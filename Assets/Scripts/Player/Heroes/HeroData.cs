using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Hero")]
public class HeroData : ScriptableObject
{
    [Header("Hero select")]
    public string heroName;
    [Tooltip("Shown as a silhouette and cannot be played")]
    public bool comingSoon;
    [Tooltip("Idle animation of the select page, 64 x 56 pixels per frame")]
    public Sprite[] idleFrames;

    [Header("Gameplay")]
    public RuntimeAnimatorController animator;
    [Tooltip("Arm that holds the weapon, 24 x 24 pixels. The layout is in ArmSpriteInfo")]
    public Sprite[] armSprites;
    [Tooltip("The first one is the starting weapon")]
    public WeaponData[] weapons;

    public bool CanUse(Ability ability)
    {
        foreach (var weapon in weapons)
        {
            if (ability.IsUsableWith(weapon)) return true;
        }
        return false;
    }
}
