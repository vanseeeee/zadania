using UnityEngine;
using UnityEngine.UI;

/// <summary>Marks a Text as localized. Refreshes itself whenever the language changes.</summary>
[RequireComponent(typeof(Text))]
public class LocalizedText : MonoBehaviour
{
    public string Key;

    private Text label;

    private void Awake()
    {
        label = GetComponent<Text>();
        Refresh();
    }

    private void OnEnable()
    {
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.LanguageChanged -= Refresh;
    }

    public void Refresh()
    {
        if (label == null) label = GetComponent<Text>();
        if (label != null && !string.IsNullOrEmpty(Key)) label.text = Localization.Get(Key);
    }
}
