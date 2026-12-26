using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyAnimator : MonoBehaviour
{
    // Physics runs slower than rendering, so keep walking for a short time between two steps.
    private const float MoveGraceTime = 0.07f;
    private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    [SerializeField] private SpriteRenderer body;
    [SerializeField] private SpriteRenderer smoke;
    [SerializeField] private SpriteRenderer crown;
    [SerializeField] private SpriteRenderer warningIcon;
    [SerializeField] private SpriteClip smokeClip;

    [Header("Hit")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private Material frozenMaterial;
    [SerializeField] private float hurtTime = 0.19f;
    [SerializeField] private float flashTime = 0.075f;

    [Header("Death")]
    [SerializeField] private Material dissolveMaterial;

    [Header("Boss and elite")]
    [SerializeField] private SpriteClip enragedClip;
    [SerializeField] private SpriteClip phaseChangeClip;
    [SerializeField] private Color enragedColor = new Color(1f, 0.84f, 0.94f);
    [SerializeField] private float bossLightRadius = 4.2f;
    [SerializeField] private float eliteLightRadius = 2.8f;

    private Enemy enemy;
    private EnemyData data;
    private Material normalMaterial;
    // Changes the dissolve amount of this enemy only, without a copy of the material.
    private MaterialPropertyBlock properties;
    private Vector3 lastPosition;
    private int direction;
    // Time since the spawn, or since the death.
    private float age;
    private float animationTime;
    private float moveTimer;
    private float hurtTimer;
    private float flashTimer;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        data = enemy.Data;
        normalMaterial = body.sharedMaterial;
        properties = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        enemy.Damaged += OnDamaged;
        enemy.Died += OnDied;
        age = 0;
        animationTime = Random.value;
        moveTimer = 0;
        hurtTimer = 0;
        flashTimer = 0;
        direction = 0;
        lastPosition = transform.position;
        body.enabled = true;
        body.flipX = false;
        body.sharedMaterial = normalMaterial;
        body.sprite = data.MoveClip.Sample(animationTime);
    }

    private void OnDisable()
    {
        enemy.Damaged -= OnDamaged;
        enemy.Died -= OnDied;
    }

    private void LateUpdate()
    {
        UpdateSmoke();
        age += Time.deltaTime;
        if (enemy.IsDead)
        {
            if (data.DeathClip) body.sprite = data.DeathClip.SampleOnce(age, direction);
            UpdateDissolve();
            return;
        }
        animationTime += Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        flashTimer -= Time.deltaTime;
        crown.enabled = enemy.IsElite;
        warningIcon.enabled = enemy.IsWindingUp;
        UpdateDirection();
        body.sprite = GetCurrentSprite();
        body.color = enemy.IsEnraged ? enragedColor : Color.white;
        body.sharedMaterial = GetCurrentMaterial();
        if (enemy.IsBoss) LightMap.AddLight(transform.position, bossLightRadius, LightColors.Magic);
        if (enemy.IsElite) LightMap.AddLight(transform.position, eliteLightRadius, LightColors.Gold, 0.8f);
    }

    private void OnDamaged()
    {
        hurtTimer = hurtTime;
        flashTimer = flashTime;
    }

    private void OnDied(Enemy deadEnemy)
    {
        age = 0;
        body.enabled = data.DeathClip;
        body.color = Color.white;
        body.sharedMaterial = normalMaterial;
        warningIcon.enabled = false;
        crown.enabled = false;
    }

    // The last frame of the death animation breaks into pixels.
    private void UpdateDissolve()
    {
        float amount = Mathf.InverseLerp(data.DeathDuration - data.DissolveTime, data.DeathDuration, age);
        if (amount <= 0) return;
        body.sharedMaterial = dissolveMaterial;
        body.GetPropertyBlock(properties);
        properties.SetFloat(DissolveId, amount);
        body.SetPropertyBlock(properties);
    }

    // Enemies appear in smoke and disappear in smoke if they have no death animation.
    private void UpdateSmoke()
    {
        bool hasSmoke = !enemy.IsDead || !data.DeathClip || enemy.IsBoss;
        smoke.enabled = hasSmoke && age < smokeClip.Duration;
        if (smoke.enabled) smoke.sprite = smokeClip.Sample(age);
    }

    // The direction does not change during an attack.
    private void UpdateDirection()
    {
        if (enemy.Brain.CurrentAttack) return;
        Vector2 toPlayer = enemy.PlayerTarget.position - transform.position;
        direction = data.MoveClip.GetSmoothDirection(toPlayer, direction);
        body.flipX = data.MoveClip.DirectionCount == 1 && !enemy.IsBoss && toPlayer.x < 0;
    }

    private Sprite GetCurrentSprite()
    {
        bool isMoving = IsMoving();
        if (enemy.PhaseTimer > 0) return phaseChangeClip.SampleOnce(phaseChangeClip.Duration - enemy.PhaseTimer);

        var attack = enemy.Brain.CurrentAttack;
        if (attack)
        {
            var attackClip = attack.Clip ? attack.Clip : data.AttackClip;
            if (attackClip) return attackClip.SampleAttack(enemy.Brain.Timer, direction);
        }
        else if (hurtTimer > 0 && data.HurtClip)
        {
            return data.HurtClip.SampleOnce(hurtTime - hurtTimer, direction);
        }

        if (enemy.IsEnraged) return enragedClip.Sample(animationTime, direction);
        if (isMoving && data.WalkClip) return data.WalkClip.Sample(animationTime, direction);
        return data.MoveClip.Sample(animationTime, direction);
    }

    private Material GetCurrentMaterial()
    {
        if (flashTimer > 0) return flashMaterial;
        if (enemy.IsSlowed) return frozenMaterial;
        return normalMaterial;
    }

    private bool IsMoving()
    {
        moveTimer -= Time.deltaTime;
        if (lastPosition != transform.position) moveTimer = MoveGraceTime;
        lastPosition = transform.position;
        return moveTimer > 0;
    }
}
