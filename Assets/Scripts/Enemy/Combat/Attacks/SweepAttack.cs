using UnityEngine;

// A clock hand moves over an arc and hits everything it passes.
public class SweepAttack : AreaAttack
{
    // The hand reaches the end a little before the attack ends.
    private const float SweepSpeed = 1.15f;

    [SerializeField, Range(30, 330)] private float arc = 210;

    private float previousSweep;

    protected override float Arc => arc;

    protected override void ShowWarning()
    {
        previousSweep = 0;
        Enemy.AttackIndicator.ShowSweep(WarningSprite, Center, Aim, Area.OuterRadius, arc);
    }

    protected override bool IsHit(Vector2 playerOffset, float progress)
    {
        float sweep = Mathf.Min(1, progress * SweepSpeed);
        Enemy.AttackIndicator.SetSweep(sweep, arc);
        // Only the part that the hand has passed since the last step.
        bool isHit = Area.Contains(playerOffset, Aim, sweep, previousSweep);
        previousSweep = sweep;
        return isHit;
    }
}
