using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Minimap : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform mapRoot;
    [SerializeField] private GenerateDungeon dungeon;
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";

    [Header("Map Settings")]
    [SerializeField] private float cellSize = 12f;
    [SerializeField] private float panelPadding = 10f;
    [SerializeField] private float shrinkStep = 0.05f;

    [Header("Colors")]
    [SerializeField] private Color roomColor = Color.white;
    [SerializeField] private Color corridorColor = Color.gray;
    [SerializeField] private Color startRoomColor = Color.green;
    [SerializeField] private Color finalRoomColor = Color.red;
    [SerializeField] private Color playerColor = Color.blue;

    private RectTransform playerMarker;
    private readonly List<GameObject> generatedTiles = new();
    private readonly Dictionary<Vector2Int, Image> mapTiles = new();
    private readonly HashSet<Vector2Int> revealedPositions = new();

    private float mapScale = 1f;
    private Vector2 mapCenter;

    private int displayedGeneration = -1;
    private bool isBuilding;

    private void OnEnable()
    {
        displayedGeneration = -1;
        isBuilding = false;
    }

    private void Start()
    {
        RefreshReferences();
    }

    private void Update()
    {
        RefreshReferences();

        if (dungeon == null || mapRoot == null)
            return;

        if (!dungeon.IsGenerated)
            return;

        if (dungeon.GenerationVersion != displayedGeneration && !isBuilding)
            StartCoroutine(RefreshMap());

        UpdatePlayerMarker();
    }

    private void RefreshReferences()
    {
        if (dungeon == null)
            dungeon = FindFirstObjectByType<GenerateDungeon>();

        if (player == null)
        {
            GameObject playerObject = null;

            try
            {
                playerObject = GameObject.FindGameObjectWithTag(playerTag);
            }
            catch (UnityException)
            {
                Debug.LogError("Minimap: Player tag does not exist.");
            }

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private IEnumerator RefreshMap()
    {
        isBuilding = true;

        while (dungeon == null || !dungeon.IsGenerated)
        {
            RefreshReferences();
            yield return null;
        }

        while (mapRoot == null || mapRoot.rect.width <= 0f || mapRoot.rect.height <= 0f)
            yield return null;

        Canvas.ForceUpdateCanvases();

        BuildMap();

        displayedGeneration = dungeon.GenerationVersion;
        isBuilding = false;

        Debug.Log("Minimap: Rebuilt for generation " + displayedGeneration);
    }

    public void RebuildMap()
    {
        if (dungeon == null || !dungeon.IsGenerated || mapRoot == null || isBuilding)
            return;

        BuildMap();
        displayedGeneration = dungeon.GenerationVersion;
    }

    private void BuildMap()
    {
        ClearMap();

        List<Vector2Int> rooms = new List<Vector2Int>(dungeon.RoomPositions);
        List<Vector2Int> corridors = new List<Vector2Int>(dungeon.CorridorPositions);

        if (rooms.Count == 0)
        {
            Debug.LogWarning("Minimap: No rooms available to display.");
            return;
        }

        List<Vector2Int> allPositions = new List<Vector2Int>(rooms);
        allPositions.AddRange(corridors);

        Vector2 min = allPositions[0];
        Vector2 max = allPositions[0];

        foreach (Vector2Int position in allPositions)
        {
            min = Vector2.Min(min, position);
            max = Vector2.Max(max, position);
        }

        mapCenter = (min + max) / 2f;

        float mapWidth = (max.x - min.x + 1) * cellSize;
        float mapHeight = (max.y - min.y + 1) * cellSize;

        float availableWidth = Mathf.Max(1f, mapRoot.rect.width - panelPadding * 2f);
        float availableHeight = Mathf.Max(1f, mapRoot.rect.height - panelPadding * 2f);

        mapScale = Mathf.Min(1f, availableWidth / mapWidth, availableHeight / mapHeight);

        mapScale = Mathf.Max(0.05f, mapScale);

        foreach (Vector2Int position in corridors)
            CreateTile(position, corridorColor);

        foreach (Vector2Int position in rooms)
        {
            Color color = roomColor;

            if (position == dungeon.StartPosition)
                color = startRoomColor;

            if (position == dungeon.FinalPosition)
                color = finalRoomColor;

            CreateTile(position, color);
        }

        CreatePlayerMarker();

        RevealConnectedRooms(dungeon.StartPosition);

        UpdatePlayerMarker();
    }

    private void CreateTile(Vector2Int gridPosition, Color color)
    {
        GameObject tile = new GameObject("MapTile_" + gridPosition, typeof(RectTransform), typeof(Image));

        tile.transform.SetParent(mapRoot, false);
        generatedTiles.Add(tile);

        RectTransform rect = tile.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = Vector2.one * cellSize * mapScale;
        rect.anchoredPosition = GetMapPosition(gridPosition);

        Image image = tile.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.enabled = false;

        mapTiles.Add(gridPosition, image);
    }

    public void RevealConnectedRooms(Vector2Int roomPosition)
    {
        if (dungeon == null || mapTiles.Count == 0)
            return;

        RevealTile(roomPosition);

        IReadOnlyCollection<Vector2Int> connections =
            dungeon.GetConnectedRooms(roomPosition);

        foreach (Vector2Int connectedRoom in connections)
        {
            RevealTile(connectedRoom);

            Vector2Int corridorPosition =
                (roomPosition + connectedRoom) / 2;

            RevealTile(corridorPosition);
        }
    }

    private void RevealTile(Vector2Int position)
    {
        if (!revealedPositions.Add(position))
            return;

        if (mapTiles.TryGetValue(position, out Image image))
            image.enabled = true;
    }

    private void CreatePlayerMarker()
    {
        GameObject marker = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));

        marker.transform.SetParent(mapRoot, false);
        generatedTiles.Add(marker);

        playerMarker = marker.GetComponent<RectTransform>();

        playerMarker.anchorMin = new Vector2(0.5f, 0.5f);
        playerMarker.anchorMax = new Vector2(0.5f, 0.5f);
        playerMarker.pivot = new Vector2(0.5f, 0.5f);

        playerMarker.sizeDelta = Vector2.one * cellSize * 0.7f * mapScale;

        Image image = marker.GetComponent<Image>();
        image.color = playerColor;
        image.raycastTarget = false;

        marker.transform.SetAsLastSibling();
    }

    private Vector2 GetMapPosition(Vector2 gridPosition)
    {
        return (gridPosition - mapCenter) * cellSize * mapScale;
    }

    private void UpdatePlayerMarker()
    {
        if (playerMarker == null || player == null || dungeon == null)
            return;

        float spacing = Vector2.Distance(dungeon.GetMapWorldPosition(Vector2Int.zero), dungeon.GetMapWorldPosition(Vector2Int.right));

        if (spacing <= 0f)
            return;

        Vector2 gridPosition = (Vector2)player.position / spacing;

        playerMarker.anchoredPosition = GetMapPosition(gridPosition);
    }

    private void ClearMap()
    {
        foreach (GameObject tile in generatedTiles)
        {
            if (tile != null)
                Destroy(tile);
        }

        generatedTiles.Clear();
        mapTiles.Clear();
        revealedPositions.Clear();
        playerMarker = null;
    }
}
