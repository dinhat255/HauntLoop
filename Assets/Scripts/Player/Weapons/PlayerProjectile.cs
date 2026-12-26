using UnityEngine;

// Arrow or spell of the player. With the Pierce ability it flies on after the first enemy.
public class PlayerProjectile : Projectile
{
    private WeaponAttacker attacker;
    private AttackInfo attack;
    private Enemy firstTarget;

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (IsFinished || !other.TryGetComponent<Enemy>(out var enemy)) return;
        if (enemy.IsDead || enemy == firstTarget) return;

        float damage = firstTarget ? attack.Damage * attacker.Modifiers.PierceDamage : attack.Damage;
        attacker.HitWithProjectile(enemy, attack, damage);
        if (firstTarget || !attacker.Modifiers.IsPiercing) Finish();
        else firstTarget = enemy;
    }

    public void Launch(WeaponAttacker newAttacker, AttackInfo newAttack, float range)
    {
        attacker = newAttacker;
        attack = newAttack;
        firstTarget = null;
        var weapon = attack.Weapon;
        Launch(weapon.projectileClip, attack.Aim * weapon.projectileSpeed, range, weapon.LightColor, weapon.muzzleDistance);
    }
}
