using UnityEngine;

[RequireComponent(typeof(HitDetector), typeof(WeaponEffects))]
public class WeaponAttacker : MonoBehaviour
{
    [SerializeField] private PlayerProjectile projectilePrefab;

    [Header("Attack in all directions")]
    [SerializeField] private int ringProjectiles = 10;
    [SerializeField] private float ringRadius = 3.3f;

    private HitDetector hitDetector;
    private WeaponEffects effects;
    private PlayerStats stats;
    private PlayerEffects playerEffects;
    private PlayerAbilities abilities;
    private PrefabPool<PlayerProjectile> projectiles;

    public WeaponData Weapon { get; set; }
    public AttackModifiers Modifiers { get; } = new AttackModifiers();
    public float Damage => stats.Damage * Weapon.damageMultiplier;

    private void Awake()
    {
        hitDetector = GetComponent<HitDetector>();
        effects = GetComponent<WeaponEffects>();
        var player = GetComponentInParent<PlayerCombat>();
        abilities = player.Abilities;
        stats = GetComponentInParent<PlayerStats>();
        playerEffects = GetComponentInParent<PlayerEffects>();
        Weapon = PlayerLoadout.Weapon;
        projectiles = new PrefabPool<PlayerProjectile>(projectilePrefab, 6, null, shot => shot.Finished += () => projectiles.Release(shot));
        abilities.Initialize(new AbilityContext(player, this));
    }

    private void OnDisable()
    {
        projectiles.ReleaseAll();
    }

    public void Attack(Vector2 aim, bool isBackSwing)
    {
        var attack = new AttackInfo(Weapon, transform.position, aim, Damage);
        PlaySound(Weapon);
        PerformAttack(attack, transform, isBackSwing);
        abilities.OnAttack(attack);
    }

    // Without a transform to follow, the slash effect stays in place.
    public void PerformAttack(AttackInfo attack, Transform follow = null, bool isBackSwing = false)
    {
        if (attack.Weapon.IsRanged) Shoot(attack);
        else Swing(attack, follow, isBackSwing);
    }

    // Attacks in all directions with the current weapon.
    public void AttackAround(float damage)
    {
        Vector2 origin = transform.position;
        PlaySound(Weapon);
        if (Weapon.IsRanged)
        {
            effects.PlayMuzzle(origin, Weapon.LightColor);
            for (int i = 0; i < ringProjectiles; i++)
            {
                Vector2 direction = Quaternion.Euler(0, 0, i * 360f / ringProjectiles) * Vector2.right;
                SpawnProjectile(new AttackInfo(Weapon, origin, direction, damage));
            }
        }
        else
        {
            float radius = ringRadius * stats[Stat.AttackRange];
            hitDetector.HitArea(origin, radius, damage, Weapon.hitClip);
            effects.PlayWave(origin, radius, Weapon.effectColor);
        }
    }

    public void HitWithProjectile(Enemy target, AttackInfo attack, float damage)
    {
        var weapon = attack.Weapon;
        if (weapon.explosionRadius <= 0)
        {
            hitDetector.HitEnemy(target, damage, attack.Aim, weapon.hitClip);
            return;
        }
        Vector2 center = target.transform.position;
        float radius = weapon.explosionRadius * stats[Stat.AttackRange];
        hitDetector.HitArea(center, radius, damage, weapon.hitClip);
        effects.PlayExplosion(weapon.explosionClip, center, radius, weapon.LightColor);
        playerEffects.ShakeCamera(1.5f);
    }

    private void Swing(AttackInfo attack, Transform follow, bool isBackSwing)
    {
        var weapon = attack.Weapon;
        float radius = GetRange(weapon);
        float damage = attack.Damage * Modifiers.Damage;
        if (weapon.hitsAround)
        {
            int hits = hitDetector.HitArea(attack.Origin, radius, damage, weapon.hitClip);
            if (hits > 0) playerEffects.PlayImpact(4, 0.05f);
            effects.PlayWave(attack.Origin, radius, weapon.effectColor);
        }
        else
        {
            Vector2 forward = Modifiers.IsFullCircle ? Vector2.zero : attack.Aim;
            int hits = hitDetector.HitArea(attack.Origin, radius, damage, weapon.hitClip, forward);
            if (hits > 0) playerEffects.PlayImpact(2, 0.025f);
            effects.PlaySlash(attack, follow, radius, isBackSwing, Modifiers.IsFullCircle);
        }
    }

    private void Shoot(AttackInfo attack)
    {
        var weapon = attack.Weapon;
        effects.PlayMuzzle(attack.Origin + attack.Aim * weapon.muzzleDistance, weapon.LightColor);
        int count = weapon.projectileCount + Modifiers.ExtraProjectiles;
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * 0.5f) * weapon.spreadAngle;
            Vector2 direction = Quaternion.Euler(0, 0, angle) * attack.Aim;
            SpawnProjectile(new AttackInfo(weapon, attack.Origin, direction, attack.Damage));
        }
    }

    private void SpawnProjectile(AttackInfo attack)
    {
        projectiles.Get(attack.Origin).Launch(this, attack, GetRange(attack.Weapon));
    }

    private float GetRange(WeaponData weapon)
    {
        return weapon.range * Modifiers.Range * stats[Stat.AttackRange];
    }

    private static void PlaySound(WeaponData weapon)
    {
        if (AudioManager.Instance) AudioManager.Instance.PlayWeaponSfx(weapon.attackSound);
    }
}
