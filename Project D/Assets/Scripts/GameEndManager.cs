using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    private bool gameEnded = false;

    public void Victory()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        // Change this to your actual main menu scene name.
        SceneManager.LoadScene("MainMenu");
    }
}
