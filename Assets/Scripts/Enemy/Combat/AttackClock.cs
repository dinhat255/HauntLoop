using System;

public enum AttackPhase { Ready, Warning, Active, Recovery }

// Pure per-instance timing. An active phase always receives at least one physics step.
public sealed class AttackClock
{
    private float warning, active, recovery;
    public float Age { get; private set; }
    public AttackPhase Phase { get; private set; }
    public float Progress => Phase switch
    {
        AttackPhase.Warning => Fraction(Age, warning),
        AttackPhase.Active => Fraction(Age - warning, active),
        AttackPhase.Recovery => Fraction(Age - warning - active, recovery),
        _ => 0
    };

    private static float Fraction(float value, float duration) =>
        duration <= 0 ? 1 : Math.Clamp(value / duration, 0, 1);

    public void Begin(float windup, float contact, float rest)
    {
        warning = Math.Max(0, windup);
        active = Math.Max(0, contact);
        recovery = Math.Max(0, rest);
        Age = 0;
        Phase = AttackPhase.Warning;
    }

    public void Advance(float dt)
    {
        if (dt <= 0 || Phase == AttackPhase.Ready) return;
        Age += dt;
        if (Phase == AttackPhase.Warning && Age >= warning) Phase = AttackPhase.Active;
        else if (Phase == AttackPhase.Active && Age >= warning + active) Phase = AttackPhase.Recovery;
        else if (Phase == AttackPhase.Recovery && Age >= warning + active + recovery) Reset();
    }

    public void Reset()
    {
        Phase = AttackPhase.Ready;
        Age = 0;
    }
}
