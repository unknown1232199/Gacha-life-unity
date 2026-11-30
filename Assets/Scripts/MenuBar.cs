using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuBar : MonoBehaviour
{
    public void Click(string toScene)
    {
        if (string.IsNullOrEmpty(toScene))
        {
            Debug.LogWarning("Menu navigation was called without a scene name.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(toScene))
        {
            Debug.LogWarning("The scene '" + toScene +
                "' is not included in this build or is not present in the project yet.");
            return;
        }

        SceneManager.LoadScene(toScene);
    }
}
