using System;
using UnityEngine;

public enum Stat { Damage, MoveSpeed, AttackSpeed, AttackRange, LightRadius, MaxHearts, Knockback, PickupRadius }

// Current stats of the player: base values plus all changes of this run.
[DisallowMultipleComponent]
public class PlayerStats : MonoBehaviour
{
    // Health is counted in half hearts.
    public const int HealthPerHeart = 2;

    [SerializeField] private PlayerStatsData baseStats;

    private readonly float[] multipliers = new float[Enum.GetValues(typeof(Stat)).Length];
    private int bonusHealth;

    public float this[Stat stat] => multipliers[(int)stat];
    public float MaxHealth => Mathf.Max(HealthPerHeart, baseStats.maxHealth + bonusHealth);
    public float MoveSpeed => baseStats.moveSpeed * this[Stat.MoveSpeed];
    public float Damage => baseStats.damage * this[Stat.Damage];
    public float PickupRadius => baseStats.pickupRadius * this[Stat.PickupRadius];
    public float LightRadius => Mathf.Min(baseStats.maxLightRadius, baseStats.lightRadius * this[Stat.LightRadius]);

    public event Action StatsChanged;

    private void Awake()
    {
        Array.Fill(multipliers, 1f);
    }

    // MaxHearts adds whole hearts. Other stats are percentages, so 0.25 means +25%.
    public void ApplyChange(Stat stat, float amount)
    {
        if (stat == Stat.MaxHearts) bonusHealth += Mathf.RoundToInt(amount * HealthPerHeart);
        else multipliers[(int)stat] *= 1 + amount;
        StatsChanged?.Invoke();
    }
}
