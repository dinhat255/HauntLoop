using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

// Draws three cards per level up. Ready fusions are always offered first.
public class AbilityDeck
{
    public const int CardCount = 3;
    // Chance to offer the second ability of a fusion.
    private const float PartnerChance = 0.5f;

    private readonly Func<Ability, int> getLevel;
    private readonly Ability[] abilities;
    private readonly Ability[] bonuses;
    private readonly Fusion[] fusions;
    private readonly Ability[] cards = new Ability[CardCount];
    private readonly List<Ability> available = new List<Ability>();

    public AbilityDeck(UpgradeDatabase database, Func<Ability, int> getLevel, HeroData hero)
    {
        this.getLevel = getLevel;
        bonuses = database.bonuses;
        abilities = Array.FindAll(database.abilities, hero.CanUse);
        fusions = Array.FindAll(database.fusions, hero.CanUse);
        var startingAbilities = Array.FindAll(database.startingAbilities, hero.CanUse);
        for (int i = 0; i < CardCount; i++) cards[i] = i < startingAbilities.Length ? startingAbilities[i] : bonuses[i];
    }

    public Ability GetCard(int slot)
    {
        return cards[slot];
    }

    public Fusion FindFusion(Ability ability)
    {
        return Array.Find(fusions, fusion => fusion.GetPartner(ability));
    }

    public void DrawCards(Ability lastPicked)
    {
        available.Clear();
        foreach (var ability in abilities)
        {
            if (getLevel(ability) < ability.MaxLevel) available.Add(ability);
        }

        cards[0] = DrawCard(0, lastPicked);
        cards[1] = DrawCard(1, FindNeededPartner(lastPicked));
        cards[2] = DrawCard(2);
        var readyFusion = Array.Find(fusions, fusion => fusion.IsReady(getLevel));
        if (readyFusion) cards[2] = readyFusion;
    }

    private Ability FindNeededPartner(Ability ability)
    {
        var fusion = FindFusion(ability);
        if (!fusion) return null;
        var partner = fusion.GetPartner(ability);
        bool isNeeded = getLevel(partner) < Fusion.RequiredLevel;
        return isNeeded && Random.value < PartnerChance ? partner : null;
    }

    // Draws the given card or a random one. Falls back to a bonus when no card is left.
    private Ability DrawCard(int slot, Ability wanted = null)
    {
        if (available.Count == 0) return bonuses[slot];
        int index = available.IndexOf(wanted);
        if (index < 0) index = Random.Range(0, available.Count);
        var card = available[index];
        available.RemoveAt(index);
        return card;
    }
}
