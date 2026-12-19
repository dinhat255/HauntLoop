using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Manual Play Mode regression. Run in GamePlayScene after Start. All test actors
// live outside the arena and are removed synchronously before the next physics step.
public static class EnemyPlayChecks
{
    [MenuItem("Tools/HauntLoop/Test Enemy Reuse in Play Mode")]
    public static void Run()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Start GamePlayScene first.");
        var manager = Object.FindFirstObjectByType<EnemyManager>();
        var player = Object.FindFirstObjectByType<PlayerHealth>();
        if (!manager || !player) throw new InvalidOperationException("Start a run before testing.");
        var staging = new GameObject("Temporary test shots");
        try
        {
            var pool = new EnemyPool();
            var shots = new EnemyProjectiles(staging.transform, player.GetComponent<SpriteRenderer>().sharedMaterial, player);
            foreach (var row in manager.spawnWaves) Check(row.enemyPrefab, pool, shots, player);
            Debug.Log($"Enemy reuse PASS. {manager.spawnWaves.Length} prefabs x 100 cycles.");
        }
        finally { Object.Destroy(staging); }
    }

    private static void Check(GameObject prefab, EnemyPool pool, EnemyProjectiles shots, PlayerHealth player)
    {
        var first = pool.Rent(prefab);
        var other = pool.Rent(prefab);
        var area = new Rect(95, 95, 10, 10);
        var deaths = 0;
        void Spawn(EnemyAgent actor)
        {
            actor.transform.position = new Vector3(100, 100);
            actor.ConfigureForSpawn(player, 1, 1, 1, area, shots, pool.Return, null);
            actor.gameObject.SetActive(true);
        }
        void Require(bool valid)
        {
            if (!valid) throw new InvalidOperationException("Recycling failed on " + prefab.name);
        }
        try
        {
            Spawn(other);
            var instance = first;
            for (int i = 0; i < 100; i++)
            {
                if (i > 0) instance = pool.Rent(prefab);
                Require(instance == first && !instance.gameObject.activeSelf);
                Spawn(instance);
                Require(instance.Health == instance.Definition.Health && !instance.Enraged);
                Require(instance.GetComponent<Collider2D>().enabled && instance.Brain.Clock.Phase == AttackPhase.Ready);
                var hit = instance.GetComponentInChildren<EnemyHitbox>(true);
                Require(!hit || !hit.gameObject.activeSelf);
                instance.Died += Count;
                instance.Brain.Tick(Vector2.right * .4f, .02f, true);
                Require(instance.WindingUp);
                if (i % 3 != 0) instance.Brain.Tick(Vector2.one, 1f, true);
                if (i % 3 == 2) instance.Brain.Tick(Vector2.one, 1f, true);
                instance.TakeDamage(instance.MaxHealth);
                instance.TakeDamage(1);
                Require(deaths == i + 1 && !instance.Striking && !instance.WindingUp);
                Require(!hit || !hit.gameObject.activeSelf);
                Require(!instance.GetComponent<Collider2D>().enabled && other.Health == other.MaxHealth);
                instance.Died -= Count;
                pool.Return(instance);
            }
        }
        finally
        {
            Object.Destroy(first.gameObject);
            Object.Destroy(other.gameObject);
        }
        void Count() => deaths++;
    }
}
