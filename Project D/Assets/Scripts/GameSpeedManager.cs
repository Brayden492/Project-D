using TMPro;
using UnityEngine;

public class GameSpeedManager : MonoBehaviour
{
    public TMP_Text speedButtonText;

    private int currentSpeed = 1;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateButtonText();
    }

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
