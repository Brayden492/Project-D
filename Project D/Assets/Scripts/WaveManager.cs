using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Defines an enemy type and how many of that enemy should spawn
[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    public int enemyCount;
}

// Stores all enemy entries for a single wave
[System.Serializable]
public class WaveDefinition
{
    public EnemySpawnEntry[] enemies;
}

// Controls wave progression and enemy spawning and wave rewards
public class WaveManager : MonoBehaviour
{
    public EnemySpawner enemySpawner;
    public CurrencyManager currencyManager;

    public TMP_Text waveText;
    public Button startWaveButton;

    public WaveDefinition[] waves;

    public int waveReward = 50;
    public float spawnInterval = 1.5f;

    private int currentWave = 0;
    private int enemiesRemaining = 0;
    private bool waveActive = false;

    public GameEndManager gameEndManager;

    // Initializes the wave display and makes the start button available
    void Start()
    {
        UpdateWaveText();
        startWaveButton.gameObject.SetActive(true);
    }

    // Starts the next wave and counts how many enemies need to be defeated
    public void StartWave()
    {
        if (waveActive)
            return;

        if (currentWave >= waves.Length)
        {
            Debug.Log("All configured waves completed");
            startWaveButton.gameObject.SetActive(false);
            return;
        }

        currentWave++;
        waveActive = true;

        enemiesRemaining = 0;

        foreach (EnemySpawnEntry entry in waves[currentWave - 1].enemies)
        {
            enemiesRemaining += entry.enemyCount;
        }

        UpdateWaveText();
        startWaveButton.gameObject.SetActive(false);

        Debug.Log("Starting Wave " + currentWave);

        StartCoroutine(SpawnWave());
    }

    // Spawns each enemy in the wave with a delay between spawns
    IEnumerator SpawnWave()
    {
        foreach (EnemySpawnEntry entry in waves[currentWave - 1].enemies)
        {
            for (int i = 0; i < entry.enemyCount; i++)
            {
                enemySpawner.SpawnEnemy(entry.enemyPrefab);

                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }

    // Tracks defeated enemies and checks whether the wave is finished
    public void EnemyRemoved()
    {
        if (!waveActive)
            return;

        enemiesRemaining--;

        Debug.Log("Enemies Remaining: " + enemiesRemaining);

        if (enemiesRemaining <= 0)
        {
            CompleteWave();
        }
    }

    // Rewards the player and either starts the next wave or ends the game
    void CompleteWave()
    {
        waveActive = false;

        Debug.Log("Wave " + currentWave + " Complete");

        currencyManager.AddMoney(waveReward);

        UpdateWaveText();

        if (currentWave >= waves.Length)
        {
            gameEndManager.Victory();
            return;
        }

        startWaveButton.gameObject.SetActive(true);
    }

    // Updates the displayed wave number or completion message
    void UpdateWaveText()
    {
        if (waveActive)
            waveText.text = "Wave: " + currentWave;
        else if (currentWave == 0)
            waveText.text = "Next Wave: 1";
        else
            waveText.text = "Wave " + currentWave + " Complete";
    }
}