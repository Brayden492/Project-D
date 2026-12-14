using UnityEngine;

// Spawns enemies and assigns the references they need for movement and rewards and base damage
public class EnemySpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public Transform[] waypoints;
    public BaseHealth baseHealth;
    public CurrencyManager currencyManager;
    public WaveManager waveManager;

    // Creates an enemy and connects its movement and stats systems
    public void SpawnEnemy(GameObject enemyPrefab)
    {
        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

        movement.baseHealth = baseHealth;
        movement.SetWaypoints(waypoints);

        EnemyStats stats = enemy.GetComponent<EnemyStats>();
        stats.currencyManager = currencyManager;
        stats.waveManager = waveManager;
    }
}
