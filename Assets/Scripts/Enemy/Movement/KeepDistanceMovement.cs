using UnityEngine;

public sealed class KeepDistanceMovement : EnemyMovement
{
    [SerializeField, Range(.1f, .7f)] private float retreatFraction = .3f;

    public override Vector2 Direction(Vector2 offset, float range)
    {
        if (offset.sqrMagnitude > range * range * .64f) return offset.normalized;
        if (offset.sqrMagnitude < range * range * retreatFraction * retreatFraction)
            return -offset.normalized * .35f;
        return Vector2.zero;
    }
}
