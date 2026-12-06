using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public Transform[] waypoints;
    public BaseHealth baseHealth;
    public CurrencyManager currencyManager;
    public WaveManager waveManager;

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
