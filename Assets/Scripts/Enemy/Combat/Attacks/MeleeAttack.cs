using UnityEngine;

public class MeleeAttack : EnemyAttack
{
    [SerializeField] private EnemyHitbox hitbox;

    public override bool IsConfigured => hitbox && hitbox.GetComponent<Collider2D>();

    protected override void OnAttack()
    {
        hitbox.Damage = Enemy.Damage;
        hitbox.gameObject.SetActive(true);
    }

    protected override void OnAttackEnd()
    {
        hitbox.gameObject.SetActive(false);
    }
}
