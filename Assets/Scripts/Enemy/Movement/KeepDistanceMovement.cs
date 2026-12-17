using UnityEngine;

public sealed class KeepDistanceMovement : EnemyMovement
{
    [SerializeField, Range(.1f, .7f)] private float retreatFraction = .3f;
    [SerializeField, Range(0, .8f)] private float strafeSpeed = .35f;

    protected override Vector2 DesiredMotion(Vector2 course, Vector2 tangent, float distance, float range)
    {
        float fraction = distance / range;
        float inward = Mathf.InverseLerp(.74f, .96f, fraction);
        float retreat = Mathf.InverseLerp(retreatFraction, .05f, fraction);
        float strafe = (1f - inward) * strafeSpeed * Side;
        return course * (inward - retreat * .55f) + tangent * strafe;
    }
}
