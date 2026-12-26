using UnityEngine;

// Time that keeps running while the game is paused.
// Time.unscaledTime ignores captureFramerate, so recorded test runs need this class.
public static class UnscaledTime
{
    public static float DeltaTime => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
}
