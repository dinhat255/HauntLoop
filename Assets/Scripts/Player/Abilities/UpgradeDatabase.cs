using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Upgrade Database")]
public class UpgradeDatabase : ScriptableObject
{
    [Tooltip("Offered on level up")]
    public Ability[] abilities;
    [Tooltip("Offered on the first level up")]
    public Ability[] startingAbilities;
    [Tooltip("Offered when both required abilities are ready")]
    public Fusion[] fusions;
    [Tooltip("Offered when no ability is left. Needs one per card")]
    public Ability[] bonuses;
    [Tooltip("Offered by chests")]
    public Ability[] relics;
}
