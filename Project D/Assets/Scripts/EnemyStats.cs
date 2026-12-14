using UnityEngine;

// Stores enemy stats and handles damage and death and rewards and reaching the base
public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float moveSpeed = 3f;
    public int baseDamage = 10;
    public int moneyReward = 10;

    private float currentHealth;
    private bool hasBeenRemoved = false;

    public CurrencyManager currencyManager;
    public WaveManager waveManager;

    // Sets the enemys health to its maximum when it spawns
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Applies damage and removes the enemy when its health reaches zero
    public void TakeDamage(float damage)
    {
        if (hasBeenRemoved)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Rewards the player and notifies the wave manager when an enemy dies
    void Die()
    {
        if (hasBeenRemoved)
            return;

        hasBeenRemoved = true;

        currencyManager.AddMoney(moneyReward);
        waveManager.EnemyRemoved();

        Destroy(gameObject);
    }

    // Damages the base and notifies the wave manager when an enemy reaches it
    public void ReachBase(BaseHealth baseHealth)
    {
        if (hasBeenRemoved)
            return;

        hasBeenRemoved = true;

        baseHealth.TakeDamage(baseDamage);
        waveManager.EnemyRemoved();

        Destroy(gameObject);
    }

    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.K))
    //    {
    //        TakeDamage(100);
    //    }
    //}
}
