using UnityEngine;
using UnityEngine.UI;

public class WeaponHUD : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSlotUI
    {
        public Image background;
        public Image weaponIcon;
        public Outline outline;
    }

    [Header("References")]
    [SerializeField] private PlayerWeapon playerWeapon;

    [Header("Weapon Slots")]
    [SerializeField] private WeaponSlotUI[] slots = new WeaponSlotUI[2];

    [Header("Colors")]
    [SerializeField] private Color equippedColor = Color.white;
    [SerializeField] private Color carriedColor = new Color(0.55f, 0.6f, 0.7f);
    [SerializeField] private Color emptyColor = new Color(0.4f, 0.45f, 0.55f);
    [SerializeField] private Color equippedIconColor = Color.white;
    [SerializeField] private Color carriedIconColor = new Color(0.75f, 0.75f, 0.8f);
    [SerializeField] private Color slotBackgroundColor = new Color(0.12f, 0.15f, 0.22f, 1f);
    [SerializeField] private Color emptyBackgroundColor = new Color(0.12f, 0.15f, 0.22f, 1f);

    private void Awake()
    {
        if (playerWeapon == null)
            playerWeapon = FindFirstObjectByType<PlayerWeapon>();
    }

    private void Update()
    {
        if (playerWeapon == null)
            return;

        UpdateWeaponSlots();
    }

    private void UpdateWeaponSlots()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
                continue;

            WeaponData weapon = playerWeapon.GetWeaponAtSlot(i);
            bool isEquipped = playerWeapon.GetCurrentWeaponIndex() == i;

            UpdateSlot(i, weapon, isEquipped);
        }
    }

    private void UpdateSlot(int index, WeaponData weapon, bool isEquipped)
    {
        WeaponSlotUI slot = slots[index];

        if (weapon == null)
        {
            if (slot.weaponIcon != null)
                slot.weaponIcon.enabled = false;

            if (slot.outline != null)
                slot.outline.effectColor = emptyColor;

            if (slot.background != null)
                slot.background.color = emptyBackgroundColor;

            return;
        }

        if (slot.weaponIcon != null)
        {
            if (weapon.weaponSprite != null)
                slot.weaponIcon.sprite = weapon.weaponSprite;

            slot.weaponIcon.enabled = true;
            slot.weaponIcon.color = isEquipped ? equippedIconColor : carriedIconColor;
            slot.weaponIcon.preserveAspect = true;
        }

        if (slot.outline != null)
            slot.outline.effectColor = isEquipped ? equippedColor : carriedColor;

        if (slot.background != null)
            slot.background.color = slotBackgroundColor;
    }
}
