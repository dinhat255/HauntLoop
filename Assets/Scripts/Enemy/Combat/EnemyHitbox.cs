using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    private const string PlayerTag = "Player";

    public float damage;
    private bool landed;

    private void OnEnable() => landed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (landed || !other.CompareTag(PlayerTag))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            landed = true;
            playerHealth.TakeDamage(damage);
        }
    }
}
