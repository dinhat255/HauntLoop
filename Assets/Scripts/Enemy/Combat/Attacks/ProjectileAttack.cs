using UnityEngine;

public sealed class ProjectileAttack : EnemyAttack
{
    [SerializeField, Min(.1f)] private float speed = 5;
    [SerializeField, Range(1, 7)] private int count = 1;
    [SerializeField, Range(0, 60)] private float spacing = 22;

    protected override void Telegraph() => Agent.Marker.Line(Aim, Mathf.Min(Agent.Definition.Range, 4));

    protected override void Strike()
    {
        Agent.Marker.Hide();
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * .5f) * spacing;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Aim;
            Agent.Shots.Fire(Origin, dir * speed, Agent.Damage);
        }
    }
}
