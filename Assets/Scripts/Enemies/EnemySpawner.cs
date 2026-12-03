using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyEntry
    {
        public GameObject prefab;
        [Min(1)] public int unlockFloor = 1;
        [Min(0)] public int spawnWeight = 10;
    }

    [Header("Enemy Pool")]
    [SerializeField] private EnemyEntry[] enemyPool;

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
    private GenerateDungeon dungeon;

    public int SpawnedEnemyCount { get; private set; }

    private void Awake()
    {
        roomController = GetComponentInParent<RoomController>();
        dungeon = FindFirstObjectByType<GenerateDungeon>();

        if (roomController == null)
            Debug.LogError("EnemySpawner: No RoomController found in parent!");

        if (dungeon == null)
            Debug.LogError("EnemySpawner: No GenerateDungeon found!");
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

        if (dungeon == null)
        {
            dungeon = FindFirstObjectByType<GenerateDungeon>();

            if (dungeon == null)
            {
                Debug.LogError("EnemySpawner: Cannot spawn enemies because GenerateDungeon was not found!");
                return;
            }
        }

        List<EnemyEntry> availableEnemies = GetAvailableEnemies();

        if (availableEnemies.Count == 0)
        {
            Debug.LogWarning("EnemySpawner: No valid enemies unlocked for floor " + dungeon.CurrentFloor);
            return;
        }

        hasSpawned = true;

        int enemyCount = Random.Range(Mathf.Max(0, minEnemies), Mathf.Max(minEnemies, maxEnemies) + 1);

        StartCoroutine(SpawnEnemiesRoutine(enemyCount, availableEnemies));
    }

    private List<EnemyEntry> GetAvailableEnemies()
    {
        List<EnemyEntry> available = new List<EnemyEntry>();

        if (enemyPool == null || dungeon == null)
            return available;

        int currentFloor = dungeon.CurrentFloor;

        foreach (EnemyEntry entry in enemyPool)
        {
            if (entry == null || entry.prefab == null)
                continue;

            if (entry.unlockFloor <= currentFloor && entry.spawnWeight > 0)
                available.Add(entry);
        }

        return available;
    }

    private GameObject GetWeightedRandomEnemy(List<EnemyEntry> availableEnemies)
    {
        int totalWeight = 0;

        foreach (EnemyEntry entry in availableEnemies)
            totalWeight += entry.spawnWeight;

        if (totalWeight <= 0)
            return null;

        int randomValue = Random.Range(0, totalWeight);

        foreach (EnemyEntry entry in availableEnemies)
        {
            randomValue -= entry.spawnWeight;

            if (randomValue < 0)
                return entry.prefab;
        }

        return availableEnemies[0].prefab;
    }

    private IEnumerator SpawnEnemiesRoutine(int enemyCount, List<EnemyEntry> availableEnemies)
    {
        int successfulSpawns = 0;

        for (int i = 0; i < enemyCount; i++)
        {
            if (roomController == null || roomController.roomCleared)
                yield break;

            GameObject prefab = GetWeightedRandomEnemy(availableEnemies);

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

            if (spawnDelay > 0f)
                yield return new WaitForSeconds(spawnDelay);

            if (roomController == null || roomController.roomCleared)
                yield break;

            GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            if (enemy == null)
                continue;

            roomController.RegisterEnemy(enemy);

            SpawnedEnemyCount++;
            successfulSpawns++;

            if (spawnInterval > 0f && i < enemyCount - 1)
                yield return new WaitForSeconds(spawnInterval);
        }

        if (successfulSpawns == 0 && roomController != null)
            roomController.EnemiesCleared();

        Debug.Log("EnemySpawner spawned " + SpawnedEnemyCount + " enemies.");
    }

    public void ResetSpawner()
    {
        hasSpawned = false;
        SpawnedEnemyCount = 0;
    }
}
