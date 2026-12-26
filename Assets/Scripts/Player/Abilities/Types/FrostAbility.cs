using UnityEngine;

// Hits slow enemies. At the last level, killed enemies explode in ice.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Frost")]
public class FrostAbility : Ability
{
    [Header("One value per level")]
    [Tooltip("Slow duration in seconds")]
    [SerializeField] private float[] slowDuration = { 1, 2, 2, 2 };
    [Tooltip("Damage multiplier against slowed enemies")]
    [SerializeField] private float[] damage = { 1, 1, 1.3f, 1.3f };
    [Header("Ice burst")]
    [SerializeField] private int iceBurstLevel = 4;
    [SerializeField] private float iceBurstRadius = 2.2f;
    [SerializeField] private float iceBurstDamage = 0.8f;
    [SerializeField] private SpriteClip explosionClip;

    public override void OnHit(ref HitInfo hit)
    {
        if (hit.Target.IsSlowed) hit.Damage *= GetLevelValue(damage);
        hit.SlowDuration = Mathf.Max(hit.SlowDuration, GetLevelValue(slowDuration));
    }

    public override void OnKill(KillInfo kill)
    {
        if (Level < iceBurstLevel) return;
        Explode(explosionClip, LightColors.Ice, kill, iceBurstRadius, iceBurstDamage, isIce: true);
        NotifyTriggered();
    }
}
