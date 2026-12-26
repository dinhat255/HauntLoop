using System;
using UnityEngine;

// A sprite animation. The sheet has one row of frames, or one row per direction, counterclockwise from the right.
[CreateAssetMenu(menuName = "HauntLoop/Sprite Clip")]
public class SpriteClip : ScriptableObject
{
    [Tooltip("All frames of the first direction, then all frames of the next one")]
    [SerializeField] private Sprite[] frames = { };
    [Tooltip("Milliseconds per frame")]
    [SerializeField] private int[] durations = { };
    [SerializeField, Min(1)] private int directionCount = 1;

    [Header("Attack clips")]
    [Tooltip("First frame of the hit. 0 for all other clips")]
    [SerializeField, Min(0)] private int hitFrame;
    [Tooltip("First frame after the hit")]
    [SerializeField, Min(0)] private int recoveryFrame;

    // In seconds.
    public float Duration { get; private set; }
    public int DirectionCount => directionCount;
    // Width of a frame in units.
    public float Width => frames[0].rect.width / PixelGrid.PixelsPerUnit;
    private float DegreesPerDirection => 360f / directionCount;

    private void OnEnable()
    {
        UpdateDuration();
    }

    private void OnValidate()
    {
        UpdateDuration();
    }

    // Used by the checks in the editor.
    public bool IsComplete()
    {
        if (frames.Length == 0 || frames.Length != directionCount * durations.Length) return false;
        if (!Array.TrueForAll(frames, frame => frame) || !Array.TrueForAll(durations, time => time > 0)) return false;
        if (hitFrame == 0) return recoveryFrame == 0;
        return hitFrame < recoveryFrame && recoveryFrame < durations.Length;
    }

    public int GetDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return (Mathf.RoundToInt(angle / DegreesPerDirection) + directionCount) % directionCount;
    }

    // Keeps the previous direction near a border to avoid flickering.
    public int GetSmoothDirection(Vector2 direction, int previous)
    {
        if (directionCount == 1 || direction == Vector2.zero) return previous;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float turn = Mathf.Abs(Mathf.DeltaAngle(angle, previous * DegreesPerDirection));
        return turn < DegreesPerDirection * 0.62f ? previous : GetDirection(direction);
    }

    // Plays in a loop.
    public Sprite Sample(float seconds, int direction = 0)
    {
        float time = Mathf.Repeat(seconds, Duration) * 1000;
        int frame = 0;
        while (frame < durations.Length - 1 && time >= durations[frame])
        {
            time -= durations[frame];
            frame++;
        }
        return GetFrame(frame, direction);
    }

    // Stops at the last frame.
    public Sprite SampleOnce(float seconds, int direction = 0)
    {
        return Sample(Mathf.Clamp(seconds, 0, Duration - 0.001f), direction);
    }

    // Shows the hit frames during the active phase of the attack.
    public Sprite SampleAttack(AttackTimer timer, int direction = 0)
    {
        if (hitFrame == 0) return SampleOnce(timer.Elapsed, direction);
        int first = 0;
        int end = hitFrame;
        if (timer.Phase == AttackPhase.Active)
        {
            first = hitFrame;
            end = recoveryFrame;
        }
        else if (timer.Phase == AttackPhase.Recovery)
        {
            first = recoveryFrame;
            end = durations.Length;
        }
        int frame = first + Mathf.FloorToInt(timer.Progress * (end - first));
        return GetFrame(Mathf.Min(frame, end - 1), direction);
    }

    private Sprite GetFrame(int frame, int direction)
    {
        return frames[direction % directionCount * durations.Length + frame];
    }

    private void UpdateDuration()
    {
        int milliseconds = 0;
        foreach (int duration in durations) milliseconds += duration;
        Duration = milliseconds * 0.001f;
    }
}
