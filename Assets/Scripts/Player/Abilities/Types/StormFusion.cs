using System.Collections.Generic;
using UnityEngine;

// Lightning hits the nearest enemies after enough attacks.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Storm")]
public class StormFusion : Fusion
{
    [Header("Lightning")]
    [SerializeField] private int attacksNeeded = 4;
    [SerializeField] private int maxTargets = 4;
    [SerializeField] private float range = 9;
    [SerializeField] private float radius = 1.7f;
    [SerializeField] private float damage = 1.8f;

    private readonly List<Enemy> nearbyEnemies = new List<Enemy>();

    public override void OnAttack(AttackInfo attack)
    {
        if (!AddCharge(attacksNeeded)) return;
        Context.HitDetector.FindNearest(Context.Player.position, range, maxTargets, nearbyEnemies);
        if (nearbyEnemies.Count == 0) return;
        foreach (var target in nearbyEnemies)
        {
            Context.WeaponEffects.PlayLightning(target.transform.position);
            Context.HitDetector.DamageArea(target.transform.position, radius * Context.Stats[Stat.AttackRange], attack.Damage * damage);
        }
        Context.PlayerEffects.ShakeCamera(3);
        if (AudioManager.Instance) AudioManager.Instance.PlayThunderSfx();
    }

    protected override void OnLevelUp()
    {
        Charge = 0;
    }
}
