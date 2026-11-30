using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class SaveFile : MonoBehaviour
{
    private sealed class SaveCacheEntry
    {
        public DateTime LastWriteUtc;
        public JObject Data;
    }

    private readonly Dictionary<string, SaveCacheEntry> cache =
        new Dictionary<string, SaveCacheEntry>();

    public string GUPath = "";
    public string SaveDirectory = "";

    void Awake()
    {
        if (SystemInfo.deviceType == DeviceType.Handheld)
            GUPath = Application.persistentDataPath;
        else
            GUPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GachaUnity");

        SaveDirectory = Path.Combine(GUPath, "Life");
        Directory.CreateDirectory(SaveDirectory);
    }

    string GetSavePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Save path cannot be empty.", nameof(path));

        string normalized = path.Replace('\\', Path.DirectorySeparatorChar)
                                .Replace('/', Path.DirectorySeparatorChar);

        if (Path.IsPathRooted(normalized))
            throw new ArgumentException("Save path must be relative.", nameof(path));

        foreach (string part in normalized.Split(Path.DirectorySeparatorChar))
        {
            if (part == "..")
                throw new ArgumentException("Save path cannot leave the save directory.", nameof(path));
        }

        string fullPath = Path.GetFullPath(Path.Combine(SaveDirectory, normalized));
        string root = Path.GetFullPath(SaveDirectory) + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Save path must stay inside the save directory.", nameof(path));

        return fullPath;
    }

    JObject ReadObject(string path, bool preserveCorruptFile)
    {
        if (!File.Exists(path))
            return new JObject();

        try
        {
            return JObject.Parse(File.ReadAllText(path));
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Could not read save file '" + path + "': " + ex.Message);

            if (preserveCorruptFile)
            {
                string backupPath = path + ".corrupt." + DateTime.UtcNow.Ticks;
                File.Copy(path, backupPath, false);
            }

            return new JObject();
        }
    }

    public void Save(string path, string varName, string varData)
    {
        if (string.IsNullOrWhiteSpace(varName))
            throw new ArgumentException("Save key cannot be empty.", nameof(varName));

        string purePath = GetSavePath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(purePath));

        JObject data = ReadObject(purePath, true);
        data[varName] = varData ?? "";

        string tempPath = purePath + ".tmp";
        File.WriteAllText(tempPath, data.ToString(Formatting.Indented));

        if (File.Exists(purePath))
        {
            string backupPath = purePath + ".bak";
            File.Copy(purePath, backupPath, true);
            File.Delete(purePath);
        }

        File.Move(tempPath, purePath);

        cache[purePath] = new SaveCacheEntry
        {
            LastWriteUtc = File.GetLastWriteTimeUtc(purePath),
            Data = data
        };
    }

    public string Load(string path, string varName)
    {
        try
        {
            string purePath = GetSavePath(path);
            if (!File.Exists(purePath))
            {
                cache.Remove(purePath);
                return "";
            }

            DateTime lastWrite = File.GetLastWriteTimeUtc(purePath);
            SaveCacheEntry entry;
            if (!cache.TryGetValue(purePath, out entry) || entry.LastWriteUtc != lastWrite)
            {
                entry = new SaveCacheEntry
                {
                    LastWriteUtc = lastWrite,
                    Data = JObject.Parse(File.ReadAllText(purePath))
                };
                cache[purePath] = entry;
            }

            JObject data = entry.Data;
            JToken value = data[varName];

            if (value == null || value.Type == JTokenType.Null)
                return "";

            return value.Type == JTokenType.String ? (string)value : value.ToString();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Could not load save value '" + varName + "' from '" + path + "': " + ex.Message);
            return "";
        }
    }

    void OnEnable()
    {
        GameObject existing = GameObject.Find("File");
        if (existing == null || existing == gameObject)
            DontDestroyOnLoad(gameObject);
        else
            Destroy(gameObject);
    }
}
