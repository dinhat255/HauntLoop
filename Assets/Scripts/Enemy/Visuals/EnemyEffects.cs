using UnityEngine;

public class EnemyEffects : MonoBehaviour
{
    [SerializeField] private SpriteEffect effectPrefab;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [Tooltip("Small pieces that fly off a killed enemy")]
    [SerializeField] private ParticleSystem debris;
    [SerializeField] private float hitLightRadius = 1.6f;

    private EffectPool effects;
    private PrefabPool<EnemyProjectile> projectiles;
    private CameraFollow2D cameraFollow;

    private void Awake()
    {
        effects = new EffectPool(effectPrefab, 24);
        projectiles = new PrefabPool<EnemyProjectile>(projectilePrefab, 12, null, shot => shot.Finished += () => projectiles.Release(shot));
        cameraFollow = Camera.main.GetComponent<CameraFollow2D>();
    }

    public void ShakeCamera(float pixels)
    {
        cameraFollow.Shake(pixels);
    }

    public void PlayArea(SpriteClip clip, Vector2 center, float innerRadius, float outerRadius)
    {
        effects.PlayArea(clip, center, innerRadius, outerRadius, LightColors.Magic);
    }

    public void PlayHit(SpriteClip clip, Vector2 position)
    {
        effects.Play(new EffectInfo(clip, position) { LightRadius = hitLightRadius, LightColor = LightColors.Magic });
    }

    public void PlayDebris(Vector2 position, Vector2 direction, Color color, int count)
    {
        debris.transform.position = position;
        debris.transform.right = direction;
        var main = debris.main;
        main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.black, 0.4f));
        debris.Emit(count);
    }

    public void FireProjectile(SpriteClip clip, SpriteClip hitClip, Vector2 position, Vector2 velocity, float damage)
    {
        projectiles.Get(position).Launch(this, clip, hitClip, velocity, damage);
    }

    public void Clear()
    {
        effects.Clear();
        projectiles.ReleaseAll();
        debris.Clear();
    }
}
