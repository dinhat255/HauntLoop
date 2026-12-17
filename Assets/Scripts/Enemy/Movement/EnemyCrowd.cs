using System;
using UnityEngine;

// A single fixed-step snapshot. All agents see the same neighbors regardless of tick order.
public sealed class EnemyCrowd
{
    private const float CellSize = 3f;
    private readonly Vector2 origin;
    private readonly int columns, rows;
    private readonly int[] heads;
    private Member[] members;
    private int count;
    private Vector2 previousTarget;
    private float attackDelay;
    public Vector2 TargetVelocity { get; private set; }

    private struct Member
    {
        public int Id, Next;
        public Vector2 Position;
        public float Radius;
    }

    public EnemyCrowd(Rect bounds, int capacity, Vector2 target)
    {
        origin = bounds.min;
        columns = Mathf.Max(1, Mathf.CeilToInt(bounds.width / CellSize));
        rows = Mathf.Max(1, Mathf.CeilToInt(bounds.height / CellSize));
        heads = new int[columns * rows];
        members = new Member[Mathf.Max(1, capacity)];
        previousTarget = target;
    }

    public void BeginStep(Vector2 target, float deltaTime)
    {
        Array.Clear(heads, 0, heads.Length);
        count = 0;
        attackDelay -= deltaTime;
        Vector2 velocity = Vector2.ClampMagnitude((target - previousTarget) / deltaTime, 6f);
        TargetVelocity = Vector2.Lerp(TargetVelocity, velocity, deltaTime * 7f);
        previousTarget = target;
    }

    // Stagger new warnings only. Never retime a committed attack.
    public bool TryStartAttack(bool boss)
    {
        if (!boss && attackDelay > 0f) return false;
        attackDelay = boss ? .32f : .12f;
        return true;
    }

    private int Column(float x) => Mathf.Clamp(Mathf.FloorToInt((x - origin.x) / CellSize), 0, columns - 1);
    private int Row(float y) => Mathf.Clamp(Mathf.FloorToInt((y - origin.y) / CellSize), 0, rows - 1);

    public void Add(int id, Vector2 position, float radius)
    {
        if (count == members.Length) Array.Resize(ref members, count * 2);
        int cell = Row(position.y) * columns + Column(position.x);
        members[count] = new Member { Id = id, Position = position, Radius = radius, Next = heads[cell] };
        heads[cell] = ++count; // 1-based links, zero marks the end of a bucket.
    }

    public Vector2 Separation(int id, Vector2 position, float radius)
    {
        int x = Column(position.x), y = Row(position.y);
        Vector2 push = Vector2.zero;
        for (int row = Mathf.Max(0, y - 1); row <= Mathf.Min(rows - 1, y + 1); row++)
        for (int col = Mathf.Max(0, x - 1); col <= Mathf.Min(columns - 1, x + 1); col++)
        {
            for (int link = heads[row * columns + col]; link != 0;)
            {
                Member neighbor = members[link - 1];
                link = neighbor.Next;
                if (id == neighbor.Id) continue;
                Vector2 gap = position - neighbor.Position;
                float desired = radius + neighbor.Radius;
                float squared = gap.sqrMagnitude;
                if (squared >= desired * desired) continue;
                if (squared < .000001f)
                {
                    // Opposite directions for a coincident pair, even on a grid boundary.
                    push += id < neighbor.Id ? Vector2.left : Vector2.right;
                    continue;
                }
                float distance = Mathf.Sqrt(squared);
                push += gap * ((1f - distance / desired) / distance);
            }
        }
        return Vector2.ClampMagnitude(push * 2.3f, 1.45f);
    }
}
