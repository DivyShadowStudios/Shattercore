
using System.Collections.Generic;
using UnityEngine;

public class SpawnProps : MonoBehaviour
{
    [Header("Prop Prefabs")]
    public GameObject barrel;
    public GameObject crate;
    public GameObject wall;
    public GameObject lava;

    [Header("Spawn Toggles")]
    public bool spawnBarrels = true;
    public bool spawnCrates = true;
    public bool spawnWalls = true;
    public bool spawnLava = false;

    [Header("Spawn Area (World Units)")]
    [SerializeField] private Vector2 spawnArea = new Vector2(8f, 8f);
    [SerializeField] private float spacing = 0.2f;
    [SerializeField] private int spawnAttempts = 30;

    [Header("Crates")]
    [SerializeField] private Vector2Int crateCount = new Vector2Int(0, 3);
    [SerializeField] private Vector2 crateSize = new Vector2(1f, 1f);

    [Header("Barrels")]
    [SerializeField] private Vector2Int barrelCount = new Vector2Int(0, 3);
    [SerializeField] private Vector2 barrelSize = new Vector2(1f, 1f);

    [Header("Walls")]
    [SerializeField] private Vector2Int wallCount = new Vector2Int(1, 4);
    [SerializeField] private Vector2 wallBaseSize = new Vector2(1f, 1f);
    [SerializeField] private Vector2Int wallLengthRange = new Vector2Int(1, 3);

    [Header("Lava")]
    [SerializeField] private Vector2Int lavaCount = new Vector2Int(0, 2);
    [SerializeField] private Vector2 lavaSize = new Vector2(1f, 1f);

    private readonly List<PlacedProp> placedProps = new List<PlacedProp>();
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    private RoomController roomController;

    private class PlacedProp
    {
        public Vector2 position;
        public Vector2 size;
    }

    private void Start()
    {
        roomController = GetComponentInParent<RoomController>();

        if (roomController != null && roomController.isChestRoom)
        {
            Debug.Log("Chest room detected. Prop spawning skipped.", gameObject);
            return;
        }

        SpawnRandomProps();
    }

    private void SpawnRandomProps()
    {
        placedProps.Clear();

        if (spawnCrates)
            SpawnRandomly(crate, crateCount, crateSize);

        if (spawnBarrels)
            SpawnRandomly(barrel, barrelCount, barrelSize);

        if (spawnWalls)
            SpawnWalls();

        if (spawnLava)
            SpawnRandomly(lava, lavaCount, lavaSize);
    }

    private void SpawnRandomly(GameObject prefab, Vector2Int countRange, Vector2 size)
    {
        if (prefab == null)
            return;

        int count = Random.Range(countRange.x, countRange.y + 1);

        for (int i = 0; i < count; i++)
        {
            TrySpawn(prefab, size, Quaternion.identity);
        }
    }

    private void SpawnWalls()
    {
        if (wall == null)
            return;

        int count = Random.Range(wallCount.x, wallCount.y + 1);

        for (int i = 0; i < count; i++)
        {
            int length = Random.Range(wallLengthRange.x, wallLengthRange.y + 1);

            Vector2 size = new Vector2(wallBaseSize.x * length, wallBaseSize.y);

            bool rotate = Random.value > 0.5f;

            Quaternion rotation = rotate
                ? Quaternion.Euler(0f, 0f, 90f)
                : Quaternion.identity;

            Vector2 finalSize = rotate
                ? new Vector2(size.y, size.x)
                : size;

            TrySpawn(wall, finalSize, rotation, size);
        }
    }

    private void TrySpawn(GameObject prefab, Vector2 size, Quaternion rotation, Vector2? objectScale = null)
    {
        if (prefab == null)
            return;

        for (int attempt = 0; attempt < spawnAttempts; attempt++)
        {
            Vector2 offset = new Vector2(Random.Range(-spawnArea.x / 2f, spawnArea.x / 2f), Random.Range(-spawnArea.y / 2f, spawnArea.y / 2f));

            Vector2 spawnPosition = (Vector2)transform.position + offset;

            if (IsOverlapping(spawnPosition, size))
                continue;

            GameObject spawnedObject = Instantiate(prefab, spawnPosition, rotation, transform);

            spawnedObject.transform.position = spawnPosition;

            if (objectScale.HasValue)
            {
                SetWorldScale(spawnedObject.transform, new Vector3(objectScale.Value.x, objectScale.Value.y, 1f));
            }
            else
            {
                SetWorldScale(spawnedObject.transform, prefab.transform.lossyScale);
            }

            spawnedObjects.Add(spawnedObject);

            placedProps.Add(new PlacedProp
            {
                position = spawnPosition,
                size = size
            });

            return;
        }
    }

    private void SetWorldScale(Transform target, Vector3 worldScale)
    {
        Vector3 parentScale = target.parent != null
            ? target.parent.lossyScale
            : Vector3.one;

        target.localScale = new Vector3(DivideScale(worldScale.x, parentScale.x), DivideScale(worldScale.y, parentScale.y), DivideScale(worldScale.z, parentScale.z));
    }

    private float DivideScale(float value, float divisor)
    {
        if (Mathf.Abs(divisor) < 0.0001f)
            return value;

        return value / divisor;
    }

    private bool IsOverlapping(Vector2 position, Vector2 size)
    {
        foreach (PlacedProp prop in placedProps)
        {
            Vector2 combinedSize = prop.size + size + Vector2.one * spacing;

            Rect checkRect = new Rect(
                position - combinedSize / 2f, combinedSize);

            Rect existingRect = new Rect(prop.position - prop.size / 2f, prop.size);

            if (checkRect.Overlaps(existingRect))
                return true;
        }

        return false;
    }
}
