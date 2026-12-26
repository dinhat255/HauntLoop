using UnityEngine;

// More damage to enemies inside the light of the player.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Lantern")]
public class LanternAbility : Ability
{
    [Header("One value per level")]
    [SerializeField] private float[] damage = { 1.15f, 1.3f, 1.45f, 1.6f };

    public override void OnHit(ref HitInfo hit)
    {
        float distance = Vector2.Distance(hit.Target.transform.position, Context.Player.position);
        if (distance < Context.Stats.LightRadius) hit.Damage *= GetLevelValue(damage);
    }
}
