
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestRoomController : MonoBehaviour
{
    [Header("Room State")]
    public bool choiceMade;

    [Header("Chest References")]
    public TreasureChest[] chests;

    [Header("Weapon Reward")]
    public WeaponPickup weaponPickupPrefab;
    public WeaponData[] normalWeapons;
    public WeaponData[] rareWeapons;

    [Header("Reward Launch")]
    public float launchForce = 3f;
    public float randomLaunchVariation = 0.5f;

    [Header("Upgrade Rewards")]
    [SerializeField] private UpgradePickup upgradePickupPrefab;
    [SerializeField] private UpgradeData[] standardUpgrades;
    [SerializeField] private UpgradeData[] rareUpgrades;
    [SerializeField] private float rareUpgradeChance = 0.10f;
    [SerializeField] private float upgradeLaunchForce = 3f;

    [Header("Trap Enemies")]
    [SerializeField] private GameObject[] trapEnemyPrefabs;
    [SerializeField] private int minTrapEnemiesPerChest = 1;
    [SerializeField] private int maxTrapEnemiesPerChest = 2;
    [SerializeField] private float trapSpawnRadius = 0.5f;
    [SerializeField] private float trapSpawnDelay = 0.5f;
    [SerializeField] private float trapSpawnInterval = 0.15f;

    private RoomController roomController;
    private TreasureChest selectedChest;

    private void Awake()
    {
        FindRoomController();
    }

    private void FindRoomController()
    {
        roomController = GetComponent<RoomController>();

        if (roomController == null)
            roomController = GetComponentInParent<RoomController>();

        if (roomController == null)
            roomController = GetComponentInChildren<RoomController>();

        if (roomController == null)
            Debug.LogError("ChestRoomController: Could not find RoomController!", gameObject);
    }

    public void TryOpenChest(TreasureChest chest)
    {
        if (choiceMade || chest == null)
            return;

        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyManager is missing!");
            return;
        }

        bool rewardAvailable = chest.chestType == ChestType.Upgrade
            ? CanSpawnUpgrade()
            : CanSpawnReward(chest.chestType);

        if (!rewardAvailable)
        {
            Debug.LogWarning("Reward cannot be spawned. Purchase cancelled.");
            return;
        }

        if (!CurrencyManager.Instance.SpendMoney(chest.cost))
        {
            Debug.Log("Not enough credits!");
            return;
        }

        choiceMade = true;
        selectedChest = chest;

        ResolveRoom();
    }

    // =========================
    // WEAPON REWARDS
    // =========================

    private bool CanSpawnReward(ChestType type)
    {
        if (weaponPickupPrefab == null)
            return false;

        WeaponData[] pool = type == ChestType.RareWeapon
            ? rareWeapons
            : normalWeapons;

        if (pool == null || pool.Length == 0)
            return false;

        foreach (WeaponData weapon in pool)
        {
            if (weapon != null)
                return true;
        }

        return false;
    }

    private bool SpawnReward(ChestType type)
    {
        WeaponData[] pool = type == ChestType.RareWeapon
            ? rareWeapons
            : normalWeapons;

        if (pool == null || pool.Length == 0)
            return false;

        WeaponData weapon = null;

        for (int i = 0; i < pool.Length * 2; i++)
        {
            WeaponData candidate = pool[Random.Range(0, pool.Length)];

            if (candidate != null)
            {
                weapon = candidate;
                break;
            }
        }

        if (weapon == null)
            return false;

        WeaponPickup pickup = Instantiate(
            weaponPickupPrefab,
            selectedChest.transform.position,
            Quaternion.identity
        );

        pickup.Initialize(weapon);

        Rigidbody2D rb = pickup.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;

            if (direction == Vector2.zero)
                direction = Vector2.right;

            direction += Random.insideUnitCircle * randomLaunchVariation;
            direction.Normalize();

            rb.AddForce(direction * launchForce, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-2f, 2f), ForceMode2D.Impulse);
        }
        else
        {
            Debug.LogWarning("Weapon pickup has no Rigidbody2D!");
        }

        return true;
    }

    // =========================
    // UPGRADE REWARDS
    // =========================

    private bool CanSpawnUpgrade()
    {
        if (upgradePickupPrefab == null)
            return false;

        if (standardUpgrades == null || standardUpgrades.Length == 0)
            return false;

        foreach (UpgradeData upgrade in standardUpgrades)
        {
            if (upgrade != null)
                return true;
        }

        return false;
    }

    private UpgradeData GetRandomUpgrade(UpgradeData[] pool)
    {
        if (pool == null || pool.Length == 0)
            return null;

        List<UpgradeData> validUpgrades = new List<UpgradeData>();

        foreach (UpgradeData upgrade in pool)
        {
            if (upgrade != null)
                validUpgrades.Add(upgrade);
        }

        if (validUpgrades.Count == 0)
            return null;

        return validUpgrades[Random.Range(0, validUpgrades.Count)];
    }

    private bool SpawnUpgrade()
    {
        if (!CanSpawnUpgrade())
            return false;

        UpgradeData selectedUpgrade = null;

        bool tryRare = Random.value < rareUpgradeChance;

        if (tryRare)
            selectedUpgrade = GetRandomUpgrade(rareUpgrades);

        if (selectedUpgrade == null)
            selectedUpgrade = GetRandomUpgrade(standardUpgrades);

        if (selectedUpgrade == null)
            return false;

        UpgradePickup pickup = Instantiate(
            upgradePickupPrefab,
            selectedChest.transform.position,
            Quaternion.identity
        );

        pickup.Initialize(selectedUpgrade);

        Rigidbody2D rb = pickup.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;

            if (direction.sqrMagnitude < 0.01f)
                direction = Vector2.up;

            rb.AddForce(
                direction * upgradeLaunchForce,
                ForceMode2D.Impulse
            );

            rb.AddTorque(
                Random.Range(-2f, 2f),
                ForceMode2D.Impulse
            );
        }

        Debug.Log("Upgrade dropped: " + selectedUpgrade.upgradeName);

        return true;
    }

    // =========================
    // ROOM RESOLUTION
    // =========================

    private void ResolveRoom()
    {
        if (selectedChest == null)
            return;

        bool rewardSpawned = selectedChest.chestType == ChestType.Upgrade
            ? SpawnUpgrade()
            : SpawnReward(selectedChest.chestType);

        if (!rewardSpawned)
        {
            Debug.LogWarning("Reward failed to spawn!");
            return;
        }

        TreasureChest purchasedChest = selectedChest;

        List<TreasureChest> rejectedChests = new List<TreasureChest>();

        foreach (TreasureChest chest in chests)
        {
            if (chest == null)
                continue;

            chest.DisableInteraction();

            if (chest == purchasedChest)
                continue;

            rejectedChests.Add(chest);
        }

        Destroy(purchasedChest.gameObject);

        if (rejectedChests.Count > 0)
            StartCoroutine(TriggerAllTrapsRoutine(rejectedChests));

        Debug.Log("Chest room resolved!");
    }

    // =========================
    // CHEST TRAPS
    // =========================

    private IEnumerator TriggerAllTrapsRoutine(List<TreasureChest> rejectedChests)
    {
        if (roomController == null)
        {
            FindRoomController();

            if (roomController == null)
                yield break;
        }

        if (trapEnemyPrefabs == null || trapEnemyPrefabs.Length == 0)
        {
            Debug.LogWarning("No trap enemy prefabs assigned!");

            foreach (TreasureChest chest in rejectedChests)
            {
                if (chest != null)
                    Destroy(chest.gameObject);
            }

            yield break;
        }

        roomController.BeginChestTrap();

        foreach (TreasureChest chest in rejectedChests)
        {
            if (chest == null)
                continue;

            int enemyCount = Random.Range(
                minTrapEnemiesPerChest,
                maxTrapEnemiesPerChest + 1
            );

            Debug.Log($"Trap triggered! Spawning {enemyCount} enemies.");

            for (int i = 0; i < enemyCount; i++)
            {
                GameObject prefab = trapEnemyPrefabs[
                    Random.Range(0, trapEnemyPrefabs.Length)
                ];

                if (prefab == null)
                    continue;

                Vector2 offset = Random.insideUnitCircle * trapSpawnRadius;

                Vector3 spawnPosition =
                    chest.transform.position + (Vector3)offset;

                if (trapSpawnDelay > 0f)
                    yield return new WaitForSeconds(trapSpawnDelay);

                GameObject enemy = Instantiate(
                    prefab,
                    spawnPosition,
                    Quaternion.identity
                );

                roomController.RegisterEnemy(enemy);

                if (trapSpawnInterval > 0f && i < enemyCount - 1)
                    yield return new WaitForSeconds(trapSpawnInterval);
            }

            Destroy(chest.gameObject);
        }

        roomController.FinishChestTrapSpawning();

        Debug.Log("All chest traps finished spawning!");
    }
}
