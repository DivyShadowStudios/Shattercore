using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponData weaponData;

    private int savedAmmo;
    private bool playerInRange;
    private PlayerWeapon playerWeapon;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }

    public void Initialize(WeaponData newWeapon)
    {
        Initialize(newWeapon, newWeapon != null
            ? newWeapon.magazineSize
            : 0);
    }

    public void Initialize(WeaponData newWeapon, int ammo)
    {
        weaponData = newWeapon;
        savedAmmo = ammo;

        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (spriteRenderer != null && weaponData != null)
        {
            spriteRenderer.sprite = weaponData.weaponSprite;
        }
    }

    private void Update()
    {
        if (!playerInRange || playerWeapon == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (playerWeapon.TryPickupWeapon(weaponData, savedAmmo))
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayWeaponPickup();

                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        playerWeapon = other.GetComponent<PlayerWeapon>();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        playerWeapon = null;
    }
}
