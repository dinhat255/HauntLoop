using UnityEngine;

// Killed enemies explode.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Blaze")]
public class BlazeAbility : Ability
{
    [Header("One value per level")]
    [SerializeField] private float[] radius = { 1.75f, 2.3f, 2.3f, 3 };
    [Tooltip("Part of the damage of the killing hit")]
    [SerializeField] private float[] damage = { 0.65f, 0.65f, 1.3f, 1.3f };
    [SerializeField] private SpriteClip explosionClip;

    public override void OnKill(KillInfo kill)
    {
        Explode(explosionClip, LightColors.Fire, kill, GetLevelValue(radius), GetLevelValue(damage));
        NotifyTriggered();
    }
}
