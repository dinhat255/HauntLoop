using UnityEngine;

// Layout of the hero sheets. The rows are idle, running, recoil and fade.
public static class HeroSpriteInfo
{
    public const int CellWidth = 64;
    public const int CellHeight = 56;
    public const int IdleFrames = 4;

    // Pivot of every frame in pixels.
    public static readonly Vector2 Anchor = new Vector2(32, 21);

    // Body movement in pixels per frame. The weapon and the arm move with it.
    private static readonly Vector2[] FadeOffsets = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    private static readonly Vector2[] RecoilOffsets = { new Vector2(-1, 0), new Vector2(0, 0) };
    private static readonly Vector2[] RunOffsets =
    {
        new Vector2(1, 0), new Vector2(1, -1), new Vector2(1, 1),
        new Vector2(1, 0), new Vector2(1, -1), new Vector2(1, 1)
    };
    private static readonly Vector2[] IdleOffsets = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0), new Vector2(0, -1) };

    // Unity counts the rows from the bottom.
    private static readonly Vector2[][] Rows = { FadeOffsets, RecoilOffsets, RunOffsets, IdleOffsets };

    public static Vector2 GetBodyOffset(Sprite sprite)
    {
        int row = (int)sprite.rect.y / CellHeight;
        int column = (int)sprite.rect.x / CellWidth;
        return Rows[row][column];
    }
}
