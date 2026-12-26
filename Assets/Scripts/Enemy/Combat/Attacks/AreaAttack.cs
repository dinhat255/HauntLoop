using UnityEngine;

// Hits everything inside a circle or a ring.
public class AreaAttack : EnemyAttack
{
    [SerializeField, Min(0)] private float innerRadius;
    [SerializeField, Min(0.1f)] private float radius = 1.35f;
    [SerializeField] private bool targetPlayer;
    [Tooltip("Warning on the ground with the same radius, 16 pixels per unit")]
    [SerializeField] private Sprite warningSprite;
    [Tooltip("Optional clip played over the damaged area")]
    [SerializeField] private SpriteClip impactClip;
    [Tooltip("Camera shake in pixels")]
    [SerializeField, Min(0)] private float cameraShake = 3;

    private bool hasHit;

    public override bool IsConfigured => innerRadius < radius && warningSprite && warningSprite.rect.width == GetWarningSize();

    protected AttackArea Area { get; private set; }
    protected Vector2 Center { get; private set; }
    protected Sprite WarningSprite => warningSprite;
    protected virtual float Arc => 360;

    protected override void OnWindup()
    {
        hasHit = false;
        Area = new AttackArea(innerRadius, radius, Arc);
        Center = targetPlayer ? Target : Origin;
        ShowWarning();
    }

    protected override void OnAttack()
    {
        Enemy.Context.Effects.ShakeCamera(cameraShake);
        if (impactClip) Enemy.Context.Effects.PlayArea(impactClip, Center, innerRadius, radius);
    }

    protected override void UpdateActive(float progress, float dt)
    {
        bool isHit = IsHit((Vector2)Enemy.PlayerTarget.position - Center, progress);
        if (hasHit || !isHit) return;
        hasHit = true;
        Enemy.PlayerHealth.TakeDamage(Enemy.Damage);
    }

    protected override void OnAttackEnd()
    {
        Enemy.AttackIndicator.Hide();
    }

    protected virtual void ShowWarning()
    {
        Enemy.AttackIndicator.ShowArea(warningSprite, Center);
    }

    protected virtual bool IsHit(Vector2 playerOffset, float progress)
    {
        return Area.Contains(playerOffset, Aim);
    }

    private int GetWarningSize()
    {
        return 2 * Mathf.CeilToInt(radius * PixelGrid.PixelsPerUnit);
    }
}
