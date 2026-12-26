using UnityEngine;

public static class PixelGrid
{
    public const int PixelsPerUnit = 16;
    // Base resolution. It scales to 720p, 1080p, 1440p and 4K without uneven pixels.
    public const int ViewWidth = 640;
    public const int ViewHeight = 360;
    // Height of the pivot above the feet of a character, in pixels.
    public const int FeetOffset = 11;

    public static float Snap(float units)
    {
        return Mathf.Round(units * PixelsPerUnit) / PixelsPerUnit;
    }

    public static Vector3 ToUnits(float x, float y)
    {
        return new Vector3(x, y) / PixelsPerUnit;
    }
}
