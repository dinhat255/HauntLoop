using System.Collections.Generic;
using UnityEngine;

public class HitDetector : MonoBehaviour
{
    private const int MaxHits = 96;

    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private float knockbackForce = 4.2f;

    private readonly Collider2D[] hits = new Collider2D[MaxHits];
    // DamageArea can run while HitArea is still going through its hits.
    private readonly Collider2D[] splashHits = new Collider2D[MaxHits];
    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();
    private readonly HashSet<Enemy> splashedEnemies = new HashSet<Enemy>();
    private readonly List<Enemy> killedEnemies = new List<Enemy>();
    private ContactFilter2D filter;
    private PlayerStats stats;
    private PlayerAbilities abilities;
    private WeaponEffects effects;

    private void Awake()
    {
        stats = GetComponentInParent<PlayerStats>();
        abilities = GetComponentInParent<PlayerCombat>().Abilities;
        effects = GetComponent<WeaponEffects>();
        filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(enemyLayers);
    }

    // Area damage that does not trigger other abilities. Returns the killed enemies.
    public List<Enemy> DamageArea(Vector2 center, float radius, float damage)
    {
        killedEnemies.Clear();
        splashedEnemies.Clear();
        int count = Physics2D.OverlapCircle(center, radius, filter, splashHits);
        for (int i = 0; i < count; i++)
        {
            if (!splashHits[i].TryGetComponent<Enemy>(out var enemy) || enemy.IsDead) continue;
            if (!splashedEnemies.Add(enemy)) continue;
            Vector2 direction = (Vector2)enemy.transform.position - center;
            enemy.TakeDamage(damage);
            enemy.ApplyKnockback(direction.normalized, knockbackForce);
            if (enemy.IsDead) killedEnemies.Add(enemy);
        }
        return killedEnemies;
    }

    // Returns the number of enemies hit. With a forward direction only enemies in front are hit.
    public int HitArea(Vector2 origin, float radius, float damage, SpriteClip hitClip, Vector2 forward = default)
    {
        hitEnemies.Clear();
        int count = Physics2D.OverlapCircle(origin, radius, filter, hits);
        for (int i = 0; i < count; i++)
        {
            if (!hits[i].TryGetComponent<Enemy>(out var enemy) || enemy.IsDead) continue;
            if (forward != Vector2.zero && !IsInFront(origin, forward, enemy)) continue;
            // An enemy has more than one collider.
            if (!hitEnemies.Add(enemy)) continue;
            HitEnemy(enemy, damage, enemy.transform.position - transform.position, hitClip);
        }
        return hitEnemies.Count;
    }

    public void HitEnemy(Enemy enemy, float damage, Vector2 direction, SpriteClip hitClip)
    {
        effects.PlayHit(hitClip, enemy.transform.position);
        var hit = new HitInfo { Target = enemy, Damage = damage };
        abilities.OnHit(ref hit);

        bool isExecuted = !enemy.IsBoss && enemy.Health - hit.Damage <= enemy.MaxHealth * hit.ExecuteThreshold;
        // An executed enemy loses all health, but the kill event still gets the real damage.
        enemy.TakeDamage(isExecuted ? Mathf.Max(hit.Damage, enemy.Health) : hit.Damage);
        enemy.ApplyKnockback(direction.normalized, knockbackForce * stats[Stat.Knockback]);
        if (hit.SlowDuration > 0) enemy.ApplySlow(hit.SlowDuration);
        if (AudioManager.Instance) AudioManager.Instance.PlayHitEnemySfx();
        if (enemy.IsDead) abilities.OnKill(new KillInfo(enemy.transform.position, hit.Damage, isExecuted));
    }

    // Living enemies around a point, sorted by distance.
    public void FindNearest(Vector2 origin, float radius, int limit, List<Enemy> results)
    {
        results.Clear();
        int count = Physics2D.OverlapCircle(origin, radius, filter, splashHits);
        for (int i = 0; i < count; i++)
        {
            if (!splashHits[i].TryGetComponent<Enemy>(out var enemy) || enemy.IsDead) continue;
            if (!results.Contains(enemy)) results.Add(enemy);
        }
        results.Sort((a, b) => GetDistance(a).CompareTo(GetDistance(b)));
        if (results.Count > limit) results.RemoveRange(limit, results.Count - limit);

        float GetDistance(Enemy enemy)
        {
            return Vector2.Distance(origin, enemy.transform.position);
        }
    }

    private static bool IsInFront(Vector2 origin, Vector2 forward, Enemy enemy)
    {
        Vector2 offset = (Vector2)enemy.transform.position - origin;
        // Very close enemies are always hit.
        return offset.magnitude <= 0.5f || Vector2.Dot(forward, offset.normalized) >= 0.25f;
    }
}
