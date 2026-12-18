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
    public event Action UpgradeOffered;
    public event Action<Upgrade> UpgradeApplied;
    public int PendingUpgrades { get; private set; }
    public enum Upgrade { Damage, Speed, Health }

    private void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        playerHealth = GetComponent<PlayerHealth>();

        StatsChanged?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.activeInHierarchy || !other.CompareTag(ExperienceTag)) return;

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

        bool wasPending = PendingUpgrades > 0;
        while (expToNextLevel > 0 && currentEXP >= expToNextLevel)
        {
            currentEXP -= expToNextLevel;
            LevelUp();
        }
        StatsChanged?.Invoke();
        if (!wasPending && PendingUpgrades > 0) UpgradeOffered?.Invoke();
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

        PendingUpgrades++;
    }

    public void ChooseUpgrade(Upgrade upgrade)
    {
        if (PendingUpgrades <= 0 || playerHealth.CurrentHealth <= 0) return;
        switch (upgrade)
        {
            case Upgrade.Damage:
                playerStats.AddDamageMultiplier(playerStats.DamageMultiplierPerLevel);
                break;
            case Upgrade.Speed:
                playerStats.AddMoveSpeedMultiplier(playerStats.SpeedMultiplierPerLevel);
                break;
            case Upgrade.Health:
                playerStats.AddMaxHealth(playerStats.MaxHealthPerLevel);
                playerHealth.Heal(playerStats.MaxHealthPerLevel);
                break;
            default: return;
        }
        PendingUpgrades--;
        UpgradeApplied?.Invoke(upgrade);
        StatsChanged?.Invoke();
    }

}
