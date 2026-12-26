using UnityEngine;

public class EffectPool
{
    private const float MinSpacing = 1.2f;
    private const float Overlap = 0.55f;

    private readonly PrefabPool<SpriteEffect> pool;
    private readonly int maxEffects;

    // PlayArea only shows its center sprite when there are more effects than maxEffects.
    public EffectPool(SpriteEffect prefab, int prewarmCount, int maxEffects = int.MaxValue)
    {
        this.maxEffects = maxEffects;
        pool = new PrefabPool<SpriteEffect>(prefab, prewarmCount, onCreate: effect => effect.Finished += () => pool.Release(effect));
    }

    public void Play(EffectInfo info)
    {
        pool.Get(info.Position).Play(info);
    }

    // Fills a ring with evenly spaced sprites. An inner radius of 0 makes a circle.
    public void PlayArea(SpriteClip clip, Vector2 center, float innerRadius, float outerRadius, Color lightColor)
    {
        bool isCircle = innerRadius <= 0;
        // Only the center sprite of a circle has a light.
        if (isCircle) Play(new EffectInfo(clip, center) { LightRadius = outerRadius * 1.9f, LightColor = lightColor });
        float lightRadius = isCircle ? 0 : 1.4f;

        float spacing = Mathf.Max(MinSpacing, clip.Width * 0.75f);
        float halfWidth = Mathf.Max(0.35f, clip.Width * 0.3f);
        // A small area only needs one sprite.
        if (isCircle && outerRadius < halfWidth * 2.4f) return;

        // Keep the sprites inside the damaged area.
        float firstRadius = Mathf.Max(innerRadius + 0.35f, spacing * 0.6f);
        float lastRadius = outerRadius - halfWidth;
        float startAngle = Random.value * 2 * Mathf.PI;
        int rings = Mathf.Max(1, Mathf.RoundToInt((lastRadius - firstRadius) / spacing) + 1);
        for (int ring = 0; ring < rings; ring++)
        {
            float radius = Mathf.Max(0.35f, (firstRadius + lastRadius) * 0.5f);
            if (rings > 1) radius = Mathf.Lerp(firstRadius, lastRadius, ring / (rings - 1f));
            int count = Mathf.Max(4, Mathf.RoundToInt(2 * Mathf.PI * radius / (spacing * 1.3f)));
            for (int i = 0; i < count; i++)
            {
                float angle = startAngle + 2 * Mathf.PI * (i + ring * 0.5f) / count;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 position = center + direction * (radius - 0.18f * (i % 2));
                if (pool.ActiveItems.Count >= maxEffects || IsOccupied(position, spacing * Overlap)) continue;
                Play(new EffectInfo(clip, position)
                {
                    Delay = 0.035f * ring + 0.02f * (i % 3),
                    LightRadius = lightRadius,
                    LightColor = lightColor
                });
            }
        }
    }

    public void Clear()
    {
        pool.ReleaseAll();
    }

    private bool IsOccupied(Vector2 position, float distance)
    {
        foreach (var effect in pool.ActiveItems)
        {
            if (effect.IsBlocking(position, distance)) return true;
        }
        return false;
    }
}
