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

    private int enemiesAlive;

    private bool chestTrapSpawning;
    private bool chestTrapMode;

    public int EnemiesAlive => enemiesAlive;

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

        Debug.Log("Starting Room: " + gameObject.name);
    }

    public void SetFinalRoom()
    {
        isFinalRoom = true;
        Debug.Log("Final Room: " + gameObject.name);
    }

    public void SetChestRoom()
    {
        isChestRoom = true;
        roomCleared = false;
        roomActive = false;
        chestTrapMode = false;
        chestTrapSpawning = false;

        OpenDoors();

        Debug.Log("Chest Room: " + gameObject.name);
    }

    public void EnterRoom()
    {
        if (isStartingRoom || roomCleared || roomActive)
            return;

        if (isChestRoom)
            return;

        roomActive = true;

        Debug.Log("Combat started in: " + gameObject.name);

        if (!isFinalRoom || isHordeRoom)
            CloseDoors();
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

        Debug.Log("Chest trap spawning finished. Enemies alive: " + enemiesAlive);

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

        if (chestTrapMode)
        {
            CheckChestTrapCompletion();
            return;
        }

        if (roomActive && enemiesAlive == 0)
            EnemiesCleared();
    }

    private void CheckChestTrapCompletion()
    {
        if (!chestTrapMode || chestTrapSpawning || enemiesAlive > 0)
            return;

        chestTrapMode = false;
        roomActive = false;
        roomCleared = true;

        OpenDoors();

        Debug.Log("Chest room traps cleared. Doors unlocked.");
    }

    public void EnemiesCleared()
    {
        if (roomCleared)
            return;

        enemiesAlive = 0;
        roomActive = false;
        roomCleared = true;

        OpenDoors();

        Debug.Log("Room cleared: " + gameObject.name);
    }

    public void OpenDoors()
    {
        if (northDoor != null)
            northDoor.SetActive(!northConnected);

        if (southDoor != null)
            southDoor.SetActive(!southConnected);

        if (eastDoor != null)
            eastDoor.SetActive(!eastConnected);

        if (westDoor != null)
            westDoor.SetActive(!westConnected);
    }

    public void CloseDoors()
    {
        if (northDoor != null && northConnected)
            northDoor.SetActive(true);

        if (southDoor != null && southConnected)
            southDoor.SetActive(true);

        if (eastDoor != null && eastConnected)
            eastDoor.SetActive(true);

        if (westDoor != null && westConnected)
            westDoor.SetActive(true);
    }
}
