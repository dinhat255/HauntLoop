using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Run in the editor, or with -batchmode -executeMethod EnemyChecks.Run -quit.
public static class EnemyChecks
{
    private const string ManagerPath = "Assets/Prefabs/Enemy/EnemyManager 1.prefab";

    [MenuItem("Tools/HauntLoop/Validate Enemy Roster")]
    public static void Run()
    {
        var manager = AssetDatabase.LoadAssetAtPath<GameObject>(ManagerPath).GetComponent<EnemyManager>();
        Validate(manager);
        CheckClock();
        CheckZones();
        CheckSchedule(manager);
        Debug.Log("Enemy checks PASS. Validated roster, timing, attack geometry and spawn schedule.");
    }

    private static void Require(bool condition, string issue)
    {
        if (!condition) throw new InvalidOperationException("Enemy check failed. " + issue);
    }

    private static void Validate(EnemyManager manager)
    {
        var ids = new HashSet<string>();
        int openings = 0;
        bool fallback = false;
        foreach (var row in manager.spawnWaves)
        {
            Require(row.enemyPrefab, "Missing enemy prefab");
            var actor = row.enemyPrefab.GetComponent<EnemyAgent>();
            string path = AssetDatabase.GetAssetPath(row.enemyPrefab);
            Require(actor && actor.Definition, path + " requires an EnemyDefinition");
            var data = actor.Definition;
            Require(!string.IsNullOrWhiteSpace(data.Id) && ids.Add(data.Id), path + " missing or duplicate ID");
            Require(data.Health > 0 && data.Speed > 0 && data.Cooldown > 0 && data.Range > 0, path + " invalid stats");
            Require(actor.expGem && actor.expGem.GetComponent<ExpGemPickup>(), path + " missing pickup");
            Require(actor.GetComponent<EnemyMovement>() && actor.GetComponent<EnemyPresentation>() &&
                    actor.GetComponent<Collider2D>() && actor.GetComponent<Rigidbody2D>(), path + " missing component");
            bool usable = false;
            CheckClip(data.MoveClip, path);
            if (!string.IsNullOrEmpty(data.AttackClip)) CheckClip(data.AttackClip, path);
            foreach (var attack in actor.GetComponents<EnemyAttack>())
            {
                Require(attack.IsConfigured, path + " invalid " + attack.GetType().Name);
                if (!string.IsNullOrEmpty(attack.Clip)) CheckClip(attack.Clip, path);
                usable |= attack.enabled && !attack.SecondPhaseOnly;
            }
            Require(usable, path + " needs an enabled first-phase attack");
            Require(row.weight > 0 && row.firstWave > 0 && (row.lastWave == 0 || row.lastWave >= row.firstWave),
                path + " invalid spawn settings");
            if (row.openingOnly)
            {
                openings++;
                Require(actor.IsBoss && row.firstWave == row.lastWave, path + " invalid boss slot");
            }
            if (row.firstWave == 1 && row.lastWave == 0 && row.escort && row.limit == 0) fallback = true;
        }
        Require(openings == 1 && fallback, "Expected a single reserved boss and an uncapped escort");
    }

    private static void CheckClip(string id, string path)
    {
        try { Require(PixelClip.Get(id).Duration > 0, path + " empty clip " + id); }
        catch (KeyNotFoundException) { throw new InvalidOperationException(path + " missing clip " + id); }
    }

    private static void CheckClock()
    {
        var timer = new AttackClock();
        timer.Begin(.67f, .19f, .34f);
        timer.Advance(.66f);
        timer.Advance(0);
        Require(timer.Phase == AttackPhase.Warning, "Damage before bell contact");
        timer.Advance(.02f);
        Require(timer.Phase == AttackPhase.Active, "Missed first active tick");
        timer.Advance(.2f);
        Require(timer.Phase == AttackPhase.Recovery, "Late contact");
        timer.Reset();
        Require(timer.Age == 0 && timer.Phase == AttackPhase.Ready, "Interrupted attack leaked");
        timer.Begin(0, 0, 0);
        timer.Advance(1);
        Require(timer.Phase == AttackPhase.Active, "Skipped an instantaneous attack");
        timer.Advance(1);
        timer.Advance(1);
        Require(timer.Phase == AttackPhase.Ready, "Overshoot left attack active");
    }

    private static void CheckZones()
    {
        var ring = new DangerZone(1.2f, 3.2f, 360);
        var forward = Vector2.right;
        Require(!ring.Contains(Vector2.zero, forward) && ring.Contains(Vector2.up * 2, forward) &&
            !ring.Contains(Vector2.up * 4, forward), "Ring boundaries");
        var arc = new DangerZone(0, 3.8f, 210);
        Require(!arc.Contains(Vector2.left, forward), "Escape wedge missing");
        Require(!arc.Contains(forward, forward, .45f) && arc.Contains(forward, forward, .52f, .48f) &&
            !arc.Contains(forward, forward, .9f, .85f), "Hand hit before or after crossing");
    }

    private static void CheckSchedule(EnemyManager manager)
    {
        var rows = manager.spawnWaves;
        var picks = new EncounterRoster(rows);
        Require(picks.Pick(1, 0, 0, false, 0) < 0, "Spawn before unlock");
        int boss = picks.Pick(3, 0, 90, false, .99f);
        Require(boss >= 0 && rows[boss].openingOnly, "Missing reserved opening");
        picks.Spawned(boss);
        int escort = picks.Pick(3, 1, 92, true, 0);
        Require(escort >= 0 && rows[escort].escort, "Invalid escort");
        picks.Returned(boss);
        Require(picks.Pick(3, 2, 95, false, .8f) != boss && picks.Pick(4, 0, 160, false, .8f) != boss,
            "Duplicate boss");
        var limited = new EncounterRoster(new[] { new EnemySpawnWave { enemyPrefab = rows[0].enemyPrefab, limit = 1 } });
        limited.Spawned(0);
        Require(limited.Pick(1, 1, 2, false, 0) == -1, "Spawn cap ignored");
        limited.Returned(0);
        Require(limited.Pick(1, 1, 2, false, .5f) == 0, "Spawn slot leaked");
    }
}
