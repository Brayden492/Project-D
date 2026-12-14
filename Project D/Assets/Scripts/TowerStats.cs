using UnityEngine;

// Stores the damage and range and cooldown and upgrade cost for each tower level
[System.Serializable]
public class TowerLevelStats
{
    public float damage;
    public float attackRange;
    public float attackCooldown;
    public int upgradeCost;
}

public class TowerStats : MonoBehaviour
{
    public int towerCost = 100;

    public TowerLevelStats[] levels = new TowerLevelStats[3];

    private int currentLevel = 1;

    private TowerAttack towerAttack;

    // Returns the stats for the towers current level
    public TowerLevelStats GetCurrentStats()
    {
        return levels[currentLevel - 1];
    }

    // Returns the stats for the next level if an upgrade is available
    public TowerLevelStats GetNextLevelStats()
    {
        if (!CanUpgrade())
            return null;

        return levels[currentLevel];
    }

    void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();
        ApplyLevelStats();
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    // Checks whether the tower can be upgraded further
    public bool CanUpgrade()
    {
        return currentLevel < levels.Length;
    }

    // Gets the cost of upgrading to the next level
    public int GetUpgradeCost()
    {
        if (!CanUpgrade())
            return 0;

        return levels[currentLevel].upgradeCost;
    }

    // Increases the towers level and applies its new stats
    public void Upgrade()
    {
        if (!CanUpgrade())
            return;

        currentLevel++;
        ApplyLevelStats();
    }

    // Transfers the current levels stats to the towers attack system
    void ApplyLevelStats()
    {
        TowerLevelStats stats = levels[currentLevel - 1];

        towerAttack.attackDamage = stats.damage;
        towerAttack.attackRange = stats.attackRange;
        towerAttack.attackCooldown = stats.attackCooldown;
    }


    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.U))
    //    {
    //        Upgrade();

    //        Debug.Log(
    //            "Tower Level: " + currentLevel +
    //            " | Damage: " + towerAttack.attackDamage +
    //            " | Range: " + towerAttack.attackRange +
    //            " | Cooldown: " + towerAttack.attackCooldown
    //        );
    //    }
    //}
}
