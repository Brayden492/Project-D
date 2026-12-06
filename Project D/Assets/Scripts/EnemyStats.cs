using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float moveSpeed = 3f;
    public int baseDamage = 10;
    public int moneyReward = 10;

    private float currentHealth;

    public CurrencyManager currencyManager;
    public WaveManager waveManager;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        currencyManager.AddMoney(moneyReward);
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
