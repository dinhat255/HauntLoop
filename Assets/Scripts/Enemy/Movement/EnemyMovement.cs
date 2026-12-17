using UnityEngine;

[DisallowMultipleComponent]
public abstract class EnemyMovement : MonoBehaviour
{
    [Header("Approach")]
    [SerializeField, Range(.35f, 1.5f)] private float personalRadius = .75f;
    [SerializeField, Range(0, 3)] private float flankWidth = 1.4f;
    [SerializeField, Range(0, .8f)] private float leadSeconds = .2f;
    [SerializeField, Range(0, .8f)] private float sway = .1f;
    [SerializeField, Range(0, 1)] private float yieldStrength = 1f;

    public float PersonalRadius => personalRadius;
    protected float Side { get; private set; }
    private float phase, pace;
    private Vector2 steering;

    public void ResetApproach(int spawnId)
    {
        // Stable per-life variation. No random samples in the physics loop.
        float variation = Mathf.Repeat(spawnId * .618034f, 1f);
        Side = (spawnId % 2 == 0 ? 1 : -1) * (.55f + variation * .55f);
        phase = variation * Mathf.PI * 2;
        pace = .91f + variation * .09f;
        steering = Vector2.zero;
    }

    public Vector2 Steer(Vector2 offset, float range, bool visible, Vector2 targetVelocity,
        Vector2 separation, float deltaTime)
    {
        phase += deltaTime * (2.1f + Mathf.Abs(Side));
        float distance = offset.magnitude;
        Vector2 forward = distance > .001f ? offset / distance : Vector2.right;
        Vector2 tangent = new Vector2(-forward.y, forward.x);
        float approach = Mathf.InverseLerp(range, range + 3f, distance);
        float lateral = Side * flankWidth + sway * Mathf.Sin(phase);
        // Lead only across the pursuit line. Never turn away when the player reverses.
        lateral += Vector2.Dot(targetVelocity, tangent) * leadSeconds;
        Vector2 course = (offset + tangent * (lateral * approach)).normalized;
        Vector2 desired = visible ? DesiredMotion(course, tangent, distance, range) : course;
        // A blocked follower peels to one side instead of braking in a straight queue.
        float obstruction = Mathf.Max(0, -Vector2.Dot(separation, forward));
        desired += tangent * (Side * obstruction * .8f);
        desired = Vector2.ClampMagnitude(desired * pace + separation * yieldStrength, 1f);
        steering = Vector2.MoveTowards(steering, desired, deltaTime * 9f);
        return steering;
    }

    public void Stop() => steering = Vector2.zero;

    protected abstract Vector2 DesiredMotion(Vector2 course, Vector2 tangent, float distance, float range);
}
