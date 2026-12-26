using UnityEngine;

public class AbilityContext
{
    public Transform Player { get; }
    public PlayerStats Stats { get; }
    public PlayerHealth Health { get; }
    public PlayerEffects PlayerEffects { get; }
    public PlayerAbilities Abilities { get; }
    public WeaponAttacker Weapon { get; }
    public HeldWeapon HeldWeapon { get; }
    public HitDetector HitDetector { get; }
    public WeaponEffects WeaponEffects { get; }
    public AttackModifiers Modifiers => Weapon.Modifiers;

    public AbilityContext(PlayerCombat player, WeaponAttacker weapon)
    {
        Player = player.transform;
        Abilities = player.Abilities;
        Stats = player.GetComponent<PlayerStats>();
        Health = player.GetComponent<PlayerHealth>();
        PlayerEffects = player.GetComponent<PlayerEffects>();
        Weapon = weapon;
        HeldWeapon = weapon.GetComponent<HeldWeapon>();
        HitDetector = weapon.GetComponent<HitDetector>();
        WeaponEffects = weapon.GetComponent<WeaponEffects>();
    }
}
