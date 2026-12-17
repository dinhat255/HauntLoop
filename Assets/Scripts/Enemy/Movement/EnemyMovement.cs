using UnityEngine;

[DisallowMultipleComponent]
public abstract class EnemyMovement : MonoBehaviour
{
    public abstract Vector2 Direction(Vector2 offset, float range);
}
