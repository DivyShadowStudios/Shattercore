
using UnityEngine;

public enum UpgradeType
{
    Damage,
    SpeedPotion,
    ProjectileSpeed,
    CriticalChance,
    ProjectileCount,
    Medkit,
    HeartOfRenewal,
    MovementSpeed,
    DashLength
}

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Shattercore/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Header("Identity")]
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Upgrade")]
    public UpgradeType upgradeType;
    public float value = 1f;

    [Header("Rarity")]
    public bool isRare;
}
