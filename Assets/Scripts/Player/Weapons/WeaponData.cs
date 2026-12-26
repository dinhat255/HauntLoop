using UnityEngine;

// Each type has its own swing animation in WeaponPose.
public enum WeaponType { None = 0, Sword = 1, Bow = 2, Staff = 3, Hammer = 4 }

// Data of one weapon. Add it to the weapon list of a hero to use it.
[CreateAssetMenu(menuName = "HauntLoop/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Hero select")]
    public string weaponName = "WEAPON";
    [Tooltip("Short text below the name")]
    public string description;
    [Tooltip("32 x 32 pixels")]
    public Sprite icon;
    [Tooltip("56 x 56 pixels, pivot at the grip. The hero holds it on the select page")]
    public Sprite portrait;

    [Header("Combat")]
    public WeaponType type = WeaponType.Sword;
    [Tooltip("Multiplies the base damage of the player")]
    public float damageMultiplier = 1f;
    [Tooltip("Seconds between two attacks")]
    public float cooldown = 0.5f;
    [Tooltip("Melee range or projectile range")]
    public float range = 1f;
    [Tooltip("Move speed multiplier while attacking")]
    [Range(0.3f, 1)] public float moveSpeedMultiplier = 0.8f;
    [Tooltip("Melee only. Hits all around the player")]
    public bool hitsAround;

    [Header("Projectile")]
    [Tooltip("0 for melee weapons")]
    [Min(0)] public float projectileSpeed;
    [Min(1)] public int projectileCount = 1;
    [Tooltip("Degrees between two projectiles")]
    [Min(0)] public float spreadAngle = 5;
    [Tooltip("0 for a single target")]
    [Min(0)] public float explosionRadius;
    [Tooltip("Distance from the player where the projectile becomes visible")]
    [Min(0)] public float muzzleDistance;

    [Header("Visuals and sound")]
    [Tooltip("Clip with 16 directions, pivot at the grip")]
    public SpriteClip heldClip;
    [Tooltip("Clip with 16 directions. Empty for melee weapons")]
    public SpriteClip projectileClip;
    [Tooltip("Clip that fills the explosion area")]
    public SpriteClip explosionClip;
    [Tooltip("Played on every enemy hit")]
    public SpriteClip hitClip;
    public Color effectColor = Color.white;
    public AudioClip attackSound;

    public bool IsRanged => projectileSpeed > 0;
    // Softer than the effect color.
    public Color LightColor => Color.Lerp(Color.white, effectColor, 0.45f);
}
