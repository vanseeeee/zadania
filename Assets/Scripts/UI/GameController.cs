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
    private bool gameOver;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && !paused && !gameOver) ToggleCraft();
        if (!Input.GetKeyDown(KeyCode.Escape) || gameOver) return;
        if (paused) Resume();
        else TogglePause();
    }

    public void TogglePause()
    {
        if (gameOver) return;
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
        bool opening = !CraftRoot.activeSelf;
        CraftRoot.SetActive(opening);
        if (opening)
        {
            var craft = CraftRoot.GetComponent<CraftController>();
            if (craft != null)
            {
                craft.HideAllSections();
                craft.HideAllDetails();
                craft.ShowSection(0);
            }
        }
    }

    public void ShowGameOver()
    {
        gameOver = true;
        paused = false;
        if (PausePanel != null) PausePanel.SetActive(false);
        if (GameOverPanel != null) GameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void HideGameOver()
    {
        gameOver = false;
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
