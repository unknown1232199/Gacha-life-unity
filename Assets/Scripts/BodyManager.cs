using System.IO;
using UnityEngine;

public class BodyManager : MonoBehaviour
{
    void Start()
    {
        TextAsset offsets = Resources.Load<TextAsset>("BodyOffset");
        if (offsets != null)
        {
            Debug.Log(offsets.text);
            return;
        }

#if UNITY_EDITOR
        string editorPath = Path.Combine(Application.dataPath, "Code", "BodyOffset.txt");
        if (File.Exists(editorPath))
            Debug.Log(File.ReadAllText(editorPath));
        else
            Debug.LogWarning("BodyOffset.txt was not found. Body offsets will use their defaults.");
#else
        Debug.LogWarning("BodyOffset.txt is not included in Resources. Body offsets will use their defaults.");
#endif
    }
}
