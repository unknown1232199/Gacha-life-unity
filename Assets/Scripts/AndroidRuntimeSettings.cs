using UnityEngine;

public class AndroidRuntimeSettings : MonoBehaviour
{
    void Awake()
    {
#if UNITY_ANDROID
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        Input.multiTouchEnabled = true;
        Screen.sleepTimeout = SleepTimeout.SystemSetting;

        // Keep the default profile on larger devices and use the lightweight
        // profile on phones with 4 GB of system memory or less.
        int qualityLevel = SystemInfo.systemMemorySize <= 4096 ? 1 : 2;
        QualitySettings.SetQualityLevel(qualityLevel, true);
#endif
    }
}
