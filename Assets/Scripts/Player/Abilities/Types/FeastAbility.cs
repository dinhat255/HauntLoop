using UnityEngine;

// Heals after enough gems and pushes enemies away.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Feast")]
public class FeastAbility : Ability
{
    [Header("One value per level")]
    [SerializeField] private int[] gemsNeeded = { 30, 24, 18, 14 };
    [Header("Heal")]
    [Tooltip("In half hearts")]
    [SerializeField] private int healAmount = 1;
    [SerializeField] private float radius = 3;
    [SerializeField] private float damage = 2;

    public override void OnGemCollected(int gemCount)
    {
        for (int i = 0; i < gemCount; i++)
            if (AddCharge(GetLevelValue(gemsNeeded))) HealPlayer();
    }

    protected override void OnLevelUp()
    {
        if (Level == 1) Charge = 0;
    }

    private void HealPlayer()
    {
        Context.Health.Heal(healAmount);
        Vector2 center = Context.Player.position;
        float scaledRadius = radius * Context.Stats[Stat.AttackRange];
        Context.WeaponEffects.PlayWave(center, scaledRadius, LightColors.Heal);
        Context.HitDetector.DamageArea(center, scaledRadius, Context.Weapon.Damage * damage);
        Context.PlayerEffects.ShakeCamera(3);
        if (AudioManager.Instance) AudioManager.Instance.PlayExplosionSfx(false);
    }
}
