
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Pool")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private int minEnemies = 2;
    [SerializeField] private int maxEnemies = 4;
    [SerializeField] private float spawnRadius = 0.35f;

    [Header("Spawn Effect")]
    [SerializeField] private GameObject spawnEffectPrefab;
    [SerializeField] private float spawnDelay = 0.8f;
    [SerializeField] private float spawnInterval = 0.15f;

    private bool hasSpawned;
    private RoomController roomController;

    public int SpawnedEnemyCount { get; private set; }

    private void Awake()
    {
        roomController = GetComponentInParent<RoomController>();

        if (roomController == null)
        {
            Debug.LogError("EnemySpawner: No RoomController found in parent!");
        }
    }

    public void SpawnEnemies()
    {
        if (hasSpawned || roomController == null || roomController.roomCleared)
            return;

        if (roomController.isChestRoom)
        {
            hasSpawned = true;
            Debug.Log("Chest room detected. Normal spawning skipped.");
            return;
        }

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: No enemy prefabs assigned!");
            return;
        }

        hasSpawned = true;

        int enemyCount = Random.Range(minEnemies, maxEnemies + 1);

        StartCoroutine(SpawnEnemiesRoutine(enemyCount));
    }

    private IEnumerator SpawnEnemiesRoutine(int enemyCount)
    {
        int successfulSpawns = 0;

        for (int i = 0; i < enemyCount; i++)
        {
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

            if (prefab == null)
                continue;

            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPosition = transform.position + (Vector3)randomOffset;

            Color spawnColor = Color.white;

            EnemySpawnSettings settings = prefab.GetComponent<EnemySpawnSettings>();

            if (settings != null)
                spawnColor = settings.SpawnColor;

            if (spawnEffectPrefab != null)
            {
                GameObject effectObject = Instantiate(spawnEffectPrefab, spawnPosition, Quaternion.identity);

                EnemySpawnEffect effect = effectObject.GetComponent<EnemySpawnEffect>();

                if (effect != null)
                    effect.Play(spawnColor);
                else
                    Destroy(effectObject, spawnDelay);
            }

            yield return new WaitForSeconds(spawnDelay);

            GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            SpawnedEnemyCount++;
            successfulSpawns++;

            roomController.RegisterEnemy(enemy);

            if (spawnInterval > 0f && i < enemyCount - 1)
                yield return new WaitForSeconds(spawnInterval);
        }

        if (successfulSpawns == 0)
            roomController.EnemiesCleared();

        Debug.Log($"EnemySpawner spawned {SpawnedEnemyCount} enemies.");
    }

    public void ResetSpawner()
    {
        hasSpawned = false;
        SpawnedEnemyCount = 0;
    }
}
