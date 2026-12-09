using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A UI-only key binding selector for module B. Saves the chosen key and restores
/// the button label when the scene is reopened. Game input rebinding belongs to
/// the later gameplay module.
/// </summary>
[RequireComponent(typeof(Button))]
public class KeybindButton : MonoBehaviour
{
    public KeyCode Key = KeyCode.W;

    private Text label;
    private bool waiting;

    private string PreferenceKey { get { return "Settings.Keybind." + gameObject.name; } }

    private void Awake()
    {
        label = GetComponentInChildren<Text>();
        Key = (KeyCode)PlayerPrefs.GetInt(PreferenceKey, (int)Key);
        var button = GetComponent<Button>();
        button.onClick.AddListener(StartRebind);
        UpdateLabel();
    }

    private void OnDisable()
    {
        waiting = false;
        UpdateLabel();
    }

    private void StartRebind()
    {
        waiting = true;
        if (label != null) label.text = "...";
    }

    private void Update()
    {
        if (!waiting) return;

        // Escape cancels a rebind without changing the saved key.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            waiting = false;
            UpdateLabel();
            return;
        }

        foreach (KeyCode code in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (!Input.GetKeyDown(code)) continue;
            string name = code.ToString();
            if (name.StartsWith("Mouse") || name.StartsWith("Joystick") || code == KeyCode.None) continue;

            Key = code;
            waiting = false;
            PlayerPrefs.SetInt(PreferenceKey, (int)Key);
            PlayerPrefs.Save();
            UpdateLabel();
            break;
        }
    }

    private void UpdateLabel()
    {
        if (label != null) label.text = Key.ToString();
    }
}
