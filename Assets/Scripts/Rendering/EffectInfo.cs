using UnityEngine;

public struct EffectInfo
{
    public SpriteClip Clip;
    // Offset from the followed transform, or a world position without one.
    public Vector2 Position;
    public Transform Follow;
    public float Angle;
    public float Delay;
    public bool FlipY;
    public bool UseUnscaledTime;
    public Color Color;
    // The light fades out while the clip plays.
    public float LightRadius;
    public Color LightColor;

    public EffectInfo(SpriteClip clip, Vector2 position)
    {
        this = default;
        Clip = clip;
        Position = position;
        Color = Color.white;
    }
}
