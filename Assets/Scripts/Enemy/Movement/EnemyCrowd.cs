using System.Collections.Generic;
using UnityEngine;

// Grid around the player, filled again every physics step. Enemies only compare
// their distance with the enemies in the cells next to them.
public class EnemyCrowd
{
    private struct Member
    {
        public int Id;
        public Vector2 Position;
        public float Radius;
    }

    // At least the distance that two large enemies keep.
    private const float CellSize = 2.5f;
    private const int Columns = 24;
    private const int Rows = 16;
    private const float MaxTargetSpeed = 6;
    // Seconds between the start of two attacks.
    private const float AttackDelay = 0.12f;
    private const float BossAttackDelay = 0.32f;

    private readonly List<Member>[,] cells = new List<Member>[Columns, Rows];
    private Vector2 gridCorner;
    private Vector2 previousTarget;
    private float attackDelay;

    // Smoothed velocity of the player.
    public Vector2 TargetVelocity { get; private set; }

    public EnemyCrowd(Vector2 target)
    {
        previousTarget = target;
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++) cells[x, y] = new List<Member>();
        }
    }

    public void BeginStep(Vector2 target, float dt)
    {
        foreach (var cell in cells) cell.Clear();
        gridCorner = target - new Vector2(Columns, Rows) * CellSize / 2;
        attackDelay -= dt;
        Vector2 velocity = Vector2.ClampMagnitude((target - previousTarget) / dt, MaxTargetSpeed);
        TargetVelocity = Vector2.Lerp(TargetVelocity, velocity, dt * 7);
        previousTarget = target;
    }

    // Limits how many attacks can start at the same time.
    public bool TryStartAttack(bool isBoss)
    {
        if (!isBoss && attackDelay > 0) return false;
        attackDelay = isBoss ? BossAttackDelay : AttackDelay;
        return true;
    }

    public void Add(int id, Vector2 position, float radius)
    {
        Vector2Int cell = GetCell(position);
        cells[cell.x, cell.y].Add(new Member { Id = id, Position = position, Radius = radius });
    }

    // Direction away from all enemies that are too close.
    public Vector2 GetSeparation(int id, Vector2 position, float radius)
    {
        Vector2 push = Vector2.zero;
        Vector2Int cell = GetCell(position);
        for (int x = Mathf.Max(0, cell.x - 1); x <= Mathf.Min(Columns - 1, cell.x + 1); x++)
        {
            for (int y = Mathf.Max(0, cell.y - 1); y <= Mathf.Min(Rows - 1, cell.y + 1); y++)
            {
                foreach (var neighbor in cells[x, y])
                {
                    if (neighbor.Id != id) push += GetPush(id, position, radius, neighbor);
                }
            }
        }
        return Vector2.ClampMagnitude(push * 2.3f, 1.45f);
    }

    // Gets stronger the closer the neighbor is.
    private static Vector2 GetPush(int id, Vector2 position, float radius, Member neighbor)
    {
        Vector2 offset = position - neighbor.Position;
        float minDistance = radius + neighbor.Radius;
        // Most neighbors are far enough away, so check that without a square root.
        if (offset.sqrMagnitude >= minDistance * minDistance) return Vector2.zero;
        float distance = offset.magnitude;
        // Two enemies at the same position are pushed in opposite directions.
        if (distance < 0.001f) return id < neighbor.Id ? Vector2.left : Vector2.right;
        return offset / distance * (1 - distance / minDistance);
    }

    // Enemies outside the grid count to the cells at the edge.
    private Vector2Int GetCell(Vector2 position)
    {
        Vector2Int cell = Vector2Int.FloorToInt((position - gridCorner) / CellSize);
        cell.Clamp(Vector2Int.zero, new Vector2Int(Columns - 1, Rows - 1));
        return cell;
    }
}
