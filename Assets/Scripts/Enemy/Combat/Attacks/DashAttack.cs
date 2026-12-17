using UnityEngine;

public sealed class DashAttack : ContactAttack
{
    [SerializeField] private float dashInSpeedMultiplier = 4f;
    [SerializeField] private float dashOutSpeedMultiplier = 3f;
    [SerializeField] private float retreatDuration = .18f;
    private float retreat;

    protected override void Telegraph() => Agent.Marker.Line(Aim, 2.6f);

    protected override void Strike()
    {
        base.Strike();
        Agent.Marker.Hide();
        retreat = retreatDuration;
    }

    protected override void TickActive(float progress, float dt) =>
        Agent.MoveTowards(Aim, dt, dashInSpeedMultiplier);

    protected override void TickRecovery(float progress, float dt)
    {
        if (retreat > 0) Agent.MoveTowards(-Aim, Mathf.Min(dt, retreat), dashOutSpeedMultiplier);
        retreat -= dt;
    }
}
