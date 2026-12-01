using UnityEngine;

public class BulwarkAI : EnemyBase
{
    [Header("Bulwark")]
    [SerializeField] private float bulwarkSpeed = 1.2f;

    protected override void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        Vector2 newPosition =
            rb.position + direction * bulwarkSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }
}