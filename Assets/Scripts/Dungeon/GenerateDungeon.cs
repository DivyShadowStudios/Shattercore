
using System.Collections.Generic;
using UnityEngine;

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
    [SerializeField] private int generationAttemptsPerRoom = 100;

    [Header("Dimensions")]
    [SerializeField] private float roomSize = 1f;
    [SerializeField] private float hallwayLength = 1f;
    [SerializeField] private float hallwayWidth = 1f;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Generation")]
    [SerializeField] private bool generateOnStart = true;

    // Distance between room centres
    private float RoomSpacing => roomSize + hallwayLength;

    private readonly List<Vector2Int> roomPositions = new();
    private readonly HashSet<Vector2Int> occupiedPositions = new();
    private readonly HashSet<Vector2Int> corridorPositions = new();

    private readonly Dictionary<Vector2Int, GameObject> spawnedRooms = new();
    private readonly Dictionary<Vector2Int, HashSet<Vector2Int>> roomConnections = new();

    private readonly List<GameObject> generatedObjects = new();

    private Vector2Int startPosition = Vector2Int.zero;
    private Vector2Int finalPosition;

    public Vector2 SpawnPosition { get; private set; }
    public IReadOnlyList<Vector2Int> RoomPositions => roomPositions;
    public IReadOnlyCollection<Vector2Int> CorridorPositions => corridorPositions;

    public Vector2Int StartPosition => startPosition;
    public Vector2Int FinalPosition => finalPosition;
    public bool IsGenerated { get; private set; }

    public Vector2 GetMapWorldPosition(Vector2Int gridPosition)
    {
        return GetWorldPosition(gridPosition);
    }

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
        ClearDungeon();

        if (!CheckPrefabs())
            return;

        roomPositions.Clear();
        occupiedPositions.Clear();
        corridorPositions.Clear();
        spawnedRooms.Clear();
        roomConnections.Clear();

        startPosition = Vector2Int.zero;

        AddRoom(startPosition);

        for (int i = 1; i < roomCount; i++)
        {
            TryCreateRoom();
        }

        FindFinalRoom();

        ShowRooms();
        ShowCorridors();
        ConfigureRoomConnections();

        SpawnPosition = GetWorldPosition(startPosition);

        TeleportPlayer(SpawnPosition);

        IsGenerated = true;

        Debug.Log("Dungeon generated. Rooms: " + roomPositions.Count);
    }

    private bool CheckPrefabs()
    {
        if (roomPrefab == null ||
            startRoomPrefab == null ||
            finalRoomPrefab == null ||
            hallwayHorizontalPrefab == null ||
            hallwayVerticalPrefab == null)
        {
            Debug.LogError("One or more dungeon prefabs are missing");
            return false;
        }

        return true;
    }

    private void TryCreateRoom()
    {
        for (int attempt = 0; attempt < generationAttemptsPerRoom; attempt++)
        {
            Vector2Int parentPosition =
                roomPositions[Random.Range(0, roomPositions.Count)];

            Vector2Int direction =
                directions[Random.Range(0, directions.Length)];

            Vector2Int newPosition =
                parentPosition + direction * 2;

            Vector2Int corridorPosition =
                parentPosition + direction;

            if (occupiedPositions.Contains(newPosition))
                continue;

            if (occupiedPositions.Contains(corridorPosition))
                continue;

            AddRoom(newPosition);
            corridorPositions.Add(corridorPosition);

            roomConnections[parentPosition].Add(newPosition);
            roomConnections[newPosition].Add(parentPosition);

            return;
        }

        Debug.LogWarning("Could not create another room.");
    }

    private void AddRoom(Vector2Int position)
    {
        roomPositions.Add(position);
        occupiedPositions.Add(position);

        roomConnections.Add(position, new HashSet<Vector2Int>());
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
            GameObject prefab;

            if (position == startPosition)
                prefab = startRoomPrefab;
            else if (position == finalPosition)
                prefab = finalRoomPrefab;
            else
                prefab = roomPrefab;

            GameObject room = Instantiate(prefab, GetWorldPosition(position), Quaternion.identity, transform);

            room.transform.localScale = new Vector3(roomSize, roomSize, 1f);

            generatedObjects.Add(room);
            spawnedRooms.Add(position, room);

            RoomController controller = room.GetComponent<RoomController>();

            if (controller == null)
            {
                Debug.LogError("RoomController missing on " + room.name);
                continue;
            }

            if (position == startPosition)
                controller.SetStartingRoom();

            if (position == finalPosition)
                controller.SetFinalRoom();
        }
    }

    private void ShowCorridors()
    {
        foreach (Vector2Int corridorPosition in corridorPositions)
        {
            Vector2Int parentA = corridorPosition + Vector2Int.up;
            Vector2Int parentB = corridorPosition + Vector2Int.down;

            bool vertical = roomPositions.Contains(parentA * 2) ||
                           roomPositions.Contains(parentB * 2);

            bool horizontal = corridorPosition.x != 0 &&
                             corridorPosition.x % 2 != 0;

            if (corridorPosition.y != 0 &&
                corridorPosition.y % 2 != 0)
            {
                horizontal = false;
            }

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

            if (!roomConnections.TryGetValue(position, out HashSet<Vector2Int> connections))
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
        }
        else
        {
            player.position = position;
        }
    }

    public void ClearDungeon()
    {
        for (int i = generatedObjects.Count - 1; i >= 0; i--)
        {
            if (generatedObjects[i] != null)
                Destroy(generatedObjects[i]);
        }

        generatedObjects.Clear();
    }

    public Vector2 GetSpawnPosition()
    {
        return SpawnPosition;
    }
}
