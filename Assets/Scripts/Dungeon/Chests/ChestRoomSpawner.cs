
using System.Collections.Generic;
using UnityEngine;

public class ChestRoomSpawner : MonoBehaviour
{
    [Header("Chest Prefabs")]
    public TreasureChest weaponChestPrefab;
    public TreasureChest upgradeChestPrefab;
    public TreasureChest rareWeaponChestPrefab;

    [Header("1 Chest Layout")]
    [SerializeField] private Transform singleChestPoint;

    [Header("2 Chest Layout")]
    [SerializeField] private Transform[] twoChestPoints = new Transform[2];

    [Header("3 Chest Layout")]
    [SerializeField] private Transform[] threeChestPoints = new Transform[3];

    [Header("Room Controller")]
    public ChestRoomController roomController;

    [Header("Spawn Settings")]
    [Range(1, 3)]
    public int minChests = 1;

    [Range(1, 3)]
    public int maxChests = 3;

    private void Start()
    {
        FindChestRoomController();

        if (roomController == null)
            return;

        RoomController baseController = roomController.GetComponent<RoomController>();

        if (baseController == null)
            baseController = roomController.GetComponentInParent<RoomController>();

        if (baseController == null || !baseController.isChestRoom)
        {
            Debug.Log("Not a chest room. Chest spawning skipped.");
            return;
        }

        SpawnChests();
    }

    private void FindChestRoomController()
    {
        if (roomController != null)
            return;

        roomController = GetComponent<ChestRoomController>();

        if (roomController == null)
            roomController = GetComponentInParent<ChestRoomController>();

        if (roomController == null)
            roomController = GetComponentInChildren<ChestRoomController>();

        if (roomController == null)
        {
            Debug.LogError("ChestRoomSpawner: ChestRoomController not found!");
        }
    }

    public void SpawnChests()
    {
        if (roomController == null)
        {
            Debug.LogError("ChestRoomController is missing!");
            return;
        }

        int availableLayoutCount = GetAvailableLayoutCount();

        if (availableLayoutCount == 0)
        {
            Debug.LogError("No valid chest spawn layout configured!");
            return;
        }

        int count = Random.Range(Mathf.Clamp(minChests, 1, availableLayoutCount), Mathf.Clamp(maxChests, 1, availableLayoutCount) + 1);

        Transform[] selectedPoints = GetLayout(count);

        if (selectedPoints == null || selectedPoints.Length < count)
        {
            Debug.LogError("Chest layout for " + count + " chests is incomplete!");
            return;
        }

        List<ChestType> chestTypes = new List<ChestType>
        {
            ChestType.Weapon,
            ChestType.Upgrade,
            ChestType.RareWeapon
        };

        ShuffleChestTypes(chestTypes);

        List<TreasureChest> spawnedChests = new List<TreasureChest>();

        for (int i = 0; i < count; i++)
        {
            if (selectedPoints[i] == null)
            {
                Debug.LogError("Chest spawn point " + i + " is missing!");
                continue;
            }

            ChestType type = chestTypes[i];
            TreasureChest prefab = GetPrefab(type);

            if (prefab == null)
            {
                Debug.LogError("Missing chest prefab for " + type);
                continue;
            }

            Transform spawnPoint = selectedPoints[i];

            TreasureChest chest = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);

            SetChestWorldScale(chest.transform, prefab.transform.lossyScale);

            chest.Initialize(roomController, type);

            spawnedChests.Add(chest);
        }

        roomController.chests = spawnedChests.ToArray();

        Debug.Log("Chest layout selected: " + count + ". Successfully spawned: " + spawnedChests.Count);
    }

    private Transform[] GetLayout(int count)
    {
        switch (count)
        {
            case 1:
                return singleChestPoint != null
                    ? new Transform[] { singleChestPoint }
                    : null;

            case 2:
                return twoChestPoints != null && twoChestPoints.Length >= 2
                    ? new Transform[] { twoChestPoints[0], twoChestPoints[1] }
                    : null;

            case 3:
                return threeChestPoints != null && threeChestPoints.Length >= 3
                    ? new Transform[]
                    {
                        threeChestPoints[0],
                        threeChestPoints[1],
                        threeChestPoints[2]
                    }
                    : null;

            default:
                return null;
        }
    }

    private int GetAvailableLayoutCount()
    {
        if (threeChestPoints != null &&
            threeChestPoints.Length >= 3 &&
            threeChestPoints[0] != null &&
            threeChestPoints[1] != null &&
            threeChestPoints[2] != null)
        {
            return 3;
        }

        if (twoChestPoints != null &&
            twoChestPoints.Length >= 2 &&
            twoChestPoints[0] != null &&
            twoChestPoints[1] != null)
        {
            return 2;
        }

        if (singleChestPoint != null)
            return 1;

        return 0;
    }

    private void ShuffleChestTypes(List<ChestType> types)
    {
        for (int i = 0; i < types.Count; i++)
        {
            int randomIndex = Random.Range(i, types.Count);

            ChestType temp = types[i];
            types[i] = types[randomIndex];
            types[randomIndex] = temp;
        }
    }

    private void SetChestWorldScale(Transform chest, Vector3 worldScale)
    {
        Vector3 parentScale = chest.parent != null
            ? chest.parent.lossyScale
            : Vector3.one;

        chest.localScale = new Vector3(DivideScale(worldScale.x, parentScale.x), DivideScale(worldScale.y, parentScale.y), DivideScale(worldScale.z, parentScale.z));
    }

    private float DivideScale(float value, float divisor)
    {
        if (Mathf.Abs(divisor) < 0.0001f)
            return value;

        return value / divisor;
    }

    private TreasureChest GetPrefab(ChestType type)
    {
        switch (type)
        {
            case ChestType.Weapon:
                return weaponChestPrefab;

            case ChestType.Upgrade:
                return upgradeChestPrefab;

            case ChestType.RareWeapon:
                return rareWeaponChestPrefab;

            default:
                return null;
        }
    }
}
