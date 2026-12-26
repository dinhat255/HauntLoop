using UnityEngine;

// The damage is copied at launch, so the enemy can die before the hit.
public class EnemyProjectile : Projectile
{
    private const float MaxFlightTime = 3;

    private EnemyEffects effects;
    private SpriteClip hitClip;
    private float damage;

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (IsFinished || !other.TryGetComponent<PlayerHealth>(out var player)) return;
        player.TakeDamage(damage);
        effects.PlayHit(hitClip, transform.position);
        Finish();
    }

    public void Launch(EnemyEffects newEffects, SpriteClip clip, SpriteClip newHitClip, Vector2 velocity, float newDamage)
    {
        effects = newEffects;
        hitClip = newHitClip;
        damage = newDamage;
        Launch(clip, velocity, velocity.magnitude * MaxFlightTime, LightColors.Magic);
    }
}
