using System;
using UnityEngine;

// Plays a sprite clip once.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteEffect : MonoBehaviour
{
    // A new effect may overlap this one after this part of the clip.
    private const float BlockingPart = 0.6f;

    private SpriteRenderer spriteRenderer;
    private EffectInfo info;
    private float age;

    public event Action Finished;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        age += info.UseUnscaledTime ? UnscaledTime.DeltaTime : Time.deltaTime;
        if (age >= info.Clip.Duration)
        {
            Finished?.Invoke();
            return;
        }
        UpdateSprite();
        if (info.LightRadius <= 0 || age < 0) return;
        LightMap.AddLight(transform.position, info.LightRadius, info.LightColor, 1 - age / info.Clip.Duration);
    }

    public void Play(EffectInfo newInfo)
    {
        info = newInfo;
        age = -info.Delay;
        transform.rotation = Quaternion.Euler(0, 0, info.Angle);
        spriteRenderer.color = info.Color;
        spriteRenderer.flipY = info.FlipY;
        UpdateSprite();
    }

    public bool IsBlocking(Vector2 position, float distance)
    {
        if (info.Follow || age >= info.Clip.Duration * BlockingPart) return false;
        return (info.Position - position).sqrMagnitude < distance * distance;
    }

    private void UpdateSprite()
    {
        transform.position = info.Follow ? (Vector2)info.Follow.position + info.Position : info.Position;
        spriteRenderer.sprite = age < 0 ? null : info.Clip.SampleOnce(age);
    }
}
