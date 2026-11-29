
using System.Collections;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("Weapons")]
    [SerializeField] private WeaponData[] weapons;
    [SerializeField] private int startingWeaponIndex = 0;
    [SerializeField] private int maxWeaponSlots = 2;

    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    private int currentWeaponIndex;
    private int[] currentAmmo;

    private float nextFireTime;
    private bool isReloading;
    private Coroutine reloadCoroutine;

    // Upgrade hooks
    private float reloadSpeedMultiplier = 1f;

    private WeaponData CurrentWeapon =>
        weapons[currentWeaponIndex];

    private void Awake()
    {
        if (weapons == null || weapons.Length == 0)
        {
            Debug.LogWarning("No weapons assigned!");
            return;
        }

        // Limit the carried weapons
        maxWeaponSlots = Mathf.Max(1, maxWeaponSlots);

        if (weapons.Length > maxWeaponSlots)
        {
            Debug.LogWarning(
                "Weapon count exceeds carry capacity. " +
                "Only the first " + maxWeaponSlots + " slots will be used."
            );
        }

        currentWeaponIndex = Mathf.Clamp(
            startingWeaponIndex,
            0,
            Mathf.Min(weapons.Length, maxWeaponSlots) - 1
        );

        currentAmmo = new int[weapons.Length];

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
                currentAmmo[i] = weapons[i].magazineSize;
        }
    }

    private void Update()
    {
        if (weapons == null || weapons.Length == 0)
            return;

        HandleWeaponSwitching();
        HandleReloadInput();
        HandleFireInput();
    }

    // Q cycles to the next carried weapon
    private void HandleWeaponSwitching()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchToNextWeapon();
        }
    }

    private void SwitchToNextWeapon()
    {
        int weaponCount = Mathf.Min(weapons.Length, maxWeaponSlots);

        if (weaponCount <= 1)
            return;

        CancelReload();

        currentWeaponIndex = (currentWeaponIndex + 1) % weaponCount;

        nextFireTime = 0f;

        Debug.Log("Equipped: " + CurrentWeapon.weaponName);
    }

    private void HandleReloadInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }
    }

    private void HandleFireInput()
    {
        if (isReloading)
            return;

        if (firePoint == null || projectilePrefab == null)
            return;

        if (CurrentWeapon == null || CurrentWeapon.fireRate <= 0f)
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

        for (int i = 0; i < CurrentWeapon.projectileCount; i++)
        {
            Vector2 direction = firePoint.right;

            if (CurrentWeapon.spread > 0f)
            {
                float angle = Random.Range(
                    -CurrentWeapon.spread,
                    CurrentWeapon.spread
                );

                direction = Quaternion.Euler(0f, 0f, angle) * direction;
            }

            GameObject projectileObject = Instantiate(
                projectilePrefab,
                firePoint.position,
                Quaternion.identity
            );

            Projectile projectile =
                projectileObject.GetComponent<Projectile>();

            if (projectile != null)
            {
                projectile.Initialize(
                    CurrentWeapon.damage,
                    CurrentWeapon.projectileSpeed,
                    CurrentWeapon.range,
                    direction
                );
            }
        }

        if (currentAmmo[currentWeaponIndex] <= 0)
        {
            StartReload();
        }
    }

    private void StartReload()
    {
        if (isReloading)
            return;

        if (CurrentWeapon == null)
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

    // Upgrade: increase carried weapon capacity
    public void IncreaseWeaponCapacity(int amount = 1)
    {
        maxWeaponSlots += amount;
        Debug.Log("Weapon capacity increased to " + maxWeaponSlots);
    }

    // Upgrade hook for reload speed
    public void SetReloadSpeedMultiplier(float multiplier)
    {
        reloadSpeedMultiplier = Mathf.Max(0.01f, multiplier);
    }
}
