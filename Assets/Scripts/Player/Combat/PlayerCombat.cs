using UnityEngine;
using System;

[RequireComponent(typeof(PlayerStats))]
public class PlayerCombat : MonoBehaviour
{
    private const string ExperienceTag = "Experience";

    [Header("EXP & Level")]
    public int currentLevel = 1;
    public int expToNextLevel = 100;

    private int currentEXP = 0;
    public int totalEXP = 0;

    public float CurrentDamage => playerStats.Damage;
    public int CurrentEXP => currentEXP;
    public int ExpToNextLevel => expToNextLevel;

    private PlayerStats playerStats;
    private PlayerHealth playerHealth;

    public event Action StatsChanged;

    private void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        playerHealth = GetComponent<PlayerHealth>();

        StatsChanged?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(ExperienceTag)) return;

        ExpGemPickup pickup = other.GetComponent<ExpGemPickup>();
        int amount = pickup != null ? pickup.ExpValue : 1;

        GainExp(amount);

        if (pickup != null)
        {
            pickup.Collect();
        }
        else
        {
            Destroy(other.gameObject);
        }
    }

    private void GainExp(int amount)
    {
        currentEXP += amount;
        totalEXP += amount;

        while (currentEXP >= expToNextLevel)
        {
            currentEXP -= expToNextLevel;
            LevelUp();
        }
        StatsChanged?.Invoke();
    }

    private void LevelUp()
    {
        currentLevel++;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLevelUpSfx();
        }

        if (playerHealth != null)
        {
            playerHealth.Heal(playerStats.HealPerLevel);
        }

        playerStats.AddDamageMultiplier(playerStats.DamageMultiplierPerLevel);
        playerStats.AddMoveSpeedMultiplier(playerStats.SpeedMultiplierPerLevel);
        StatsChanged?.Invoke();
    }

}
