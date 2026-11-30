using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SceneFunctions : MonoBehaviour
{
    SaveFile Saves;
    public bool Transfer;
    public bool skipTOS;
    private string CharSlot;
    private string lastBackground;
    private string lastCharacter;
    private bool musicStateKnown;
    private bool musicEnabled;
    private float nextSettingsCheck;

    IEnumerator FadeIn()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite == null) yield break;

        sprite.enabled = true;
        sprite.color = new Color(0, 0, 0, 1);
        float alpha = sprite.color.a;

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.15f)
        {
            sprite.color = new Color(0, 0, 0, Mathf.Lerp(alpha, 0, t));
            yield return null;
        }

        sprite.color = new Color(0, 0, 0, 0);
    }

    IEnumerator Splash()
    {
        yield return new WaitForSeconds(2f);

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite == null) yield break;

        sprite.enabled = true;
        sprite.color = new Color(0, 0, 0, 0);

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            sprite.color = new Color(0, 0, 0, t);
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("StartScreen");
    }

    IEnumerator Menu()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite == null) yield break;

        float alpha = sprite.color.a;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            sprite.color = new Color(0, 0, 0, Mathf.Lerp(alpha, 1, t));
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("MainMenu");
    }

    public void ChangeCharacter()
    {
        if (Saves == null || EventSystem.current == null ||
            EventSystem.current.currentSelectedGameObject == null)
            return;

        string slotName = EventSystem.current.currentSelectedGameObject.name;
        if (slotName.Length <= 4)
            return;

        Saves.Save("PlayerData.dat", "CurrentCharacter", slotName.Substring(4));
        RefreshMainMenu();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        lastBackground = null;
        lastCharacter = null;
        RefreshScene(scene.name);

        switch (scene.name)
        {
            case "StartScreen":
                StartCoroutine(FadeIn());
                break;
            case "SplashScreen":
                StartCoroutine(Splash());
                break;
            case "MainMenu":
            case "Options":
                SpriteRenderer sprite = GetComponent<SpriteRenderer>();
                if (sprite != null)
                    sprite.color = new Color(0, 0, 0, 1);
                if (scene.name == "MainMenu" && Saves.Load("Options.dat", "PreloadImages") == "true")
                {
#if !UNITY_ANDROID
                    Resources.LoadAll<Texture2D>("Assets/Backgrounds");
#else
                    if (SystemInfo.systemMemorySize > 6144)
                        Resources.LoadAll<Texture2D>("Assets/Backgrounds");
#endif
                }
                StartCoroutine(FadeIn());
                break;
        }
    }

    void RefreshScene(string sceneName)
    {
        if (Saves == null)
            return;

        if (sceneName == "MainMenu")
            RefreshMainMenu();
        else if (sceneName == "Options")
            RefreshBackground();
        RefreshMusic();
    }

    void RefreshMainMenu()
    {
        if (Saves == null)
            return;

        CharSlot = Saves.Load("PlayerData.dat", "CurrentCharacter");
        if (string.IsNullOrEmpty(CharSlot))
        {
            CharSlot = "1";
            Saves.Save("PlayerData.dat", "CurrentCharacter", CharSlot);
        }

        RefreshBackground();

        GameObject slots = GameObject.Find("Slots");
        if (slots != null)
        {
            foreach (Transform slot in slots.transform)
            {
                if (slot.name.Length <= 4)
                    continue;

                Image image = slot.GetComponent<Image>();
                if (image == null)
                    continue;

                image.sprite = slot.name.Substring(4) == CharSlot
                    ? Resources.Load<Sprite>("BoxSelected")
                    : Resources.Load<Sprite>("Box");
            }
        }

        lastCharacter = CharSlot;
    }

    void RefreshBackground()
    {
        if (Saves == null)
            return;

        string character = Saves.Load("PlayerData.dat", "CurrentCharacter");
        if (string.IsNullOrEmpty(character))
            character = "1";

        string backgroundId = Saves.Load("Characters/" + character + ".oc", "BG");
        if (string.IsNullOrEmpty(backgroundId))
        {
            backgroundId = "1";
            Saves.Save("Characters/" + character + ".oc", "BG", backgroundId);
        }

        if (backgroundId == lastBackground && character == lastCharacter)
            return;

        GameObject background = GameObject.Find("Background");
        if (background != null)
        {
            SpriteRenderer renderer = background.GetComponent<SpriteRenderer>();
            if (renderer != null)
                renderer.sprite = Resources.Load<Sprite>("Assets/Backgrounds/" + backgroundId);
        }

        lastBackground = backgroundId;
        lastCharacter = character;
    }

    void RefreshMusic()
    {
        if (Saves == null)
            return;

        bool enabled = Saves.Load("PlayerData.dat", "BGM") == "true";
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            return;

        if (!musicStateKnown || enabled != musicEnabled)
        {
            musicEnabled = enabled;
            musicStateKnown = true;

            if (enabled)
            {
                if (!audioSource.isPlaying)
                    audioSource.Play();
            }
            else if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    bool StartScreenTap(out bool overUi)
    {
        overUi = false;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Began)
                    continue;

                overUi = EventSystem.current != null &&
                         EventSystem.current.IsPointerOverGameObject(touch.fingerId);
                return true;
            }

            return false;
        }

        if (!Input.GetMouseButtonDown(0))
            return false;

        overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        return true;
    }

    void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "StartScreen")
        {
            bool overUi;
            if (StartScreenTap(out overUi))
            {
                if (!GameObject.Find("Canvas").GetComponent<Canvas>().enabled &&
                    !GameObject.Find("Transfer").GetComponent<Canvas>().enabled)
                {
                    if (overUi)
                        Transfer = true;

                    if (!skipTOS)
                        GameObject.Find("Canvas").GetComponent<Canvas>().enabled = true;
                    else if (Transfer)
                    {
                        Transfer = false;
                        GameObject.Find("Transfer").GetComponent<Canvas>().enabled = true;
                        GameObject.Find("Canvas").GetComponent<Canvas>().enabled = false;
                    }
                    else
                        StartCoroutine(Menu());
                }
            }
        }

        if (Time.unscaledTime >= nextSettingsCheck)
        {
            nextSettingsCheck = Time.unscaledTime + 0.5f;

            if (sceneName == "MainMenu")
            {
                string character = Saves.Load("PlayerData.dat", "CurrentCharacter");
                if (character != lastCharacter)
                    RefreshMainMenu();
                else
                    RefreshBackground();
            }
            else if (sceneName == "Options")
                RefreshBackground();

            RefreshMusic();
        }
    }

    void OnEnable()
    {
        if (GameObject.Find("File") == null)
        {
            GameObject newFile = new GameObject("File");
            newFile.AddComponent<SaveFile>();
            DontDestroyOnLoad(newFile);
        }

        GameObject existingFade = GameObject.Find("FadeBG");
        if (existingFade == null || existingFade == gameObject)
            DontDestroyOnLoad(gameObject);
        else
        {
            Destroy(gameObject);
            return;
        }

        Saves = GameObject.Find("File").GetComponent<SaveFile>();

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.clip = Resources.Load<AudioClip>("Audio/20_popmusic");

        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshScene(SceneManager.GetActiveScene().name);
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
