using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth = 100f;
    [SerializeField] private float maxHealth = 200f;

    [Header("Damage")]
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    [Header("Damage Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private Color flashColor2 = Color.black;
    [SerializeField] private float flashInterval = 0.08f;

    [Header("Upgrade Modifiers")]
    [SerializeField, Range(0f, 0.9f)]
    private float damageReduction = 0f;

    private float currentHealth;
    private float lastDamageTime = -Mathf.Infinity;
    private Color originalColor;
    private Coroutine flashCoroutine;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool HasPinkHealth => currentHealth > 100f;
    public float DamageReduction => damageReduction;
    public bool IsInvulnerable => Time.time < lastDamageTime + invulnerabilityDuration;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = Mathf.Clamp(startingHealth, 0f, maxHealth);

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        PlayerController player = GetComponent<PlayerController>();

        if (player != null && player.IsDashInvincible)
            return;

        if (IsInvulnerable)
            return;

        if (currentHealth <= 0f)
            return;

        lastDamageTime = Time.time;

        float baseDamage = HasPinkHealth ? 20f : 10f;
        float actualDamage = baseDamage * (1f - damageReduction);

        currentHealth = Mathf.Max(currentHealth - actualDamage, 0f);

        Debug.Log($"Player took {actualDamage} damage. HP: {currentHealth}/{maxHealth}");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTakeDamage();

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        if (spriteRenderer != null)
            flashCoroutine = StartCoroutine(DamageFlashRoutine());

        if (currentHealth <= 0f)
            Die();
    }

    private IEnumerator DamageFlashRoutine()
    {
        float elapsed = 0f;
        bool flashingWhite = true;

        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.color = flashingWhite ? flashColor : flashColor2;

            flashingWhite = !flashingWhite;

            yield return new WaitForSeconds(flashInterval);

            elapsed += flashInterval;
        }

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        Debug.Log($"Player healed. HP: {currentHealth}/{maxHealth}");
    }

    public void CollectHealthUpgrade()
    {
        Heal(20f);
    }

    public void AddDefense(float amount)
    {
        damageReduction = Mathf.Clamp(damageReduction + amount, 0f, 0.9f);

        Debug.Log($"Damage reduction increased to {damageReduction * 100f}%");
    }

    public void CollectHeartOfRenewal()
    {
        if (isDead)
            return;

        if (currentHealth >= 160f)
            currentHealth = Mathf.Min(currentHealth + 20f, maxHealth);
        else
            currentHealth = Mathf.Min(160f, maxHealth);

        Debug.Log($"Heart of Renewal collected! HP: {currentHealth}/{maxHealth}");
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player defeated!");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeath();

        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.GameOver();
    }
}
