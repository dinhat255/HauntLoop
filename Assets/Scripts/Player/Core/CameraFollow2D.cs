using UnityEngine;

// Follows the player and shakes. Runs after all other movement.
[DefaultExecutionOrder(10000)]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Follow")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 followOffset = new Vector3(0, 0, -10);
    [SerializeField] private float followSpeed = 12;

    [Header("Shake, in pixels")]
    [Tooltip("How fast a shake gets weaker per second")]
    [SerializeField] private float shakeDecay = 26;
    [Tooltip("Seconds between two positions of a shake")]
    [SerializeField] private float shakeInterval = 0.033f;
    [Tooltip("How fast the camera moves back after a kick")]
    [SerializeField] private float kickDecay = 22;

    // Exact position. The transform is snapped to whole pixels.
    private Vector3 smoothPosition;
    private Vector3 shakeOffset;
    private Vector2 kick;
    private float shakeStrength;
    private float shakeTimer;

    private void Start()
    {
        smoothPosition = target.position + followOffset;
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = target.position + followOffset;
        smoothPosition = Vector3.Lerp(smoothPosition, targetPosition, 1 - Mathf.Exp(-followSpeed * Time.deltaTime));
        // Round the target and the distance to it separately, so the player does not jitter.
        Vector3 distance = smoothPosition - targetPosition;
        transform.position = new Vector3(
            PixelGrid.Snap(targetPosition.x) + PixelGrid.Snap(distance.x),
            PixelGrid.Snap(targetPosition.y) + PixelGrid.Snap(distance.y),
            targetPosition.z);
        if (Time.timeScale == 0) return;
        UpdateShake();
        UpdateKick();
    }

    // Only the strongest shake counts.
    public void Shake(float pixels)
    {
        shakeStrength = Mathf.Max(shakeStrength, pixels);
    }

    // Short push in one direction.
    public void Kick(Vector2 pixels)
    {
        kick = pixels;
    }

    private void UpdateShake()
    {
        shakeStrength = Mathf.MoveTowards(shakeStrength, 0, shakeDecay * UnscaledTime.DeltaTime);
        shakeTimer -= UnscaledTime.DeltaTime;
        if (shakeTimer <= 0)
        {
            shakeTimer = shakeInterval;
            Vector2 offset = Random.insideUnitCircle.normalized * shakeStrength;
            shakeOffset = PixelGrid.ToUnits(Mathf.Round(offset.x), Mathf.Round(offset.y));
        }
        transform.position += shakeOffset;
    }

    private void UpdateKick()
    {
        kick = Vector2.MoveTowards(kick, Vector2.zero, kickDecay * UnscaledTime.DeltaTime);
        transform.position += PixelGrid.ToUnits(Mathf.Round(kick.x), Mathf.Round(kick.y));
    }
}
