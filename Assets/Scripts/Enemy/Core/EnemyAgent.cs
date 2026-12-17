using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class EnemyAgent : MonoBehaviour
{
    [SerializeField] private EnemyDefinition definition;
    [SerializeField] private bool phased;
    public GameObject expGem;

    private Rigidbody2D body;
    private Collider2D[] colliders;
    private Camera arenaCamera;
    private float currentSpeed, transition, vanish;
    private Rect bounds;
    private Action<EnemyAgent> returnToPool;
    private Action<GameObject, Vector3, Transform> drop;
    public EnemyDefinition Definition => definition;
    public EnemyBrain Brain { get; private set; }
    public AttackMarker Marker { get; private set; }
    public EnemyProjectiles Shots { get; private set; }
    public Transform PlayerTarget { get; private set; }
    public PlayerHealth Victim { get; private set; }
    public float Health { get; private set; }
    public float MaxHealth { get; private set; }
    public float Damage { get; private set; }
    public bool Enraged { get; private set; }
    public bool IsBoss => phased;
    public float Transition => transition;
    public float VanishDuration => phased ? .8f : .30f;
    public bool WindingUp => Brain.Clock.Phase == AttackPhase.Warning;
    public bool Striking => Brain.Clock.Phase == AttackPhase.Active;
    public event Action Damaged;
    public event Action Died;
    public event Action PhaseChanged;

    protected virtual void Awake() => Initialize();

    private void Initialize()
    {
        if (Brain != null) return;
        body = GetComponent<Rigidbody2D>();
        colliders = GetComponents<Collider2D>();
        arenaCamera = Camera.main;
        Marker = new AttackMarker(GetComponent<SpriteRenderer>());
        Brain = new EnemyBrain(this);
    }

    public void ConfigureForSpawn(PlayerHealth player, float healthMul, float damageMul, float speedMul,
        Rect arena, EnemyProjectiles shots, Action<EnemyAgent> onReturn, Action<GameObject, Vector3, Transform> onDrop,
        EnemyCrowd crowd = null, int spawnId = 0)
    {
        Initialize();
        Victim = player;
        PlayerTarget = player.transform;
        Shots = shots;
        bounds = arena;
        returnToPool = onReturn;
        drop = onDrop;
        Health = MaxHealth = definition.Health * healthMul;
        Damage = definition.Damage * damageMul;
        currentSpeed = Mathf.Min(definition.Speed * speedMul, 125f / 16f);
        transition = vanish = 0;
        Enraged = false;
        body.position = transform.position;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0;
        foreach (var collider in colliders) collider.enabled = true;
        Brain.PrepareForSpawn(crowd, spawnId);
    }

    protected virtual void FixedUpdate()
    {
        if (IsDead())
        {
            vanish -= Time.fixedDeltaTime;
            if (vanish <= 0) returnToPool?.Invoke(this);
            return;
        }
        if (!PlayerTarget || Victim.CurrentHealth <= 0)
        {
            if (Brain.Current) Brain.Reset();
            return;
        }
        Vector2 delta = transform.position - arenaCamera.transform.position;
        // The pixel camera shows 384 x 216 pixels at 16 pixels per unit.
        bool visible = Mathf.Abs(delta.x) < 11.4f && Mathf.Abs(delta.y) < 6.1f;
        Brain.Tick(PlayerTarget.position - transform.position, Time.fixedDeltaTime, visible);
    }

    public bool UpdatePhase(float dt)
    {
        if (!phased) return false;
        if (!Enraged && Health <= MaxHealth * .5f)
        {
            Enraged = true;
            transition = .75f;
            StopMoving();
            PhaseChanged?.Invoke();
        }
        transition = Mathf.Max(0, transition - dt);
        return transition > 0;
    }

    public bool IsDead() => Health <= 0;

    public void TakeDamage(float amount)
    {
        if (IsDead() || amount <= 0) return;
        Health = Mathf.Max(0, Health - amount);
        Damaged?.Invoke();
        if (!IsDead()) return;
        StopMoving();
        Brain.Reset();
        foreach (var collider in colliders) collider.enabled = false;
        if (expGem)
            for (int i = 0; i < definition.Gems; i++) drop?.Invoke(expGem, transform.position, PlayerTarget);
        vanish = VanishDuration;
        Died?.Invoke();
    }

    public void MoveTowards(Vector2 direction, float dt, float multiplier = 1f)
    {
        var point = body.position + direction * (currentSpeed * multiplier * dt);
        point.x = Mathf.Clamp(point.x, bounds.xMin, bounds.xMax);
        point.y = Mathf.Clamp(point.y, bounds.yMin, bounds.yMax);
        body.MovePosition(point);
    }

    public void StopMoving() => body.linearVelocity = Vector2.zero;
}
