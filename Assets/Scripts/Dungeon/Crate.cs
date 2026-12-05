using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Crate : MonoBehaviour
{
    [Header("Crate")]
    [SerializeField] private float projectilePushForce = 0.5f;

    [Header("Money Loot")]
    [SerializeField] private GameObject moneyPickupPrefab;
    [SerializeField] private float dropOffset = 0.3f;

    [Header("Weapon Loot")]
    [SerializeField] private GameObject weaponPickupPrefab;
    [SerializeField] private WeaponData[] possibleWeapons;
    [SerializeField, Range(0f, 100f)] private float weaponDropChance = 10f;

    [Header("Upgrade Loot")]
    [SerializeField] private GameObject upgradePickupPrefab;
    [SerializeField] private UpgradeData[] possibleUpgrades;
    [SerializeField, Range(0f, 100f)] private float upgradeDropChance = 15f;

    [Header("Destruction")]
    [SerializeField] private GameObject destructionParticlesPrefab;

    private Rigidbody2D rb;
    private bool destroyed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (destroyed)
            return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null && player.IsDashing)
            DestroyCrate();
    }

    public void Push(Vector2 direction)
    {
        if (destroyed)
            return;

        rb.AddForce(direction.normalized * projectilePushForce, ForceMode2D.Impulse);
    }

    public void DestroyCrate()
    {
        if (destroyed)
            return;

        destroyed = true;

        SpawnDestructionParticles();
        RollLoot();

        Destroy(gameObject);
    }

    private void SpawnDestructionParticles()
    {
        if (destructionParticlesPrefab == null)
            return;

        Instantiate(destructionParticlesPrefab, transform.position, Quaternion.identity);
    }

    private void RollLoot()
    {
        bool canDropUpgrade = HasValidUpgrades() && upgradePickupPrefab != null;
        bool canDropWeapon = HasValidWeapons() && weaponPickupPrefab != null;

        float upgradeChance = canDropUpgrade ? upgradeDropChance : 0f;
        float weaponChance = canDropWeapon ? weaponDropChance : 0f;

        float roll = Random.Range(0f, 100f);

        if (roll < upgradeChance)
        {
            DropUpgrade();
        }
        else if (roll < upgradeChance + weaponChance)
        {
            DropWeapon();
        }
        else
        {
            DropMoney();
        }
    }

    private bool HasValidWeapons()
    {
        if (possibleWeapons == null || possibleWeapons.Length == 0)
            return false;

        foreach (WeaponData weapon in possibleWeapons)
        {
            if (weapon != null)
                return true;
        }

        return false;
    }

    private bool HasValidUpgrades()
    {
        if (possibleUpgrades == null || possibleUpgrades.Length == 0)
            return false;

        foreach (UpgradeData upgrade in possibleUpgrades)
        {
            if (upgrade != null)
                return true;
        }

        return false;
    }

    private void DropUpgrade()
    {
        UpgradeData selectedUpgrade = GetRandomUpgrade();

        if (selectedUpgrade == null || upgradePickupPrefab == null)
        {
            DropMoney();
            return;
        }

        Vector2 offset = Random.insideUnitCircle * dropOffset;

        GameObject pickupObject = Instantiate(upgradePickupPrefab, transform.position + (Vector3)offset, Quaternion.identity);

        UpgradePickup pickup = pickupObject.GetComponent<UpgradePickup>();

        if (pickup != null)
        {
            pickup.Initialize(selectedUpgrade);
            Debug.Log("Crate dropped upgrade: " + selectedUpgrade.upgradeName);
        }
        else
        {
            Debug.LogWarning("UpgradePickup component missing from prefab!");
            Destroy(pickupObject);
            DropMoney();
        }
    }

    private UpgradeData GetRandomUpgrade()
    {
        if (possibleUpgrades == null || possibleUpgrades.Length == 0)
            return null;

        List<UpgradeData> validUpgrades = new List<UpgradeData>();

        foreach (UpgradeData upgrade in possibleUpgrades)
        {
            if (upgrade != null)
                validUpgrades.Add(upgrade);
        }

        if (validUpgrades.Count == 0)
            return null;

        return validUpgrades[Random.Range(0, validUpgrades.Count)];
    }

    private void DropWeapon()
    {
        WeaponData selectedWeapon = GetRandomWeapon();

        if (selectedWeapon == null || weaponPickupPrefab == null)
        {
            DropMoney();
            return;
        }

        Vector2 offset = Random.insideUnitCircle * dropOffset;

        GameObject pickupObject = Instantiate(weaponPickupPrefab, transform.position + (Vector3)offset, Quaternion.identity);

        WeaponPickup pickup = pickupObject.GetComponent<WeaponPickup>();

        if (pickup != null)
        {
            pickup.Initialize(selectedWeapon);
            Debug.Log("Crate dropped: " + selectedWeapon.weaponName);
        }
        else
        {
            Debug.LogWarning("WeaponPickup component missing from prefab!");
            Destroy(pickupObject);
            DropMoney();
        }
    }

    private WeaponData GetRandomWeapon()
    {
        if (possibleWeapons == null || possibleWeapons.Length == 0)
            return null;

        List<WeaponData> validWeapons = new List<WeaponData>();

        foreach (WeaponData weapon in possibleWeapons)
        {
            if (weapon != null)
                validWeapons.Add(weapon);
        }

        if (validWeapons.Count == 0)
            return null;

        return validWeapons[Random.Range(0, validWeapons.Count)];
    }

    private void DropMoney()
    {
        if (moneyPickupPrefab == null)
        {
            Debug.LogWarning("Money Pickup Prefab is missing on crate!");
            return;
        }

        int roll = Random.Range(0, 100);

        int amount;

        if (roll < 50)
            amount = 1;
        else if (roll < 95)
            amount = 2;
        else
            amount = 3;

        Vector2 offset = Random.insideUnitCircle * dropOffset;

        GameObject pickup = Instantiate(moneyPickupPrefab, transform.position + (Vector3)offset, Quaternion.identity);

        MoneyPickup money = pickup.GetComponent<MoneyPickup>();

        if (money != null)
            money.SetAmount(amount);
    }
}
