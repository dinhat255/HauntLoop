using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Row with an arrow on both sides. The left and right keys change the value while the row is selected.
public class OptionRow : Selectable, ISubmitHandler
{
    private const float ArrowMoveTime = 0.4f;

    [SerializeField] private Button previousArrow;
    [SerializeField] private Button nextArrow;

    private RectTransform previousPosition;
    private RectTransform nextPosition;
    private Vector2 previousStart;
    private Vector2 nextStart;

    // -1 for the previous value, 1 for the next one.
    public event Action<int> Changed;
    public event Action Submitted;

    protected override void Awake()
    {
        base.Awake();
        // Selectables also run in the editor.
        if (!Application.isPlaying) return;
        previousPosition = (RectTransform)previousArrow.transform;
        nextPosition = (RectTransform)nextArrow.transform;
        previousStart = previousPosition.anchoredPosition;
        nextStart = nextPosition.anchoredPosition;
        previousArrow.onClick.AddListener(() => Change(-1));
        nextArrow.onClick.AddListener(() => Change(1));
    }

    // The arrows of the selected row move.
    private void Update()
    {
        if (!Application.isPlaying) return;
        bool isOut = currentSelectionState == SelectionState.Selected && Time.unscaledTime % (ArrowMoveTime * 2) < ArrowMoveTime;
        var offset = isOut ? Vector2.right : Vector2.zero;
        previousPosition.anchoredPosition = previousStart - offset;
        nextPosition.anchoredPosition = nextStart + offset;
    }

    public void ShowArrows(bool isVisible)
    {
        previousArrow.gameObject.SetActive(isVisible);
        nextArrow.gameObject.SetActive(isVisible);
    }

    public override void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Left) Change(-1);
        else if (eventData.moveDir == MoveDirection.Right) Change(1);
        else base.OnMove(eventData);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        Submitted?.Invoke();
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        bool isSelected = state == SelectionState.Selected || state == SelectionState.Pressed;
        Color color = isSelected ? UIColors.Highlight : UIColors.TextMuted;
        SetColor(previousArrow, color);
        SetColor(nextArrow, color);
    }

    private void Change(int step)
    {
        Select();
        Changed?.Invoke(step);
    }

    private static void SetColor(Button arrow, Color color)
    {
        if (!arrow) return;
        var colors = arrow.colors;
        colors.normalColor = color;
        arrow.colors = colors;
    }
}
