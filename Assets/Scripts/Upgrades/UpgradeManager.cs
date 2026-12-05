using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Player References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Upgrade Notification")]
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private float notificationDuration = 2f;

    private readonly Dictionary<UpgradeType, int> upgradeCounts = new();

    private Coroutine notificationCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (!playerController)
            playerController = FindFirstObjectByType<PlayerController>();

        if (!playerWeapon)
            playerWeapon = FindFirstObjectByType<PlayerWeapon>();

        if (!playerHealth)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (notificationText != null)
            notificationText.gameObject.SetActive(false);
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        if (upgrade == null)
            return;

        switch (upgrade.upgradeType)
        {
            case UpgradeType.Damage:
                playerWeapon?.AddDamageMultiplier(upgrade.value);
                break;

            case UpgradeType.SpeedPotion:
                playerController?.AddMoveSpeedMultiplier(upgrade.value);
                break;

            case UpgradeType.ProjectileSpeed:
                playerWeapon?.AddProjectileSpeedMultiplier(upgrade.value);
                break;

            case UpgradeType.CriticalChance:
                playerWeapon?.AddCriticalChance(upgrade.value);
                break;

            case UpgradeType.ProjectileCount:
                playerWeapon?.AddBonusProjectiles(Mathf.RoundToInt(upgrade.value));
                break;

            case UpgradeType.Medkit:
                playerHealth?.Heal(upgrade.value);
                break;

            case UpgradeType.HeartOfRenewal:
                playerHealth?.CollectHeartOfRenewal();
                break;

            case UpgradeType.MovementSpeed:
                playerController?.AddMoveSpeedMultiplier(upgrade.value);
                break;

            case UpgradeType.DashLength:
                playerController?.AddDashLengthMultiplier(upgrade.value);
                break;
        }

        if (!upgradeCounts.ContainsKey(upgrade.upgradeType))
            upgradeCounts[upgrade.upgradeType] = 0;

        upgradeCounts[upgrade.upgradeType]++;

        ShowUpgradeNotification(upgrade.upgradeName);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUpgradePickup();

        Debug.Log("Upgrade collected: " + upgrade.upgradeName);
    }

    private void ShowUpgradeNotification(string upgradeName)
    {
        if (notificationText == null)
            return;

        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);

        notificationText.text = upgradeName.ToUpper();
        notificationText.gameObject.SetActive(true);

        notificationCoroutine = StartCoroutine(HideNotification());
    }

    private IEnumerator HideNotification()
    {
        yield return new WaitForSeconds(notificationDuration);

        if (notificationText != null)
            notificationText.gameObject.SetActive(false);

        notificationCoroutine = null;
    }

    public int GetUpgradeCount(UpgradeType type)
    {
        return upgradeCounts.TryGetValue(type, out int count) ? count : 0;
    }
}
