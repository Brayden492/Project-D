using TMPro;
using UnityEngine;

// Allows the player to change the games speed during gameplay
public class GameSpeedManager : MonoBehaviour
{
    public TMP_Text speedButtonText;

    private int currentSpeed = 1;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateButtonText();
    }

    // Cycles between 1x and 2x and 3x game speed
    public void CycleSpeed()
    {
        currentSpeed++;

        if (currentSpeed > 3)
        {
            currentSpeed = 1;
        }

        Time.timeScale = currentSpeed;

        UpdateButtonText();
    }

    void UpdateButtonText()
    {
        speedButtonText.text = currentSpeed + "x";
    }
}
