using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerStats : MonoBehaviour
{
    [Header("Base Data")]
    [SerializeField] private PlayerStatsData baseStats;

    public float MaxHealth { get; private set; }
    public float MoveSpeed { get; private set; }
    public float Damage { get; private set; }
    public float PickupRadius { get; private set; }
    public float AttackCooldown { get; private set; }
    public float HealPerLevel { get; private set; }
    public float DamageMultiplierPerLevel { get; private set; }
    public float SpeedMultiplierPerLevel { get; private set; }
    public float MaxHealthPerLevel => baseStats.maxHealthPerLevel;

    public event Action StatsChanged;

    private void Awake()
    {
        ResetStats();
    }

    public void ResetStats()
    {
        if (baseStats == null)
        {
            Debug.LogError($"{nameof(PlayerStats)} on {name} requires a {nameof(PlayerStatsData)} asset.", this);
            return;
        }

        MaxHealth = baseStats.maxHealth;
        MoveSpeed = baseStats.moveSpeed;
        Damage = baseStats.damage;
        PickupRadius = baseStats.pickupRadius;
        AttackCooldown = baseStats.attackCooldown;
        HealPerLevel = baseStats.healPerLevel;
        DamageMultiplierPerLevel = baseStats.damageMultiplierPerLevel;
        SpeedMultiplierPerLevel = baseStats.speedMultiplierPerLevel;

        StatsChanged?.Invoke();
    }

    public void AddMaxHealth(float amount)
    {
        MaxHealth += amount;
        StatsChanged?.Invoke();
    }

    public void AddMoveSpeedMultiplier(float multiplier)
    {
        MoveSpeed *= multiplier;
        StatsChanged?.Invoke();
    }

    public void AddDamageMultiplier(float multiplier)
    {
        Damage *= multiplier;
        StatsChanged?.Invoke();
    }

    public void AddPickupRadius(float amount)
    {
        PickupRadius += amount;
        StatsChanged?.Invoke();
    }

    public void AddAttackCooldown(float amount)
    {
        AttackCooldown = Mathf.Max(0f, AttackCooldown + amount);
        StatsChanged?.Invoke();
    }
}
