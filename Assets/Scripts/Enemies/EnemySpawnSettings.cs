using UnityEngine;

public class EnemySpawnSettings : MonoBehaviour
{
    [Header("Spawn Appearance")]
    [SerializeField] private Color spawnColor = Color.white;

    public Color SpawnColor => spawnColor;
}