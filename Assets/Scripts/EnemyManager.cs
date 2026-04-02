using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject enemyPrefab1;
    [SerializeField] private GameObject enemyPrefab2;
    [SerializeField] private GameObject enemyPrefab3;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int enemiesPerWave = 6;
    [SerializeField] private int totalWaves = 2;

    private int enemiesRemaining;
    private int currentWave = 0;

    void Start()
    {
        if (enemiesPerWave < 1)
            enemiesPerWave = 1;

        if (totalWaves < 1)
            totalWaves = 1;

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned in EnemyManager.");
            return;
        }

        SpawnNextWave();
    }

    private void SpawnNextWave()
    {
        currentWave++;

        int spawnedCount = 0;

        for (int i = 0; i < enemiesPerWave; i++)
        {
            GameObject enemyToSpawn = GetRandomEnemyPrefab();
            if (enemyToSpawn == null)
            {
                Debug.LogWarning("Enemy prefab missing.");
                continue;
            }

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (spawnPoint == null)
            {
                Debug.LogWarning("A spawn point entry is null.");
                continue;
            }

            GameObject spawnedEnemy = Instantiate(
                enemyToSpawn,
                spawnPoint.position,
                spawnPoint.rotation
            );

            EnemyHealth enemyHealth = spawnedEnemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.SetManager(this);
            }
            else
            {
                Debug.LogWarning("Spawned enemy is missing EnemyHealth: " + spawnedEnemy.name);
            }

            spawnedCount++;
        }

        enemiesRemaining = spawnedCount;
        Debug.Log("Wave " + currentWave + " started. Enemies remaining: " + enemiesRemaining);
    }

    private GameObject GetRandomEnemyPrefab()
    {
        GameObject[] enemyOptions = { enemyPrefab1, enemyPrefab2, enemyPrefab3 };
        return enemyOptions[Random.Range(0, enemyOptions.Length)];
    }

    public void EnemyDefeated()
    {
        enemiesRemaining--;
        Debug.Log("Enemies remaining in wave " + currentWave + ": " + enemiesRemaining);

        if (enemiesRemaining <= 0)
        {
            if (currentWave < totalWaves)
            {
                Debug.Log("Wave cleared. Spawning next wave...");
                SpawnNextWave();
            }
            else
            {
                Debug.Log("All waves cleared.");
                SceneManager.LoadScene("WinScene");
            }
        }
    }
}
