
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBase : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] protected float moveSpeed = 2f;

    [Header("Contact Damage")]
    [SerializeField] protected float contactDamage = 10f;
    [SerializeField] protected float damageCooldown = 1f;

    [Header("Target")]
    [SerializeField] protected Transform player;

    protected Rigidbody2D rb;

    private float damageTimer;
    private float baseMoveSpeed;
    private float baseContactDamage;

    public Transform Player => player;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        baseMoveSpeed = moveSpeed;
        baseContactDamage = contactDamage;
    }

    protected virtual void Start()
    {
        FindPlayer();
    }

    protected virtual void Update()
    {
        if (damageTimer > 0f)
            damageTimer -= Time.deltaTime;
    }

    protected virtual void FixedUpdate()
    {
        if (player == null)
            return;

        MoveTowardsPlayer();
    }

    public virtual void ApplyFloorScaling(
        float healthMultiplier,
        float contactDamageMultiplier,
        float movementSpeedMultiplier,
        float projectileDamageMultiplier)
    {
        moveSpeed = baseMoveSpeed * movementSpeedMultiplier;
        contactDamage = baseContactDamage * contactDamageMultiplier;

        EnemyHealth enemyHealth = GetComponent<EnemyHealth>();

        if (enemyHealth != null)
            enemyHealth.ApplyHealthMultiplier(healthMultiplier);
    }

    protected virtual void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning($"{gameObject.name}: Player not found!");
    }

    protected virtual void MoveTowardsPlayer()
    {
        Vector2 direction = ((Vector2)player.position - rb.position).normalized;

        Vector2 newPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    protected virtual void TryDamagePlayer(GameObject target)
    {
        if (!target.CompareTag("Player"))
            return;

        if (damageTimer > 0f)
            return;

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(contactDamage);
        damageTimer = damageCooldown;
    }
}
