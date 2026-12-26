using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerLight : MonoBehaviour
{
    [SerializeField] private float pulseDuration = 0.6f;
    [Tooltip("In pixels")]
    [SerializeField] private float flickerSize = 3;
    [SerializeField] private float flickerSpeed = 5;

    private PlayerStats stats;
    private float pulseTimer;
    private float pulseRadius;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        pulseTimer = Mathf.Max(0, pulseTimer - Time.deltaTime);
        float pulseProgress = pulseTimer / pulseDuration;
        float pulse = pulseRadius * pulseProgress * pulseProgress;
        // Flicker in whole pixels.
        float flicker = Mathf.Round(Mathf.PerlinNoise(Time.time * flickerSpeed, 0) * flickerSize) / PixelGrid.PixelsPerUnit;
        LightMap.AddLight(transform.position, stats.LightRadius + flicker + pulse, LightColors.Player);
    }

    // Makes the light larger for a moment.
    public void Pulse(float radius)
    {
        pulseRadius = radius;
        pulseTimer = pulseDuration;
    }
}
