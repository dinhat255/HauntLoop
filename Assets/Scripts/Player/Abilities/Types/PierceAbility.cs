using UnityEngine;

// Projectiles hit a second enemy.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Pierce")]
public class PierceAbility : Ability
{
    [Header("One value per level")]
    [SerializeField] private float[] range = { 1, 1.2f, 1.2f, 1.2f };
    [Tooltip("Damage multiplier for the second enemy")]
    [SerializeField] private float[] pierceDamage = { 1, 1, 1.5f, 1.5f };
    [SerializeField] private int[] extraProjectiles = { 0, 0, 0, 1 };

    protected override void OnLevelUp()
    {
        Context.Modifiers.IsPiercing = true;
        Context.Modifiers.Range = GetLevelValue(range);
        Context.Modifiers.PierceDamage = GetLevelValue(pierceDamage);
        Context.Modifiers.ExtraProjectiles = GetLevelValue(extraProjectiles);
    }
}
