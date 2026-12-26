using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStats), typeof(PlayerHealth))]
public class PlayerCombat : MonoBehaviour
{
    private enum ChoiceType { Level, Relic }

    [SerializeField] private UpgradeDatabase upgrades;

    [Header("EXP for the next level")]
    [SerializeField] private int firstLevelExp = 40;
    [Tooltip("Added with every level")]
    [SerializeField] private int expPerLevel = 24;
    [Tooltip("Makes high levels more expensive. Multiplied by the square of the level")]
    [SerializeField] private float expGrowth = 1.2f;

    // Level ups and chests that wait for a card.
    private readonly Queue<ChoiceType> pendingChoices = new Queue<ChoiceType>();
    private PlayerStats playerStats;
    private PlayerHealth playerHealth;
    private AbilityDeck deck;
    private RelicDeck relics;

    public PlayerAbilities Abilities { get; } = new PlayerAbilities();
    public int CurrentLevel { get; private set; } = 1;
    public int CurrentExp { get; private set; }
    public int TotalExp { get; private set; }
    public int ExpToNextLevel { get; private set; }
    public float PickupRadius => playerStats.PickupRadius;
    public int PendingUpgrades => pendingChoices.Count;
    public bool IsChoosingRelic => pendingChoices.Count > 0 && pendingChoices.Peek() == ChoiceType.Relic;

    public event Action StatsChanged;
    public event Action UpgradeOffered;
    public event Action<Ability> UpgradeApplied;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        playerHealth = GetComponent<PlayerHealth>();
        deck = new AbilityDeck(upgrades, Abilities.GetLevel, PlayerLoadout.Hero);
        relics = new RelicDeck(upgrades.relics);
        ExpToNextLevel = GetExpForLevel(CurrentLevel);
    }

    private void OnDestroy()
    {
        Abilities.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // The player has two colliders, so a gem can enter twice.
        if (!other.TryGetComponent<ExpGemPickup>(out var gem) || !gem.isActiveAndEnabled) return;
        GainExp(gem.ExpValue);
        Abilities.OnGemCollected(gem.GemCount);
        gem.Collect();
    }

    // Offers an ability when no relics are left.
    public void AddRelicChoice()
    {
        int pendingRelics = 0;
        foreach (var choice in pendingChoices)
        {
            if (choice == ChoiceType.Relic) pendingRelics++;
        }
        AddChoice(relics.HasEnough(pendingRelics) ? ChoiceType.Relic : ChoiceType.Level);
    }

    public CardData GetCard(int slot)
    {
        var ability = IsChoosingRelic ? relics.GetCard(slot) : deck.GetCard(slot);
        int nextLevel = Abilities.GetLevel(ability) + 1;
        var fusion = deck.FindFusion(ability);
        if (!fusion || Abilities.GetLevel(fusion) > 0) return new CardData(ability, nextLevel);
        var partner = fusion.GetPartner(ability);
        return new CardData(ability, nextLevel, Abilities.GetLevel(partner) > 0 ? partner : null);
    }

    public void ChooseUpgrade(int slot)
    {
        if (pendingChoices.Count == 0 || playerHealth.IsDead) return;
        var ability = GetCard(slot).Ability;
        if (AudioManager.Instance) AudioManager.Instance.PlaySelectSfx(slot);
        Abilities.Add(ability);
        if (IsChoosingRelic) relics.Remove(slot);
        else deck.DrawCards(ability);
        pendingChoices.Dequeue();
        if (IsChoosingRelic) relics.DrawCards();
        UpgradeApplied?.Invoke(ability);
        StatsChanged?.Invoke();
    }

    private void GainExp(int amount)
    {
        CurrentExp += amount;
        TotalExp += amount;
        while (CurrentExp >= ExpToNextLevel)
        {
            CurrentExp -= ExpToNextLevel;
            LevelUp();
        }
        StatsChanged?.Invoke();
    }

    private void LevelUp()
    {
        CurrentLevel++;
        ExpToNextLevel = GetExpForLevel(CurrentLevel);
        if (AudioManager.Instance) AudioManager.Instance.PlayLevelUpSfx();
        AddChoice(ChoiceType.Level);
    }

    private int GetExpForLevel(int level)
    {
        int steps = level - 1;
        return firstLevelExp + steps * expPerLevel + (int)(steps * steps * expGrowth);
    }

    private void AddChoice(ChoiceType choice)
    {
        pendingChoices.Enqueue(choice);
        // The other choices wait until the open page is closed.
        if (pendingChoices.Count > 1) return;
        if (IsChoosingRelic) relics.DrawCards();
        UpgradeOffered?.Invoke();
    }
}
