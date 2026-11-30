using UnityEditor;
using UnityEngine;

public static class AndroidAssetOptimization
{
    [MenuItem("Build/Android/Optimize Music Memory")]
    public static void OptimizeMusicMemory()
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Resources" });
        int updated = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!IsBackgroundMusic(path))
                continue;

            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null)
                continue;

            AudioImporterSampleSettings settings = importer.GetOverrideSampleSettings("Android");
            settings.loadType = AudioClipLoadType.Streaming;
            importer.SetOverrideSampleSettings("Android", settings);

            if (AssetDatabase.WriteImportSettingsIfDirty(path))
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                updated++;
            }
        }

        Debug.Log("Android music streaming settings updated for " + updated + " audio assets.");
    }

    static bool IsBackgroundMusic(string path)
    {
        string fileName = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
        return fileName.Contains("music") ||
               fileName == "bgm" ||
               fileName == "title" ||
               fileName == "20_popmusic";
    }
}
