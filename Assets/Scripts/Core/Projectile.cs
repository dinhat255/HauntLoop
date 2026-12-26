using System;
using UnityEngine;

// Flies straight ahead until it hits something or reaches its range.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float lightRadius = 1.7f;
    [SerializeField, Range(0, 1)] private float lightIntensity = 0.75f;

    private Rigidbody2D rb;
    private SpriteClip clip;
    private Color lightColor;
    private Vector2 startPosition;
    private int spriteDirection;
    private float range;
    private float muzzleDistance;
    private float age;

    protected Vector2 Direction { get; private set; }
    protected bool IsFinished { get; private set; }

    public event Action Finished;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        age += Time.deltaTime;
        float distance = Vector2.Distance(startPosition, transform.position);
        if (distance >= range)
        {
            Finish();
            return;
        }
        UpdateSprite(distance);
        LightMap.AddLight(spriteRenderer.transform.position, lightRadius, lightColor, lightIntensity);
    }

    protected abstract void OnTriggerEnter2D(Collider2D other);

    // The sprite waits at the muzzle until the projectile gets there.
    protected void Launch(SpriteClip newClip, Vector2 velocity, float newRange, Color newLightColor, float newMuzzleDistance = 0)
    {
        clip = newClip;
        range = newRange;
        lightColor = newLightColor;
        muzzleDistance = newMuzzleDistance;
        startPosition = transform.position;
        Direction = velocity.normalized;
        spriteDirection = clip.GetDirection(velocity);
        age = 0;
        IsFinished = false;
        rb.linearVelocity = velocity;
        UpdateSprite(0);
    }

    protected void Finish()
    {
        IsFinished = true;
        Finished?.Invoke();
    }

    private void UpdateSprite(float distance)
    {
        spriteRenderer.sprite = clip.Sample(age, spriteDirection);
        spriteRenderer.transform.localPosition = Direction * Mathf.Max(0, muzzleDistance - distance);
    }
}
