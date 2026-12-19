using System;
using System.Collections.Generic;

// Grid coordinates match the walls and the six existing light sources in GamePlayScene.
internal static class MoonlitLayout
{
    internal const int DefaultSeed = 3110;
    internal const int DefaultDensity = 42;
    internal const int DefaultSpacing = 2;

    // Centre lines are hand placed. The paint pass only derives the verge tiles.
    private static readonly (int x, int y)[][] Paths =
    {
        new[] { (-15, -3), (-9, -2), (-5, 0), (-2, 0), (3, -2), (7, -1),
            (12, 2), (16, 2), (21, 0), (26, -1) },
        new[] { (6, 14), (6, 9), (4, 6), (4, 3), (6, 0), (6, -4),
            (4, -7), (4, -10), (6, -15) }
    };

    internal static Dictionary<(int x, int y), string> Ground(int seed)
    {
        // Sample corners shared by adjacent cells. A diagonal verge connects
        // two neighbours without introducing a staircase of square tiles.
        var trail = new HashSet<(int, int)>();
        for (int y = -14; y <= 14; y++)
        for (int x = -14; x <= 26; x++)
        {
            foreach (var path in Paths)
            {
                for (int i = 1; i < path.Length; i++)
                {
                    var a = path[i - 1];
                    var b = path[i];
                    double dx = b.x - a.x;
                    double dy = b.y - a.y;
                    double projection = ((x - a.x) * dx + (y - a.y) * dy) / (dx * dx + dy * dy);
                    double t = Math.Min(1, Math.Max(0, projection));
                    double u = x - a.x - t * dx;
                    double v = y - a.y - t * dy;
                    double width = 1.3 + 0.22 * Math.Sin(x * .8 + y * .43);
                    if (u * u + v * v < width * width) trail.Add((x, y));
                }
            }
        }

        var random = new Random(seed);
        var tiles = new Dictionary<(int, int), string>();
        for (int y = -14; y < 14; y++)
        for (int x = -14; x < 26; x++)
        {
            int corners = 0;
            if (trail.Contains((x, y + 1))) corners |= 1;
            if (trail.Contains((x + 1, y + 1))) corners |= 2;
            if (trail.Contains((x + 1, y))) corners |= 4;
            if (trail.Contains((x, y))) corners |= 8;
            int roll = random.Next(100);
            if (corners == 0)
                tiles[(x, y)] = roll < 7 ? "Clover" : roll < 25 ? "Fern" : "Moss";
            else if (corners == 15)
                tiles[(x, y)] = roll < 31 ? "Pebbles" : "Track";
            else
                tiles[(x, y)] = "Trail" + corners;
        }
        return tiles;
    }

    internal static Dictionary<(int x, int y), string> Scenery(int seed, int density, int spacing)
    {
        var props = new Dictionary<(int, int), string>();
        for (int x = -11; x <= 23; x++)
        {
            if (Math.Abs(x - 6) > 1) props[(x, 10)] = "fence";
            if (Math.Abs(x - 4) > 1) props[(x, -12)] = "fence";
        }
        props[(6, 10)] = "gate";
        props[(4, -12)] = "gate";
        for (int y = -11; y <= 9; y++)
        {
            props[(-12, y)] = "rail";
            props[(24, y)] = "rail";
        }

        foreach (var lamp in new[] { (-10, 8), (8, 8), (22, 6), (0, -3), (21, -6), (8, -10) })
            props[lamp] = "lamp";

        foreach (var (x, y) in new[] { (-8, 8), (-3, 9), (12, 8), (20, 7), (22, -8),
                                       (14, -10), (-6, -10), (-10, -6) })
        {
            props[(x, y)] = "stone";
        }
        props[(-9, 7)] = "stone";
        props[(-7, 8)] = "petal";
        props[(13, 8)] = "stone";
        props[(12, 7)] = "MoonGrass";
        props[(21, -9)] = "petal";
        props[(15, -9)] = "stone";
        props[(13, -10)] = "shroom";
        props[(-9, -6)] = "petal";

        foreach (var (x, y) in new[] { (-10, 5), (-5, 9), (1, 9), (17, 9),
                                       (22, 4), (22, -4), (17, -10), (-2, -10), (-10, -9) })
        {
            props[(x, y)] = y % 2 == 0 ? "WitchPine" : "Grove";
        }
        props[(-9, 4)] = "shroom";
        props[(17, 8)] = "petal";
        props[(22, 3)] = "MoonGrass";
        props[(-3, -11)] = "shroom";

        var random = new Random(seed);
        var accents = new[] { "shroom", "petal", "MoonGrass", "MoonGrass" };
        for (int y = -14; y <= 13; y++)
        for (int x = -14; x <= 25; x++)
        {
            if (props.ContainsKey((x, y))) continue;
            if (x < -11 || x > 23 || y > 10 || y < -12)
            {
                if (Math.Abs(x - 6) <= 1 && y == 11) continue;
                if (Math.Abs(x - 4) <= 1 && y == -13) continue;
                int roll = random.Next(100);
                if (roll < 43) props[(x, y)] = "WitchPine";
                else if (roll < 68) props[(x, y)] = "Grove";
                else if (roll < 92) props[(x, y)] = "MoonGrass";
                continue;
            }
            // No scattered props across the combat lanes or the original spawn.
            if (x > -9 && x < 21 && y > -9 && y < 7) continue;
            if (Math.Abs(x + 9) < 3 && Math.Abs(y) < 3) continue;
            if (random.Next(100) >= density) continue;
            if (IsClear(props, x, y, spacing))
            {
                props[(x, y)] = accents[random.Next(accents.Length)];
            }
        }
        return props;
    }

    private static bool IsClear(Dictionary<(int, int), string> props, int x, int y, int spacing)
    {
        for (int dx = 1 - spacing; dx < spacing; dx++)
        for (int dy = 1 - spacing; dy < spacing; dy++)
        {
            if (dx * dx + dy * dy < spacing * spacing && props.ContainsKey((x + dx, y + dy)))
                return false;
        }
        return true;
    }
}
