using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Tooltip("Prefab with collider, movement and attacks")]
    [SerializeField] private Enemy prefab;

    [Header("Stats")]
    [SerializeField, Min(1)] private float health = 40;
    [Tooltip("Units per second. The player runs at 4")]
    [SerializeField, Min(0.1f)] private float speed = 3;
    [Tooltip("In half hearts")]
    [SerializeField, Min(0)] private float damage = 1;
    [Tooltip("Seconds between two attacks")]
    [SerializeField, Min(0.1f)] private float attackCooldown = 2;
    [Tooltip("Distance at which an attack starts")]
    [SerializeField, Min(0.1f)] private float attackRange = 1;
    [Tooltip("EXP dropped on death")]
    [SerializeField, Min(0)] private int expDrop = 4;
    [Tooltip("Does not avoid obstacles")]
    [SerializeField] private bool isFlying;
    [Tooltip("Seconds between two spawns when used as a special enemy")]
    [SerializeField, Min(1)] private float specialInterval = 15;

    [Header("Animation")]
    [Tooltip("The other clips are optional")]
    [SerializeField] private SpriteClip moveClip;
    [SerializeField] private SpriteClip walkClip;
    [SerializeField] private SpriteClip hurtClip;
    [SerializeField] private SpriteClip attackClip;
    [SerializeField] private SpriteClip deathClip;
    [Tooltip("Seconds to dissolve after the death animation")]
    [SerializeField, Min(0)] private float dissolveTime = 0.4f;
    [Tooltip("Color of the debris on death")]
    [SerializeField] private Color debrisColor = new Color(0.93f, 0.45f, 0.13f);
    [SerializeField, Min(0)] private int debrisCount = 5;

    public Enemy Prefab => prefab;
    public bool IsBoss => prefab && prefab.IsBoss;
    public float Health => health;
    public float Speed => speed;
    public float Damage => damage;
    public float AttackCooldown => attackCooldown;
    public float AttackRange => attackRange;
    public int ExpDrop => expDrop;
    public bool IsFlying => isFlying;
    public float SpecialInterval => specialInterval;
    public SpriteClip MoveClip => moveClip;
    public SpriteClip WalkClip => walkClip;
    public SpriteClip HurtClip => hurtClip;
    public SpriteClip AttackClip => attackClip;
    public SpriteClip DeathClip => deathClip;
    public float DissolveTime => dissolveTime;
    // Time until a dead enemy disappears.
    public float DeathDuration => (deathClip ? deathClip.Duration : 0.3f) + dissolveTime;
    public Color DebrisColor => debrisColor;
    public int DebrisCount => debrisCount;
}
