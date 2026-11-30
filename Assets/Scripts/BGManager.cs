using System;
using System.IO;
using UnityEngine;

public class BGManager : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private string studioFilePath;
    private DateTime lastWriteTimeUtc = DateTime.MinValue;
    private float nextCheckTime;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject fileObject = GameObject.Find("File");
        if (fileObject == null)
        {
            Debug.LogError("BGManager: SaveFile object was not found.");
            enabled = false;
            return;
        }

        SaveFile saves = fileObject.GetComponent<SaveFile>();
        studioFilePath = Path.Combine(saves.GUPath, "CurrentStudio", "Current.oc");
        RefreshBackground(true);
    }

    void Update()
    {
        if (Time.unscaledTime < nextCheckTime)
            return;

        nextCheckTime = Time.unscaledTime + 0.5f;
        RefreshBackground(false);
    }

    void RefreshBackground(bool force)
    {
        if (spriteRenderer == null || string.IsNullOrEmpty(studioFilePath) ||
            !File.Exists(studioFilePath))
            return;

        DateTime writeTime;
        try
        {
            writeTime = File.GetLastWriteTimeUtc(studioFilePath);
        }
        catch (IOException ex)
        {
            Debug.LogWarning("BGManager: Could not inspect studio data: " + ex.Message);
            return;
        }

        if (!force && writeTime == lastWriteTimeUtc)
            return;

        lastWriteTimeUtc = writeTime;

        try
        {
            foreach (string line in File.ReadLines(studioFilePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Trim().Split(new char[] { ' ', '\t', '=', ':' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2 || !string.Equals(parts[0], "BG", StringComparison.OrdinalIgnoreCase))
                    continue;

                string backgroundId = parts[parts.Length - 1];
                string resourceName = "Assets/Backgrounds/" + backgroundId;
                Sprite background = Resources.Load<Sprite>(resourceName);

                if (background != null)
                    spriteRenderer.sprite = background;
                else
                    Debug.LogWarning("BGManager: Background resource not found: " + resourceName);

                break;
            }
        }
        catch (IOException ex)
        {
            Debug.LogWarning("BGManager: Could not read studio data: " + ex.Message);
        }
    }
}
