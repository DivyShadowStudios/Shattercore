using UnityEngine;

public class SkitterAI : EnemyBase
{
    [Header("Skitter Movement")]
    [SerializeField] private float normalSpeed = 3.5f;
    [SerializeField] private float burstSpeed = 8f;

    [Header("Burst")]
    [SerializeField] private float burstDuration = 0.4f;
    [SerializeField] private float burstCooldown = 2f;

    private float burstTimer;
    private float cooldownTimer;
    private bool isBursting;

    protected override void Awake()
    {
        base.Awake();

        cooldownTimer = burstCooldown;
    }

    protected override void Update()
    {
        base.Update();

        if (isBursting)
        {
            burstTimer -= Time.deltaTime;

            if (burstTimer <= 0f)
            {
                isBursting = false;
                cooldownTimer = burstCooldown;
            }
        }
        else
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                StartBurst();
            }
        }
    }

    protected override void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        float currentSpeed = isBursting ? burstSpeed : normalSpeed;

        Vector2 newPosition =
            rb.position + direction * currentSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void StartBurst()
    {
        isBursting = true;
        burstTimer = burstDuration;
    }
}