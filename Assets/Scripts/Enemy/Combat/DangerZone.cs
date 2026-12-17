using UnityEngine;

// Both rasterization and damage use these exact radial bounds and angles.
public readonly struct DangerZone
{
    public readonly float Inner, Outer, Arc;

    public DangerZone(float inner, float outer, float arc)
    {
        Inner = inner;
        Outer = outer;
        Arc = arc;
    }

    public bool Contains(Vector2 point, Vector2 forward, float progress = 1, float from = 0)
    {
        float r = point.sqrMagnitude;
        if (r < Inner * Inner || r > Outer * Outer) return false;
        if (Arc >= 360) return true;
        float angle = Vector2.SignedAngle(forward, point);
        return angle >= Arc * (from - .5f) && angle <= Arc * (progress - .5f);
    }
}
