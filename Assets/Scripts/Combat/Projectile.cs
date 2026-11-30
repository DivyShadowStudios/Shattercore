
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private float maxDistance;

    private Vector2 direction;
    private Vector2 startPosition;

    private bool initialized;
    private bool hasHit;

    public void Initialize(float damage, float speed, float range, Vector2 direction)
    {
        this.damage = damage;
        this.speed = speed;
        this.maxDistance = range;
        this.direction = direction.normalized;

        startPosition = transform.position;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized || hasHit)
            return;

        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        float traveledDistance = Vector2.Distance(
            startPosition,
            transform.position
        );

        if (traveledDistance >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        if (other.CompareTag("Enemy") || other.transform.root.CompareTag("Enemy"))
        {
            hasHit = true;

            EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall") || other.transform.root.CompareTag("Wall"))
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
