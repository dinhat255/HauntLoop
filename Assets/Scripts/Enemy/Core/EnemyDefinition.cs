using UnityEngine;

[CreateAssetMenu(menuName = "HauntLoop/Enemy Definition")]
public sealed class EnemyDefinition : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField, Min(1)] private float health = 40;
    [SerializeField, Min(.1f)] private float speed = 3;
    [SerializeField, Min(0)] private float damage = 10;
    [SerializeField, Min(.1f)] private float cooldown = 2;
    [SerializeField, Min(.1f)] private float range = 1;
    [SerializeField, Min(0)] private int gems = 4;
    [SerializeField] private string moveClip;
    [SerializeField] private string attackClip;
    public string Id => id;
    public float Health => health;
    public float Speed => speed;
    public float Damage => damage;
    public float Cooldown => cooldown;
    public float Range => range;
    public int Gems => gems;
    public string MoveClip => moveClip;
    public string AttackClip => attackClip;
}
