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

    private float mapScale = 1f;
    private Vector2 mapCenter;

    private int displayedFloor = -1;
    private bool isBuilding;

    private void Start()
    {
        StartCoroutine(Initialize());
    }

    private IEnumerator Initialize()
    {
        if (dungeon == null)
            dungeon = FindObjectOfType<GenerateDungeon>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (dungeon == null)
        {
            Debug.LogError("Minimap: GenerateDungeon not found!");
            yield break;
        }

        if (mapRoot == null)
        {
            Debug.LogError("Minimap: MapRoot not assigned!");
            yield break;
        }

        while (!dungeon.IsGenerated)
            yield return null;

        BuildMap();
    }

    private void Update()
    {
        if (dungeon == null || mapRoot == null)
            return;

        if (dungeon.CurrentFloor != displayedFloor && dungeon.IsGenerated && !isBuilding)
        {
            StartCoroutine(RefreshMap());
        }

        UpdatePlayerMarker();
    }

    private IEnumerator RefreshMap()
    {
        isBuilding = true;

        while (!dungeon.IsGenerated)
            yield return null;

        BuildMap();

        isBuilding = false;
    }

    private void BuildMap()
    {
        ClearMap();

        List<Vector2Int> rooms = new List<Vector2Int>(dungeon.RoomPositions);
        List<Vector2Int> corridors = new List<Vector2Int>(dungeon.CorridorPositions);

        if (rooms.Count == 0)
            return;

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

        float availableWidth = mapRoot.rect.width - panelPadding * 2f;
        float availableHeight = mapRoot.rect.height - panelPadding * 2f;

        mapScale = 1f;

        while (mapWidth * mapScale > availableWidth ||
               mapHeight * mapScale > availableHeight)
        {
            mapScale -= shrinkStep;

            if (mapScale <= 0.05f)
            {
                mapScale = 0.05f;
                break;
            }
        }

        Debug.Log("Minimap building. Rooms: " + rooms.Count +
                  " Corridors: " + corridors.Count +
                  " Scale: " + mapScale);

        foreach (Vector2Int position in corridors)
        {
            CreateTile(position, corridorColor);
        }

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
        UpdatePlayerMarker();

        displayedFloor = dungeon.CurrentFloor;
    }

    private void CreateTile(Vector2Int gridPosition, Color color)
    {
        GameObject tile = new GameObject("MapTile_" + gridPosition, typeof(RectTransform), typeof(Image));

        tile.transform.SetParent(mapRoot, false);

        RectTransform rect = tile.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = Vector2.one * cellSize * mapScale;

        rect.anchoredPosition = GetMapPosition(gridPosition);

        tile.GetComponent<Image>().color = color;
    }

    private void CreatePlayerMarker()
    {
        GameObject marker = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));

        marker.transform.SetParent(mapRoot, false);

        playerMarker = marker.GetComponent<RectTransform>();

        playerMarker.anchorMin = new Vector2(0.5f, 0.5f);
        playerMarker.anchorMax = new Vector2(0.5f, 0.5f);
        playerMarker.pivot = new Vector2(0.5f, 0.5f);

        playerMarker.sizeDelta = Vector2.one * cellSize * 0.7f * mapScale;

        marker.GetComponent<Image>().color = playerColor;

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
        if (mapRoot == null)
            return;

        for (int i = mapRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(mapRoot.GetChild(i).gameObject);
        }

        playerMarker = null;
    }
}
