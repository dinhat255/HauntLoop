using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Large text button. The text moves to the right and shows a lantern while it is selected.
public class MenuButton : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    private const int MoveDistance = 3;
    private const float MoveStepTime = 0.022f;
    private const float BlinkTime = 0.12f;
    private const float BlinkInterval = 2.6f;

    [SerializeField] private RectTransform content;
    [SerializeField] private Image lantern;

    private float selectedTime;

    private void OnDisable()
    {
        SetSelected(false);
    }

    private void Update()
    {
        if (!lantern.enabled) return;
        selectedTime += UnscaledTime.DeltaTime;
        content.anchoredPosition = new Vector2(Mathf.Min(MoveDistance, Mathf.FloorToInt(selectedTime / MoveStepTime)), 0);
        bool isBlinking = selectedTime % BlinkInterval > BlinkInterval - BlinkTime;
        lantern.color = isBlinking ? UIColors.TextDisabled : Color.white;
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetSelected(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetSelected(false);
    }

    private void SetSelected(bool isSelected)
    {
        lantern.enabled = isSelected;
        selectedTime = 0;
        content.anchoredPosition = Vector2.zero;
    }
}
