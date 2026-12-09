using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Game scene state: pause, game over, audio and scene reload.</summary>
public class GameController : MonoBehaviour
{
    public GameObject PausePanel;
    public GameObject GameOverPanel;
    public GameObject CraftRoot;
    public string NewGameScene = "Game";

    private bool paused;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (paused) Resume();
        else if (PausePanel != null && PausePanel.activeSelf == false) TogglePause();
    }

    public void TogglePause()
    {
        paused = !paused;
        if (PausePanel != null) PausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void Resume()
    {
        paused = false;
        if (PausePanel != null) PausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ToggleCraft()
    {
        if (CraftRoot == null) return;
        CraftRoot.SetActive(!CraftRoot.activeSelf);
    }

    public void ShowGameOver()
    {
        if (GameOverPanel != null) GameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void HideGameOver()
    {
        if (GameOverPanel != null) GameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void NewGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(NewGameScene);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("HasSave", 1);
        PlayerPrefs.Save();
        Debug.Log("Game saved.");
    }

    public void LoadGame()
    {
        Debug.Log("Load last save requested.");
    }

    public void ToggleAudio()
    {
        AudioListener.volume = AudioListener.volume > 0.5f ? 0f : 1f;
    }
}
