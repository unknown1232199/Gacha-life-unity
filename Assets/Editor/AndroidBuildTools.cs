using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildTools
{
    private const string DefaultApplicationId = "com.unknown1232199.gachalifeunity";
    private const string OutputPath = "Builds/Android/GachaLifeUnity.apk";

    [MenuItem("Build/Android/Build APK")]
    public static void BuildApk()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("Could not switch the active build target to Android.");
            return;
        }

        string[] scenes =
        {
            "Assets/Scenes/SplashScreen.unity",
            "Assets/Scenes/StartScreen.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Options.unity",
            "Assets/Scenes/Games.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene))
            {
                Debug.LogError("Required Android scene is missing: " + scene);
                return;
            }
        }

        string applicationId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
        if (string.IsNullOrEmpty(applicationId))
        {
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android, DefaultApplicationId);
        }

        PlayerSettings.Android.forceInternetPermission = true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        AndroidAssetOptimization.OptimizeMusicMemory();
        EditorUserBuildSettings.buildAppBundle = false;
        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Android APK created: " + OutputPath +
                      " (" + report.summary.totalSize + " bytes)");
        }
        else
        {
            Debug.LogError("Android build failed: " + report.summary.result +
                           ". Check the Editor log for the first compiler or Gradle error.");
        }
    }
}
