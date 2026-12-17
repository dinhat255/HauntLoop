using System.Collections.Generic;
using UnityEngine;

// Scene-owned shots retain a damage snapshot, never the caster.
public sealed class EnemyProjectiles
{
    private sealed class Shot
    {
        public SpriteRenderer Sprite;
        public Vector2 Position, Velocity;
        public float Damage, Remaining;
    }

    private readonly List<Shot> live = new();
    private readonly Stack<Shot> spare = new();
    private readonly Transform parent;
    private readonly Material material;
    private readonly PlayerHealth player;
    private readonly PixelClip orb;

    public EnemyProjectiles(Transform parent, Material material, PlayerHealth player)
    {
        this.parent = parent;
        this.material = material;
        this.player = player;
        orb = PixelClip.Get("spell");
        for (int i = 0; i < 12; i++) spare.Push(Create());
    }

    private Shot Create()
    {
        var sprite = new GameObject("Enemy orb").AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(parent, false);
        sprite.sharedMaterial = material;
        sprite.sortingLayerName = "FX";
        sprite.sortingOrder = 2;
        sprite.enabled = false;
        return new Shot { Sprite = sprite };
    }

    public void Fire(Vector2 position, Vector2 velocity, float damage)
    {
        var shot = spare.Count > 0 ? spare.Pop() : Create();
        shot.Position = position;
        shot.Velocity = velocity;
        shot.Damage = damage;
        shot.Remaining = 3f;
        shot.Sprite.enabled = true;
        shot.Sprite.transform.position = position;
        shot.Sprite.sprite = orb.Sample(0);
        live.Add(shot);
    }

    public void Tick(float dt)
    {
        for (int i = live.Count - 1; i >= 0; i--)
        {
            var shot = live[i];
            shot.Remaining -= dt;
            Vector2 step = shot.Velocity * dt;
            Vector2 delta = (Vector2)player.transform.position - shot.Position;
            float t = Mathf.Clamp01(Vector2.Dot(delta, step) / Mathf.Max(.000001f, step.sqrMagnitude));
            bool hit = (delta - t * step).sqrMagnitude <= .48f * .48f;
            if (hit) player.TakeDamage(shot.Damage);
            if (hit || shot.Remaining <= 0 || player.CurrentHealth <= 0)
            {
                shot.Sprite.enabled = false;
                spare.Push(shot);
                live.RemoveAt(i);
                continue;
            }
            shot.Position += step;
            shot.Sprite.transform.position = shot.Position;
            shot.Sprite.sprite = orb.Sample(3 - shot.Remaining);
        }
    }
}
