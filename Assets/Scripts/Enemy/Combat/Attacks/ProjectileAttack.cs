using UnityEngine;

public class ProjectileAttack : EnemyAttack
{
    private const float MaxLineLength = 4;

    [SerializeField, Min(0.1f)] private float speed = 5;
    [SerializeField, Range(1, 7)] private int count = 1;
    [SerializeField, Range(0, 60)] private float spreadAngle = 22;
    [SerializeField] private Sprite lineSprite;
    [Tooltip("Clip with 16 directions")]
    [SerializeField] private SpriteClip projectileClip;
    [SerializeField] private SpriteClip hitClip;

    public override bool IsConfigured => lineSprite && projectileClip && hitClip;

    protected override void OnWindup()
    {
        Enemy.AttackIndicator.ShowLine(lineSprite, Aim, Mathf.Min(Enemy.Data.AttackRange, MaxLineLength));
    }

    protected override void OnAttack()
    {
        Enemy.AttackIndicator.Hide();
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * 0.5f) * spreadAngle;
            Vector2 direction = Quaternion.Euler(0, 0, angle) * Aim;
            Enemy.Context.Effects.FireProjectile(projectileClip, hitClip, Origin, direction * speed, Enemy.Damage);
        }
    }
}
