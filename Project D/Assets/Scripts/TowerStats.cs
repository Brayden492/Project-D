using UnityEngine;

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

    public TowerLevelStats GetCurrentStats()
    {
        return levels[currentLevel - 1];
    }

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

    public bool CanUpgrade()
    {
        return currentLevel < levels.Length;
    }

    public int GetUpgradeCost()
    {
        if (!CanUpgrade())
            return 0;

        return levels[currentLevel].upgradeCost;
    }

    public void Upgrade()
    {
        if (!CanUpgrade())
            return;

        currentLevel++;
        ApplyLevelStats();
    }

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
