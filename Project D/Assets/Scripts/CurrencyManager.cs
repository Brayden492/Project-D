using TMPro;
using UnityEngine;

// Manages the players money including earning and spending and displaying currency.
public class CurrencyManager : MonoBehaviour
{
    public int startingMoney = 100;

    public TMP_Text currencyText;

    private int currentMoney;

    // Sets the players starting money when the game begins
    void Start()
    {
        currentMoney = startingMoney;
        UpdateCurrencyDisplay();
    }

    // Adds money to the players total and updates the display
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateCurrencyDisplay();
    }

    // Attempts to spend money and returns false if the player cannot afford it
    public bool SpendMoney(int amount)
    {
        if (currentMoney < amount)
            return false;

        currentMoney -= amount;
        UpdateCurrencyDisplay();

        return true;
    }

    // Updates the on screen currency amount
    void UpdateCurrencyDisplay()
    {
        currencyText.text = "Money: " + currentMoney;
    }
}
