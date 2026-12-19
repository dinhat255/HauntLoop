using UnityEngine;
using System.Collections.Generic;

public class WeaponHitbox : MonoBehaviour
{
    public float damage = 1f;

    private readonly HashSet<EnemyAgent> alreadyHitEnemies = new HashSet<EnemyAgent>();
    private PlayerFeedback feedback;

    private void Awake()
    {
        feedback = GetComponentInParent<PlayerFeedback>();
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
        if (!other.TryGetComponent<EnemyAgent>(out var enemy) || enemy.IsDead())
        {
            return;
        }

        if (alreadyHitEnemies.Contains(enemy))
        {
            return;
        }

        alreadyHitEnemies.Add(enemy);
        if (feedback != null) feedback.Hit(other.bounds.center);
        enemy.TakeDamage(damage);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHitEnemySfx();
        }
    }
}
