using System;
using UnityEngine;

// Stronger ability that needs two other abilities at the required level.
public abstract class Fusion : Ability
{
    public const int RequiredLevel = 2;

    [Header("Required abilities")]
    public Ability first;
    public Ability second;

    public Ability GetPartner(Ability ability)
    {
        if (ability == first) return second;
        if (ability == second) return first;
        return null;
    }

    public bool IsReady(Func<Ability, int> getLevel)
    {
        return getLevel(this) == 0 && getLevel(first) >= RequiredLevel && getLevel(second) >= RequiredLevel;
    }
}
