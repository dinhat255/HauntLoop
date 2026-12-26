using UnityEngine;

// Walks to the player and stops inside the attack range.
public class ChaseMovement : EnemyMovement
{
    [Tooltip("Part of the attack range")]
    [SerializeField, Range(0.1f, 1)] private float stopFraction = 0.8f;

    protected override Vector2 GetDesiredVelocity(Vector2 direction, Vector2 tangent, float distance, float range)
    {
        return distance > range * stopFraction ? direction : Vector2.zero;
    }
}
