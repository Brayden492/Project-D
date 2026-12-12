using UnityEngine;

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

    void Start()
    {
        currentHealth = maxHealth;
    }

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

    void Die()
    {
        if (hasBeenRemoved)
            return;

        hasBeenRemoved = true;

        currencyManager.AddMoney(moneyReward);
        waveManager.EnemyRemoved();

        Destroy(gameObject);
    }

    public void ReachBase(BaseHealth baseHealth)
    {
        if (hasBeenRemoved)
            return;

        hasBeenRemoved = true;

        baseHealth.TakeDamage(baseDamage);
        waveManager.EnemyRemoved();

        Destroy(gameObject);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(100);
        }
    }
}
