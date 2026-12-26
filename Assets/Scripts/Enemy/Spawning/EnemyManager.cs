using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

// Spawns enemies from the wave schedule and keeps track of all living enemies.
// The boss ends a Midnight run. In Endless a new, harder night starts after the boss.
[DefaultExecutionOrder(-20)]
[RequireComponent(typeof(EnemyEffects))]
public class EnemyManager : MonoBehaviour
{
    private const float SpawnRetryDelay = 0.2f;

    [SerializeField] private PlayerHealth player;
    [SerializeField] private GameManager game;
    [SerializeField] private ExpGemPickup gemPrefab;

    [Header("Spawning")]
    [Tooltip("Enemies in the first wave of a run")]
    [SerializeField] private int firstWaveSize = 3;
    [Tooltip("Seconds after the boss arrives until normal enemies spawn again")]
    [SerializeField] private float bossEscortDelay = 6;

    [Header("Created while the scene loads")]
    [SerializeField] private int enemiesPerType = 8;
    [SerializeField] private int gemCount = 24;

    private readonly Dictionary<EnemyData, PrefabPool<Enemy>> enemyPools = new Dictionary<EnemyData, PrefabPool<Enemy>>();
    private readonly List<Enemy> activeEnemies = new List<Enemy>();
    private WaveSchedule schedule;
    private EnemyContext context;
    private EnemyCrowd crowd;
    private SpawnPositionPicker spawnPositions;
    private ExpGemPool gems;

    // Current time in the schedule. Endless moves it back after every boss.
    private float scheduleTime;
    private float spawnTimer;
    private float nextSpecialTime;
    private int stageIndex = -1;
    private int spawnedInStage;
    private int lastSpawnId;
    private int teleportCount;
    private bool isBossFight;
    private bool isEliteReady;

    // Set by the Game Design window to start a run at a later time.
    public static float StartTime { get; set; }

    public Enemy CurrentBoss { get; private set; }
    public Enemy CurrentElite { get; private set; }
    public int KillCount { get; private set; }
    public int Night { get; private set; } = 1;
    public float TimeToBoss => schedule ? schedule.BossTime - scheduleTime : 0;

    public event Action<Enemy> BossChanged;
    // Raised with the position where a relic chest drops.
    public event Action<Vector2> ChestDropped;

    private void Start()
    {
        schedule = WaveSchedule.Instance;
        int maxEnemies = PlayerLoadout.IsEndless ? schedule.endless.maxEnemies : schedule.MaxEnemies;
        crowd = new EnemyCrowd(player.transform.position);
        spawnPositions = new SpawnPositionPicker();
        gems = new ExpGemPool(gemPrefab, player.transform, gemCount);
        context = new EnemyContext { Player = player, Crowd = crowd, Effects = GetComponent<EnemyEffects>() };
        CreateEnemyPools(maxEnemies);
        scheduleTime = StartTime;
        StartStage(schedule.GetStageIndex(scheduleTime));
    }

    private void FixedUpdate()
    {
        crowd.BeginStep(player.transform.position, Time.fixedDeltaTime);
        spawnPositions.ViewExtent = PixelView.Current.HalfSize;
        Enemy distantEnemy = null;
        foreach (var enemy in activeEnemies)
        {
            if (enemy.IsDead) continue;
            enemy.Brain.RegisterPosition(enemy.transform.position);
            Vector2 offset = enemy.transform.position - player.transform.position;
            if (!enemy.Brain.CurrentAttack && spawnPositions.IsTooFar(offset)) distantEnemy = enemy;
        }
        // Move at most one distant enemy per step.
        if (distantEnemy && TryGetSpawnPosition(teleportCount++, out Vector2 position)) distantEnemy.Teleport(position);
    }

    private void Update()
    {
        if (Time.timeScale == 0 || player.IsDead) return;
        scheduleTime += Time.deltaTime;
        spawnTimer -= Time.deltaTime;

        int currentStage = schedule.GetStageIndex(scheduleTime);
        if (stageIndex != currentStage) StartStage(currentStage);
        if (spawnTimer > 0) return;

        var stage = schedule.stages[stageIndex];
        if (!isBossFight && stage.HasBoss) StartBossFight(stage.specialEnemy);
        else SpawnWave(stage);
    }

