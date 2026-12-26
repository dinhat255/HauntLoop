using System;
using UnityEngine;

// Lights up when the player touches it. It heals the player, damages nearby enemies and burns for a while.
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class PumpkinLantern : MonoBehaviour
{
    [SerializeField] private SpriteClip igniteClip;
    [SerializeField] private SpriteClip litClip;
    [SerializeField] private float lightRadius = 6;
    [Tooltip("Seconds until the fire is out")]
    [SerializeField] private float litTime = 14;
    [SerializeField] private float fadeTime = 2;

    [Header("Explosion")]
    [SerializeField] private SpriteClip explosionClip;
    [SerializeField] private float explosionDelay = 0.24f;
    [SerializeField] private float explosionRadius = 6.5f;
    [SerializeField] private float explosionDamage = 45;
    [SerializeField] private float knockbackForce = 15;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private float explosionFlashTime = 0.5f;

    private SpriteRenderer spriteRenderer;
    private EffectPool effects;
    // Seconds since it was lit.
    private float age;
    private bool hasExploded;

    public bool IsLit { get; private set; }

    public event Action<PumpkinLantern> BurnedOut;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!IsLit || Time.timeScale == 0) return;
        age += Time.deltaTime;
        if (!hasExploded && age >= explosionDelay) Explode();
        // The end of the ignite clip only shows the lit pumpkin.
        spriteRenderer.sprite = age < igniteClip.Duration * 0.6f ? igniteClip.SampleOnce(age) : litClip.Sample(age);
        LightMap.AddLight(transform.position, GetLightRadius(), LightColors.Fire);
        if (age >= litTime) BurnedOut?.Invoke(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsLit || !other.TryGetComponent<PlayerHealth>(out var player)) return;
        IsLit = true;
        player.Heal(PlayerStats.HealthPerHeart);
        if (AudioManager.Instance) AudioManager.Instance.PlayPumpkinSfx();
    }

    public void Initialize(EffectPool effectPool)
    {
        effects = effectPool;
    }

    private void Explode()
    {
        hasExploded = true;
        EnemyKnockback.PushAway(transform.position, explosionRadius, knockbackForce, enemyLayers, explosionDamage);
        effects.PlayArea(explosionClip, transform.position, explosionRadius * 0.72f, explosionRadius * 0.95f, LightColors.Fire);
    }

    private float GetLightRadius()
    {
        float radius = lightRadius * Mathf.Clamp01((litTime - age) / fadeTime);
        if (!hasExploded) return radius;
        // The light is larger for a moment after the explosion.
        float flash = Mathf.Clamp01(1 - (age - explosionDelay) / explosionFlashTime);
        return radius + 5 * flash * flash;
    }
}
