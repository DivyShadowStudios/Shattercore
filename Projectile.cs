
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private float maxDistance;

    private Vector2 direction;
    private Vector2 startPosition;

    private bool initialized;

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
        if (!initialized)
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
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
}
