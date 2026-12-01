using UnityEngine;

public class FloorPortal : MonoBehaviour
{
    private bool activated;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player"))
            return;

        GenerateDungeon dungeon = FindFirstObjectByType<GenerateDungeon>();

        if (dungeon == null)
            return;

        activated = true;
        dungeon.NextFloor();
    }
}