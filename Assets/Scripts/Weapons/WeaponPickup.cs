
using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponData weaponData;

    private bool playerInRange;
    private PlayerWeapon playerWeapon;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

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
            if (playerWeapon.TryPickupWeapon(weaponData))
            {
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
