using UnityEngine;

// Scrolling list of heroes. The list wraps around.
public class HeroCarousel
{
    // Distance between two heroes in pixels.
    public const int Spacing = 120;
    private const float SlideSpeed = 13;
    // How far a swipe keeps sliding, in seconds.
    private const float FlickTime = 0.16f;
    private const float ShakeTime = 0.3f;

    private readonly HeroData[] heroes;
    // Current position. It is between two slots while the list slides.
    private float position;
    private float shakeTimer;
    private bool isDragging;

    public int SelectedSlot { get; private set; }
    public HeroData SelectedHero => GetHero(SelectedSlot);

    public HeroCarousel(HeroData[] heroes)
    {
        this.heroes = heroes;
    }

    public void Reset(HeroData hero)
    {
        SelectedSlot = Mathf.Max(0, System.Array.IndexOf(heroes, hero));
        position = SelectedSlot;
        shakeTimer = 0;
        isDragging = false;
    }

    public HeroData GetHero(int slot)
    {
        return heroes[(int)Mathf.Repeat(slot, heroes.Length)];
    }

    // Distance from the center in pixels.
    public int GetOffset(int slot)
    {
        int offset = Mathf.RoundToInt((slot - position) * Spacing);
        return slot == SelectedSlot ? offset + GetShakeOffset() : offset;
    }

    // 1 in the center, 0 when one slot away.
    public float GetCenterFactor(int slot)
    {
        return 1 - Mathf.Min(1, Mathf.Abs(slot - position));
    }

    public void Move(int slots)
    {
        SelectedSlot += slots;
    }

    public void Drag(float pixels)
    {
        isDragging = true;
        position -= pixels / Spacing;
        SelectedSlot = Mathf.RoundToInt(position);
    }

    public void Release(float pixelsPerSecond)
    {
        isDragging = false;
        SelectedSlot = Mathf.RoundToInt(position - pixelsPerSecond * FlickTime / Spacing);
    }

    // Shakes the hero when it is not playable.
    public void Shake()
    {
        shakeTimer = ShakeTime;
    }

    public void Tick(float dt)
    {
        shakeTimer = Mathf.Max(0, shakeTimer - dt);
        if (isDragging) return;
        position = Mathf.Lerp(position, SelectedSlot, 1 - Mathf.Exp(-SlideSpeed * dt));
        if (Mathf.Abs(SelectedSlot - position) < 0.004f) position = SelectedSlot;
    }

    private int GetShakeOffset()
    {
        if (shakeTimer <= 0) return 0;
        return Mathf.FloorToInt(shakeTimer / 0.05f) % 2 == 0 ? -3 : 3;
    }
}
