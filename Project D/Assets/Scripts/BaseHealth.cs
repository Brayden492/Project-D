using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public int CurrentHealth => currentHealth;

    public GameEndManager gameEndManager;

    // Sets the bases health to its maximum when the game starts
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Handles damage to the base and triggers game over when health reaches zero
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log("Base Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("GAME OVER!");
            gameEndManager.GameOver();
        }
    }
}
