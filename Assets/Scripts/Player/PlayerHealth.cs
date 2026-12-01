using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth = 100f;
    [SerializeField] private float maxHealth = 200f;

    [Header("Damage")]
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    private float currentHealth;
    private float lastDamageTime = -Mathf.Infinity;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool HasPinkHealth => currentHealth > 100f;

    private void Awake()
    {
        currentHealth = Mathf.Clamp(startingHealth, 0f, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        PlayerController player = GetComponent<PlayerController>();

        if (player != null && player.IsDashInvincible)
            return;
            
        if (Time.time < lastDamageTime + invulnerabilityDuration)
            return;

        if (currentHealth <= 0f)
            return;

        lastDamageTime = Time.time;

        float actualDamage = HasPinkHealth ? 20f : 10f;

        currentHealth = Mathf.Max(currentHealth - actualDamage, 0f);

        Debug.Log($"Player took {actualDamage} damage. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (currentHealth <= 0f || amount <= 0f)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        Debug.Log($"Player healed. HP: {currentHealth}/{maxHealth}");
    }

    public void CollectHealthUpgrade()
    {
        Heal(20f);
    }

    private void Die()
    {
        Debug.Log("Player defeated!");
    }
}
