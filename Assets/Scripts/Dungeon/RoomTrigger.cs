using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private RoomController roomController;
    private EnemySpawner enemySpawner;

    private void Awake()
    {
        roomController = GetComponentInParent<RoomController>();

        if (roomController == null)
        {
            Debug.LogError("RoomTrigger: No RoomController found in parent!");
            return;
        }

        enemySpawner = roomController.GetComponentInChildren<EnemySpawner>();

        if (enemySpawner == null)
            Debug.LogWarning("RoomTrigger: No EnemySpawner found in room!");
    }

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (roomController == null)
            return;

        if (roomController.roomCleared || roomController.roomActive)
            return;

        if (roomController.isChestRoom)
        {
            roomController.RevealAdjacentRooms();
            return;
        }

        if (roomController.isFinalRoom && !roomController.isHordeRoom)
        {
            roomController.RevealAdjacentRooms();
            return;
        }

        if (roomController.isFinalRoom && roomController.isHordeRoom)
            roomController.RevealAdjacentRooms();

        roomController.EnterRoom();

        if (roomController.isHordeRoom)
        {
            roomController.StartHordeEvent();
            return;
        }

        if (enemySpawner != null)
            enemySpawner.SpawnEnemies();
    }
}
