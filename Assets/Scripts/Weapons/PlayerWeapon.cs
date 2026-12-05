using System.Collections;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private int maxWeaponSlots = 2;
    [SerializeField] private WeaponData[] weapons;

    [Header("Dropping")]
    [SerializeField] private GameObject weaponPickupPrefab;
    [SerializeField] private float dropDistance = 1.5f;
    [SerializeField] private float throwForce = 6f;
    [SerializeField] private float throwSpin = 180f;

    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Upgrade Modifiers")]
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private float projectileSpeedMultiplier = 1f;
    [SerializeField, Range(0f, 1f)] private float criticalChance = 0f;
    [SerializeField] private float criticalDamageMultiplier = 2f;
    [SerializeField] private int bonusProjectiles = 0;

    private int currentWeaponIndex;
    private int[] currentAmmo;

    private float nextFireTime;
    private bool isReloading;
    private Coroutine reloadCoroutine;

    private float reloadSpeedMultiplier = 1f;

    private WeaponData CurrentWeapon
    {
        get
        {
            if (weapons == null ||
                currentWeaponIndex < 0 ||
                currentWeaponIndex >= weapons.Length)
                return null;

            return weapons[currentWeaponIndex];
        }
    }

    private void Awake()
    {
        maxWeaponSlots = Mathf.Max(1, maxWeaponSlots);

        if (weapons == null)
            weapons = new WeaponData[maxWeaponSlots];

        if (weapons.Length != maxWeaponSlots)
            System.Array.Resize(ref weapons, maxWeaponSlots);

        currentAmmo = new int[maxWeaponSlots];

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
                currentAmmo[i] = weapons[i].magazineSize;
        }

        currentWeaponIndex = FindFirstOccupiedSlot();

        if (currentWeaponIndex == -1)
            currentWeaponIndex = 0;
    }

    private void Update()
    {
        HandleWeaponSwitching();
        HandleDropInput();
        HandleReloadInput();
        HandleFireInput();
    }

    private void HandleWeaponSwitching()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            SwitchToNextWeapon();
    }

    private void SwitchToNextWeapon()
    {
        if (weapons.Length <= 1)
            return;

        for (int i = 1; i <= weapons.Length; i++)
        {
            int nextIndex = (currentWeaponIndex + i) % weapons.Length;

            if (weapons[nextIndex] != null)
            {
                CancelReload();

                currentWeaponIndex = nextIndex;
                nextFireTime = 0f;

                Debug.Log("Equipped: " + CurrentWeapon.weaponName);
                return;
            }
        }
    }

    private int FindFirstOccupiedSlot()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
                return i;
        }

        return -1;
    }

    private void HandleDropInput()
    {
        if (Input.GetKeyDown(KeyCode.Z))
            DropCurrentWeapon();
    }

    public void DropCurrentWeapon()
    {
        if (CurrentWeapon == null)
        {
            Debug.Log("No weapon equipped to drop.");
            return;
        }

        if (weaponPickupPrefab == null)
        {
            Debug.LogWarning("Weapon Pickup Prefab is not assigned!");
            return;
        }

        CancelReload();

        WeaponData droppedWeapon = weapons[currentWeaponIndex];
        int droppedAmmo = currentAmmo[currentWeaponIndex];

        Vector2 throwDirection = transform.up.normalized;

        Vector2 dropPosition =
            (Vector2)transform.position + throwDirection * dropDistance;

        GameObject droppedObject = Instantiate(weaponPickupPrefab, dropPosition, transform.rotation);

        WeaponPickup pickup = droppedObject.GetComponent<WeaponPickup>();

        if (pickup == null)
        {
            Debug.LogError("WeaponPickup component missing from pickup prefab!");
            Destroy(droppedObject);
            return;
        }

        pickup.Initialize(droppedWeapon, droppedAmmo);

        Rigidbody2D droppedRb = droppedObject.GetComponent<Rigidbody2D>();

        if (droppedRb != null)
        {
            droppedRb.linearVelocity = throwDirection * throwForce;
            droppedRb.angularVelocity = throwSpin;
        }

        weapons[currentWeaponIndex] = null;
        currentAmmo[currentWeaponIndex] = 0;

        nextFireTime = 0f;

        int nextWeapon = FindFirstOccupiedSlot();

        if (nextWeapon != -1)
        {
            currentWeaponIndex = nextWeapon;
            Debug.Log("Equipped: " + CurrentWeapon.weaponName);
        }
        else
        {
            currentWeaponIndex = 0;
            Debug.Log("Dropped weapon. Inventory is now empty.");
        }

        Debug.Log("Thrown: " + droppedWeapon.weaponName);
    }

    public bool TryPickupWeapon(WeaponData weaponData)
    {
        if (weaponData == null)
            return false;

        return TryPickupWeapon(weaponData, weaponData.magazineSize);
    }

    public bool TryPickupWeapon(WeaponData weaponData, int ammo)
    {
        if (weaponData == null)
            return false;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == weaponData)
            {
                Debug.Log("Already carrying " + weaponData.weaponName);
                return false;
            }
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == null)
            {
                weapons[i] = weaponData;

                currentAmmo[i] = Mathf.Clamp(
                    ammo,
                    0,
                    weaponData.magazineSize
                );

                CancelReload();

                currentWeaponIndex = i;
                nextFireTime = 0f;

                Debug.Log("Picked up: " + weaponData.weaponName);

                return true;
            }
        }

        Debug.Log("Inventory full!");
        return false;
    }

    private void HandleReloadInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
            StartReload();
    }

    private void StartReload()
    {
        if (isReloading || CurrentWeapon == null)
            return;

        if (currentAmmo[currentWeaponIndex] >= CurrentWeapon.magazineSize)
            return;

        isReloading = true;
        reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        Debug.Log("Reloading " + CurrentWeapon.weaponName);

        float duration = CurrentWeapon.reloadTime /
                         Mathf.Max(0.01f, reloadSpeedMultiplier);

        yield return new WaitForSeconds(duration);

        if (CurrentWeapon != null)
            currentAmmo[currentWeaponIndex] = CurrentWeapon.magazineSize;

        isReloading = false;
        reloadCoroutine = null;

        Debug.Log("Reload complete!");
    }

    private void CancelReload()
    {
        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            reloadCoroutine = null;
        }

        isReloading = false;
    }

    private void HandleFireInput()
    {
        if (isReloading || CurrentWeapon == null)
            return;

        if (firePoint == null || projectilePrefab == null)
            return;

        if (CurrentWeapon.fireRate <= 0f)
            return;

        bool fireInput = CurrentWeapon.automatic
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (!fireInput || Time.time < nextFireTime)
            return;

        if (currentAmmo[currentWeaponIndex] <= 0)
        {
            StartReload();
            return;
        }

        Fire();
    }

    private void Fire()
    {
        nextFireTime = Time.time + (1f / CurrentWeapon.fireRate);

        currentAmmo[currentWeaponIndex]--;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShoot();

        int totalProjectiles =
            CurrentWeapon.projectileCount + bonusProjectiles;

        for (int i = 0; i < totalProjectiles; i++)
        {
            Vector2 direction = firePoint.right;

            if (CurrentWeapon.spread > 0f)
            {
                float angle = Random.Range(-CurrentWeapon.spread, CurrentWeapon.spread);

                direction = Quaternion.Euler(0f, 0f, angle) * direction;
            }

            GameObject projectileObject = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

            Projectile projectile =
                projectileObject.GetComponent<Projectile>();

            if (projectile != null)
            {
                float finalDamage =
                    CurrentWeapon.damage * damageMultiplier;

                bool isCritical = Random.value < criticalChance;

                if (isCritical)
                    finalDamage *= criticalDamageMultiplier;

                float finalSpeed =
                    CurrentWeapon.projectileSpeed * projectileSpeedMultiplier;

                projectile.Initialize(finalDamage, finalSpeed, CurrentWeapon.range, direction);

                if (isCritical)
                    Debug.Log("CRITICAL HIT!");
            }
        }

        if (currentAmmo[currentWeaponIndex] <= 0)
            StartReload();
    }

    public void AddDamageMultiplier(float multiplier)
    {
        damageMultiplier *= Mathf.Max(0.01f, multiplier);

        Debug.Log("Damage multiplier: " + damageMultiplier);
    }

    public void AddProjectileSpeedMultiplier(float multiplier)
    {
        projectileSpeedMultiplier *= Mathf.Max(0.01f, multiplier);

        Debug.Log("Projectile speed multiplier: " + projectileSpeedMultiplier);
    }

    public void AddCriticalChance(float amount)
    {
        criticalChance = Mathf.Clamp01(criticalChance + amount);

        Debug.Log("Critical chance: " + criticalChance * 100f + "%");
    }

    public void AddBonusProjectiles(int amount)
    {
        bonusProjectiles += Mathf.Max(0, amount);

        Debug.Log("Bonus projectiles: " + bonusProjectiles);
    }

    public void IncreaseWeaponCapacity(int amount = 1)
    {
        amount = Mathf.Max(1, amount);

        maxWeaponSlots += amount;

        System.Array.Resize(ref weapons, maxWeaponSlots);
        System.Array.Resize(ref currentAmmo, maxWeaponSlots);

        Debug.Log("Weapon capacity: " + maxWeaponSlots);
    }

    public void SetReloadSpeedMultiplier(float multiplier)
    {
        reloadSpeedMultiplier = Mathf.Max(0.01f, multiplier);
    }

    public WeaponData GetWeaponAtSlot(int slot)
    {
        if (slot < 0 || slot >= weapons.Length)
            return null;

        return weapons[slot];
    }

    public int GetAmmoAtSlot(int slot)
    {
        if (slot < 0 || slot >= currentAmmo.Length)
            return 0;

        return currentAmmo[slot];
    }

    public int GetCurrentWeaponIndex()
    {
        return currentWeaponIndex;
    }

    public int GetWeaponCapacity()
    {
        return maxWeaponSlots;
    }
}
