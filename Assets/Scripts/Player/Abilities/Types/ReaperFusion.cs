using UnityEngine;

// Kills enemies with low health and heals after enough kills.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Reaper")]
public class ReaperFusion : Fusion
{
    [Header("Execute and heal")]
    [SerializeField, Range(0, 1)] private float executeThreshold = 0.3f;
    [SerializeField] private int soulsNeeded = 25;
    [Tooltip("In half hearts")]
    [SerializeField] private int healAmount = 1;

    public override void OnHit(ref HitInfo hit)
    {
        hit.ExecuteThreshold = Mathf.Max(hit.ExecuteThreshold, executeThreshold);
    }

    public override void OnKill(KillInfo kill)
    {
        if (!kill.IsExecuted) return;
        Context.WeaponEffects.PlaySoul(kill.Position);
        if (AddCharge(soulsNeeded)) Context.Health.Heal(healAmount);
    }

    protected override void OnLevelUp()
    {
        Charge = 0;
    }
}
