using System;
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

    [Header("Horde Settings")]
    [SerializeField] private int additionalEnemiesPerWave = 2;

    [Header("Spawn Collision")]
    [SerializeField] private string blockingTag = "Wall";
    [SerializeField] private float clearanceRadius = 0.3f;
    [SerializeField] private int maxPositionAttempts = 20;

    [Header("Spawn Effect")]
    [SerializeField] private GameObject spawnEffectPrefab;
    [SerializeField] private float spawnDelay = 0.8f;
    [SerializeField] private float spawnInterval = 0.15f;

    [Header("Difficulty Scaling")]
    [SerializeField] private float healthIncreasePerFloor = 0.05f;
    [SerializeField] private float contactDamageIncreasePerFloor = 0.03f;
    [SerializeField] private float movementSpeedIncreasePerFloor = 0.01f;
    [SerializeField] private float projectileDamageIncreasePerFloor = 0.03f;

    private bool hasSpawned;
    private bool isSpawning;
    private bool isHordeWave;

    private RoomController roomController;
    private GenerateDungeon dungeon;

    public int SpawnedEnemyCount { get; private set; }
    public bool IsSpawning => isSpawning;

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
        if (hasSpawned || isSpawning || roomController == null || roomController.roomCleared)
            return;

        if (roomController.isChestRoom)
        {
            hasSpawned = true;
            return;
        }

        if (!EnsureDungeon())
            return;

        List<EnemyEntry> availableEnemies = GetAvailableEnemies();

        if (availableEnemies.Count == 0)
        {
            Debug.LogWarning("EnemySpawner: No valid enemies unlocked for floor " + dungeon.CurrentFloor);
            return;
        }

        hasSpawned = true;

        int minimum = Mathf.Max(0, minEnemies);
        int maximum = Mathf.Max(minimum, maxEnemies);
        int baseEnemyCount = UnityEngine.Random.Range(minimum, maximum + 1);
        int enemyCount = Mathf.RoundToInt(baseEnemyCount * dungeon.EnemyMultiplier);

        if (baseEnemyCount > 0)
            enemyCount = Mathf.Max(1, enemyCount);

        isHordeWave = false;
        isSpawning = true;

        StartCoroutine(SpawnEnemiesRoutine(enemyCount, availableEnemies, false, null));
    }

    public void SpawnHordeWave(int wave, Action onComplete)
    {
        if (roomController == null || !roomController.HordeEventActive || isSpawning)
        {
            onComplete?.Invoke();
            return;
        }

        if (!EnsureDungeon())
        {
            onComplete?.Invoke();
            return;
        }

        List<EnemyEntry> availableEnemies = GetAvailableEnemies();

        if (availableEnemies.Count == 0)
        {
            Debug.LogWarning("EnemySpawner: No valid enemies available for horde wave.");
            onComplete?.Invoke();
            return;
        }

        int minimum = Mathf.Max(0, minEnemies);
        int maximum = Mathf.Max(minimum, maxEnemies);

        int baseEnemyCount = UnityEngine.Random.Range(minimum, maximum + 1);
        int waveBonus = Mathf.Max(0, wave - 1) * additionalEnemiesPerWave;

        int enemyCount = Mathf.RoundToInt((baseEnemyCount + waveBonus) * dungeon.EnemyMultiplier);

        if (baseEnemyCount + waveBonus > 0)
            enemyCount = Mathf.Max(1, enemyCount);

        isHordeWave = true;
        isSpawning = true;

        StartCoroutine(SpawnEnemiesRoutine(enemyCount, availableEnemies, true, onComplete));
    }

    private bool EnsureDungeon()
    {
        if (dungeon == null)
            dungeon = FindFirstObjectByType<GenerateDungeon>();

        if (dungeon != null)
            return true;

        Debug.LogError("EnemySpawner: GenerateDungeon was not found!");
        return false;
    }

    private List<EnemyEntry> GetAvailableEnemies()
    {
        List<EnemyEntry> available = new List<EnemyEntry>();

        if (enemyPool == null || dungeon == null)
            return available;

        foreach (EnemyEntry entry in enemyPool)
        {
            if (entry == null || entry.prefab == null)
                continue;

            if (entry.unlockFloor <= dungeon.CurrentFloor && entry.spawnWeight > 0)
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

        int randomValue = UnityEngine.Random.Range(0, totalWeight);

        foreach (EnemyEntry entry in availableEnemies)
        {
            randomValue -= entry.spawnWeight;

            if (randomValue < 0)
                return entry.prefab;
        }

        return availableEnemies[0].prefab;
    }

    private bool IsBlockingWall(Collider2D col)
    {
        if (col == null)
            return false;

        Transform current = col.transform;

        while (current != null)
        {
            if (current.CompareTag(blockingTag))
                return true;

            current = current.parent;
        }

        return false;
    }

    private bool IsSpawnPositionBlocked(Vector3 position)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, clearanceRadius);

        foreach (Collider2D col in colliders)
        {
            if (IsBlockingWall(col))
                return true;
        }

        return false;
    }

    private bool TryGetValidSpawnPosition(out Vector3 spawnPosition)
    {
        int attempts = Mathf.Max(1, maxPositionAttempts);

        for (int attempt = 0; attempt < attempts; attempt++)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * spawnRadius;
            Vector3 candidatePosition = transform.position + (Vector3)randomOffset;

            if (!IsSpawnPositionBlocked(candidatePosition))
            {
                spawnPosition = candidatePosition;
                return true;
            }
        }

        spawnPosition = Vector3.zero;
        return false;
    }

    private void PlaySpawnEffect(GameObject prefab, Vector3 position)
    {
        if (spawnEffectPrefab == null)
            return;

        GameObject effectObject = Instantiate(spawnEffectPrefab, position, Quaternion.identity);
        EnemySpawnEffect effect = effectObject.GetComponent<EnemySpawnEffect>();
        EnemySpawnSettings settings = prefab.GetComponent<EnemySpawnSettings>();

        Color spawnColor = settings != null ? settings.SpawnColor : Color.white;

        if (effect != null)
            effect.Play(spawnColor);
        else
            Destroy(effectObject, spawnDelay);
    }

    private IEnumerator SpawnEnemiesRoutine(
        int enemyCount,
        List<EnemyEntry> availableEnemies,
        bool hordeWave,
        Action onComplete)
    {
        int successfulSpawns = 0;
        int floor = dungeon.CurrentFloor;

        float healthMultiplier = 1f + (floor - 1) * healthIncreasePerFloor;
        float contactDamageMultiplier = 1f + (floor - 1) * contactDamageIncreasePerFloor;
        float movementSpeedMultiplier = 1f + (floor - 1) * movementSpeedIncreasePerFloor;
        float projectileDamageMultiplier = 1f + (floor - 1) * projectileDamageIncreasePerFloor;

        for (int i = 0; i < enemyCount; i++)
        {
            if (roomController == null)
                break;

            if (!hordeWave && roomController.roomCleared)
                break;

            GameObject prefab = GetWeightedRandomEnemy(availableEnemies);

            if (prefab == null)
                continue;

            if (!TryGetValidSpawnPosition(out Vector3 spawnPosition))
            {
                Debug.LogWarning("EnemySpawner: Could not find a clear spawn position.");
                continue;
            }

            PlaySpawnEffect(prefab, spawnPosition);

            if (spawnDelay > 0f)
                yield return new WaitForSeconds(spawnDelay);

            if (roomController == null)
                break;

            if (!hordeWave && roomController.roomCleared)
                break;

            if (IsSpawnPositionBlocked(spawnPosition))
            {
                if (!TryGetValidSpawnPosition(out spawnPosition))
                {
                    Debug.LogWarning("EnemySpawner: Spawn position became blocked. Enemy skipped.");
                    continue;
                }
            }

            GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            if (enemy == null)
                continue;

            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();

            if (enemyBase != null)
            {
                enemyBase.ApplyFloorScaling(
                    healthMultiplier,
                    contactDamageMultiplier,
                    movementSpeedMultiplier,
                    projectileDamageMultiplier
                );
            }
            else
            {
                Debug.LogWarning(enemy.name + " has no EnemyBase component!");
            }

            roomController.RegisterEnemy(enemy);

            SpawnedEnemyCount++;
            successfulSpawns++;

            if (spawnInterval > 0f && i < enemyCount - 1)
                yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
        isHordeWave = false;

        Debug.Log("EnemySpawner spawned " + successfulSpawns + " enemies on floor " + floor + ".");

        if (successfulSpawns == 0 && roomController != null && !hordeWave)
            roomController.EnemiesCleared();

        onComplete?.Invoke();
    }

    public void ResetSpawner()
    {
        hasSpawned = false;
        isSpawning = false;
        isHordeWave = false;
        SpawnedEnemyCount = 0;
    }
}
