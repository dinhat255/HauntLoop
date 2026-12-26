using UnityEngine;

public readonly struct AttackInfo
{
    public readonly WeaponData Weapon;
    public readonly Vector2 Origin;
    public readonly Vector2 Aim;
    public readonly float Damage;

    public AttackInfo(WeaponData weapon, Vector2 origin, Vector2 aim, float damage)
    {
        Weapon = weapon;
        Origin = origin;
        Aim = aim;
        Damage = damage;
    }
}

// Raised before the damage is applied, so abilities can change it.
public struct HitInfo
{
    public Enemy Target;
    public float Damage;
    // Enemies below this part of their health die at once.
    public float ExecuteThreshold;
    // In seconds.
    public float SlowDuration;
}

public readonly struct KillInfo
{
    public readonly Vector2 Position;
    public readonly float Damage;
    public readonly bool IsExecuted;

    public KillInfo(Vector2 position, float damage, bool isExecuted)
    {
        Position = position;
        Damage = damage;
        IsExecuted = isExecuted;
    }
}
