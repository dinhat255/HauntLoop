using UnityEngine;

public class PulseAttack : EnemyAttack
{
    [SerializeField, Min(0)] private float innerRadius;
    [SerializeField, Min(.1f)] private float radius = 1.35f;
    [SerializeField] private bool targetPlayer;
    protected virtual float Angle => 360;
    private DangerZone zone;
    private Vector2 center;
    private bool landed;
    private float previous;

    public override bool IsConfigured => innerRadius < radius;

    protected override void Telegraph()
    {
        landed = false;
        previous = 0;
        center = targetPlayer ? Target : Origin;
        zone = new DangerZone(innerRadius, radius, Angle);
        Agent.Marker.Area(zone, center, Aim);
    }

    protected override void TickActive(float progress, float dt)
    {
        float sweep = Mathf.Min(1, progress * 1.15f);
        if (Angle < 360) Agent.Marker.Sweep(sweep, Angle);
        Vector2 point = (Vector2)Agent.PlayerTarget.position - center;
        bool touched = zone.Contains(point, Aim, sweep, previous);
        previous = sweep;
        if (landed || !touched) return;
        landed = true;
        Agent.Victim.TakeDamage(Agent.Damage);
    }

    protected override void EndContact() => Agent.Marker.Hide();
}
