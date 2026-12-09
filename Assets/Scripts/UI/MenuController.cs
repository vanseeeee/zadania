using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Button handlers for the main menu scene.</summary>
public class MenuController : MonoBehaviour
{
    public GameObject SettingsPanel;
    public GameObject MapPanel;
    public GameObject MainButtons;
    public string GameSceneName = "Game";

    public void Play()
    {
        if (MapPanel != null) MapPanel.SetActive(true);
        if (MainButtons != null) MainButtons.SetActive(false);
    }

    public void LoadLastGame()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    public void OpenSettings()
    {
        if (SettingsPanel != null) SettingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
    }

    public void CloseMap()
    {
        if (MapPanel != null) MapPanel.SetActive(false);
        if (MainButtons != null) MainButtons.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
