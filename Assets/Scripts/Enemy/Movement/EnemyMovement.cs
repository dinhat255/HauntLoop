using UnityEngine;

[DisallowMultipleComponent]
public abstract class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Space to other enemies")]
    [SerializeField, Range(0.35f, 1.5f)] private float separationRadius = 0.75f;
    [SerializeField, Range(0, 1)] private float separationStrength = 1;
    [Tooltip("Enemies come from the sides instead of in one line")]
    [SerializeField, Range(0, 3)] private float flankWidth = 1.4f;
    [Tooltip("Seconds the enemy looks ahead while the player moves")]
    [SerializeField, Range(0, 0.8f)] private float predictionTime = 0.2f;
    [Tooltip("Small movement to the left and right")]
    [SerializeField, Range(0, 0.8f)] private float sway = 0.1f;

    private float swayTime;
    private float pace;
    private Vector2 steering;

    public float SeparationRadius => separationRadius;
    // Side and distance to the direct way. Negative values are on the right.
    protected float Side { get; private set; }

    // The values depend on the spawn, so enemies do not all move the same way.
    public void ResetApproach(int spawnId)
    {
        float variation = Mathf.Repeat(spawnId * 0.618f, 1);
        Side = 0.55f + variation * 0.55f;
        if (spawnId % 2 != 0) Side = -Side;
        swayTime = variation * Mathf.PI * 2;
        pace = 0.91f + variation * 0.09f;
        steering = Vector2.zero;
    }

    public void Stop()
    {
        steering = Vector2.zero;
    }

    // Returns the movement direction. The offset is the way to the player.
    public Vector2 Steer(Vector2 offset, float range, bool isInView, Vector2 targetVelocity, Vector2 separation, float dt)
    {
        swayTime += dt * (2.1f + Mathf.Abs(Side));
        float distance = offset.magnitude;
        Vector2 forward = offset.normalized;
        Vector2 tangent = Vector2.Perpendicular(forward);

        // Predict only sideways movement, so enemies never turn away from the player.
        float prediction = Vector2.Dot(targetVelocity, tangent) * predictionTime;
        float sideOffset = Side * flankWidth + sway * Mathf.Sin(swayTime) + prediction;
        // Close enemies go straight to the player.
        sideOffset *= Mathf.InverseLerp(range, range + 3, distance);
        Vector2 direction = (offset + tangent * sideOffset).normalized;
        Vector2 desired = isInView ? GetDesiredVelocity(direction, tangent, distance, range) : direction;

        // Move around a blocked enemy instead of queueing behind it.
        float obstruction = Mathf.Max(0, -Vector2.Dot(separation, forward));
        desired += tangent * (Side * obstruction * 0.8f);
        desired = Vector2.ClampMagnitude(desired * pace + separation * separationStrength, 1);
        steering = Vector2.MoveTowards(steering, desired, dt * 9);
        return steering;
    }

    protected abstract Vector2 GetDesiredVelocity(Vector2 direction, Vector2 tangent, float distance, float range);
}
