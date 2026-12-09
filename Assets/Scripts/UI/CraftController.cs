using UnityEngine;
using UnityEngine.UI;

/// <summary>Handles opening craft categories, item windows and the anvil toggle.</summary>
public class CraftController : MonoBehaviour
{
    public GameObject[] Sections;
    public GameObject[] DetailPanels;

    private int currentSection = -1;

    public void ToggleFirstSection()
    {
        ShowSection(currentSection < 0 ? 0 : -1);
    }

    public void ShowSection(int index)
    {
        if (Sections == null || index < -1 || index >= Sections.Length) return;
        // Pressing the same category again hides it, just like the anvil panel.
        if (index == currentSection)
        {
            HideAllSections();
            HideAllDetails();
            currentSection = -1;
            return;
        }

        for (int i = 0; i < Sections.Length; i++)
        {
            if (Sections[i] != null) Sections[i].SetActive(i == index);
        }
        HideAllDetails();
        currentSection = index;
    }

    public void HideAllSections()
    {
        if (Sections == null) return;
        currentSection = -1;
        for (int i = 0; i < Sections.Length; i++)
        {
            if (Sections[i] != null) Sections[i].SetActive(false);
        }
    }

    public void ShowSection0() { ShowSection(0); }
    public void ShowSection1() { ShowSection(1); }
    public void ShowSection2() { ShowSection(2); }
    public void ShowSection3() { ShowSection(3); }
    public void ShowSection4() { ShowSection(4); }
    public void ShowSection5() { ShowSection(5); }

    public void HideAllDetails()
    {
        if (DetailPanels == null) return;
        for (int i = 0; i < DetailPanels.Length; i++)
        {
            if (DetailPanels[i] != null) DetailPanels[i].SetActive(false);
        }
    }

    public void ShowDetail(GameObject panel)
    {
        if (panel != null && panel.activeSelf)
        {
            panel.SetActive(false);
            return;
        }
        HideAllDetails();
        if (panel != null) panel.SetActive(true);
    }

    public void Craft()
    {
        Debug.Log("Craft requested.");
    }
}
