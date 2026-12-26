using UnityEngine;

// Decides if an enemy moves or attacks.
public class EnemyBrain
{
    private readonly Enemy enemy;
    private readonly EnemyMovement movement;
    private readonly EnemyAttack[] attacks;
    private EnemyCrowd crowd;
    private int spawnId;
    private int nextAttack;
    private float cooldown;

    public AttackTimer Timer { get; } = new AttackTimer();
    public EnemyAttack CurrentAttack { get; private set; }

    public EnemyBrain(Enemy enemy)
    {
        this.enemy = enemy;
        movement = enemy.GetComponent<EnemyMovement>();
        attacks = enemy.GetComponents<EnemyAttack>();
        foreach (var attack in attacks) attack.Initialize(enemy);
    }

    public void Reset()
    {
        foreach (var attack in attacks) attack.Cancel();
        CurrentAttack = null;
        nextAttack = 0;
        cooldown = 0;
        Timer.Reset();
        movement.Stop();
        enemy.AttackIndicator.Hide();
    }

    public void Initialize(EnemyCrowd newCrowd, int newSpawnId)
    {
        crowd = newCrowd;
        spawnId = newSpawnId;
        Reset();
        movement.ResetApproach(spawnId);
    }

    // Other enemies keep their distance to this position.
    public void RegisterPosition(Vector2 position)
    {
        crowd.Add(spawnId, position, movement.SeparationRadius);
    }

    public void Tick(Vector2 playerOffset, float dt, bool isInView)
    {
        cooldown -= dt;
        if (CurrentAttack)
        {
            UpdateAttack(dt);
            return;
        }
        if (enemy.PhaseTimer > 0)
        {
            movement.Stop();
            return;
        }
        bool canAttack = isInView && cooldown <= 0 && playerOffset.magnitude <= enemy.Data.AttackRange;
        if (canAttack && TryStartAttack()) return;
        Move(playerOffset, dt, isInView);
    }

    private void UpdateAttack(float dt)
    {
        CurrentAttack.Tick(Timer, dt);
        enemy.AttackIndicator.SetProgress(Timer.Phase, Timer.Progress);
        if (Timer.Phase != AttackPhase.Ready) return;
        CurrentAttack.Cancel();
        CurrentAttack = null;
        enemy.AttackIndicator.Hide();
    }

    private bool TryStartAttack()
    {
        var attack = GetNextAttack();
        if (!attack || !crowd.TryStartAttack(enemy.IsBoss)) return false;
        nextAttack = (nextAttack + 1) % attacks.Length;
        cooldown = enemy.Data.AttackCooldown;
        movement.Stop();
        enemy.StopMoving();
        CurrentAttack = attack;
        CurrentAttack.Begin(Timer);
        return true;
    }

    // Skips attacks that are switched off or only for the second phase.
    private EnemyAttack GetNextAttack()
    {
        for (int i = 0; i < attacks.Length; i++)
        {
            var attack = attacks[nextAttack];
            if (attack.enabled && (enemy.IsEnraged || !attack.SecondPhaseOnly)) return attack;
            nextAttack = (nextAttack + 1) % attacks.Length;
        }
        return null;
    }

    private void Move(Vector2 playerOffset, float dt, bool isInView)
    {
        Vector2 separation = crowd.GetSeparation(spawnId, enemy.transform.position, movement.SeparationRadius);
        Vector2 direction = movement.Steer(playerOffset, enemy.Data.AttackRange, isInView, crowd.TargetVelocity, separation, dt);
        if (direction == Vector2.zero) enemy.StopMoving();
        else enemy.MoveTowards(direction, dt);
    }
}
