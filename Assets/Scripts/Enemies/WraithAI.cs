using UnityEngine;

public class WraithAI : EnemyBase
{
    [Header("Wraith Movement")]
    [SerializeField] private float wraithSpeed = 4f;
    [SerializeField] private float preferredRange = 7f;
    [SerializeField] private float retreatRange = 4f;

    [Header("Sniper")]
    [SerializeField] private float firingRange = 12f;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private float projectileDamage = 15f;

    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    private float fireTimer;
    private float baseWraithSpeed;
    private float baseProjectileDamage;

    protected override void Awake()
    {
        base.Awake();

        baseWraithSpeed = wraithSpeed;
        baseProjectileDamage = projectileDamage;
    }

    public override void ApplyFloorScaling(float healthMultiplier, float contactDamageMultiplier, float movementSpeedMultiplier, float projectileDamageMultiplier)
    {
        base.ApplyFloorScaling(healthMultiplier, contactDamageMultiplier, movementSpeedMultiplier, projectileDamageMultiplier);

        wraithSpeed = baseWraithSpeed * movementSpeedMultiplier;
        projectileDamage = baseProjectileDamage * projectileDamageMultiplier;
    }

    protected override void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distance = toPlayer.magnitude;

        if (distance <= 0.01f)
            return;

        Vector2 direction = toPlayer.normalized;

        AimAtPlayer(direction);

        if (distance > preferredRange && distance <= firingRange)
        {
            Move(direction);
        }
        else if (distance < retreatRange)
        {
            Move(-direction);
        }
        else
        {
            StopMovement();
        }

        if (distance <= firingRange)
        {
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

    private void Move(Vector2 direction)
    {
        Vector2 newPosition = rb.position + direction * wraithSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Fire(Vector2 direction)
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning(gameObject.name + ": Wraith projectile or FirePoint missing!");
            fireTimer = fireRate;
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        EnemyProjectile enemyProjectile = projectile.GetComponent<EnemyProjectile>();

        if (enemyProjectile != null)
        {
            enemyProjectile.Initialize(direction, projectileSpeed, projectileDamage, gameObject);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayEnemyShoot();
        }
        else
        {
            Debug.LogError("Wraith projectile has no EnemyProjectile script!");
            Destroy(projectile);
        }

        fireTimer = fireRate;
    }
}
