using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Shows the heroes side by side. They can be clicked, dragged and scrolled.
public class HeroCarouselView : MonoBehaviour, IPointerClickHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    // The selected hero stands closer to the camera.
    private const int StepForward = 9;
    private const int FramesPerSecond = 5;

    [SerializeField] private HeroSlot slotPrefab;
    [SerializeField] private RectTransform slotParent;
    [SerializeField] private RectTransform groundLight;

    private readonly List<HeroSlot> slots = new List<HeroSlot>();
    private HeroCarousel carousel;
    private float time;

    public HeroData SelectedHero => carousel.SelectedHero;

    public event Action HeroChanged;

    private void Update()
    {
        time += UnscaledTime.DeltaTime;
        carousel.Tick(UnscaledTime.DeltaTime);
        UpdateSlots();
    }

    public void Show(HeroData hero)
    {
        if (carousel == null) carousel = new HeroCarousel(HeroDatabase.Instance.heroes);
        carousel.Reset(hero);
        UpdateSlots();
    }

    public void Move(int slots)
    {
        carousel.Move(slots);
        HeroChanged?.Invoke();
    }

    public void Shake()
    {
        carousel.Shake();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, eventData.position, eventData.pressEventCamera, out Vector2 point);
        int distance = Mathf.RoundToInt(point.x / HeroCarousel.Spacing);
        if (distance != 0) Move(distance);
    }

    public void OnDrag(PointerEventData eventData)
    {
        int before = carousel.SelectedSlot;
        carousel.Drag(eventData.delta.x / PixelView.Current.Zoom);
        if (carousel.SelectedSlot != before) HeroChanged?.Invoke();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        int before = carousel.SelectedSlot;
        float pixels = eventData.delta.x / PixelView.Current.Zoom;
        carousel.Release(pixels / Mathf.Max(UnscaledTime.DeltaTime, 0.001f));
        if (carousel.SelectedSlot != before) HeroChanged?.Invoke();
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (eventData.scrollDelta.y != 0) Move(eventData.scrollDelta.y > 0 ? -1 : 1);
    }

    // The list wraps around, so the slots are reused while it moves.
    private void UpdateSlots()
    {
        int side = PixelView.Current.Size.x / 2 / HeroCarousel.Spacing + 2;
        int count = side * 2 + 1;
        while (slots.Count < count) slots.Add(Instantiate(slotPrefab, slotParent));
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].gameObject.SetActive(i < count);
            if (i >= count) continue;
            ShowSlot(slots[i], carousel.SelectedSlot - side + i);
        }
    }

    private void ShowSlot(HeroSlot slot, int index)
    {
        bool isSelected = index == carousel.SelectedSlot;
        // Neighbors start at different frames.
        int frame = (int)Mathf.Repeat(time * FramesPerSecond + index, HeroSpriteInfo.IdleFrames);
        slot.Show(carousel.GetHero(index), frame, isSelected);
        int stepForward = Mathf.RoundToInt(StepForward * carousel.GetCenterFactor(index));
        var position = new Vector2(carousel.GetOffset(index), -stepForward);
        ((RectTransform)slot.transform).anchoredPosition = position;
        if (!isSelected) return;
        slot.transform.SetAsLastSibling();
        groundLight.anchoredPosition = position;
    }
}
