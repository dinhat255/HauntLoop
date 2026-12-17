using UnityEngine;

public sealed class ChaseMovement : EnemyMovement
{
    [SerializeField, Range(.1f, 1)] private float stopFraction = .8f;

    public override Vector2 Direction(Vector2 offset, float range) =>
        offset.sqrMagnitude > range * range * stopFraction * stopFraction ? offset.normalized : Vector2.zero;
}
