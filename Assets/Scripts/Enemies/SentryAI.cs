
using UnityEngine;

public class SentryAI : EnemyBase
{
    [Header("Sentry Movement")]
    [SerializeField] private float chaseSpeed = 2f;

    [Header("Combat")]
    [SerializeField] private float firingRange = 8f;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private float projectileDamage = 10f;

    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    private float fireTimer;
    private float baseChaseSpeed;
    private float baseProjectileDamage;

    protected override void Awake()
    {
        base.Awake();

        baseChaseSpeed = chaseSpeed;
        baseProjectileDamage = projectileDamage;
    }

    public override void ApplyFloorScaling(
        float healthMultiplier,
        float contactDamageMultiplier,
        float movementSpeedMultiplier,
        float projectileDamageMultiplier)
    {
        base.ApplyFloorScaling(
            healthMultiplier,
            contactDamageMultiplier,
            movementSpeedMultiplier,
            projectileDamageMultiplier
        );

        chaseSpeed = baseChaseSpeed * movementSpeedMultiplier;
        projectileDamage = baseProjectileDamage * projectileDamageMultiplier;
    }

    protected override void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        float distance = Vector2.Distance(rb.position, player.position);

        AimAtPlayer(direction);

        if (distance > firingRange)
        {
            ChasePlayer(direction);
        }
        else
        {
            StopMovement();

            fireTimer -= Time.fixedDeltaTime;

            if (fireTimer <= 0f)
                Fire(direction);
        }
    }

    private void AimAtPlayer(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        rb.MoveRotation(angle - 90f);
    }

    private void ChasePlayer(Vector2 direction)
    {
        Vector2 newPosition = rb.position + direction * chaseSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Fire(Vector2 direction)
    {
        Debug.Log(gameObject.name + " ATTEMPTING TO FIRE!");

        if (projectilePrefab == null)
        {
            Debug.LogError(gameObject.name + ": Projectile prefab is missing!");
            return;
        }

        if (firePoint == null)
        {
            Debug.LogError(gameObject.name + ": FirePoint is missing!");
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Debug.Log("Projectile spawned at: " + firePoint.position);

        EnemyProjectile enemyProjectile = projectile.GetComponent<EnemyProjectile>();

        if (enemyProjectile == null)
        {
            Debug.LogError("Projectile prefab has NO EnemyProjectile script!");
            Destroy(projectile);
            return;
        }

        enemyProjectile.Initialize(direction, projectileSpeed, projectileDamage, gameObject);

        Debug.Log("Projectile successfully initialized!");

        fireTimer = fireRate;
    }
}
