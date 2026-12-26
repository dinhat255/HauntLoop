using UnityEngine;

// Calculates the zoom and the visible area for the current window size.
public readonly struct PixelView
{
    // The view may get this much larger than the base resolution to keep a whole number as zoom.
    private const float MaxExtraView = 1.25f;

    public readonly float Zoom;
    public readonly bool IsWholeZoom;
    // Visible area in pixels. Never smaller than the base resolution.
    public readonly Vector2Int Size;

    public static PixelView Current => new PixelView(Screen.width, Screen.height);
    // Half of the visible area in world units.
    public Vector2 HalfSize => (Vector2)Size / (2 * PixelGrid.PixelsPerUnit);

    public PixelView(int width, int height)
    {
        float fit = Mathf.Min((float)width / PixelGrid.ViewWidth, (float)height / PixelGrid.ViewHeight);
        fit = Mathf.Max(0.25f, fit);
        int wholeZoom = Mathf.FloorToInt(fit);
        IsWholeZoom = wholeZoom > 0 && fit <= wholeZoom * MaxExtraView;
        Zoom = IsWholeZoom ? wholeZoom : fit;
        Size = new Vector2Int(FloorToEven(width / Zoom), FloorToEven(height / Zoom));
    }

    // An even size keeps the center of the view between two pixels.
    private static int FloorToEven(float pixels)
    {
        return Mathf.FloorToInt(pixels / 2 + 0.01f) * 2;
    }
}
