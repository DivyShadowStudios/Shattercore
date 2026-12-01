using UnityEngine;

public class BomberAI : EnemyBase
{
    [Header("Bomber Movement")]
    [SerializeField] private float bomberSpeed = 3f;

    [Header("Detonation")]
    [SerializeField] private float detonationRange = 2f;
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private float explosionDamage = 25f;

    [Header("Visuals")]
    [SerializeField] private GameObject explosionPrefab;

    private bool isDetonating;
    private float warningTimer;

    protected override void FixedUpdate()
    {
        if (player == null || isDetonating)
            return;

        float distance = Vector2.Distance(rb.position, player.position);

        if (distance <= detonationRange)
        {
            BeginDetonation();
            return;
        }

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        Vector2 newPosition =
            rb.position + direction * bomberSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void BeginDetonation()
    {
        if (isDetonating)
            return;

        isDetonating = true;
        warningTimer = warningDuration;

        rb.linearVelocity = Vector2.zero;

        Debug.Log(gameObject.name + " is preparing to detonate!");
    }

    private void Update()
    {
        if (!isDetonating)
            return;

        warningTimer -= Time.deltaTime;

        if (warningTimer <= 0f)
        {
            Detonate();
        }
    }

    private void Detonate()
    {
        Vector2 explosionPosition = rb.position;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, explosionPosition, Quaternion.identity);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(explosionPosition, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Player"))
                continue;

            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(explosionDamage);
            }
        }

        Debug.Log(gameObject.name + " detonated!");

        EnemyHealth enemyHealth = GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(99999f);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
    }

    protected override void OnCollisionStay2D(Collision2D collision)
    {
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detonationRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}