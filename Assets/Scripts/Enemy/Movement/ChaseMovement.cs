using UnityEngine;

public sealed class ChaseMovement : EnemyMovement
{
    [SerializeField, Range(.1f, 1)] private float stopFraction = .8f;

    protected override Vector2 DesiredMotion(Vector2 course, Vector2 tangent, float distance, float range)
        => distance > range * stopFraction ? course : Vector2.zero;
}
