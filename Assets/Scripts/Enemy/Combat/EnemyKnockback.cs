using UnityEngine;

public static class EnemyKnockback
{
    private const int MaxHits = 96;

    private static readonly Collider2D[] Hits = new Collider2D[MaxHits];

    // The push gets weaker with distance.
    public static void PushAway(Vector2 origin, float radius, float force, LayerMask enemyLayers, float damage = 0)
    {
        var filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(enemyLayers);
        int count = Physics2D.OverlapCircle(origin, radius, filter, Hits);
        for (int i = 0; i < count; i++)
        {
            if (!Hits[i].TryGetComponent<Enemy>(out var enemy) || enemy.IsDead) continue;
            Vector2 offset = (Vector2)enemy.transform.position - origin;
            enemy.ApplyKnockback(offset.normalized, force * (1 - 0.5f * offset.magnitude / radius));
            enemy.TakeDamage(damage);
        }
    }
}
