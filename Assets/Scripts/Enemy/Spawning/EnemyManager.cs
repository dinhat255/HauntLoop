using UnityEngine;
using System.Collections.Generic;
using System;

// Gather a shared snapshot before any EnemyAgent makes its movement decision.
[DefaultExecutionOrder(-20)]
public class EnemyManager : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private const float SpawnRampDuration = 90f;

    [Header("Enemy Unlock Waves")]
    public EnemySpawnWave[] spawnWaves;

    [Header("Spawn Settings")]
    public float initialSpawnInterval = 2.0f;
    public float minSpawnInterval = 0.5f;
    public int maxEnemies = 50;
    public float minSpawnRadius = 10f;
    public float maxSpawnRadius = 15f;
    public int poolPrewarmPerEnemyType = 8;
    public int expPoolPrewarmPerType = 24;

    [Header("Wave Flow")]
    public int baseEnemiesPerWave = 12;
    public int enemiesPerWaveIncrement = 4;
    public float nextWaveDelay = 1.0f;

    [Header("Difficulty Scaling")]
    public float healthMultiplierPerWave = 1.15f;
    public float damageMultiplierPerWave = 1.10f;
    public float speedMultiplierPerWave = 1.05f;

    public int currentWave = 1;
    private float spawnTimer = 0f;
    private float gameTimer = 0f;
    [SerializeField] private Rect spawnBounds = new Rect(-10.4625f, -11.1955f, 33.945f, 20.865f);
    public int ActiveEnemyCount => activeAgents.Count;
    private readonly HashSet<EnemyAgent> activeAgents = new HashSet<EnemyAgent>();

    public Transform NearestTarget(Vector2 origin)
    {
        Transform nearest = null;
        float best = float.PositiveInfinity;
        foreach (var agent in activeAgents)
        {
            if (!agent || agent.IsDead()) continue;
            float distance = ((Vector2)agent.transform.position - origin).sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            nearest = agent.transform;
        }
        return nearest;
    }
    private bool spawnPaused = false;
    private bool waveActive = false;
    private int spawnedInWave = 0;
    private int targetEnemiesInWave = 0;
    private float nextWaveTimer = 0f;

    private Transform player;
    private readonly Dictionary<EnemyAgent, int> slots = new();
    private EncounterRoster roster;
    private EnemyProjectiles shots;
    private PlayerHealth victim;
    private EnemyCrowd crowd;
    private SpawnFormation formation;
    private int spawnSequence;
    private EnemyAgent boss;
    private Action<EnemyAgent> returnAgent;
    private Action<GameObject, Vector3, Transform> spawnGem;
    public event Action<EnemyAgent> BossChanged;
    public EnemyAgent Boss => boss;
    private EnemyPool enemyPool;
    private ExpGemPool expGemPool;

    public event Action<int> WaveChanged;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag(PlayerTag)?.transform;
        enemyPool = new EnemyPool();
        expGemPool = new ExpGemPool();

        if (player == null)
        {
            enabled = false;
            return;
        }

        returnAgent = ReturnEnemyToPool;
        spawnGem = expGemPool.Spawn;
        victim = player.GetComponent<PlayerHealth>();
        roster = new EncounterRoster(spawnWaves);
        crowd = new EnemyCrowd(spawnBounds, maxEnemies, player.position);
        formation = new SpawnFormation(spawnBounds, minSpawnRadius, maxSpawnRadius, maxEnemies);
        shots = new EnemyProjectiles(transform, player.GetComponent<SpriteRenderer>().sharedMaterial, victim);
        InitializePools();
        BeginWave(currentWave);
    }

    private void FixedUpdate()
    {
        if (!player || crowd == null) return;
        crowd.BeginStep(player.position, Time.fixedDeltaTime);
        foreach (var enemy in activeAgents)
            if (enemy && !enemy.IsDead()) enemy.Brain.RegisterPosition(enemy.transform.position);
    }

    private void Update()
    {
        if (player == null || Time.timeScale == 0f)
        {
            return;
        }

        gameTimer += Time.deltaTime;
        spawnTimer -= Time.deltaTime;

        shots.Tick(Time.deltaTime);

        if (!waveActive)
        {
            HandleNextWaveCountdown();
            return;
        }

        if (IsCurrentWaveCompleted())
        {
            EndCurrentWave();
            return;
        }

        if (spawnTimer > 0f)
        {
            return;
        }

        if (spawnPaused)
        {
            return;
        }

        if (spawnedInWave >= targetEnemiesInWave)
        {
            return;
        }

        if (activeAgents.Count >= maxEnemies) return;
        if (SpawnEnemy())
        {
            spawnTimer = boss && spawnedInWave == 0 ? 6f : CalculateSpawnInterval();
            spawnedInWave++;
        }
        else spawnTimer = .1f;
    }

    private void HandleNextWaveCountdown()
    {
        if (nextWaveTimer > 0f)
        {
            nextWaveTimer -= Time.deltaTime;
            return;
        }

        BeginWave(currentWave);
    }

    private bool SpawnEnemy()
    {
        if (boss && activeAgents.Count >= 3) return false;
        int index = roster.Pick(currentWave, spawnedInWave, gameTimer, boss, UnityEngine.Random.value);
        if (index < 0) return false;
        formation.ClearOccupants();
        foreach (var agent in activeAgents)
            if (agent) formation.Avoid(agent.transform.position);
        if (!formation.TryChoose(player.position, crowd.TargetVelocity, spawnedInWave,
                UnityEngine.Random.value, out Vector2 spawn)) return false;
        GameObject prefab = spawnWaves[index].enemyPrefab;
        EnemyAgent enemy = enemyPool.Rent(prefab);
        if (!enemy) return false;
        enemy.transform.SetPositionAndRotation(spawn, Quaternion.identity);
        float healthScale = Mathf.Pow(healthMultiplierPerWave, currentWave - 1);
        float damageScale = Mathf.Pow(damageMultiplierPerWave, currentWave - 1);
        float speedScale = Mathf.Pow(speedMultiplierPerWave, currentWave - 1);

        enemy.ConfigureForSpawn(victim, healthScale, damageScale, speedScale, spawnBounds,
            shots, returnAgent, spawnGem, crowd, ++spawnSequence);
        activeAgents.Add(enemy);
        slots.Add(enemy, index);
        roster.Spawned(index);
        enemy.gameObject.SetActive(true);
        if (enemy.IsBoss)
        {
            boss = enemy;
            BossChanged?.Invoke(boss);
        }
        return true;
    }

    private float CalculateSpawnInterval()
    {
        return Mathf.Lerp(initialSpawnInterval, minSpawnInterval, gameTimer / SpawnRampDuration);
    }

    private bool IsCurrentWaveCompleted()
    {
        return spawnedInWave >= targetEnemiesInWave && activeAgents.Count == 0;
    }

    private void EndCurrentWave()
    {
        waveActive = false;
        nextWaveTimer = Mathf.Max(0f, nextWaveDelay);
        currentWave++;
    }

    private void BeginWave(int waveNumber)
    {
        formation.BeginWave(UnityEngine.Random.value * 360f);
        waveActive = true;
        spawnedInWave = 0;
        targetEnemiesInWave = Mathf.Max(1, baseEnemiesPerWave + (waveNumber - 1) * enemiesPerWaveIncrement);
        spawnTimer = 0f;
        WaveChanged?.Invoke(waveNumber);
    }

    public void SetSpawnPaused(bool paused)
    {
        spawnPaused = paused;
    }

    private void InitializePools()
    {
        if (spawnWaves == null)
        {
            return;
        }

        HashSet<GameObject> uniquePrefabs = new HashSet<GameObject>();
        foreach (EnemySpawnWave wave in spawnWaves)
        {
            if (wave != null && wave.enemyPrefab != null)
            {
                uniquePrefabs.Add(wave.enemyPrefab);
            }
        }

        foreach (GameObject prefab in uniquePrefabs)
        {
            enemyPool.Prewarm(prefab, prefab.GetComponent<EnemyAgent>().IsBoss ? 1 : poolPrewarmPerEnemyType);
        }

        expGemPool.PrewarmFromEnemies(uniquePrefabs, expPoolPrewarmPerType);
    }

    private void ReturnEnemyToPool(EnemyAgent enemy)
    {
        if (!activeAgents.Remove(enemy)) return;
        if (enemy == null)
        {
            return;
        }

        roster.Returned(slots[enemy]);
        slots.Remove(enemy);
        if (enemy == boss)
        {
            boss = null;
            BossChanged?.Invoke(null);
        }
        enemyPool.Return(enemy);
    }
}
