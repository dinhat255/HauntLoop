using UnityEngine;

// Each enemy samples its own target at a lower frequency when far away.
public sealed class ChaseMovement
{
    private float timeUntilSample;
    private Vector2 direction;

    public void Reset(float initialDelay)
    {
        timeUntilSample = initialDelay;
        direction = Vector2.zero;
    }

    public Vector2 Tick(Vector2 offset, float deltaTime, float attackRange, float farDistance,
        float nearInterval, float farInterval)
    {
        timeUntilSample -= deltaTime;
        if (timeUntilSample > 0f) return direction;

        float distanceSquared = offset.sqrMagnitude;
        direction = distanceSquared > attackRange * attackRange ? offset.normalized : Vector2.zero;
        float interval = distanceSquared > farDistance * farDistance ? farInterval : nearInterval;
        timeUntilSample = Mathf.Max(.01f, interval);
        return direction;
    }
}
