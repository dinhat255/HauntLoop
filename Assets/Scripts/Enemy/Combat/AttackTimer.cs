using UnityEngine;

public enum AttackPhase { Ready, Windup, Active, Recovery }

// Timing of one attack. Every phase lasts at least one physics step.
public class AttackTimer
{
    private float windupTime;
    private float activeTime;
    private float recoveryTime;
    // Time since the current phase started.
    private float phaseTime;

    // Time since the attack started.
    public float Elapsed { get; private set; }
    public AttackPhase Phase { get; private set; }
    // Progress of the current phase from 0 to 1.
    public float Progress => Phase == AttackPhase.Ready ? 0 : Mathf.Clamp01(phaseTime / Mathf.Max(0.001f, PhaseDuration));

    private float PhaseDuration
    {
        get
        {
            switch (Phase)
            {
                case AttackPhase.Windup: return windupTime;
                case AttackPhase.Active: return activeTime;
                case AttackPhase.Recovery: return recoveryTime;
                default: return 0;
            }
        }
    }

    public void Reset()
    {
        Phase = AttackPhase.Ready;
        Elapsed = 0;
        phaseTime = 0;
    }

    public void Begin(float windup, float active, float recovery)
    {
        windupTime = windup;
        activeTime = active;
        recoveryTime = recovery;
        Elapsed = 0;
        phaseTime = 0;
        Phase = AttackPhase.Windup;
    }

    public void Tick(float dt)
    {
        if (Phase == AttackPhase.Ready) return;
        Elapsed += dt;
        phaseTime += dt;
        if (phaseTime < PhaseDuration) return;
        phaseTime -= PhaseDuration;
        if (Phase == AttackPhase.Recovery) Reset();
        else Phase++;
    }
}
