using UnityEngine;

// Attacks in all directions after enough gems.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Nova")]
public class NovaFusion : Fusion
{
    [Header("Ring")]
    [SerializeField] private int gemsNeeded = 12;
    [SerializeField] private float damage = 0.9f;

    public override void OnGemCollected(int gemCount)
    {
        if (!AddCharge(gemsNeeded)) return;
        Context.PlayerEffects.ShakeCamera(3);
        Context.Weapon.AttackAround(Context.Weapon.Damage * damage);
    }

    protected override void OnLevelUp()
    {
        Charge = 0;
    }
}
