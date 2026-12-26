using System;
using UnityEngine;

// EXP gem. It drops, waits and then flies to the player once in pickup range.
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class ExpGemPickup : MonoBehaviour
{
    // Number of merged drops that are shown as a pile.
    private const int PileSize = 3;
    // Gems farther away than this are added to the next drop.
    private const float MaxDistance = 36;

    [SerializeField] private int expValue = 1;
    [SerializeField] private SpriteClip gemClip;
    [SerializeField] private SpriteClip pileClip;

    [Header("Drop")]
    [SerializeField] private float scatterTime = 0.22f;
    [SerializeField] private float scatterDistance = 0.85f;

    [Header("Flight to the player")]
    [Tooltip("Below zero, so the gem moves back a little first")]
    [SerializeField] private float startSpeed = -4.5f;
    [SerializeField] private float acceleration = 46;
    [SerializeField] private float maxSpeed = 24;

    private SpriteRenderer spriteRenderer;
    private Collider2D trigger;
    private PlayerCombat player;
    private Vector2 scatterVelocity;
    private float age;
    private float speed;
    private bool isFlying;

    public int Amount { get; private set; }
    // Number of drops merged into this gem.
    public int GemCount { get; private set; }
    public int ExpValue => expValue * Amount;
    public bool IsOnGround => !isFlying && age >= scatterTime;

    public event Action<ExpGemPickup> Collected;
    public event Action<ExpGemPickup> LeftBehind;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        trigger = GetComponent<Collider2D>();
    }

    private void Update()
    {
        age += Time.deltaTime;
        UpdateSprite();
        if (age < scatterTime)
        {
            transform.position += (Vector3)scatterVelocity * Time.deltaTime;
            return;
        }

        trigger.enabled = true;
        float distance = Vector2.Distance(player.transform.position, transform.position);
        if (distance <= player.PickupRadius) isFlying = true;
        if (isFlying) FlyToPlayer();
        else if (distance > MaxDistance) LeftBehind?.Invoke(this);
    }

    public void Launch(Transform target, int amount)
    {
        player = target.GetComponent<PlayerCombat>();
        Amount = amount;
        GemCount = 1;
        age = 0;
        speed = startSpeed;
        isFlying = false;
        trigger.enabled = false;
        scatterVelocity = UnityEngine.Random.insideUnitCircle.normalized * (scatterDistance / scatterTime);
        UpdateSprite();
    }

    public void Add(int amount)
    {
        Amount += amount;
        GemCount++;
    }

    public void Collect()
    {
        if (AudioManager.Instance) AudioManager.Instance.PlayExpPickupSfx();
        Collected?.Invoke(this);
    }

    private void FlyToPlayer()
    {
        speed = Mathf.Min(maxSpeed, speed + acceleration * Time.deltaTime);
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    private void UpdateSprite()
    {
        var clip = GemCount < PileSize ? gemClip : pileClip;
        spriteRenderer.sprite = clip.Sample(age);
    }
}
