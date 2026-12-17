using UnityEngine;

// Each group of three uses a different pattern at the normal spawn cadence.
public sealed class SpawnFormation
{
    private const int CandidateCount = 24;
    private readonly Rect bounds;
    private readonly float minimumRadius, maximumRadius;
    private readonly Vector2[] positions;
    private int occupied;
    private float heading;
    private Vector2 lastDirection;

    public SpawnFormation(Rect bounds, float minimumRadius, float maximumRadius, int capacity)
    {
        this.bounds = bounds;
        this.minimumRadius = minimumRadius;
        this.maximumRadius = maximumRadius;
        positions = new Vector2[Mathf.Max(1, capacity)];
    }

    public void BeginWave(float angle)
    {
        heading = angle;
        lastDirection = Vector2.zero;
    }

    public void ClearOccupants() => occupied = 0;

    public void Avoid(Vector2 point)
    {
        if (occupied < positions.Length) positions[occupied++] = point;
    }

    private float PreferredAngle(int index, Vector2 velocity)
    {
        int group = index / 3, slot = index % 3;
        float axis = heading + group * 137.5f;
        switch (group % 3)
        {
            case 0: // Pincer, then pressure from the side.
                return axis + (slot == 1 ? 180f : slot * 45f);
            case 1: // Open fan, leaving the opposite side free.
                return axis + (slot - 1) * 58f;
            default: // Intercept diagonally, then send a trailing pursuer.
                if (velocity.sqrMagnitude > .5f) axis = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                return axis + (slot == 2 ? 180f : slot == 0 ? -50f : 50f);
        }
    }

    public bool TryChoose(Vector2 player, Vector2 velocity, int index, float variation, out Vector2 position)
    {
        position = default;
        float angle = PreferredAngle(index, velocity) + (variation - .5f) * 24f;
        float best = float.NegativeInfinity;
        Vector2 bestDirection = default;
        for (int i = 0; i < CandidateCount; i++)
        {
            float radians = (angle + i * (360f / CandidateCount)) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            // Test the near ring too. Clamping to a wall could spawn on top of the player.
            for (int ring = 0; ring < 2; ring++)
            {
                float radius = ring == 0 ? Mathf.Lerp(minimumRadius, maximumRadius, variation) : minimumRadius;
                Vector2 point = player + direction * radius;
                if (!bounds.Contains(point)) continue;
                float clearance = 25f;
                for (int j = 0; j < occupied; j++)
                    clearance = Mathf.Min(clearance, (point - positions[j]).sqrMagnitude);
                if (clearance < 4f) continue;
                float alignment = Mathf.Cos(i * (2f * Mathf.PI / CandidateCount));
                float repeat = Mathf.Max(0, Vector2.Dot(direction, lastDirection) - .55f);
                float score = alignment - repeat * 2.4f + clearance * .012f - ring * .04f;
                if (score <= best) continue;
                best = score;
                bestDirection = direction;
                position = point;
            }
        }
        if (float.IsNegativeInfinity(best)) return false;
        lastDirection = bestDirection;
        return true;
    }
}
