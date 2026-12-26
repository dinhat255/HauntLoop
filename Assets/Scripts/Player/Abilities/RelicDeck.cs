using System.Collections.Generic;
using UnityEngine;

// Draws three relics per chest. A picked relic is not offered again.
public class RelicDeck
{
    private readonly List<Ability> remaining;

    public RelicDeck(Ability[] relics)
    {
        remaining = new List<Ability>(relics);
    }

    // Every waiting chest needs one relic.
    public bool HasEnough(int pendingRelics)
    {
        return remaining.Count - pendingRelics >= AbilityDeck.CardCount;
    }

    public Ability GetCard(int slot)
    {
        return remaining[slot];
    }

    // The first relics of the list are the cards.
    public void DrawCards()
    {
        for (int i = 0; i < AbilityDeck.CardCount; i++)
        {
            int j = Random.Range(i, remaining.Count);
            (remaining[i], remaining[j]) = (remaining[j], remaining[i]);
        }
    }

    public void Remove(int slot)
    {
        remaining.RemoveAt(slot);
    }
}
