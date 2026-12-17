using UnityEngine;

// A reusable attack slot on the prefab. Execution order is the Inspector component order.
public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField, Min(0)] private float windup = .3f;
    [SerializeField, Min(0)] private float contact = .15f;
    [SerializeField, Min(0)] private float recovery = .28f;
    [SerializeField] private bool secondPhaseOnly;
    [SerializeField] private string clip;

    public bool SecondPhaseOnly => secondPhaseOnly;
    public string Clip => clip;
    protected EnemyAgent Agent { get; private set; }
    protected Vector2 Origin { get; private set; }
    protected Vector2 Target { get; private set; }
    protected Vector2 Aim { get; private set; }
    protected virtual void Telegraph() { }
    protected virtual void Strike() { }
    protected virtual void EndContact() { }
    protected virtual void TickActive(float progress, float dt) { }
    protected virtual void TickRecovery(float progress, float dt) { }
    public virtual bool IsConfigured => true;
    public virtual void Initialize(EnemyAgent agent) => Agent = agent;

    public void Begin(AttackClock clock)
    {
        Origin = Agent.transform.position;
        Target = Agent.PlayerTarget.position;
        Aim = (Target - Origin).normalized;
        if (Aim == Vector2.zero) Aim = Vector2.right;
        clock.Begin(windup, contact, recovery);
        Telegraph();
    }

    public void Step(AttackClock clock, float dt)
    {
        var previous = clock.Phase;
        clock.Advance(dt);
        if (clock.Phase == AttackPhase.Active)
        {
            if (previous == AttackPhase.Warning) Strike();
            TickActive(clock.Progress, dt);
        }
        else if (clock.Phase == AttackPhase.Recovery)
        {
            if (previous == AttackPhase.Active) EndContact();
            TickRecovery(clock.Progress, dt);
        }
    }

    public virtual void Cancel() => EndContact();
}
