using System.Collections.Generic;
using UnityEngine;

// Enemies killed by an explosion explode too.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Chain")]
public class ChainFusion : Fusion
{
    private struct PendingKill
    {
        public float Time;
        public KillInfo Kill;
    }

    [Header("Chain")]
    [SerializeField] private float delay = 0.11f;
    [Tooltip("Damage multiplier of every following explosion")]
    [SerializeField, Range(0, 1)] private float damageMultiplier = 0.85f;
    [SerializeField] private int maxExplosions = 24;

    private readonly List<PendingKill> pendingKills = new List<PendingKill>();

    public override void OnExplosionKill(KillInfo kill)
    {
        if (pendingKills.Count >= maxExplosions) return;
        var weakerKill = new KillInfo(kill.Position, kill.Damage * damageMultiplier, false);
        pendingKills.Add(new PendingKill { Time = Time.time + delay, Kill = weakerKill });
    }

    public override void OnTick(float dt)
    {
        // New kills are added at the end of the list during this loop.
        for (int i = pendingKills.Count - 1; i >= 0; i--)
        {
            if (pendingKills[i].Time > Time.time) continue;
            var kill = pendingKills[i].Kill;
            pendingKills.RemoveAt(i);
            NotifyTriggered();
            Context.Abilities.OnKill(kill);
        }
    }

    public override void OnStop()
    {
        pendingKills.Clear();
    }
}
