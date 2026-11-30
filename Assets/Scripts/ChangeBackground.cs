using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChangeBackground : MonoBehaviour
{
    private int currentPage = 1;
    private const int BackgroundCount = 600;
    private const int ItemsPerPage = 25;
    private int maxPages = 24;
    private SaveFile saves;
    private GameObject funcs;

    void PlaySound(string clipName)
    {
        if (funcs == null)
            return;

        AudioSource audio = funcs.GetComponent<AudioSource>();
        AudioClip clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (audio != null && clip != null)
            audio.PlayOneShot(clip);
    }

    bool TryGetSelectedBackground(out int background)
    {
        background = 0;
        GameObject selected = EventSystem.current != null
            ? EventSystem.current.currentSelectedGameObject
            : null;

        if (selected == null || selected.name.Length <= 2)
            return false;

        int itemNumber;
        if (!int.TryParse(selected.name.Substring(2), out itemNumber) ||
            itemNumber < 1 || itemNumber > ItemsPerPage)
            return false;

        background = (currentPage - 1) * ItemsPerPage + itemNumber;
        return background >= 1 && background <= BackgroundCount;
    }

    public void switchBG()
    {
        int background;
        if (saves == null || !TryGetSelectedBackground(out background))
            return;

        string character = saves.Load("PlayerData.dat", "CurrentCharacter");
        if (string.IsNullOrEmpty(character))
            character = "1";

        saves.Save("Characters/" + character + ".oc", "BG", background.ToString());
        PlaySound("click");

        Canvas canvas = transform.parent != null ? transform.parent.GetComponent<Canvas>() : null;
        if (canvas != null)
            canvas.enabled = false;
    }

    void RefreshPage()
    {
        foreach (Transform child in transform)
        {
            if (child.name.Length <= 2)
                continue;

            int itemNumber;
            if (!int.TryParse(child.name.Substring(2), out itemNumber) ||
                itemNumber < 1 || itemNumber > ItemsPerPage)
                continue;

            int backgroundId = (currentPage - 1) * ItemsPerPage + itemNumber;
            if (backgroundId > BackgroundCount)
                continue;

            Sprite sprite = Resources.Load<Sprite>("Assets/Backgrounds/" + backgroundId);
            if (child.childCount > 0)
            {
                Image image = child.GetChild(0).GetComponent<Image>();
                if (image != null)
                    image.sprite = sprite;
            }
        }

        Transform pageNumber = transform.parent != null
            ? transform.parent.Find("PageNumber")
            : null;

        if (pageNumber != null)
        {
            Text label = pageNumber.GetComponent<Text>();
            if (label != null)
                label.text = "Page\n" + currentPage + "/" + maxPages;
        }
    }

    public void Open()
    {
        if (saves == null)
            return;

        string character = saves.Load("PlayerData.dat", "CurrentCharacter");
        if (string.IsNullOrEmpty(character))
            character = "1";

        int background;
        if (!int.TryParse(saves.Load("Characters/" + character + ".oc", "BG"), out background))
            background = 1;

        background = Mathf.Clamp(background, 1, BackgroundCount);
        currentPage = Mathf.Clamp(Mathf.CeilToInt(background / (float)ItemsPerPage), 1, maxPages);
        RefreshPage();

        Canvas canvas = transform.parent != null ? transform.parent.GetComponent<Canvas>() : null;
        if (canvas != null)
            canvas.enabled = true;

        PlaySound("click");
    }

    public void Close()
    {
        Canvas canvas = transform.parent != null ? transform.parent.GetComponent<Canvas>() : null;
        if (canvas != null)
            canvas.enabled = false;

        PlaySound("cancel");
    }

    public void MovePage(bool right)
    {
        currentPage = right
            ? (currentPage >= maxPages ? 1 : currentPage + 1)
            : (currentPage <= 1 ? maxPages : currentPage - 1);

        RefreshPage();
        PlaySound("click");
    }

    void Start()
    {
        GameObject fileObject = GameObject.Find("File");
        if (fileObject != null)
            saves = fileObject.GetComponent<SaveFile>();

        funcs = GameObject.Find("FadeBG");
        maxPages = Mathf.CeilToInt(BackgroundCount / (float)ItemsPerPage);
        RefreshPage();
    }
}
