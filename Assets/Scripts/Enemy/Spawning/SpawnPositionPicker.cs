using System.Collections.Generic;
using UnityEngine;

// Picks spawn positions just outside the camera view.
public class SpawnPositionPicker
{
    // Distance from the edge of the view.
    private const float SpawnMargin = 1.5f;
    private const float SpawnDepth = 2.5f;
    private const float TeleportMargin = 2;
    private const float MinSpacing = 2;
    private const int CandidateCount = 24;

    private readonly List<Vector2> occupiedPositions = new List<Vector2>();
    private Vector2 lastDirection;
    private float waveAngle;

    // Half of the visible area.
    public Vector2 ViewExtent { get; set; }

    // Enemies that are too far away are moved back near the view.
    public bool IsTooFar(Vector2 offset)
    {
        float margin = SpawnMargin + SpawnDepth + TeleportMargin;
        return Mathf.Abs(offset.x) > ViewExtent.x + margin || Mathf.Abs(offset.y) > ViewExtent.y + margin;
    }

    public void BeginWave(float angle)
    {
        waveAngle = angle;
        lastDirection = Vector2.zero;
    }

    public void ClearOccupied()
    {
        occupiedPositions.Clear();
    }

    public void AddOccupied(Vector2 position)
    {
        occupiedPositions.Add(position);
    }

    // Tries directions all around the player and takes the best one.
    public bool TryPickPosition(Vector2 player, Vector2 velocity, int index, out Vector2 position)
    {
        position = default;
        Vector2 bestDirection = default;
        float bestScore = float.NegativeInfinity;
        float angle = GetPreferredAngle(index, velocity) + Random.Range(-12f, 12f);
        float depth = Random.Range(0, SpawnDepth);
        for (int i = 0; i < CandidateCount; i++)
        {
            float angleOffset = i * (360f / CandidateCount);
            Vector2 direction = Quaternion.Euler(0, 0, angle + angleOffset) * Vector2.right;
            Vector2 candidate = player + direction * (GetDistanceToEdge(direction) + depth);
            float freeSpace = GetFreeSpace(candidate);
            if (freeSpace < MinSpacing) continue;

            float alignment = Mathf.Cos(angleOffset * Mathf.Deg2Rad);
            float repeatPenalty = Mathf.Max(0, Vector2.Dot(direction, lastDirection) - 0.55f);
            float score = alignment - repeatPenalty * 2.4f + freeSpace * freeSpace * 0.012f;
            if (score <= bestScore) continue;
            bestScore = score;
            bestDirection = direction;
            position = candidate;
        }
        if (bestDirection == Vector2.zero) return false;
        lastDirection = bestDirection;
        return true;
    }

    // Enemies spawn in groups of three.
    private float GetPreferredAngle(int index, Vector2 velocity)
    {
        int group = index / 3;
        int slot = index % 3;
        float axis = waveAngle + group * 137.5f;
        // While the player moves, two of three groups spawn ahead.
        if (group % 3 > 0 && velocity.sqrMagnitude > 0.5f) axis = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        switch (group % 3)
        {
            case 0: // Both sides, then one from the side.
                return axis + new[] { 0f, 180f, 90f }[slot];
            case 1: // Wide arc with the opposite side free.
                return axis + new[] { -58f, 0f, 58f }[slot];
            default: // Diagonally ahead, then one from behind.
                return axis + new[] { -50f, 50f, 180f }[slot];
        }
    }

    // The view is a rectangle, so the distance depends on the direction.
    private float GetDistanceToEdge(Vector2 direction)
    {
        float distanceX = (ViewExtent.x + SpawnMargin) / Mathf.Max(0.001f, Mathf.Abs(direction.x));
        float distanceY = (ViewExtent.y + SpawnMargin) / Mathf.Max(0.001f, Mathf.Abs(direction.y));
        return Mathf.Min(distanceX, distanceY);
    }

    private float GetFreeSpace(Vector2 position)
    {
        float freeSpace = 5;
        foreach (Vector2 occupied in occupiedPositions) freeSpace = Mathf.Min(freeSpace, Vector2.Distance(position, occupied));
        return freeSpace;
    }
}
