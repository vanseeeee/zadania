using UnityEngine;
using UnityEngine.UI;

/// <summary>Hint bar shown while hovering UI elements. Sits at the top edge of the canvas
/// so it never covers the control that is being pointed at.</summary>
public class TooltipUI : MonoBehaviour
{
    public static TooltipUI Instance;

    public RectTransform Panel;
    public Text Label;
    public Canvas Canvas;

    private void Awake()
    {
        Instance = this;
        if (Panel != null) Panel.gameObject.SetActive(false);
    }

    public void Show(string text, Vector2 screenPosition)
    {
        if (Panel == null || string.IsNullOrEmpty(text)) return;
        Label.text = text;
        Panel.gameObject.SetActive(true);
        Panel.SetAsLastSibling();

        Panel.anchorMin = new Vector2(0.5f, 1f);
        Panel.anchorMax = new Vector2(0.5f, 1f);
        Panel.pivot = new Vector2(0.5f, 1f);
        Panel.anchoredPosition = new Vector2(0f, -18f);
        Panel.sizeDelta = new Vector2(720f, 54f);
    }

    public void Hide()
    {
        if (Panel != null) Panel.gameObject.SetActive(false);
    }
}
