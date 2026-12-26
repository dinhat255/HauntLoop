using System;
using UnityEngine;

[Serializable]
public struct StatChange
{
    // Card text of each stat, in the order of the enum.
    private static readonly string[] Names = { "damage", "speed", "rate", "reach", "light", "heart", "push", "pickup" };

    public Stat stat;
    [Tooltip("Whole hearts for MaxHearts, otherwise a percentage such as 0.25")]
    public float amount;

    public override string ToString()
    {
        string sign = amount > 0 ? "+" : "-";
        string name = Names[(int)stat];
        float size = Mathf.Abs(amount);
        if (stat != Stat.MaxHearts) return $"{sign}{Mathf.RoundToInt(size * 100)}% {name}";
        return size > 1 ? $"{sign}{size:0} {name}s" : $"{sign}{size:0} {name}";
    }
}
