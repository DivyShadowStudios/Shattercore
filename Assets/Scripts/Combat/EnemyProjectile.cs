using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 4f;

    private Rigidbody2D rb;
    private Collider2D projectileCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();
    }

    public void Initialize(Vector2 shootDirection, float projectileSpeed, float projectileDamage, GameObject owner = null)
    {
        speed = projectileSpeed;
        damage = projectileDamage;

        rb.linearVelocity = shootDirection.normalized * speed;

        if (owner != null)
        {
            Collider2D[] ownerColliders = owner.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D ownerCollider in ownerColliders)
            {
                if (ownerCollider != null && projectileCollider != null)
                {
                    Physics2D.IgnoreCollision(projectileCollider, ownerCollider);
                }
            }
        }

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
                playerHealth.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        if (!collision.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}