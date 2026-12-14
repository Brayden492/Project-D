using TMPro;
using UnityEngine;

public class BaseHealthUI : MonoBehaviour
{
    public BaseHealth baseHealth;
    public TMP_Text healthText;

    // Updates the on screen base health display to match the bases current health

    void Update()
    {
        healthText.text = "Base Health: " +
            baseHealth.CurrentHealth + " / " +
            baseHealth.maxHealth;
    }
}
