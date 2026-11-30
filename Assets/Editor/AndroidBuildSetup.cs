using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildSetup
{
    private const string ApplicationId = "com.unknown1232199.gachalifeunity";
    private const string OutputPath = "Builds/Android/GachaLifeUnity.apk";

    private static readonly string[] BuildScenes =
    {
        "Assets/Scenes/SplashScreen.unity",
        "Assets/Scenes/StartScreen.unity",
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/Options.unity"
    };

    [MenuItem("Gacha Life/Android/Apply Android Build Settings")]
    public static void ApplyAndroidBuildSettings()
    {
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, ApplicationId);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Landscape;
        PlayerSettings.runInBackground = false;
        PlayerSettings.stripEngineCode = true;

        var scenes = new List<EditorBuildSettingsScene>();
        foreach (string scenePath in BuildScenes)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            else
                Debug.LogWarning("Android build scene not found, skipping: " + scenePath);
        }

        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("Android build settings applied. Included scenes: " + scenes.Count);
    }

    [MenuItem("Gacha Life/Android/Build APK")]
    public static void BuildAndroidApk()
    {
        ApplyAndroidBuildSettings();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.LogError("Switch the active Build Target to Android, then run Build APK again.");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettingsSceneList(),
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("Android APK created: " + OutputPath + " (" + report.summary.totalSize + " bytes)");
        else
            Debug.LogError("Android build failed: " + report.summary.result + ". Check the Unity Editor log for details.");
    }

    private static string[] EditorBuildSettingsSceneList()
    {
        var enabledScenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
                enabledScenes.Add(scene.path);
        }
        return enabledScenes.ToArray();
    }
}