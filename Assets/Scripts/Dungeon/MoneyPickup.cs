using UnityEngine;

public class MoneyPickup : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private int amount = 10;

    private bool collected;

    public void SetAmount(int value)
    {
        amount = value;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyManager not found!");
            return;
        }

        collected = true;

        CurrencyManager.Instance.AddMoney(amount);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoreShardPickup();
        }

        Destroy(gameObject);
    }
}
