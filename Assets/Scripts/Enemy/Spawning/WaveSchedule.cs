using System;
using System.Collections.Generic;
using UnityEngine;

// List of stages with their enemies. Used by both Midnight and Endless.
[CreateAssetMenu(menuName = "HauntLoop/Wave Schedule")]
public class WaveSchedule : ScriptableObject
{
    [Serializable]
    public class Stage
    {
        [Tooltip("Start time in seconds")]
        public int startTime;
        [Tooltip("Enemies per wave")]
        public int enemiesPerWave = 1;
        [Tooltip("Seconds between two waves")]
        public float waveInterval = 2;
        [Tooltip("No new enemies above this number")]
        public int maxEnemies = 10;
        [Tooltip("Health multiplier of all enemies in this stage")]
        public float healthMultiplier = 1;
        [Tooltip("Strong enemy that spawns on its own timer")]
        public EnemyData specialEnemy;
        [Tooltip("Health of the first special enemy. It becomes an elite and drops a relic chest. 0 means no elite")]
        public float eliteHealth;
        [Tooltip("Enemies mixed into the waves. The rest are default enemies")]
        public EnemyShare[] otherEnemies = Array.Empty<EnemyShare>();

        public bool HasBoss => specialEnemy && specialEnemy.IsBoss;
    }

    // One of this many spawns is this enemy.
    [Serializable]
    public struct EnemyShare
    {
        public EnemyData enemy;
        [Min(2)] public int every;
    }

    // Multipliers are applied once per night.
    [Serializable]
    public class EndlessSettings
    {
        [Tooltip("Schedule time in seconds where the next night starts")]
        public int restartTime;
        [Tooltip("Maximum number of living enemies")]
        public int maxEnemies;
        public float healthGrowth = 1;
        public float enemyCountGrowth = 1;
        public float speedGrowth = 1;
        public float maxSpeedMultiplier = 1;
        [Tooltip("Added to the damage multiplier every night")]
        public float damageGrowth;

        public float GetHealthMultiplier(int night)
        {
            return Mathf.Pow(healthGrowth, night - 1);
        }
        public float GetDamageMultiplier(int night)
        {
            return 1 + damageGrowth * (night - 1);
        }
        public float GetSpeedMultiplier(int night)
        {
            return Mathf.Min(maxSpeedMultiplier, Mathf.Pow(speedGrowth, night - 1));
        }
        public int GetEnemyCount(int count, int night)
        {
            return Mathf.Min(maxEnemies, Mathf.RoundToInt(count * Mathf.Pow(enemyCountGrowth, night - 1)));
        }
    }

    private static WaveSchedule instance;

    [Tooltip("Enemy used for normal spawns")]
    public EnemyData defaultEnemy;
    [Tooltip("Places obstacles on the map")]
    public bool spawnObstacles = true;
    public EndlessSettings endless;
    [Tooltip("Sorted by start time. The last stage is the boss fight")]
    public Stage[] stages;

    public static WaveSchedule Instance => instance ? instance : instance = Resources.Load<WaveSchedule>("WaveSchedule");
    public int BossTime => stages[^1].startTime;

    public int MaxEnemies
    {
        get
        {
            int max = 0;
            foreach (var stage in stages) max = Mathf.Max(max, stage.maxEnemies);
            return max;
        }
    }

    public HashSet<EnemyData> GetAllEnemies()
    {
        var found = new HashSet<EnemyData> { defaultEnemy };
        foreach (var stage in stages)
        {
            if (stage.specialEnemy) found.Add(stage.specialEnemy);
            foreach (var share in stage.otherEnemies) found.Add(share.enemy);
        }
        return found;
    }

    public int GetStageIndex(float time)
    {
        int i = 0;
        while (i + 1 < stages.Length && time >= stages[i + 1].startTime) i++;
        return i;
    }

    // Uses the spawn count instead of a random number, so every run gets the same mix.
    public EnemyData PickEnemy(Stage stage, int spawnCount)
    {
        foreach (var share in stage.otherEnemies)
            if (spawnCount % share.every == share.every - 1) return share.enemy;
        return defaultEnemy;
    }
}
