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
    [SerializeField] private string playerTag = "Player";

    [Header("Portal")]
    [SerializeField] private GameObject portalPrefab;

    [Header("Horde Events")]
    [SerializeField] private int hordeFloorInterval = 5;
    [SerializeField, Range(0f, 1f)]
    private float hordeEventChance = 0.5f;

    [Header("UI")]
    [SerializeField] private TMP_Text floorText;
    [SerializeField] private string floorTextObjectName = "FloorText";
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private string tutorialTextObjectName = "TutorialText";

    private bool hordeEventThisFloor;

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

    public Vector2 SpawnPosition { get; private set; }
    public IReadOnlyList<Vector2Int> RoomPositions => roomPositions;
    public IReadOnlyCollection<Vector2Int> CorridorPositions => corridorPositions;
    public Vector2Int StartPosition => startPosition;
    public Vector2Int FinalPosition => finalPosition;
    public bool IsGenerated { get; private set; }
    public int CurrentFloor { get; private set; } = 1;

    public bool HordeEventThisFloor => hordeEventThisFloor;

    public float EnemyMultiplier => 1f + (CurrentFloor - 1) * 0.15f;
    public float RewardMultiplier => 1f + (CurrentFloor - 1) * 0.25f;

    public int GenerationVersion { get; private set; }

    private readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Start()
    {
        if (generateOnStart && !IsGenerated)
            GenerateNewDungeon();
    }

    public void StartNewRun()
    {
        Debug.Log("DUNGEON: Starting a completely new run.");

        IsGenerated = false;
        CurrentFloor = 1;

        RefreshSceneReferences();

        if (player == null)
        {
            Debug.LogError("DUNGEON: Cannot start run because Player was not found.");
            return;
        }

        GenerateNewDungeon();
    }

    private void RefreshSceneReferences()
    {
        GameObject playerObject = null;

        try
        {
            playerObject = GameObject.FindGameObjectWithTag(playerTag);
        }
        catch (UnityException)
        {
            Debug.LogError("DUNGEON: Player tag is not defined.");
        }

        player = playerObject != null ? playerObject.transform : null;

        GameObject floorObject = GameObject.Find(floorTextObjectName);

        floorText = floorObject != null
            ? floorObject.GetComponent<TMP_Text>()
            : null;

        if (player == null)
            Debug.LogError("DUNGEON: New Player reference could not be found.");

        if (floorText == null)
            Debug.LogWarning("DUNGEON: Floor UI reference could not be found.");

        GameObject tutorialObject = GameObject.Find(tutorialTextObjectName);

        if (tutorialObject != null)
            tutorialText = tutorialObject.GetComponent<TMP_Text>();
    }

    public void GenerateNewDungeon()
    {
        Debug.Log("DUNGEON: GenerateNewDungeon called on " + gameObject.name);

        IsGenerated = false;

        ClearDungeon();

        if (!CheckPrefabs())
            return;

        hordeEventThisFloor =
            hordeFloorInterval > 0 &&
            CurrentFloor % hordeFloorInterval == 0 &&
            Random.value < hordeEventChance;

        Debug.Log(hordeEventThisFloor ? "Horde Event selected for Floor " + CurrentFloor : "Normal floor generated: " + CurrentFloor);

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
        UpdateTutorialUI();
        SpawnFloorPortal();

        IsGenerated = true;
        GenerationVersion++;

        Debug.Log("DUNGEON: Floor " + CurrentFloor + " generated. Rooms: " + roomPositions.Count + " | Generation: " + GenerationVersion);
    }

    public void NextFloor()
    {
        Debug.Log("NEXT FLOOR CALLED");

        if (!IsGenerated)
        {
            Debug.LogError("NEXT FLOOR BLOCKED: Dungeon is not generated!");
            return;
        }

        CurrentFloor++;

        Debug.Log("CURRENT FLOOR IS NOW: " + CurrentFloor);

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

            if (occupiedPositions.Contains(newPosition) || occupiedPositions.Contains(corridorPosition))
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

            room.transform.localScale =
                new Vector3(roomSize, roomSize, 1f);

            generatedObjects.Add(room);
            spawnedRooms.Add(position, room);

            RoomController controller = room.GetComponent<RoomController>();

            if (controller == null)
            {
                Debug.LogError("RoomController missing on " + room.name, room);
                continue;
            }

            controller.SetGridPosition(position);

            if (isStart)
                controller.SetStartingRoom();

            if (isFinal)
            {
                controller.SetFinalRoom();
                controller.isHordeRoom = hordeEventThisFloor;
            }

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

            if (corridorPosition.y != 0 && corridorPosition.y % 2 != 0)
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
        if (hordeEventThisFloor)
        {
            Debug.Log("Horde floor detected. Portal will spawn after the event.");
            return;
        }

        SpawnPortal(GetWorldPosition(finalPosition));
    }

    public void SpawnHordePortal()
    {
        if (!hordeEventThisFloor || spawnedPortal != null)
            return;

        SpawnPortal(GetWorldPosition(finalPosition));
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
            generatedObjects.Remove(spawnedPortal);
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

    private Vector2 GetWorldPosition(Vector2Int gridPosition)
    {
        float gridSpacing = RoomSpacing / 2f;

        return new Vector2(gridPosition.x * gridSpacing, gridPosition.y * gridSpacing);
    }

    private void TeleportPlayer(Vector2 position)
    {
        if (player == null)
        {
            Debug.LogWarning("DUNGEON: Player reference missing. Cannot teleport.");
            return;
        }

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
        IsGenerated = false;

        FloorObjectRegistry.Clear();

        for (int i = generatedObjects.Count - 1; i >= 0; i--)
        {
            if (generatedObjects[i] != null)
                Destroy(generatedObjects[i]);
        }

        generatedObjects.Clear();
        spawnedPortal = null;

        roomPositions.Clear();
        occupiedPositions.Clear();
        corridorPositions.Clear();
        spawnedRooms.Clear();
        roomConnections.Clear();
    }

    private void UpdateFloorUI()
    {
        Debug.Log("UPDATING FLOOR UI: " + CurrentFloor);

        if (floorText == null)
        {
            Debug.LogError("FLOOR TEXT REFERENCE IS NULL!");
            return;
        }

        floorText.text = "FLOOR " + CurrentFloor;

        Debug.Log("FLOOR TEXT NOW SAYS: " + floorText.text);
    }

    public Vector2 GetSpawnPosition()
    {
        return SpawnPosition;
    }

    public Vector2 GetMapWorldPosition(Vector2Int gridPosition)
    {
        return GetWorldPosition(gridPosition);
    }

    public IReadOnlyCollection<Vector2Int> GetConnectedRooms(Vector2Int position)
    {
        if (roomConnections.TryGetValue(position, out HashSet<Vector2Int> connections))
            return connections;

        return System.Array.Empty<Vector2Int>();
    }

    private void UpdateTutorialUI()
    {
        if (tutorialText == null)
        {
            GameObject tutorialObject = GameObject.Find(tutorialTextObjectName);

            if (tutorialObject != null)
                tutorialText = tutorialObject.GetComponent<TMP_Text>();
        }

        if (tutorialText != null)
            tutorialText.gameObject.SetActive(CurrentFloor == 1);
    }
}
