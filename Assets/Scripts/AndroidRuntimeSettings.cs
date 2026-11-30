using UnityEngine;

public class AndroidRuntimeSettings : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
#if UNITY_ANDROID
        if (FindObjectOfType<AndroidRuntimeSettings>() != null)
            return;

        GameObject settings = new GameObject("AndroidRuntimeSettings");
        DontDestroyOnLoad(settings);
        settings.AddComponent<AndroidRuntimeSettings>();
#endif
    }

    void Awake()
    {
#if UNITY_ANDROID
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        Input.multiTouchEnabled = true;
        Screen.sleepTimeout = SleepTimeout.SystemSetting;

        int qualityLevel = SystemInfo.systemMemorySize <= 4096 ? 1 : 2;
        QualitySettings.SetQualityLevel(qualityLevel, true);
#endif
    }
}
