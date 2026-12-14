using UnityEngine;
using UnityEngine.SceneManagement;

// Manages victory and game over and returning to gameplay or the main menu
public class GameEndManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    private bool gameEnded = false;

    // Prevents multiple end game triggers and displays the victory screen
    public void Victory()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Prevents multiple end game triggers and displays the game over screen
    public void GameOver()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Reloads the current scene and restores normal game speed
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Returns the player to the main menu and restores normal game speed
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        // Change this to your actual main menu scene name.
        SceneManager.LoadScene("MainMenu");
    }
}
