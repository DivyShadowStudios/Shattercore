using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Doors")]
    public GameObject northDoor;
    public GameObject southDoor;
    public GameObject eastDoor;
    public GameObject westDoor;

    [Header("Connections")]
    public bool northConnected;
    public bool southConnected;
    public bool eastConnected;
    public bool westConnected;

    [Header("Room State")]
    public bool isStartingRoom;
    public bool isFinalRoom;
    public bool isChestRoom;
    public bool roomCleared;
    public bool roomActive;
    public bool isHordeRoom;

    [Header("Horde Event")]
    [SerializeField] private int hordeWaveCount = 3;
    [SerializeField] private float hordeWaveDelay = 1.25f;

    private int enemiesAlive;
    private int currentHordeWave;
    private bool chestTrapSpawning;
    private bool chestTrapMode;
    private bool hordeEventActive;
    private bool hordeWaveSpawning;
    private bool doorsInitialized;

    private EnemySpawner enemySpawner;
    private GenerateDungeon dungeon;
    private Coroutine hordeCoroutine;

    private Vector2Int gridPosition;

    public int EnemiesAlive => enemiesAlive;
    public int CurrentHordeWave => currentHordeWave;
    public bool HordeEventActive => hordeEventActive;

    private void Awake()
    {
        enemySpawner = GetComponentInChildren<EnemySpawner>();
        dungeon = FindFirstObjectByType<GenerateDungeon>();
    }

    public void SetGridPosition(Vector2Int position)
    {
        gridPosition = position;
    }

    private void NotifyMinimapRoomCleared()
    {
        Minimap minimap = FindFirstObjectByType<Minimap>();

        if (minimap != null)
            minimap.RevealConnectedRooms(gridPosition);
    }

    public void RevealAdjacentRooms()
    {
        NotifyMinimapRoomCleared();
    }

    public void SetConnections(bool north, bool south, bool east, bool west)
    {
        northConnected = north;
        southConnected = south;
        eastConnected = east;
        westConnected = west;

        OpenDoors();
    }

    public void SetStartingRoom()
    {
        isStartingRoom = true;
        roomCleared = true;
        roomActive = false;

        OpenDoors();
    }

    public void SetFinalRoom()
    {
        isFinalRoom = true;
    }

    public void SetChestRoom()
    {
        isChestRoom = true;
        roomCleared = false;
        roomActive = false;
        chestTrapMode = false;
        chestTrapSpawning = false;

        OpenDoors();
    }

    public void EnterRoom()
    {
        if (isStartingRoom || roomCleared || roomActive)
            return;

        if (isChestRoom)
            return;

        roomActive = true;

        if (!isFinalRoom || isHordeRoom)
            CloseDoors();

        Debug.Log("Combat started in: " + gameObject.name);
    }

    public void StartHordeEvent()
    {
        if (!isHordeRoom || hordeEventActive || roomCleared)
            return;

        if (enemySpawner == null)
            enemySpawner = GetComponentInChildren<EnemySpawner>();

        if (enemySpawner == null)
        {
            Debug.LogError("Horde event cannot start. EnemySpawner missing!");
            return;
        }

        hordeEventActive = true;
        roomActive = true;
        roomCleared = false;
        currentHordeWave = 0;

        CloseDoors();

        if (HordeEventUI.Instance != null)
            HordeEventUI.Instance.ShowHordeIncoming();

        hordeCoroutine = StartCoroutine(HordeEventRoutine());

        Debug.Log("Horde event started!");
    }

    private IEnumerator HordeEventRoutine()
    {
        for (int wave = 1; wave <= hordeWaveCount; wave++)
        {
            currentHordeWave = wave;
            hordeWaveSpawning = true;

            if (HordeEventUI.Instance != null)
                HordeEventUI.Instance.ShowWave(currentHordeWave, hordeWaveCount);

            Debug.Log("Horde Wave " + wave + "/" + hordeWaveCount + " starting!");

            enemySpawner.SpawnHordeWave(wave, OnHordeWaveSpawningFinished);

            while (hordeWaveSpawning || enemiesAlive > 0)
                yield return null;

            Debug.Log("Horde Wave " + wave + " cleared!");

            if (wave < hordeWaveCount)
                yield return new WaitForSeconds(hordeWaveDelay);
        }

        CompleteHordeEvent();
    }

    private void OnHordeWaveSpawningFinished()
    {
        hordeWaveSpawning = false;
    }

    private void CompleteHordeEvent()
    {
        hordeEventActive = false;
        hordeWaveSpawning = false;
        roomActive = false;
        roomCleared = true;
        enemiesAlive = 0;

        NotifyMinimapRoomCleared();

        if (HordeEventUI.Instance != null)
            HordeEventUI.Instance.HideAll();

        OpenDoors();

        if (dungeon == null)
            dungeon = FindFirstObjectByType<GenerateDungeon>();

        if (dungeon != null)
            dungeon.SpawnHordePortal();

        Debug.Log("Horde event completed!");
    }

    public void BeginChestTrap()
    {
        if (!isChestRoom || roomCleared)
            return;

        chestTrapMode = true;
        chestTrapSpawning = true;
        roomActive = true;

        CloseDoors();

        Debug.Log("Chest trap combat started. Doors locked.");
    }

    public void FinishChestTrapSpawning()
    {
        if (!chestTrapMode)
            return;

        chestTrapSpawning = false;

        CheckChestTrapCompletion();
    }

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy == null)
            return;

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

        if (enemyHealth == null)
        {
            Debug.LogWarning(enemy.name + " has no EnemyHealth component!");
            return;
        }

        enemyHealth.SetRoomController(this);
        enemiesAlive++;

        Debug.Log("Enemy registered. Total alive: " + enemiesAlive);
    }

    public void EnemyDied()
    {
        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);

        Debug.Log("Enemy died. Remaining: " + enemiesAlive);

        if (hordeEventActive)
            return;

        if (chestTrapMode)
        {
            CheckChestTrapCompletion();
            return;
        }

        if (roomActive && enemiesAlive == 0 && (enemySpawner == null || !enemySpawner.IsSpawning))
        {
            EnemiesCleared();
        }
    }

    private void CheckChestTrapCompletion()
    {
        if (!chestTrapMode || chestTrapSpawning || enemiesAlive > 0)
            return;

        chestTrapMode = false;
        roomActive = false;
        roomCleared = true;

        NotifyMinimapRoomCleared();

        OpenDoors();

        Debug.Log("Chest room traps cleared. Doors unlocked.");
    }

    public void EnemiesCleared()
    {
        if (roomCleared || hordeEventActive)
            return;

        enemiesAlive = 0;
        roomActive = false;
        roomCleared = true;

        NotifyMinimapRoomCleared();

        OpenDoors();

        Debug.Log("Room cleared: " + gameObject.name);
    }

    public void OpenDoors()
    {
        bool doorsChanged = false;

        SetDoorState(northDoor, !northConnected, ref doorsChanged);
        SetDoorState(southDoor, !southConnected, ref doorsChanged);
        SetDoorState(eastDoor, !eastConnected, ref doorsChanged);
        SetDoorState(westDoor, !westConnected, ref doorsChanged);

        if (doorsInitialized && doorsChanged && AudioManager.Instance != null)
            AudioManager.Instance.PlayDoorOpen();

        doorsInitialized = true;
    }

    public void CloseDoors()
    {
        bool doorsChanged = false;

        if (northConnected)
            SetDoorState(northDoor, true, ref doorsChanged);

        if (southConnected)
            SetDoorState(southDoor, true, ref doorsChanged);

        if (eastConnected)
            SetDoorState(eastDoor, true, ref doorsChanged);

        if (westConnected)
            SetDoorState(westDoor, true, ref doorsChanged);

        if (doorsInitialized && doorsChanged)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayDoorClose();

            if (CameraShake.Instance != null)
                CameraShake.Instance.Shake(0.18f, 0.09f);
        }

        doorsInitialized = true;
    }

    private void SetDoorState(GameObject door, bool active, ref bool doorsChanged)
    {
        if (door == null || door.activeSelf == active)
            return;

        door.SetActive(active);
        doorsChanged = true;
    }
}
