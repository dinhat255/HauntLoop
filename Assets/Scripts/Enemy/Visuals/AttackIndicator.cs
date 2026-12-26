using UnityEngine;

// Shows the warning area or line on the ground before an attack.
public class AttackIndicator : MonoBehaviour
{
    // Width of the line and clock hand sprites in units.
    private const float LineSpriteLength = 2;
    private const float ClockHandLength = 4;

    [SerializeField] private SpriteRenderer area;
    [Tooltip("Only for enemies with a sweep attack")]
    [SerializeField] private SpriteRenderer clockHand;
    [SerializeField] private Color startColor = new Color(0.86f, 0.2f, 0.52f, 0.78f);
    [SerializeField] private Color endColor = new Color(1f, 0.42f, 0.78f);
    [SerializeField] private Color attackColor = new Color(1f, 0.84f, 0.95f);

    private Vector3 center;
    private float angle;

    // The area stays on the ground while the enemy moves.
    private void LateUpdate()
    {
        Vector3 movement = center - area.transform.position;
        area.transform.position = center;
        if (clockHand) clockHand.transform.position += movement;
    }

    public void ShowLine(Sprite sprite, Vector2 aim, float length)
    {
        Show(sprite, (Vector2)transform.position + aim * length * 0.5f, aim);
        area.transform.localScale = new Vector3(length / LineSpriteLength, 1, 1);
    }

    public void ShowArea(Sprite sprite, Vector2 position)
    {
        Show(sprite, position, Vector2.right);
    }

    // The clock hand shows which part of the area is hit.
    public void ShowSweep(Sprite sprite, Vector2 position, Vector2 aim, float radius, float arc)
    {
        Show(sprite, position, aim);
        clockHand.enabled = true;
        clockHand.transform.localScale = new Vector3(radius / ClockHandLength, 1, 1);
        SetSweep(0, arc);
    }

    public void SetSweep(float progress, float arc)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle + arc * (progress - 0.5f));
        Vector3 offset = rotation * Vector3.right * (clockHand.transform.localScale.x * ClockHandLength / 2);
        clockHand.transform.SetPositionAndRotation(center + offset, rotation);
    }

    public void SetProgress(AttackPhase phase, float progress)
    {
        area.color = phase == AttackPhase.Active ? attackColor : Color.Lerp(startColor, endColor, progress);
    }

    public void Hide()
    {
        enabled = false;
        area.enabled = false;
        if (clockHand) clockHand.enabled = false;
    }

    private void Show(Sprite sprite, Vector2 position, Vector2 aim)
    {
        enabled = true;
        center = position;
        angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        area.enabled = true;
        area.sprite = sprite;
        area.transform.localScale = Vector3.one;
        area.transform.SetPositionAndRotation(center, Quaternion.Euler(0, 0, angle));
        SetProgress(AttackPhase.Windup, 0);
    }
}
