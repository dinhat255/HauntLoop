using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Player Stats Data")]
public class PlayerStatsData : ScriptableObject
{
    [Header("Base Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 1f;
    public float damage = 10f;
    public float pickupRadius = 1f;
    public float attackCooldown = 0f;

    [Header("Level Scaling")]
    public float healPerLevel = 10f;
    public float damageMultiplierPerLevel = 1.03f;
    public float speedMultiplierPerLevel = 1.02f;
    public float maxHealthPerLevel = 50f;
}
