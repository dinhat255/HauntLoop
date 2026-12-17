using System.Collections.Generic;
using UnityEngine;

// Each pooled actor owns reusable renderers. Equal shapes share one point-filtered sprite.
public sealed class AttackMarker
{
    private static readonly Dictionary<(float, float, float), Sprite> Shapes = new();
    private readonly SpriteRenderer source;
    private SpriteRenderer area, hand;
    private float heading;
    private Vector3 lockedCenter;

    public AttackMarker(SpriteRenderer source) => this.source = source;

    private SpriteRenderer Layer(string name, int order)
    {
        var sprite = new GameObject(name).AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(source.transform, false);
        sprite.sharedMaterial = source.sharedMaterial;
        sprite.sortingLayerID = source.sortingLayerID;
        sprite.sortingOrder = order;
        return sprite;
    }

    private static Sprite Shape(DangerZone zone)
    {
        var key = (zone.Inner, zone.Outer, zone.Arc);
        if (Shapes.TryGetValue(key, out var sprite) && sprite) return sprite;
        int radius = Mathf.CeilToInt(zone.Outer * 16);
        int width = 2 * radius + 1;
        var map = new Texture2D(width, width, TextureFormat.RGBA32, false);
        map.filterMode = FilterMode.Point;
        map.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[width * width];
        bool Inside(int x, int y) => zone.Contains(new Vector2(x, y) / 16f, Vector2.right);
        for (int y = -radius; y <= radius; y++)
        for (int x = -radius; x <= radius; x++)
        {
            if (!Inside(x, y)) continue;
            bool edge = !Inside(x + 1, y) || !Inside(x - 1, y) || !Inside(x, y + 1) || !Inside(x, y - 1);
            byte alpha = edge ? (byte)255 : (x + y) % 7 == 0 ? (byte)90 : (byte)48;
            pixels[(y + radius) * width + x + radius] = new Color32(255, 255, 255, alpha);
        }
        map.SetPixels32(pixels);
        map.Apply(false, true);
        sprite = Sprite.Create(map, new Rect(0, 0, width, width), Vector2.one * .5f, 16, 0, SpriteMeshType.FullRect);
        Shapes[key] = sprite;
        return sprite;
    }

    private void Place(Vector2 position, Vector2 aim)
    {
        if (!area) area = Layer("Warning", 0);
        heading = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        lockedCenter = position;
        area.transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, heading));
        area.enabled = true;
        SetProgress(AttackPhase.Warning, 0);
    }

    public void Line(Vector2 aim, float length)
    {
        Place((Vector2)source.transform.position + aim * length * .5f, aim);
        area.sprite = PixelClip.Get("guide").Sample(0);
        area.transform.localScale = new Vector3(length / 2, 1, 1);
    }

    public void Area(DangerZone zone, Vector2 center, Vector2 aim)
    {
        Place(center, zone.Arc >= 360 ? Vector2.right : aim);
        area.transform.localScale = Vector3.one;
        area.sprite = Shape(zone);
        if (zone.Arc < 360)
        {
            if (!hand) hand = Layer("Minute hand", 6);
            hand.sprite = PixelClip.Get("minute").Sample(0);
            hand.transform.localScale = new Vector3(zone.Outer / 4, 1, 1);
            Sweep(0, zone.Arc);
        }
    }

    public void Sweep(float progress, float arc)
    {
        hand.enabled = true;
        var rotation = Quaternion.Euler(0, 0, heading + arc * (progress - .5f));
        var offset = rotation * Vector3.right * (hand.transform.localScale.x * 2);
        hand.transform.SetPositionAndRotation(lockedCenter + offset, rotation);
    }

    public void SetProgress(AttackPhase phase, float progress)
    {
        if (!area || !area.enabled) return;
        area.transform.position = lockedCenter;
        area.color = phase == AttackPhase.Active ? new Color(1, .87f, .4f) :
            Color.Lerp(new Color(1, .22f, .42f, .78f), new Color(1, .65f, .42f), progress);
    }

    public void Anchor()
    {
        if (!area || !area.enabled) return;
        if (hand && hand.enabled) hand.transform.position += lockedCenter - area.transform.position;
        area.transform.position = lockedCenter;
    }

    public void Hide()
    {
        if (area) area.enabled = false;
        if (hand) hand.enabled = false;
    }
}
