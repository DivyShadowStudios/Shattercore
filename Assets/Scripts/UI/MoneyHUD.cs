using TMPro;
using UnityEngine;

public class MoneyHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;

    private void Awake()
    {
        if (moneyText == null)
            moneyText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (CurrencyManager.Instance == null || moneyText == null)
            return;

        moneyText.text = CurrencyManager.Instance.Money.ToString();
    }
}
