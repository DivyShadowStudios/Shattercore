using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 30f;

    [Header("Hit Effects")]
    [SerializeField] private EnemyHitFlash hitFlash;
    [SerializeField] private GameObject hitParticlesPrefab;

    private float currentHealth;
    private float baseMaxHealth;
    private RoomController roomController;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        baseMaxHealth = maxHealth;
        currentHealth = maxHealth;

        if (hitFlash == null)
            hitFlash = GetComponent<EnemyHitFlash>();
    }

    public void ApplyHealthMultiplier(float multiplier)
    {
        maxHealth = baseMaxHealth * Mathf.Max(0f, multiplier);
        currentHealth = maxHealth;
    }

    public void SetRoomController(RoomController controller)
    {
        roomController = controller;
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(damage, transform.position);
    }

    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (isDead || currentHealth <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        Debug.Log($"{gameObject.name} took {damage} damage. HP Remaining: {currentHealth}");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayEnemyTakeDamage();

        if (hitFlash != null)
            hitFlash.Flash();

        if (hitParticlesPrefab != null)
        {
            GameObject particles = Instantiate(hitParticlesPrefab, hitPoint, Quaternion.identity);
            Destroy(particles, 2f);
        }

        if (currentHealth <= 0f)
            Die();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead)
            return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null && player.IsDashing)
            KillByDash();
    }

    public void KillByDash()
    {
        if (isDead)
            return;

        Debug.Log($"{gameObject.name} was destroyed by a dash!");

        Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log($"{gameObject.name} died.");

        if (roomController != null)
            roomController.EnemyDied();

        Destroy(gameObject);
    }
}
