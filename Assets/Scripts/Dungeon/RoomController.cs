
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
    public bool roomCleared;
    public bool roomActive;

    private int enemiesAlive;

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

    public void EnterRoom()
    {
        if (isStartingRoom || roomCleared || roomActive)
            return;

        roomActive = true;

        Debug.Log("Combat started in: " + gameObject.name);

        CloseDoors();
    }

    public void RegisterEnemy(GameObject enemy)
    {
        enemiesAlive++;
    }

    public void EnemyDied()
    {
        enemiesAlive--;

        Debug.Log("Enemy died. Remaining: " + enemiesAlive);

        if (enemiesAlive <= 0)
            EnemiesCleared();
    }

    public void EnemiesCleared()
    {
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
