using UnityEngine;

// Crosshair at the aimed position. With auto aim it marks the target instead.
public class Crosshair : MonoBehaviour
{
    private const int CrossGap = 3;
    private const int FrameGap = 11;
    private const int AttackGap = 2;

    private static readonly Vector2[] ArmDirections = { Vector2.left, Vector2.right, Vector2.up, Vector2.down },
        CornerDirections = { new(-1, 1), new(1, 1), new(-1, -1), new(1, -1) };

    [SerializeField] private WeaponHolder weaponHolder;
    [SerializeField] private GameObject cross;
    [SerializeField] private GameObject targetFrame;
    [Tooltip("Left, right, up, down")]
    [SerializeField] private RectTransform[] arms;
    [Tooltip("Top left, top right, bottom left, bottom right")]
    [SerializeField] private RectTransform[] corners;

    private Canvas canvas;

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
    }

    private void OnEnable()
    {
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }

    private void LateUpdate()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform.parent, weaponHolder.GetAimScreenPoint(), canvas.worldCamera, out Vector2 point);
        ((RectTransform)transform).anchoredPosition = new Vector2(Mathf.Floor(point.x), Mathf.Ceil(point.y));
        bool hasTarget = weaponHolder.AutoAimTarget;
        cross.SetActive(!hasTarget);
        targetFrame.SetActive(hasTarget);
        int gap = weaponHolder.IsAttacking ? AttackGap : 0;
        SetGap(arms, ArmDirections, CrossGap + gap);
        SetGap(corners, CornerDirections, FrameGap + gap);
    }

    private static void SetGap(RectTransform[] parts, Vector2[] directions, int gap)
    {
        for (int i = 0; i < parts.Length; i++) parts[i].anchoredPosition = directions[i] * gap;
    }
}
