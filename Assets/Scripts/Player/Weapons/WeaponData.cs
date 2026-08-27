using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "Weapon";
    public Sprite icon;

    [Header("Combat")]
    public float damageMultiplier = 1f;
    public float cooldown = 0.5f;
    public float range = 1f;
    public float knockback = 0f;
}
