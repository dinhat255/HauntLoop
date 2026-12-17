using UnityEngine;

// Movement is supplied separately. Keep the existing type for serialized prefabs.
public class ContactAttack : EnemyAttack
{
    [SerializeField] private EnemyHitbox hitbox;
    public override bool IsConfigured => hitbox && hitbox.GetComponent<Collider2D>();

    protected override void Strike()
    {
        hitbox.damage = Agent.Damage;
        hitbox.gameObject.SetActive(true);
    }

    protected override void EndContact() => hitbox.gameObject.SetActive(false);
}
