using UnityEngine;

// Shape of an area attack: a circle, a ring or an arc.
public readonly struct AttackArea
{
    public readonly float InnerRadius;
    public readonly float OuterRadius;
    public readonly float Arc;

    public AttackArea(float innerRadius, float outerRadius, float arc)
    {
        InnerRadius = innerRadius;
        OuterRadius = outerRadius;
        Arc = arc;
    }

    // from and to are parts of the arc between 0 and 1.
    public bool Contains(Vector2 point, Vector2 forward, float to = 1, float from = 0)
    {
        float distance = point.magnitude;
        if (distance < InnerRadius || distance > OuterRadius) return false;
        if (Arc >= 360) return true;
        float angle = Vector2.SignedAngle(forward, point);
        return angle >= Arc * (from - 0.5f) && angle <= Arc * (to - 0.5f);
    }
}
