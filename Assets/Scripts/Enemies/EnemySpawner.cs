
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Pool")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private int minEnemies = 2;
    [SerializeField] private int maxEnemies = 4;
    [SerializeField] private float spawnRadius = 0.35f;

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

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: No enemy prefabs assigned!");
            return;
        }

        hasSpawned = true;

        int enemyCount = Random.Range(minEnemies, maxEnemies + 1);

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
        }

        // If no valid enemies were spawned, clear the room.
        if (SpawnedEnemyCount == 0)
        {
            roomController.EnemiesCleared();
        }

        Debug.Log($"EnemySpawner spawned {SpawnedEnemyCount} enemies.");
    }

    private void SpawnEnemy()
    {
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        if (prefab == null)
            return;

        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;

        Vector3 spawnPosition = transform.position + (Vector3)randomOffset;

        GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

        SpawnedEnemyCount++;

        roomController.RegisterEnemy(enemy);
    }

    public void ResetSpawner()
    {
        hasSpawned = false;
        SpawnedEnemyCount = 0;
    }
}
