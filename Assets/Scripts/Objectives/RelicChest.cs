using System;
using UnityEngine;
using Random = UnityEngine.Random;

// Dropped by elite enemies. Opens when the player touches it and offers relics.
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class RelicChest : MonoBehaviour
{
    [SerializeField] private Sprite openSprite;
    [SerializeField] private float lightRadius = 3.2f;
    [Tooltip("Seconds until the open chest disappears")]
    [SerializeField] private float openTime = 1.1f;

    [Header("Drop")]
    [SerializeField] private float dropTime = 0.32f;
    [SerializeField] private float dropHeight = 1.2f;

    [Header("Glint")]
    [SerializeField] private SpriteClip glintClip;
    [SerializeField] private float glintInterval = 0.7f;

    private Collider2D trigger;
    private EffectPool effects;
    // The chest itself bounces above this position.
    private Vector2 groundPosition;
    private float age;
    private float glintTimer;

    public bool IsOpened { get; private set; }

    public event Action<RelicChest> Closed;

    private void Awake()
    {
        trigger = GetComponent<Collider2D>();
        trigger.enabled = false;
        groundPosition = transform.position;
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        age += Time.deltaTime;
        LightMap.AddLight(groundPosition, lightRadius, LightColors.Gold);
        if (IsOpened)
        {
            if (age >= openTime) Closed?.Invoke(this);
            return;
        }
        UpdateDrop();
        UpdateGlint();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsOpened || !other.TryGetComponent<PlayerCombat>(out var player)) return;
        IsOpened = true;
        age = 0;
        GetComponent<SpriteRenderer>().sprite = openSprite;
        player.AddRelicChoice();
    }

    public void Initialize(EffectPool effectPool)
    {
        effects = effectPool;
    }

    // Small bounce when it lands. It can be opened afterwards.
    private void UpdateDrop()
    {
        if (trigger.enabled) return;
        float progress = Mathf.Clamp01(age / dropTime);
        float height = 4 * dropHeight * progress * (1 - progress);
        transform.position = groundPosition + Vector2.up * PixelGrid.Snap(height);
        trigger.enabled = progress >= 1;
    }

    private void UpdateGlint()
    {
        glintTimer -= Time.deltaTime;
        if (glintTimer > 0) return;
        glintTimer = glintInterval;
        Vector2 offset = PixelGrid.ToUnits(Random.Range(-10, 11), Random.Range(-4, 13));
        effects.Play(new EffectInfo(glintClip, groundPosition + offset));
    }
}
