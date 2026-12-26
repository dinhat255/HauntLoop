using UnityEngine;

// Damages the player once every time it is switched on.
public class EnemyHitbox : MonoBehaviour
{
    private bool hasHit;

    public float Damage { get; set; }

    private void OnEnable()
    {
        hasHit = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || !other.TryGetComponent<PlayerHealth>(out var player)) return;
        hasHit = true;
        player.TakeDamage(Damage);
    }
}
