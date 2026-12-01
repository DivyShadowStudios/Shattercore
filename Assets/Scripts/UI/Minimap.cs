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

    [Header("Colors")]
    [SerializeField] private Color roomColor = Color.white;
    [SerializeField] private Color corridorColor = Color.gray;
    [SerializeField] private Color startRoomColor = Color.green;
    [SerializeField] private Color finalRoomColor = Color.red;
    [SerializeField] private Color playerColor = Color.blue;

    private RectTransform playerMarker;

    private void Start()
    {
        StartCoroutine(WaitForDungeon());
    }

    private IEnumerator WaitForDungeon()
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

        // Wait for dungeon generation to finish.
        while (!dungeon.IsGenerated)
            yield return null;

        BuildMap();
    }

    private void BuildMap()
    {
        ClearMap();

        List<Vector2Int> rooms = new List<Vector2Int>(dungeon.RoomPositions);
        List<Vector2Int> corridors = new List<Vector2Int>(dungeon.CorridorPositions);

        Debug.Log("Minimap building. Rooms: " + rooms.Count +
                  " Corridors: " + corridors.Count);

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
    }

    private void CreateTile(Vector2Int gridPosition, Color color)
    {
        GameObject tile = new GameObject(
            "MapTile_" + gridPosition,
            typeof(RectTransform),
            typeof(Image)
        );

        tile.transform.SetParent(mapRoot, false);

        RectTransform rect = tile.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = Vector2.one * cellSize;

        rect.anchoredPosition = new Vector2(
            gridPosition.x * cellSize,
            gridPosition.y * cellSize
        );

        tile.GetComponent<Image>().color = color;
    }

    private void CreatePlayerMarker()
    {
        GameObject marker = new GameObject(
            "PlayerMarker",
            typeof(RectTransform),
            typeof(Image)
        );

        marker.transform.SetParent(mapRoot, false);

        playerMarker = marker.GetComponent<RectTransform>();

        playerMarker.anchorMin = new Vector2(0.5f, 0.5f);
        playerMarker.anchorMax = new Vector2(0.5f, 0.5f);
        playerMarker.pivot = new Vector2(0.5f, 0.5f);

        playerMarker.sizeDelta = Vector2.one * cellSize * 0.7f;

        marker.GetComponent<Image>().color = playerColor;

        marker.transform.SetAsLastSibling();
    }

    private void Update()
    {
        UpdatePlayerMarker();
    }

    private void UpdatePlayerMarker()
    {
        if (playerMarker == null || player == null || dungeon == null)
            return;

        float spacing = Vector2.Distance(
            dungeon.GetMapWorldPosition(Vector2Int.zero),
            dungeon.GetMapWorldPosition(Vector2Int.right)
        );

        if (spacing <= 0f)
            return;

        Vector2 gridPosition = (Vector2)player.position / spacing;

        playerMarker.anchoredPosition = gridPosition * cellSize;
    }

    private void ClearMap()
    {
        for (int i = mapRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(mapRoot.GetChild(i).gameObject);
        }

        playerMarker = null;
    }
}