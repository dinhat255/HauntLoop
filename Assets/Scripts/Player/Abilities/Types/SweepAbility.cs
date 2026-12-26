using UnityEngine;

// More melee range. The last level hits in a full circle.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Sweep")]
public class SweepAbility : Ability
{
    [Header("One value per level")]
    [SerializeField] private float[] range = { 1.15f, 1.3f, 1.45f, 1.6f };
    [SerializeField] private float[] damage = { 1, 1, 1.3f, 1.3f };
    [Header("Full circle")]
    [SerializeField] private int fullCircleLevel = 4;

    protected override void OnLevelUp()
    {
        Context.Modifiers.Range = GetLevelValue(range);
        Context.Modifiers.Damage = GetLevelValue(damage);
        Context.Modifiers.IsFullCircle = Level >= fullCircleLevel;
    }
}
