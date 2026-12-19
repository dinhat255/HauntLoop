using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Deterministic movement tests, independent of rendering, physics contacts and attack animations.
public static class EnemySteeringChecks
{
    private const float Step = .02f;
    private static readonly Rect Field = new Rect(-20, -15, 40, 30);

    [MenuItem("Tools/HauntLoop/Validate Enemy Steering")]
    public static void Run()
    {
        CheckCrowd();
        CheckFormations();
        ComparePursuit();
        Debug.Log("STEERING PASS");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void CheckCrowd()
    {
        var crowd = new EnemyCrowd(Field, 30, Vector2.zero);
        crowd.BeginStep(Vector2.right * 5, Step);
        Require(crowd.TargetVelocity.magnitude <= 1, "Unbounded lead after teleport");
        Vector2 point = new Vector2(-2, 0);
        crowd.Add(1, point, .7f);
        crowd.Add(2, point, .7f);
        var force = crowd.Separation(1, point, .7f);
        Require(force != Vector2.zero && force == -crowd.Separation(2, point, .7f), "Coincident pair");
        Require(crowd.TryStartAttack(false) && !crowd.TryStartAttack(false), "Simultaneous warnings");
        crowd.BeginStep(Vector2.zero, Step);
        Require(crowd.Separation(1, point, .7f) == Vector2.zero, "Stale neighbor");
        crowd.Add(3, point + Vector2.right * .1f, .7f);
        Require(crowd.Separation(4, point - Vector2.right * .1f, .7f).x < 0, "Cell boundary");
        for (int i = 0; i < 7; i++) crowd.BeginStep(Vector2.zero, Step);
        Require(crowd.TryStartAttack(false), "Warning gate stuck closed");
    }

    private static void CheckFormations()
    {
        var arena = new Rect(-10.4625f, -11.1955f, 33.945f, 20.865f);
        var formation = new SpawnFormation(arena, 10, 15, 30);
        foreach (Vector2 player in new[] { arena.min, arena.max, arena.center,
                     new Vector2(arena.xMin, arena.yMax), new Vector2(arena.xMax, arena.yMin) })
        {
            formation.BeginWave(17);
            formation.ClearOccupants();
            var points = new Vector2[9];
            for (int i = 0; i < points.Length; i++)
            {
                Require(formation.TryChoose(player, Vector2.right * 4, i, .45f, out var point), "Spawn failure");
                float radius = Vector2.Distance(player, point);
                Require(arena.Contains(point) && radius >= 9.999f && radius <= 15.001f, "Unsafe spawn");
                for (int j = 0; j < i; j++)
                    Require(Vector2.Distance(points[j], point) >= 2, "Stacked spawns");
                formation.Avoid(point);
                points[i] = point;
            }
            if (player == arena.center)
                Require(Vector2.Dot(points[0] - player, points[1] - player) < 0, "Pincer lost");
        }
        var blocked = new SpawnFormation(new Rect(-1, -1, 2, 2), 10, 15, 1);
        Require(!blocked.TryChoose(Vector2.zero, Vector2.zero, 0, .5f, out _), "Unsafe fallback");
    }

    private static void ComparePursuit()
    {
        const int count = 30;
        var template = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy/Pumpkin.prefab");
        var definition = template.GetComponent<EnemyAgent>().Definition;
        var crowd = new EnemyCrowd(Field, count, Vector2.zero);
        var agents = new EnemyMovement[count];
        var positions = new Vector2[count];
        var baseline = new Vector2[count];
        try
        {
            for (int i = 0; i < count; i++)
            {
                agents[i] = Object.Instantiate(template.GetComponent<EnemyMovement>());
                agents[i].ResetApproach(i + 1);
                baseline[i] = positions[i] = new Vector2(-4 - i * .42f, 0);
            }
            long startBytes = 0, startTicks = 0;
            for (int tick = 0; tick < 150; tick++)
            {
                if (tick == 10)
                {
                    startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
                    startBytes = GC.GetAllocatedBytesForCurrentThread();
                }
                var target = new Vector2(4 * Step * tick, 0);
                crowd.BeginStep(target, Step);
                for (int i = 0; i < count; i++) crowd.Add(i + 1, positions[i], agents[i].PersonalRadius);
                for (int i = 0; i < count; i++)
                {
                    var movement = agents[i];
                    var avoid = crowd.Separation(i + 1, positions[i], movement.PersonalRadius);
                    Vector2 offset = target - positions[i];
                    var direction = movement.Steer(offset, definition.Range, offset.x < 11.4f,
                        crowd.TargetVelocity, avoid, Step);
                    Require(direction.sqrMagnitude <= 1.001f, "Steering exceeded speed cap");
                    positions[i] += direction * (definition.Speed * Step);
                    baseline[i] += (target - baseline[i]).normalized * (definition.Speed * Step);
                }
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - startBytes;
            long elapsed = System.Diagnostics.Stopwatch.GetTimestamp() - startTicks;
            double microseconds = elapsed * 1e6 / (140 * System.Diagnostics.Stopwatch.Frequency);
            Debug.Log($"STEERING paired simulation, final 140 steps. {microseconds:F1} us/step, {allocated} bytes total");
            float low = 0, high = 0, advance = 0;
            for (int i = 0; i < count; i++)
            {
                low = Mathf.Min(low, positions[i].y);
                high = Mathf.Max(high, positions[i].y);
                advance += positions[i].x + 4 + i * .42f;
            }
            int before = ClosePairs(baseline), after = ClosePairs(positions);
            Debug.Log($"STEERING 30 pursuers, 3s. Width {high - low:F2}, pairs under 0.8 units {before} -> {after}, mean advance {advance/count:F2}");
            Require(low < -1 && high > 1 && after < before / 2 && advance > count * 5, "Failed to break the queue");
        }
        finally
        {
            foreach (var movement in agents)
                if (movement) Object.DestroyImmediate(movement.gameObject);
        }
    }

    private static int ClosePairs(Vector2[] points)
    {
        int pairs = 0;
        for (int i = 0; i < points.Length; i++)
            for (int j = 0; j < i; j++)
                if ((points[i] - points[j]).sqrMagnitude < .64f) pairs++;
        return pairs;
    }
}
