using UnityEngine;
using UnityEngine.UI;

/// <summary>Opens the crafting window that belongs to a specific craft option.</summary>
public class CraftItemButton : MonoBehaviour
{
    public CraftController Controller;
    public GameObject DetailPanel;

    private void Awake()
    {
        var button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(Open);
    }

    private void Open()
    {
        if (Controller != null) Controller.ShowDetail(DetailPanel);
    }
}
