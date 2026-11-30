using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Options : MonoBehaviour
{
    public bool toggle;
    public string toggleOnValue;
    public string toggleOffValue;
    public bool buttonName = true;
    public UnityEvent ClickAction;

    SaveFile GetSaves()
    {
        GameObject fileObject = GameObject.Find("File");
        return fileObject != null ? fileObject.GetComponent<SaveFile>() : null;
    }

    void updateText()
    {
        SaveFile saves = GetSaves();
        if (toggle && saves != null)
        {
            string value = saves.Load("PlayerData.dat", transform.name);
            if (string.IsNullOrEmpty(value))
            {
                value = "false";
                saves.Save("PlayerData.dat", transform.name, value);
            }

            string textValue = value == "false" ? toggleOffValue : toggleOnValue;
            Transform labelTransform = transform.Find("Text");
            Text label = labelTransform != null ? labelTransform.GetComponent<Text>() : null;
            if (label != null)
                label.text = transform.name + "\n" + textValue;

            Image image = GetComponent<Image>();
            if (image != null)
                image.sprite = Resources.Load<Sprite>(value == "false" ? "OptionOff" : "OptionOn");
        }
        else if (buttonName)
        {
            Transform labelTransform = transform.Find("Text");
            Text label = labelTransform != null ? labelTransform.GetComponent<Text>() : null;
            if (label != null)
                label.text = transform.name;
        }
        else
        {
            Transform labelTransform = transform.Find("Text");
            Text label = labelTransform != null ? labelTransform.GetComponent<Text>() : null;
            if (label != null)
                label.text = "";
        }
    }

    void Start()
    {
        updateText();
    }

    public void Click()
    {
        if (toggle)
        {
            SaveFile saves = GetSaves();
            if (saves == null)
                return;

            string currentValue = saves.Load("PlayerData.dat", transform.name);
            string nextValue = currentValue == "true" ? "false" : "true";
            saves.Save("PlayerData.dat", transform.name, nextValue);
            updateText();
        }
        else if (ClickAction != null)
            ClickAction.Invoke();
    }

    public void ToggleFullscreen()
    {
#if UNITY_ANDROID || UNITY_IOS
        Screen.fullScreen = true;
#else
        Screen.fullScreen = !Screen.fullScreen;
#endif
    }

    public void openTransfer()
    {
        GameObject menu = GameObject.Find("Menus/Transfer");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = true;
    }

    public void closeTransfer()
    {
        GameObject menu = GameObject.Find("Menus/Transfer");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = false;
    }

    public void openCredits()
    {
        GameObject menu = GameObject.Find("Menus/Credits");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = true;
    }

    public void closeCredits()
    {
        GameObject menu = GameObject.Find("Menus/Credits");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = false;
    }

    public void openMusic()
    {
        GameObject menu = GameObject.Find("Menus/CreditsMusic");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = true;
    }

    public void closeMusic()
    {
        GameObject menu = GameObject.Find("Menus/CreditsMusic");
        if (menu != null)
            menu.GetComponent<Canvas>().enabled = false;
    }

    public void openNpc()
    {
        Debug.Log("NPC credits panel is not available in this project build.");
    }

    public void closeNpc()
    {
        Debug.Log("NPC credits panel is not available in this project build.");
    }

    public void openSaves()
    {
        SaveFile saves = GetSaves();
        if (saves == null)
            return;

#if UNITY_STANDALONE_WIN
        System.Diagnostics.Process.Start("explorer.exe", "/select," + saves.SaveDirectory);
#else
        Debug.Log("Save files are stored at: " + saves.SaveDirectory);
#endif
    }
}