    public Transform GetNearestEnemy(Vector2 origin)
    {
        Transform nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var enemy in activeEnemies)
        {
            if (enemy.IsDead) continue;
            float distance = ((Vector2)enemy.transform.position - origin).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearestDistance = distance;
            nearest = enemy.transform;
        }
        return nearest;
    }

    private void CreateEnemyPools(int maxEnemies)
    {
        foreach (var data in schedule.GetAllEnemies())
        {
            int count = enemiesPerType;
            if (data.IsBoss) count = 1;
            else if (data == schedule.defaultEnemy) count = maxEnemies;
            enemyPools[data] = new PrefabPool<Enemy>(data.Prefab, count, null, SubscribeToEnemy);
        }
    }

    private void SubscribeToEnemy(Enemy enemy)
    {
        enemy.Died += OnEnemyDied;
        enemy.Disappeared += RemoveEnemy;
    }

    private void StartStage(int index)
    {
        stageIndex = index;
        nextSpecialTime = scheduleTime;
        isEliteReady = schedule.stages[index].eliteHealth > 0;
        spawnedInStage = 0;
        spawnTimer = 0;
        spawnPositions.BeginWave(Random.value * 360f);
    }

    private void SpawnWave(WaveSchedule.Stage stage)
    {
        spawnTimer = stage.waveInterval;
        int waveSize = schedule.endless.GetEnemyCount(stage.enemiesPerWave, Night);
        if (stageIndex == 0 && spawnedInStage == 0) waveSize = firstWaveSize;
        int maxEnemies = schedule.endless.GetEnemyCount(stage.maxEnemies, Night);
        for (int i = 0; i < waveSize && activeEnemies.Count < maxEnemies; i++)
        {
            bool isSpecial = !isBossFight && stage.specialEnemy && scheduleTime >= nextSpecialTime;
            var data = isSpecial ? stage.specialEnemy : schedule.PickEnemy(stage, spawnedInStage);
            var enemy = SpawnEnemy(data);
            if (!enemy) return;
            if (isSpecial) OnSpecialSpawned(enemy, stage.eliteHealth);
            spawnedInStage++;
        }
    }

    // The first special enemy of a stage is an elite.
    private void OnSpecialSpawned(Enemy enemy, float eliteHealth)
    {
        nextSpecialTime = scheduleTime + enemy.Data.SpecialInterval;
        if (!isEliteReady) return;
        isEliteReady = false;
        enemy.MakeElite(eliteHealth * schedule.endless.GetHealthMultiplier(Night));
        CurrentElite = enemy;
    }

    // Removes normal enemies before the boss fight, without EXP or kills.
    private void StartBossFight(EnemyData bossData)
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--) RemoveEnemy(activeEnemies[i]);
        context.Effects.Clear();
        CurrentBoss = SpawnEnemy(bossData);
        isBossFight = CurrentBoss;
        spawnTimer = isBossFight ? bossEscortDelay : SpawnRetryDelay;
        if (isBossFight) BossChanged?.Invoke(CurrentBoss);
    }

    // Returns null when there is no free position.
    private Enemy SpawnEnemy(EnemyData data)
    {
        if (!TryGetSpawnPosition(spawnedInStage, out Vector2 position)) return null;
        var enemy = enemyPools[data].Get(position);
        var endless = schedule.endless;
        float health = schedule.stages[stageIndex].healthMultiplier * endless.GetHealthMultiplier(Night);
        enemy.Initialize(context, ++lastSpawnId, health, endless.GetDamageMultiplier(Night), endless.GetSpeedMultiplier(Night));
        activeEnemies.Add(enemy);
        return enemy;
    }

    private bool TryGetSpawnPosition(int index, out Vector2 position)
    {
        spawnPositions.ViewExtent = PixelView.Current.HalfSize;
        spawnPositions.ClearOccupied();
        foreach (var enemy in activeEnemies) spawnPositions.AddOccupied(enemy.transform.position);
        return spawnPositions.TryPickPosition(player.transform.position, crowd.TargetVelocity, index, out position);
    }

    private void OnEnemyDied(Enemy enemy)
    {
        KillCount++;
        if (enemy.Data.ExpDrop > 0) gems.Spawn(enemy.transform.position, enemy.Data.ExpDrop);
    }

    // Called after the death animation, or when the boss fight starts.
    private void RemoveEnemy(Enemy enemy)
    {
        activeEnemies.Remove(enemy);
        enemyPools[enemy.Data].Release(enemy);
        if (enemy == CurrentElite) CurrentElite = null;
        if (enemy.IsElite && enemy.IsDead) ChestDropped?.Invoke(enemy.transform.position);
        if (enemy == CurrentBoss) OnBossKilled(enemy.transform.position);
    }

    private void OnBossKilled(Vector2 position)
    {
        CurrentBoss = null;
        BossChanged?.Invoke(null);
        if (PlayerLoadout.IsEndless)
        {
            ChestDropped?.Invoke(position);
            StartNextNight();
        }
        else
        {
            game.Win();
        }
    }

    // Endless skips the easy first stages of the next night.
    private void StartNextNight()
    {
        Night++;
        isBossFight = false;
        scheduleTime = schedule.endless.restartTime;
        StartStage(schedule.GetStageIndex(scheduleTime));
    }
}
