using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Adds a hover hint to any UI element.</summary>
public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public string Hint;
    public string HintKey;
    public string HintArg;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (TooltipUI.Instance == null) return;
        string text = !string.IsNullOrEmpty(HintKey)
            ? Localization.Format(HintKey, HintArg)
            : Hint;
        TooltipUI.Instance.Show(string.IsNullOrEmpty(text) ? name : text, eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipUI.Instance != null) TooltipUI.Instance.Hide();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (TooltipUI.Instance != null) TooltipUI.Instance.Hide();
    }
}
