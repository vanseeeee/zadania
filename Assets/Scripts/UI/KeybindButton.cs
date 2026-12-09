using UnityEngine;
using UnityEngine.UI;

/// <summary>Lets the player rebind a key by pressing it.</summary>
public class KeybindButton : MonoBehaviour
{
    public KeyCode Key = KeyCode.W;

    private Text label;
    private bool waiting;

    private void Awake()
    {
        label = GetComponentInChildren<Text>();
        var button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(StartRebind);
        if (label != null) label.text = Key.ToString();
    }

    private void StartRebind()
    {
        waiting = true;
        if (label != null) label.text = "...";
    }

    private void Update()
    {
        if (!waiting) return;
        foreach (KeyCode code in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (!Input.GetKeyDown(code)) continue;
            string name = code.ToString();
            if (name.StartsWith("Mouse") || name.StartsWith("Joystick")) continue;
            Key = code;
            waiting = false;
            if (label != null) label.text = name;
            break;
        }
    }
}
