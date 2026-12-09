using UnityEngine;

/// <summary>Opens the game over screen on F11.</summary>
public class GameOverHotkey : MonoBehaviour
{
    public GameController Controller;

    private void Update()
    {
        if (Controller == null) return;
        if (Input.GetKeyDown(KeyCode.F11)) Controller.ShowGameOver();
    }
}
