using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeapon",
    menuName = "Shattercore/New Weapon"
)]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "New Weapon";
    public Sprite weaponSprite;

    [Header("Combat")]
    public float damage = 10f;
    public float fireRate = 5f;
    public float range = 10f;
    public float spread = 0f;
    public int projectileCount = 1;
    public bool automatic = true;

    [Header("Ammo")]
    public int magazineSize = 12;
    public float reloadTime = 1.5f;

    [Header("Projectile")]
    public float projectileSpeed = 15f;
}
