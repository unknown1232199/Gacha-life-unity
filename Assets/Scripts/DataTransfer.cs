using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Unity.SharpZipLib.Utils;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class DataTransfer : MonoBehaviour
{
    private TcpListener listener;
    private volatile bool hostFiles;
    private byte[] data;
    private string saveDirectory = "";

    void SetStatus(string message)
    {
        Transform status = transform.Find("Start/Text");
        if (status == null)
            status = transform.Find("Start");

        Text label = status != null ? status.GetComponent<Text>() : null;
        if (label != null)
            label.text = message;
    }

    string GetLocalIPv4Address()
    {
        try
        {
            foreach (IPAddress address in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (address.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(address))
                    return address.ToString();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Could not determine the local IP address: " + ex.Message);
        }

        return "IP NOT FOUND";
    }

    void HandleClient(TcpClient client)
    {
        using (client)
        {
            try
            {
                client.ReceiveTimeout = 5000;
                client.SendTimeout = 15000;

                using (NetworkStream stream = client.GetStream())
                {
                    byte[] requestBuffer = new byte[8192];
                    int totalRead = 0;
                    bool headersComplete = false;

                    while (totalRead < requestBuffer.Length && !headersComplete)
                    {
                        int read = stream.Read(requestBuffer, totalRead,
                            requestBuffer.Length - totalRead);

                        if (read <= 0)
                            return;

                        totalRead += read;
                        string requestPart = Encoding.ASCII.GetString(requestBuffer, 0, totalRead);
                        headersComplete = requestPart.IndexOf("\r\n\r\n", StringComparison.Ordinal) >= 0;
                    }

                    string request = Encoding.ASCII.GetString(requestBuffer, 0, totalRead);
                    if (!request.StartsWith("GET / ", StringComparison.Ordinal))
                    {
                        byte[] notFound = Encoding.ASCII.GetBytes(
                            "HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
                        stream.Write(notFound, 0, notFound.Length);
                        return;
                    }

                    byte[] payload = data;
                    if (payload == null)
                        return;

                    string headers = "HTTP/1.1 200 OK\r\n" +
                                     "Content-Type: application/zip\r\n" +
                                     "Content-Length: " + payload.Length + "\r\n" +
                                     "Connection: close\r\n\r\n";
                    byte[] headerBytes = Encoding.ASCII.GetBytes(headers);
                    stream.Write(headerBytes, 0, headerBytes.Length);
                    stream.Write(payload, 0, payload.Length);
                    stream.Flush();
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Save transfer client disconnected: " + ex.Message);
            }
        }
    }

    void HandleRequests(TcpListener activeListener)
    {
        while (hostFiles)
        {
            try
            {
                TcpClient client = activeListener.AcceptTcpClient();
                ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
            }
            catch (SocketException)
            {
                if (hostFiles)
                    Debug.LogWarning("Save transfer server stopped after a socket error.");
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
        }
    }

    IEnumerator StartClientCoroutine(string ipAddress, int port)
    {
        string url = "http://" + ipAddress + ":" + port + "/";
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 30;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SetStatus("Error: " + request.error);
                Debug.LogError("Error connecting to save server: " + request.error);
                yield break;
            }

            string zipPath = Path.Combine(saveDirectory, "RestoredSaves.zip");
            string lifePath = Path.Combine(saveDirectory, "Life");
            string backupPath = Path.Combine(saveDirectory,
                "RestoreBackup-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));

            try
            {
                Directory.CreateDirectory(saveDirectory);
                File.WriteAllBytes(zipPath, request.downloadHandler.data);

                if (Directory.Exists(lifePath))
                    Directory.Move(lifePath, backupPath);

                try
                {
                    ZipUtility.UncompressFromZip(zipPath, null, lifePath);
                    SetStatus("Successfully downloaded!");
                }
                catch
                {
                    if (Directory.Exists(lifePath))
                        Directory.Delete(lifePath, true);

                    if (Directory.Exists(backupPath))
                        Directory.Move(backupPath, lifePath);

                    throw;
                }
            }
            catch (Exception ex)
            {
                SetStatus("Restore failed: " + ex.Message);
                Debug.LogError("Could not restore transferred saves: " + ex);
            }
            finally
            {
                if (File.Exists(zipPath))
                    File.Delete(zipPath);
            }
        }
    }

    public void StartServer()
    {
        if (hostFiles)
        {
            SetStatus("Server is already running.");
            return;
        }

        int port;
        if (!int.TryParse(transform.Find("BG/Port").GetComponent<InputField>().text, out port) ||
            port < 1024 || port > 65535)
        {
            SetStatus("Enter a valid port (1024-65535).");
            return;
        }

        try
        {
            string lifePath = Path.Combine(saveDirectory, "Life");
            if (!Directory.Exists(lifePath))
            {
                SetStatus("No save folder was found.");
                return;
            }

            SetStatus("Compressing save files...");
            string zipPath = Path.Combine(saveDirectory, "Life.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            ZipUtility.CompressFolderToZip(zipPath, null, lifePath);
            data = File.ReadAllBytes(zipPath);
            File.Delete(zipPath);

            TcpListener activeListener = new TcpListener(IPAddress.Any, port);
            activeListener.Start();
            listener = activeListener;
            hostFiles = true;

            ThreadPool.QueueUserWorkItem(_ => HandleRequests(activeListener));

            string ipAddress = GetLocalIPv4Address();
            SetStatus(ipAddress == "IP NOT FOUND"
                ? "Server running on port " + port
                : "Server running: " + ipAddress + ":" + port);
        }
        catch (Exception ex)
        {
            hostFiles = false;
            if (listener != null)
            {
                listener.Stop();
                listener = null;
            }

            SetStatus("Server error: " + ex.Message);
            Debug.LogError("Could not start save transfer server: " + ex);
        }
    }

    public void StartClient()
    {
        string ipAddress = transform.Find("BG/IP").GetComponent<InputField>().text.Trim();
        string portText = transform.Find("BG/Port").GetComponent<InputField>().text;

        int port;
        IPAddress parsedAddress;
        if (!int.TryParse(portText, out port) || port < 1 || port > 65535 ||
            !IPAddress.TryParse(ipAddress, out parsedAddress))
        {
            SetStatus("Enter a valid IPv4 address and port.");
            return;
        }

        StartCoroutine(StartClientCoroutine(ipAddress, port));
    }

    public void StopServer()
    {
        hostFiles = false;

        if (listener != null)
        {
            listener.Stop();
            listener = null;
        }

        data = null;
        SetStatus("Server stopped.");
    }

    public void CloseScreen()
    {
        StopServer();

        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null)
            canvas.enabled = false;
    }

    void Start()
    {
        GameObject fileObject = GameObject.Find("File");
        if (fileObject == null)
        {
            SetStatus("Save system is unavailable.");
            enabled = false;
            return;
        }

        SaveFile saves = fileObject.GetComponent<SaveFile>();
        saveDirectory = saves.GUPath;

        if (SceneManager.GetActiveScene().name == "Options")
        {
            string ipAddress = GetLocalIPv4Address();
            Transform ipText = transform.Find("BG/IP/BG/Text");
            Text label = ipText != null ? ipText.GetComponent<Text>() : null;
            if (label != null)
                label.text = ipAddress;
        }
    }

    void OnDestroy()
    {
        StopServer();
    }
}
