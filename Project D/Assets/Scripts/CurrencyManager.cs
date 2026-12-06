using TMPro;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int startingMoney = 100;

    public TMP_Text currencyText;

    private int currentMoney;

    void Start()
    {
        currentMoney = startingMoney;
        UpdateCurrencyDisplay();
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateCurrencyDisplay();
    }

    public bool SpendMoney(int amount)
    {
        if (currentMoney < amount)
            return false;

        currentMoney -= amount;
        UpdateCurrencyDisplay();

        return true;
    }

    void UpdateCurrencyDisplay()
    {
        currencyText.text = "Money: " + currentMoney;
    }
}
