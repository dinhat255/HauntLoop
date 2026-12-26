using System;
using System.Collections;
using UnityEngine;

// Health of the player in half hearts, with the hit and death sequence.
[RequireComponent(typeof(PlayerStats), typeof(PlayerEffects), typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Hit")]
    [SerializeField] private float invulnerableTime = 1;
    [SerializeField] private float flashInterval = 0.08f;
    [SerializeField] private Color flashColor = new Color(1, 0.56f, 0.68f);
    [Tooltip("Pushes enemies away, so the player is not hit several times in a row")]
    [SerializeField] private float knockbackRadius = 3.5f;
    [SerializeField] private float knockbackForce = 12;
    [SerializeField] private LayerMask enemyLayers;

    [Header("Death")]
    [Tooltip("Seconds until the result page opens")]
    [SerializeField] private float deathDuration = 1.15f;

    private PlayerStats playerStats;
    private PlayerEffects playerEffects;
    private SpriteRenderer spriteRenderer;
    private bool isInvulnerable;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => playerStats.MaxHealth;
    public bool IsDead => CurrentHealth <= 0;

    public event Action<float, float> HealthChanged;
    public event Action PlayerDied;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        playerEffects = GetComponent<PlayerEffects>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        CurrentHealth = MaxHealth;
    }

    private void OnEnable()
    {
        playerStats.StatsChanged += OnStatsChanged;
    }

    private void Start()
    {
        SetHealth(MaxHealth);
    }

    private void OnDisable()
    {
        playerStats.StatsChanged -= OnStatsChanged;
    }

    public void Heal(float amount)
    {
        if (!IsDead) SetHealth(CurrentHealth + amount);
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0 || isInvulnerable || IsDead) return;
        SetHealth(CurrentHealth - amount);
        if (AudioManager.Instance) AudioManager.Instance.PlayPlayerHurtSfx();
        if (IsDead)
        {
            Die();
            return;
        }
        playerEffects.PlayHurt();
        EnemyKnockback.PushAway(transform.position, knockbackRadius, knockbackForce, enemyLayers);
        StartCoroutine(FlashRoutine());
    }

    private void OnStatsChanged()
    {
        SetHealth(CurrentHealth);
    }

    private void SetHealth(float health)
    {
        CurrentHealth = Mathf.Clamp(health, 0, MaxHealth);
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private IEnumerator FlashRoutine()
    {
        isInvulnerable = true;
        for (float time = 0; time < invulnerableTime; time += flashInterval * 2)
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashInterval);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashInterval);
        }
        isInvulnerable = false;
    }

    private void Die()
    {
        GetComponent<PlayerController>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;
        GetComponentInChildren<WeaponHolder>().gameObject.SetActive(false);
        if (AudioManager.Instance) AudioManager.Instance.PlayGameOverSfx();
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        float animationTime = playerEffects.PlayDeath();
        yield return WaitUnscaled(animationTime);
        playerEffects.PlayDeathSmoke();
        yield return WaitUnscaled(deathDuration - animationTime);
        PlayerDied?.Invoke();
        gameObject.SetActive(false);
    }

    // The game can be in a hit stop when the player dies.
    private static IEnumerator WaitUnscaled(float duration)
    {
        for (float time = 0; time < duration; time += UnscaledTime.DeltaTime) yield return null;
    }
}
