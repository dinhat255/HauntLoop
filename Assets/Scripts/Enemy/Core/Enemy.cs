using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(AttackIndicator))]
public class Enemy : MonoBehaviour
{
    private const float MaxSpeed = 7.8f;
    private const float PhaseChangeTime = 0.75f;
    // Enemies do not attack from outside the view or right at its edge.
    private const float ViewMargin = 0.6f;

    [SerializeField] private EnemyData data;
    [SerializeField] private bool isBoss;
    [Tooltip("Speed multiplier while slowed")]
    [SerializeField, Range(0, 1)] private float slowMultiplier = 0.52f;
    [Tooltip("How fast a knockback gets weaker")]
    [SerializeField] private float knockbackDecay = 30;
    [Tooltip("Elite enemies are pushed less")]
    [SerializeField, Range(0, 1)] private float eliteKnockback = 0.35f;

    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private Transform cameraTransform;
    private Vector2 knockback;
    private float currentSpeed;
    private float slowEndTime;
    private float deathTimer;

    public EnemyData Data => data;
    public bool IsBoss => isBoss;
    public EnemyBrain Brain { get; private set; }
    public AttackIndicator AttackIndicator { get; private set; }
    public EnemyContext Context { get; private set; }
    public PlayerHealth PlayerHealth => Context.Player;
    public Transform PlayerTarget => Context.Player.transform;

    public float Health { get; private set; }
    public float MaxHealth { get; private set; }
    public float Damage { get; private set; }
    // Elite enemies have more health and drop a relic chest.
    public bool IsElite { get; private set; }
    // The boss is enraged below half of its health.
    public bool IsEnraged { get; private set; }
    // Time until the boss has finished its phase change.
    public float PhaseTimer { get; private set; }
    public bool IsDead => Health <= 0;
    public bool IsSlowed => slowEndTime > Time.time;
    public bool IsWindingUp => Brain.Timer.Phase == AttackPhase.Windup;
    public bool IsAttacking => Brain.Timer.Phase == AttackPhase.Active;

    public event Action Damaged;
    public event Action<Enemy> Died;
    // Raised after the death animation.
    public event Action<Enemy> Disappeared;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colliders = GetComponents<Collider2D>();
        cameraTransform = Camera.main.transform;
        AttackIndicator = GetComponent<AttackIndicator>();
        Brain = new EnemyBrain(this);
    }

    private void FixedUpdate()
    {
        if (IsDead)
        {
            deathTimer -= Time.fixedDeltaTime;
            if (deathTimer <= 0) Disappeared?.Invoke(this);
            return;
        }
        if (PlayerHealth.IsDead)
        {
            if (Brain.CurrentAttack) Brain.Reset();
            return;
        }
        UpdatePhase();
        Brain.Tick(PlayerTarget.position - transform.position, Time.fixedDeltaTime, IsInView());
    }

    public void Initialize(EnemyContext context, int spawnId, float healthMultiplier, float damageMultiplier, float speedMultiplier)
    {
        Context = context;
        MaxHealth = data.Health * healthMultiplier;
        Health = MaxHealth;
        // Player health uses half hearts, so damage must be a whole number.
        Damage = Mathf.Round(data.Damage * damageMultiplier);
        currentSpeed = Mathf.Min(data.Speed * speedMultiplier, MaxSpeed);
        IsElite = false;
        IsEnraged = false;
        PhaseTimer = 0;
        slowEndTime = 0;
        knockback = Vector2.zero;
        foreach (var hitCollider in colliders) hitCollider.enabled = true;
        Brain.Initialize(context.Crowd, spawnId);
    }

    public void MakeElite(float health)
    {
        IsElite = true;
        MaxHealth = health;
        Health = health;
        Damage = Mathf.Max(Damage, PlayerStats.HealthPerHeart);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0) return;
        Health = Mathf.Max(0, Health - amount);
        Damaged?.Invoke();
        if (IsDead) Die();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if (isBoss || IsDead || Brain.CurrentAttack) return;
        knockback = direction * (IsElite ? force * eliteKnockback : force);
    }

    public void ApplySlow(float duration)
    {
        if (!isBoss) slowEndTime = Mathf.Max(slowEndTime, Time.time + duration);
    }

    public void MoveTowards(Vector2 direction, float dt, float speedMultiplier = 1f)
    {
        if (!data.IsFlying) direction = EndlessGround.SteerAroundObstacles(rb.position, direction);
        float speed = currentSpeed * speedMultiplier;
        if (IsSlowed) speed *= slowMultiplier;
        rb.MovePosition(rb.position + (direction * speed + knockback) * dt);
        knockback = Vector2.MoveTowards(knockback, Vector2.zero, knockbackDecay * dt);
    }

    public void StopMoving()
    {
        knockback = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    // Moves an enemy that was left behind back to the edge of the view.
    public void Teleport(Vector2 point)
    {
        transform.position = point;
        knockback = Vector2.zero;
    }

    private bool IsInView()
    {
        Vector2 offset = transform.position - cameraTransform.position;
        Vector2 halfView = new Vector2(PixelGrid.ViewWidth, PixelGrid.ViewHeight) * 0.5f / PixelGrid.PixelsPerUnit;
        return Mathf.Abs(offset.x) < halfView.x - ViewMargin && Mathf.Abs(offset.y) < halfView.y - ViewMargin;
    }

    private void UpdatePhase()
    {
        PhaseTimer = Mathf.Max(0, PhaseTimer - Time.fixedDeltaTime);
        if (!isBoss || IsEnraged || Brain.CurrentAttack || Health > MaxHealth * 0.5f) return;
        IsEnraged = true;
        PhaseTimer = PhaseChangeTime;
        StopMoving();
    }

    private void Die()
    {
        StopMoving();
        Brain.Reset();
        foreach (var hitCollider in colliders) hitCollider.enabled = false;
        Vector2 away = transform.position - PlayerTarget.position;
        int debrisCount = IsElite ? data.DebrisCount * 3 : data.DebrisCount;
        Context.Effects.PlayDebris(transform.position, away.normalized, data.DebrisColor, debrisCount);
        deathTimer = data.DeathDuration;
        Died?.Invoke(this);
    }
}
