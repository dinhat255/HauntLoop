using UnityEngine;

public class WeaponEffects : MonoBehaviour
{
    // Radius of the slash, spin and wave clips in pixels, from small to large.
    private static readonly int[] ClipRadii = { 25, 29, 33, 38, 43, 48, 53 };

    [SerializeField] private SpriteEffect effectPrefab;
    [Tooltip("Drawn below the characters")]
    [SerializeField] private SpriteEffect explosionPrefab;
    [SerializeField] private int maxExplosionSprites = 32;
    [SerializeField] private int maxSparksPerFrame = 3;

    [Header("One clip per size, from small to large")]
    [SerializeField] private SpriteClip[] slashClips;
    [SerializeField] private SpriteClip[] spinClips;
    [SerializeField] private SpriteClip[] waveClips;

    [Header("Other clips")]
    [SerializeField] private SpriteClip muzzleClip;
    [SerializeField] private SpriteClip lightningClip;
    [SerializeField] private SpriteClip soulClip;

    private EffectPool effects;
    private EffectPool explosions;
    private int sparkCount;

    private void Awake()
    {
        effects = new EffectPool(effectPrefab, 16);
        explosions = new EffectPool(explosionPrefab, 24, maxExplosionSprites);
    }

    private void OnDisable()
    {
        effects.Clear();
        explosions.Clear();
    }

    private void Update()
    {
        sparkCount = 0;
    }

    // The slash is mirrored on a back swing.
    public void PlaySlash(AttackInfo attack, Transform follow, float radius, bool isBackSwing, bool isFullCircle)
    {
        var clips = isFullCircle ? spinClips : slashClips;
        effects.Play(new EffectInfo(clips[GetNearestSize(radius)], follow ? Vector2.zero : attack.Origin)
        {
            Follow = follow,
            Angle = Mathf.Atan2(attack.Aim.y, attack.Aim.x) * Mathf.Rad2Deg,
            FlipY = attack.Aim.x < 0 != isBackSwing,
            Color = attack.Weapon.effectColor
        });
    }

    public void PlayWave(Vector2 origin, float radius, Color color)
    {
        effects.Play(new EffectInfo(waveClips[GetNearestSize(radius)], origin)
        {
            Color = color,
            LightRadius = radius * 1.6f,
            LightColor = color
        });
    }

    public void PlayHit(SpriteClip clip, Vector2 position)
    {
        if (sparkCount >= maxSparksPerFrame) return;
        sparkCount++;
        // Steps of 90 degrees keep the pixels aligned.
        effects.Play(new EffectInfo(clip, position) { Angle = 90 * Random.Range(0, 4), FlipY = Random.value < 0.5f });
    }

    public void PlayMuzzle(Vector2 position, Color color)
    {
        effects.Play(new EffectInfo(muzzleClip, position) { LightRadius = 3.2f, LightColor = color });
    }

    public void PlayExplosion(SpriteClip clip, Vector2 center, float radius, Color color)
    {
        explosions.PlayArea(clip, center, 0, radius, color);
    }

    public void PlayLightning(Vector2 position)
    {
        effects.Play(new EffectInfo(lightningClip, position) { LightRadius = 4.5f, LightColor = LightColors.Gold });
    }

    public void PlaySoul(Vector2 position)
    {
        effects.Play(new EffectInfo(soulClip, position) { LightRadius = 1.8f, LightColor = LightColors.Soul });
    }

    private static int GetNearestSize(float radius)
    {
        float pixels = radius * PixelGrid.PixelsPerUnit;
        int nearest = 0;
        for (int i = 1; i < ClipRadii.Length; i++)
        {
            if (Mathf.Abs(ClipRadii[i] - pixels) < Mathf.Abs(ClipRadii[nearest] - pixels)) nearest = i;
        }
        return nearest;
    }
}
