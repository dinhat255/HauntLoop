using UnityEngine;

// Decides when to move and which component owns the current action.
public sealed class EnemyBrain
{
    private readonly EnemyAgent owner;
    private readonly EnemyAttack[] attacks;
    private readonly EnemyMovement movement;
    private int next;
    private float cooldown;
    public AttackClock Clock { get; } = new();
    public EnemyAttack Current { get; private set; }

    public EnemyBrain(EnemyAgent agent)
    {
        owner = agent;
        movement = agent.GetComponent<EnemyMovement>();
        attacks = agent.GetComponents<EnemyAttack>();
        foreach (var attack in attacks) attack.Initialize(agent);
    }

    public void Reset()
    {
        foreach (var attack in attacks) attack.Cancel();
        Current = null;
        owner.Marker.Hide();
        next = 0;
        cooldown = 0;
        Clock.Reset();
    }

    public void Tick(Vector2 offset, float dt, bool visible)
    {
        cooldown -= dt;
        if (Current)
        {
            Current.Step(Clock, dt);
            owner.Marker.SetProgress(Clock.Phase, Clock.Progress);
            if (Clock.Phase == AttackPhase.Ready)
            {
                Current.Cancel();
                Current = null;
                owner.Marker.Hide();
            }
            return;
        }
        float range = owner.Definition.Range;
        if (visible && cooldown <= 0 && offset.sqrMagnitude <= range * range)
        {
            for (int i = 0; i < attacks.Length; i++)
            {
                var attack = attacks[next];
                if (!attack.enabled)
                {
                    next = (next + 1) % attacks.Length;
                    continue;
                }
                next = (next + 1) % attacks.Length;
                owner.StopMoving();
                Current = attack;
                Current.Begin(Clock);
                cooldown = owner.Definition.Cooldown;
                return;
            }
        }
        Vector2 dir = visible ? movement.Direction(offset, range) : offset.normalized;
        if (dir != Vector2.zero) owner.MoveTowards(dir, dt);
        else owner.StopMoving();
    }
}
