using UnityEngine;
using UnityEngine.SceneManagement;


// Handles the main menu buttons including opening credits starting the game and quitting

public class MainMenuManager : MonoBehaviour
{
    public GameObject creditsPanel;

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Game Quit");
    }
}
