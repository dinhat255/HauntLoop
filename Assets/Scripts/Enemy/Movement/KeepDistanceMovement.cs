using UnityEngine;

// Stays at a distance, walks around the player and moves back when the player gets close.
public class KeepDistanceMovement : EnemyMovement
{
    [Tooltip("Moves back inside this part of the attack range")]
    [SerializeField, Range(0.1f, 0.7f)] private float retreatFraction = 0.3f;
    [SerializeField, Range(0, 0.8f)] private float strafeSpeed = 0.35f;

    protected override Vector2 GetDesiredVelocity(Vector2 direction, Vector2 tangent, float distance, float range)
    {
        float fraction = distance / range;
        float approach = Mathf.InverseLerp(0.74f, 0.96f, fraction);
        float retreat = Mathf.InverseLerp(retreatFraction, 0.05f, fraction);
        float strafe = (1 - approach) * strafeSpeed * Side;
        return direction * (approach - retreat * 0.55f) + tangent * strafe;
    }
}
