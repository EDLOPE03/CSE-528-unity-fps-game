using UnityEngine;
using UnityEngine.AI;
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

    [Header("Spawn Safety")]
    [SerializeField] private Collider mapBounds;
    [SerializeField] private bool useNavMeshForSpawns = true;
    [SerializeField] private float navMeshSampleRadius = 6f;
    [SerializeField] private int maxSpawnAttemptsPerEnemy = 8;
    [SerializeField] private bool allowFallbackToSpawnPoint = true;

    private int enemiesRemaining;
    private int currentWave = 0;

    void Start()
    {
        if (enemiesPerWave < 1)
            enemiesPerWave = 1;

        if (totalWaves < 1)
            totalWaves = 1;

        if (maxSpawnAttemptsPerEnemy < 1)
            maxSpawnAttemptsPerEnemy = 1;

        if (navMeshSampleRadius < 0.5f)
            navMeshSampleRadius = 0.5f;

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

            Vector3 spawnPosition;
            Quaternion spawnRotation;
            if (!TryGetSafeSpawnTransform(out spawnPosition, out spawnRotation))
            {
                if (!allowFallbackToSpawnPoint || !TryGetFallbackSpawnTransform(out spawnPosition, out spawnRotation))
                {
                    Debug.LogWarning("Could not find a safe spawn position for enemy.");
                    continue;
                }
            }

            GameObject spawnedEnemy = Instantiate(
                enemyToSpawn,
                spawnPosition,
                spawnRotation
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

    private bool TryGetSafeSpawnTransform(out Vector3 spawnPosition, out Quaternion spawnRotation)
    {
        spawnPosition = Vector3.zero;
        spawnRotation = Quaternion.identity;

        for (int attempt = 0; attempt < maxSpawnAttemptsPerEnemy; attempt++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (spawnPoint == null)
            {
                continue;
            }

            Vector3 candidatePosition = spawnPoint.position;
            Quaternion candidateRotation = spawnPoint.rotation;

            if (useNavMeshForSpawns)
            {
                NavMeshHit navHit;
                if (!NavMesh.SamplePosition(candidatePosition, out navHit, navMeshSampleRadius, NavMesh.AllAreas))
                {
                    continue;
                }

                candidatePosition = navHit.position;
            }

            if (mapBounds != null && !mapBounds.bounds.Contains(candidatePosition))
            {
                continue;
            }

            spawnPosition = candidatePosition;
            spawnRotation = candidateRotation;
            return true;
        }

        return false;
    }

    private bool TryGetFallbackSpawnTransform(out Vector3 spawnPosition, out Quaternion spawnRotation)
    {
        spawnPosition = Vector3.zero;
        spawnRotation = Quaternion.identity;

        for (int attempt = 0; attempt < spawnPoints.Length; attempt++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (spawnPoint == null)
            {
                continue;
            }

            Vector3 candidatePosition = spawnPoint.position;
            if (mapBounds != null)
            {
                candidatePosition = mapBounds.ClosestPoint(candidatePosition);
            }

            spawnPosition = candidatePosition;
            spawnRotation = spawnPoint.rotation;
            Debug.LogWarning("Using fallback spawn position because safe spawn checks failed.");
            return true;
        }

        return false;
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
