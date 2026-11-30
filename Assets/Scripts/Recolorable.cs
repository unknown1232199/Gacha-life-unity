using UnityEngine;

public class Recolorable : MonoBehaviour
{
    public string ColorKey1;
    public string ColorKey2;
    public bool rawColor;

    private SaveFile saves;
    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock properties;
    private string currentCharacter;
    private string lastColor1;
    private string lastColor2;
    private float nextRefreshTime;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        properties = new MaterialPropertyBlock();
        FindSaveFile();
    }

    void Start()
    {
        RefreshColors(true);
    }

    void Update()
    {
        if (Time.unscaledTime < nextRefreshTime)
            return;

        nextRefreshTime = Time.unscaledTime + 0.5f;
        RefreshColors(false);
    }

    void FindSaveFile()
    {
        if (saves != null)
            return;

        GameObject fileObject = GameObject.Find("File");
        if (fileObject != null)
            saves = fileObject.GetComponent<SaveFile>();
    }

    bool TryReadColor(string value, out Color color)
    {
        if (string.IsNullOrEmpty(value))
        {
            color = Color.white;
            return false;
        }

        string html = value.StartsWith("#") ? value : "#" + value;
        return ColorUtility.TryParseHtmlString(html, out color);
    }

    void RefreshColors(bool force)
    {
        FindSaveFile();

        if (saves == null || spriteRenderer == null)
            return;

        string character = saves.Load("PlayerData.dat", "CurrentCharacter");
        if (string.IsNullOrEmpty(character))
            character = "1";

        string characterPath = "Characters/" + character + ".oc";
        string color1 = saves.Load(characterPath, ColorKey1);
        string color2 = rawColor ? "" : saves.Load(characterPath, ColorKey2);

        if (!force && character == currentCharacter &&
            color1 == lastColor1 && color2 == lastColor2)
            return;

        currentCharacter = character;
        lastColor1 = color1;
        lastColor2 = color2;

        Color parsedColor1;
        if (!TryReadColor(color1, out parsedColor1))
            return;

        if (rawColor)
        {
            spriteRenderer.color = parsedColor1;
            return;
        }

        Color parsedColor2;
        if (!TryReadColor(color2, out parsedColor2))
            return;

        spriteRenderer.GetPropertyBlock(properties);
        properties.SetColor("_RemapColor1", parsedColor1);
        properties.SetColor("_RemapColor2", parsedColor2);
        spriteRenderer.SetPropertyBlock(properties);
    }
}
