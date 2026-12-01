using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [Header("Currency")]
    [SerializeField] private int startingMoney = 0;

    private int money;

    public int Money => money;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        money = startingMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        money += amount;

        Debug.Log($"Collected {amount} credits. Total: {money}");
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || money < amount)
            return false;

        money -= amount;

        Debug.Log($"Spent {amount} credits. Remaining: {money}");
        return true;
    }
}