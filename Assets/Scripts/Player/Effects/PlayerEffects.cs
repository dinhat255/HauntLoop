using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Animator), typeof(PlayerLight))]
public class PlayerEffects : MonoBehaviour
{
    private const float FeetHeight = -(float)PixelGrid.FeetOffset / PixelGrid.PixelsPerUnit;

    private static readonly int HurtState = Animator.StringToHash("Base Layer.PlayerRecoil");
    private static readonly int DeathState = Animator.StringToHash("Base Layer.PlayerFade");

    [Tooltip("Set in the scene")]
    [SerializeField] private GameManager game;
    [SerializeField] private SpriteRenderer shadow;

    [Header("Clips")]
    [SerializeField] private SpriteEffect effectPrefab;
    [SerializeField] private SpriteClip hurtClip;
    [SerializeField] private SpriteClip levelUpClip;
    [SerializeField] private SpriteClip deathSmokeClip;

    [Header("Dust while running")]
    [Tooltip("Drawn on the ground")]
    [SerializeField] private SpriteEffect dustPrefab;
    [SerializeField] private SpriteClip dustClip;
    [SerializeField] private Color dustColor = new Color(0.42f, 0.38f, 0.56f);

    [Header("Feedback")]
    [Tooltip("Camera movement on every attack, in pixels")]
    [SerializeField] private float attackKick = 2;
    [Tooltip("Camera shake when the player is hit, in pixels")]
    [SerializeField] private float hurtShake = 6;
    [Tooltip("Seconds the game stops when the player is hit")]
    [SerializeField] private float hurtHitStop = 0.11f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerLight playerLight;
    private CameraFollow2D cameraFollow;
    private EffectPool effects;
    private EffectPool dust;
    private bool isDying;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerLight = GetComponent<PlayerLight>();
        cameraFollow = Camera.main.GetComponent<CameraFollow2D>();
        effects = new EffectPool(effectPrefab, 4);
        dust = new EffectPool(dustPrefab, 4);
    }

    // Animation event of the run clips.
    public void Footstep(float offset)
    {
        if (isDying || Time.timeScale == 0) return;
        Vector2 foot = new Vector2(spriteRenderer.flipX ? -offset : offset, FeetHeight);
        dust.Play(new EffectInfo(dustClip, (Vector2)transform.position + foot) { Color = dustColor });
    }

    // Strength in pixels.
    public void ShakeCamera(float pixels)
    {
        cameraFollow.Shake(pixels);
    }

    public void PlayAttackKick(Vector2 aim)
    {
        cameraFollow.Kick(-aim * attackKick);
    }

    // Camera shake with a short hit stop.
    public void PlayImpact(float pixels, float hitStopTime)
    {
        cameraFollow.Shake(pixels);
        game.HitStop(hitStopTime);
    }

    public void PlayHurt()
    {
        animator.Play(HurtState, 0, 0);
        effects.Play(new EffectInfo(hurtClip, Vector2.zero) { Follow = transform, LightRadius = 4, LightColor = LightColors.Magic });
        PlayImpact(hurtShake, hurtHitStop);
    }

    public void PlayUpgrade()
    {
        effects.Play(new EffectInfo(levelUpClip, Vector2.zero) { Follow = transform });
        playerLight.Pulse(4);
        cameraFollow.Shake(2);
    }

    // Returns the length of the death animation.
    public float PlayDeath()
    {
        isDying = true;
        effects.Clear();
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        animator.Play(DeathState, 0, 0);
        // Update the animator first, so the length belongs to the death clip.
        animator.Update(0);
        return animator.GetCurrentAnimatorStateInfo(0).length;
    }

    public void PlayDeathSmoke()
    {
        spriteRenderer.enabled = false;
        shadow.enabled = false;
        effects.Play(new EffectInfo(deathSmokeClip, transform.position) { UseUnscaledTime = true });
    }
}
