using UnityEngine;

// Base class for enemy attacks. An enemy uses its attacks in component order.
public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField, Min(0)] private float windupTime = 0.3f;
    [SerializeField, Min(0)] private float activeTime = 0.15f;
    [SerializeField, Min(0)] private float recoveryTime = 0.28f;
    [SerializeField] private bool secondPhaseOnly;
    [Tooltip("Optional. Replaces the attack clip of the enemy data")]
    [SerializeField] private SpriteClip clip;

    public bool SecondPhaseOnly => secondPhaseOnly;
    public SpriteClip Clip => clip;
    public virtual bool IsConfigured => true;

    protected Enemy Enemy { get; private set; }
    protected Vector2 Origin { get; private set; }
    protected Vector2 Target { get; private set; }
    protected Vector2 Aim { get; private set; }

    public void Initialize(Enemy enemy)
    {
        Enemy = enemy;
    }

    public void Begin(AttackTimer timer)
    {
        Origin = Enemy.transform.position;
        Target = Enemy.PlayerTarget.position;
        Aim = (Target - Origin).normalized;
        if (Aim == Vector2.zero) Aim = Vector2.right;
        timer.Begin(windupTime, activeTime, recoveryTime);
        OnWindup();
    }

    public void Tick(AttackTimer timer, float dt)
    {
        var previous = timer.Phase;
        timer.Tick(dt);
        if (timer.Phase == AttackPhase.Active)
        {
            if (previous == AttackPhase.Windup) OnAttack();
            UpdateActive(timer.Progress, dt);
        }
        else if (timer.Phase == AttackPhase.Recovery)
        {
            if (previous == AttackPhase.Active) OnAttackEnd();
            UpdateRecovery(timer.Progress, dt);
        }
    }

    public void Cancel()
    {
        OnAttackEnd();
    }

    protected virtual void OnWindup() { }

    protected virtual void OnAttack() { }

    protected virtual void OnAttackEnd() { }

    protected virtual void UpdateActive(float progress, float dt) { }

    protected virtual void UpdateRecovery(float progress, float dt) { }
}
