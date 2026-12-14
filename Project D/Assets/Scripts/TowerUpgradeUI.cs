using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Handles the tower upgrade menu and displays tower stats and upgrade options
public class TowerUpgradeUI : MonoBehaviour
{
    public GameObject upgradePanel;

    public TMP_Text towerNameText;
    public TMP_Text towerLevelText;
    public TMP_Text damageText;
    public TMP_Text rangeText;
    public TMP_Text cooldownText;
    public TMP_Text nextUpgradeText;

    public Button upgradeButton;

    public CurrencyManager currencyManager;

    private TowerStats selectedTower;

    // Opens the upgrade panel for the tower the player selected
    public void SelectTower(TowerStats tower)
    {
        selectedTower = tower;
        upgradePanel.SetActive(true);
        UpdatePanel();
    }

    // Closes the upgrade panel and clears the selected tower
    public void ClosePanel()
    {
        selectedTower = null;
        upgradePanel.SetActive(false);
    }

    // Purchases an upgrade if the player has enough money
    public void UpgradeSelectedTower()
    {
        if (selectedTower == null || !selectedTower.CanUpgrade())
            return;

        int cost = selectedTower.GetUpgradeCost();

        if (currencyManager.SpendMoney(cost))
        {
            selectedTower.Upgrade();
            UpdatePanel();
        }
    }

    // Updates the panel with the selected towers current stats and next upgrade
    void UpdatePanel()
    {
        if (selectedTower == null)
            return;

        TowerLevelStats current =
            selectedTower.GetCurrentStats();

        towerNameText.text = selectedTower.gameObject.name.Replace("(Clone)", "").Trim();
        towerLevelText.text = "Level " + selectedTower.GetCurrentLevel();

        damageText.text = "Damage: " + current.damage;
        rangeText.text = "Range: " + current.attackRange;
        cooldownText.text =
            "Attack Cooldown: " + current.attackCooldown;

        if (selectedTower.CanUpgrade())
        {
            TowerLevelStats next =
                selectedTower.GetNextLevelStats();

            nextUpgradeText.text =
                "Next Level: " + (selectedTower.GetCurrentLevel() + 1) +
                "\nDamage: " + next.damage +
                "\nRange: " + next.attackRange +
                "\nCooldown: " + next.attackCooldown;

            upgradeButton.gameObject.SetActive(true);
            upgradeButton.GetComponentInChildren<TMP_Text>().text =
                "Upgrade - $" + selectedTower.GetUpgradeCost();

            upgradeButton.interactable =
                currencyManager != null;
        }
        else
        {
            nextUpgradeText.text = "Maximum Level Reached";
            upgradeButton.gameObject.SetActive(false);
        }
    }
}
