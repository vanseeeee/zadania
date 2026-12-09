using UnityEngine;
using UnityEngine.UI;

/// <summary>Opens a crafting category section.</summary>
public class SectionButton : MonoBehaviour
{
    public CraftController Controller;
    public int Index;

    private void Awake()
    {
        var button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(Open);
    }

    private void Open()
    {
        if (Controller != null) Controller.ShowSection(Index);
    }
}
