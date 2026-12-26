using UnityEngine;

// Layout of the arm sheets. A row has 8 directions from down to up, the arm is one pixel longer in every row.
public static class ArmSpriteInfo
{
    public const int CellSize = 24;
    public const int Directions = 8;
    public const int Rows = 4;
    public const int SpriteCount = Directions * Rows;

    // Angle of the first direction and degrees between two directions.
    private const float LowestAngle = -77;
    private const float AngleStep = 20;
    // Arm length of the first row in pixels.
    private const int ShortestArm = 5;

    // The pivot is at the shoulder.
    public static readonly Vector2 Anchor = new Vector2(12, 13);
    // Position of the shoulder in pixels from the pivot of the hero.
    public static readonly Vector2 Shoulder = new Vector2(5, 1);

    public static int GetIndex(float angle, float length)
    {
        int direction = Mathf.RoundToInt((angle - LowestAngle) / AngleStep);
        int row = Mathf.RoundToInt(length) - ShortestArm;
        return Mathf.Clamp(row, 0, Rows - 1) * Directions + Mathf.Clamp(direction, 0, Directions - 1);
    }

    // Hand position in pixels from the shoulder.
    public static Vector2 GetHandOffset(int index)
    {
        float angle = LowestAngle + index % Directions * AngleStep;
        int length = ShortestArm + index / Directions;
        Vector2 offset = Quaternion.Euler(0, 0, angle) * Vector2.right * length;
        return new Vector2(Mathf.Round(offset.x), Mathf.Round(offset.y));
    }
}
