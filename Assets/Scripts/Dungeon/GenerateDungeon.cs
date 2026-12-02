
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GenerateDungeon : MonoBehaviour
{
    [Header("Room Prefabs")]
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private GameObject startRoomPrefab;
    [SerializeField] private GameObject finalRoomPrefab;

    [Header("Hallway Prefabs")]
    [SerializeField] private GameObject hallwayHorizontalPrefab;
    [SerializeField] private GameObject hallwayVerticalPrefab;

    [Header("Generation")]
    [SerializeField] private int roomCount = 10;
    [SerializeField] private int roomsAddedPerFloor = 1;
    [SerializeField] private int generationAttemptsPerRoom = 100;
    [SerializeField] private bool generateOnStart = true;

    [Header("Chest Rooms")]
    [Range(0.10f, 0.15f)]
    [SerializeField] private float chestRoomChance = 0.12f;

    [Header("Dimensions")]
    [SerializeField] private float roomSize = 1f;
    [SerializeField] private float hallwayLength = 1f;
    [SerializeField] private float hallwayWidth = 1f;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Portal")]
    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private float specialRoomEnemyDetectionRadius = 4f;
    [SerializeField] private float specialRoomCheckInterval = 0.5f;

    [Header("Floor Types")]
    [SerializeField] private int minibossFloorInterval = 5;
    [SerializeField] private int bossFloorInterval = 10;

    [Header("UI")]
    [SerializeField] private TMP_Text floorText;

    private float RoomSpacing => roomSize + hallwayLength;

    private readonly List<Vector2Int> roomPositions = new();
    private readonly HashSet<Vector2Int> occupiedPositions = new();
    private readonly HashSet<Vector2Int> corridorPositions = new();

    private readonly Dictionary<Vector2Int, GameObject> spawnedRooms = new();
    private readonly Dictionary<Vector2Int, HashSet<Vector2Int>> roomConnections = new();

    private readonly List<GameObject> generatedObjects = new();

    private Vector2Int startPosition = Vector2Int.zero;
    private Vector2Int finalPosition;

    private GameObject spawnedPortal;
    private Coroutine specialPortalRoutine;

    public Vector2 SpawnPosition { get; private set; }
    public IReadOnlyList<Vector2Int> RoomPositions => roomPositions;
    public IReadOnlyCollection<Vector2Int> CorridorPositions => corridorPositions;
    public Vector2Int StartPosition => startPosition;
    public Vector2Int FinalPosition => finalPosition;
    public bool IsGenerated { get; private set; }
    public int CurrentFloor { get; private set; } = 1;

    public float EnemyMultiplier => 1f + (CurrentFloor - 1) * 0.15f;
    public float RewardMultiplier => 1f + (CurrentFloor - 1) * 0.25f;

    public bool IsMinibossFloor =>
        minibossFloorInterval > 0 &&
        CurrentFloor % minibossFloorInterval == 0 &&
        CurrentFloor % bossFloorInterval != 0;

    public bool IsBossFloor =>
        bossFloorInterval > 0 &&
        CurrentFloor % bossFloorInterval == 0;

    public bool IsSpecialFloor => IsMinibossFloor || IsBossFloor;

    private readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Start()
    {
        if (generateOnStart)
            GenerateNewDungeon();
    }

    public void GenerateNewDungeon()
    {
        IsGenerated = false;

        StopSpecialPortalRoutine();
        ClearDungeon();

        if (!CheckPrefabs())
            return;

        roomPositions.Clear();
        occupiedPositions.Clear();
        corridorPositions.Clear();
        spawnedRooms.Clear();
        roomConnections.Clear();

        startPosition = Vector2Int.zero;
        finalPosition = startPosition;

        int targetRoomCount = Mathf.Max(1, roomCount + (CurrentFloor - 1) * roomsAddedPerFloor);

        AddRoom(startPosition);

        for (int i = 1; i < targetRoomCount; i++)
            TryCreateRoom();

        FindFinalRoom();

        ShowRooms();
        ShowCorridors();
        ConfigureRoomConnections();

        SpawnPosition = GetWorldPosition(startPosition);

        TeleportPlayer(SpawnPosition);
        UpdateFloorUI();
        SpawnFloorPortal();

        IsGenerated = true;

        Debug.Log("Floor " + CurrentFloor + " generated. Rooms: " + roomPositions.Count);
    }

    public void NextFloor()
    {
        CurrentFloor++;
        GenerateNewDungeon();
    }

    private bool CheckPrefabs()
    {
        if (roomPrefab == null || startRoomPrefab == null || finalRoomPrefab == null || hallwayHorizontalPrefab == null || hallwayVerticalPrefab == null || portalPrefab == null)
        {
            Debug.LogError("GenerateDungeon: One or more prefabs are missing!");
            return false;
        }

        return true;
    }

    private void AddRoom(Vector2Int position)
    {
        roomPositions.Add(position);
        occupiedPositions.Add(position);
        roomConnections.Add(position, new HashSet<Vector2Int>());
    }

    private bool TryCreateRoom()
    {
        for (int attempt = 0; attempt < generationAttemptsPerRoom; attempt++)
        {
            Vector2Int parentPosition =
                roomPositions[Random.Range(0, roomPositions.Count)];

            Vector2Int direction =
                directions[Random.Range(0, directions.Length)];

            Vector2Int newPosition = parentPosition + direction * 2;
            Vector2Int corridorPosition = parentPosition + direction;

            if (occupiedPositions.Contains(newPosition) ||
                occupiedPositions.Contains(corridorPosition))
                continue;

            AddRoom(newPosition);
            corridorPositions.Add(corridorPosition);

            roomConnections[parentPosition].Add(newPosition);
            roomConnections[newPosition].Add(parentPosition);

            return true;
        }

        Debug.LogWarning("Could not create another room.");
        return false;
    }

    private void FindFinalRoom()
    {
        finalPosition = startPosition;
        int greatestDistance = -1;

        foreach (Vector2Int position in roomPositions)
        {
            if (position == startPosition)
                continue;

            int distance =
                Mathf.Abs(position.x - startPosition.x) +
                Mathf.Abs(position.y - startPosition.y);

            if (distance > greatestDistance)
            {
                greatestDistance = distance;
                finalPosition = position;
            }
        }
    }

    private void ShowRooms()
    {
        foreach (Vector2Int position in roomPositions)
        {
            bool isStart = position == startPosition;
            bool isFinal = position == finalPosition;

            GameObject prefab = isStart
                ? startRoomPrefab
                : isFinal
                    ? finalRoomPrefab
                    : roomPrefab;

            bool shouldBeChestRoom =
                !isStart &&
                !isFinal &&
                Random.value < chestRoomChance;

            GameObject room = Instantiate(prefab, GetWorldPosition(position), Quaternion.identity, transform);

            room.transform.localScale = new Vector3(roomSize, roomSize, 1f);

            generatedObjects.Add(room);
            spawnedRooms.Add(position, room);

            RoomController controller = room.GetComponent<RoomController>();

            if (controller == null)
            {
                Debug.LogError("RoomController missing on " + room.name, room);
                continue;
            }

            if (isStart)
                controller.SetStartingRoom();

            if (isFinal)
                controller.SetFinalRoom();

            if (shouldBeChestRoom)
            {
                controller.SetChestRoom();

                if (room.GetComponentInChildren<ChestRoomSpawner>() == null)
                    Debug.LogWarning("ChestRoomSpawner missing on " + room.name);

                if (room.GetComponentInChildren<ChestRoomController>() == null)
                    Debug.LogWarning("ChestRoomController missing on " + room.name);

                Debug.Log("Generated Chest Room at: " + position);
            }
        }
    }

    private void ShowCorridors()
    {
        foreach (Vector2Int corridorPosition in corridorPositions)
        {
            bool horizontal =
                corridorPosition.x != 0 &&
                corridorPosition.x % 2 != 0;

            if (corridorPosition.y != 0 &&
                corridorPosition.y % 2 != 0)
                horizontal = false;

            GameObject prefab = horizontal
                ? hallwayHorizontalPrefab
                : hallwayVerticalPrefab;

            GameObject hallway = Instantiate(prefab, GetWorldPosition(corridorPosition), Quaternion.identity, transform);

            hallway.transform.localScale = horizontal
                ? new Vector3(hallwayLength, hallwayWidth, 1f)
                : new Vector3(hallwayWidth, hallwayLength, 1f);

            generatedObjects.Add(hallway);
        }
    }

    private void ConfigureRoomConnections()
    {
        foreach (Vector2Int position in roomPositions)
        {
            if (!spawnedRooms.TryGetValue(position, out GameObject room))
                continue;

            if (!roomConnections.TryGetValue(
                position,
                out HashSet<Vector2Int> connections))
                continue;

            bool north = connections.Contains(position + Vector2Int.up * 2);
            bool south = connections.Contains(position + Vector2Int.down * 2);
            bool east = connections.Contains(position + Vector2Int.right * 2);
            bool west = connections.Contains(position + Vector2Int.left * 2);

            RoomController controller = room.GetComponent<RoomController>();

            if (controller != null)
                controller.SetConnections(north, south, east, west);
        }
    }

    private void SpawnFloorPortal()
    {
        Vector2 finalRoomWorldPosition = GetWorldPosition(finalPosition);

        if (!IsSpecialFloor)
        {
            SpawnPortal(finalRoomWorldPosition);
            return;
        }

        specialPortalRoutine = StartCoroutine(WaitForSpecialRoomClear(finalRoomWorldPosition));
    }

    private IEnumerator WaitForSpecialRoomClear(Vector2 finalRoomWorldPosition)
    {
        bool playerEnteredFinalRoom = false;

        while (!playerEnteredFinalRoom)
        {
            if (player != null &&
                Vector2.Distance(
                    player.position,
                    finalRoomWorldPosition
                ) <= specialRoomEnemyDetectionRadius)
            {
                playerEnteredFinalRoom = true;
            }

            yield return new WaitForSeconds(specialRoomCheckInterval);
        }

        bool enemiesWereDetected = false;

        while (!enemiesWereDetected)
        {
            if (CountEnemiesNear(finalRoomWorldPosition) > 0)
                enemiesWereDetected = true;

            yield return new WaitForSeconds(specialRoomCheckInterval);
        }

        while (CountEnemiesNear(finalRoomWorldPosition) > 0)
            yield return new WaitForSeconds(specialRoomCheckInterval);

        SpawnPortal(finalRoomWorldPosition);
        specialPortalRoutine = null;
    }

    private int CountEnemiesNear(Vector2 position)
    {
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        int count = 0;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null)
                continue;

            if (Vector2.Distance(enemy.transform.position, position) <= specialRoomEnemyDetectionRadius)
                count++;
        }

        return count;
    }

    private void SpawnPortal(Vector2 position)
    {
        if (portalPrefab == null)
        {
            Debug.LogError("Cannot spawn portal: Portal prefab is missing!");
            return;
        }

        if (spawnedPortal != null)
        {
            Destroy(spawnedPortal);
            spawnedPortal = null;
        }

        spawnedPortal = Instantiate(portalPrefab, position, Quaternion.identity);

        if (spawnedPortal == null)
        {
            Debug.LogError("Portal instantiation failed!");
            return;
        }

        spawnedPortal.transform.position = position;
        spawnedPortal.transform.localScale = Vector3.one * roomSize;
        spawnedPortal.SetActive(true);

        generatedObjects.Add(spawnedPortal);

        Debug.Log("Portal spawned at: " + spawnedPortal.transform.position);
    }

    private void StopSpecialPortalRoutine()
    {
        if (specialPortalRoutine == null)
            return;

        StopCoroutine(specialPortalRoutine);
        specialPortalRoutine = null;
    }

    private Vector2 GetWorldPosition(Vector2Int gridPosition)
    {
        float gridSpacing = RoomSpacing / 2f;

        return new Vector2(gridPosition.x * gridSpacing, gridPosition.y * gridSpacing);
    }

    private void TeleportPlayer(Vector2 position)
    {
        if (player == null)
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        else
        {
            player.position = position;
        }
    }

    public void ClearDungeon()
    {
        StopSpecialPortalRoutine();

        for (int i = generatedObjects.Count - 1; i >= 0; i--)
        {
            if (generatedObjects[i] != null)
                Destroy(generatedObjects[i]);
        }

        generatedObjects.Clear();
        spawnedPortal = null;
    }

    private void UpdateFloorUI()
    {
        if (floorText == null)
            return;

        floorText.text = "FLOOR " + CurrentFloor;
        floorText.transform.position =
            SpawnPosition + new Vector2(0f, 0.5f);
    }

    public Vector2 GetSpawnPosition()
    {
        return SpawnPosition;
    }

    public Vector2 GetMapWorldPosition(Vector2Int gridPosition)
    {
        return GetWorldPosition(gridPosition);
    }
}
