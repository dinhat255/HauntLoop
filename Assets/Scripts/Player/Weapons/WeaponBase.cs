using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    protected Transform Owner { get; private set; }
    protected PlayerStats PlayerStats { get; private set; }
    protected WeaponData Data { get; private set; }

    private float cooldownTimer;
    public virtual bool LocksAim => false;

    public virtual void Initialize(Transform owner, PlayerStats playerStats, WeaponData data)
    {
        Owner = owner;
        PlayerStats = playerStats;
        Data = data;
        cooldownTimer = 0f;
    }

    public virtual void Tick(float deltaTime)
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= deltaTime;
        }
    }

    public bool TryAttack(Vector2 aimDirection)
    {
        if (cooldownTimer > 0f || !CanAttack())
        {
            return false;
        }

        if (!Attack(aimDirection))
        {
            return false;
        }

        cooldownTimer = GetCooldown();
        return true;
    }

    protected virtual bool CanAttack()
    {
        return Owner != null && PlayerStats != null && Data != null;
    }

    protected float GetDamage()
    {
        return PlayerStats.Damage * Data.damageMultiplier;
    }

    protected float GetCooldown()
    {
        return Mathf.Max(0f, Data.cooldown + PlayerStats.AttackCooldown);
    }

    protected abstract bool Attack(Vector2 aimDirection);
}
