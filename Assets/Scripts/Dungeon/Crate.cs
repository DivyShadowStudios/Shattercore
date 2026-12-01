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
        {
            DestroyCrate();
        }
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

        Instantiate(
            destructionParticlesPrefab,
            transform.position,
            Quaternion.identity
        );
    }

    private void RollLoot()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < weaponDropChance && HasValidWeapons())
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

    private void DropWeapon()
    {
        WeaponData selectedWeapon = GetRandomWeapon();

        if (selectedWeapon == null || weaponPickupPrefab == null)
        {
            DropMoney();
            return;
        }

        Vector2 offset = Random.insideUnitCircle * dropOffset;

        GameObject pickupObject = Instantiate(
            weaponPickupPrefab,
            transform.position + (Vector3)offset,
            Quaternion.identity
        );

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

        // Build a list of valid weapons so empty slots don't affect randomness.
        System.Collections.Generic.List<WeaponData> validWeapons =
            new System.Collections.Generic.List<WeaponData>();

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

        GameObject pickup = Instantiate(
            moneyPickupPrefab,
            transform.position + (Vector3)offset,
            Quaternion.identity
        );

        MoneyPickup money = pickup.GetComponent<MoneyPickup>();

        if (money != null)
            money.SetAmount(amount);
    }
}