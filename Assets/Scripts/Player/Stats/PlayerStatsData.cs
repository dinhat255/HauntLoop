using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Player Stats Data")]
public class PlayerStatsData : ScriptableObject
{
    [Header("Base Stats")]
    [Tooltip("In half hearts")]
    public float maxHealth = 10f;
    public float moveSpeed = 4f;
    public float damage = 10f;
    [Tooltip("Light radius in units")]
    public float lightRadius = 7f;
    [Tooltip("Limit for upgrades, so parts of the screen always stay dark")]
    public float maxLightRadius = 9.5f;
    [Tooltip("Distance at which gems fly to the player")]
    public float pickupRadius = 3.5f;
}
