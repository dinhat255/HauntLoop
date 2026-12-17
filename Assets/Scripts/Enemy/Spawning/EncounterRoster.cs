using System;
using UnityEngine;

[Serializable]
public class EnemySpawnWave
{
    public GameObject enemyPrefab;
    public float timeToStartSpawning;
    [Min(1)] public int firstWave = 1;
    [Min(0)] public int lastWave;
    [Min(1)] public int weight = 1;
    [Min(0)] public int limit;
    public bool openingOnly;
    public bool escort;
}

// Selection is deterministic for a supplied roll. A slot is consumed only by a successful spawn.
public sealed class EncounterRoster
{
    private readonly EnemySpawnWave[] entries;
    private readonly int[] active;
    private readonly bool[] introduced;
    public EncounterRoster(EnemySpawnWave[] entries)
    {
        this.entries = entries;
        active = new int[entries.Length];
        introduced = new bool[entries.Length];
    }

    private bool Eligible(int i, int wave, int spawned, float time, bool bossAlive)
    {
        var row = entries[i];
        return row != null && row.enemyPrefab && time >= row.timeToStartSpawning &&
            wave >= row.firstWave && (row.lastWave == 0 || wave <= row.lastWave) &&
            (!row.openingOnly || spawned == 0) && (row.limit == 0 || active[i] < row.limit) &&
            (!bossAlive || row.escort);
    }

    public int Pick(int wave, int spawned, float time, bool bossAlive, float roll)
    {
        int total = 0, first = -1;
        for (int i = 0; i < entries.Length; i++)
        {
            if (!Eligible(i, wave, spawned, time, bossAlive)) continue;
            if (entries[i].openingOnly) return i;
            if (!introduced[i] && first < 0) first = i;
            total += entries[i].weight;
        }
        if (first >= 0) return first;
        int ticket = Mathf.FloorToInt(Mathf.Clamp(roll, 0, .999999f) * total);
        for (int i = 0; i < entries.Length; i++)
        {
            if (!Eligible(i, wave, spawned, time, bossAlive)) continue;
            ticket -= entries[i].weight;
            if (ticket < 0) return i;
        }
        return -1;
    }

    public void Spawned(int index) { active[index]++; introduced[index] = true; }
    public void Returned(int index) => active[index]--;
}
