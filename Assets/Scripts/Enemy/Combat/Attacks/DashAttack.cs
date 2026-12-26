using UnityEngine;

public class DashAttack : MeleeAttack
{
    [SerializeField] private float dashInSpeedMultiplier = 4f;
    [SerializeField] private float dashOutSpeedMultiplier = 3f;
    [SerializeField] private float retreatDuration = 0.18f;
    [SerializeField] private float lineLength = 2.6f;
    [SerializeField] private Sprite lineSprite;

    private float retreatTimer;

    protected override void OnWindup()
    {
        Enemy.AttackIndicator.ShowLine(lineSprite, Aim, lineLength);
    }

    protected override void OnAttack()
    {
        base.OnAttack();
        Enemy.AttackIndicator.Hide();
        retreatTimer = retreatDuration;
    }

    protected override void UpdateActive(float progress, float dt)
    {
        Enemy.MoveTowards(Aim, dt, dashInSpeedMultiplier);
    }

    protected override void UpdateRecovery(float progress, float dt)
    {
        if (retreatTimer > 0) Enemy.MoveTowards(-Aim, Mathf.Min(dt, retreatTimer), dashOutSpeedMultiplier);
        retreatTimer -= dt;
    }
}
