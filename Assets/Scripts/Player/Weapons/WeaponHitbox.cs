using UnityEngine;
using System.Collections.Generic;

public class WeaponHitbox : MonoBehaviour
{
    public float damage = 1f;

    private readonly HashSet<EnemyAgent> alreadyHitEnemies = new HashSet<EnemyAgent>();

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void EnableHitbox(float damageAmount)
    {
        damage = damageAmount;
        alreadyHitEnemies.Clear();
        gameObject.SetActive(true);
    }

    public void DisableHitbox()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyAgent enemy = other.GetComponentInParent<EnemyAgent>();
        if (enemy == null || enemy.IsDead())
        {
            return;
        }

        if (alreadyHitEnemies.Contains(enemy))
        {
            return;
        }

        alreadyHitEnemies.Add(enemy);
        enemy.TakeDamage(damage);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHitEnemySfx();
        }
    }
}
