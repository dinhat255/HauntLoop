using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// One uGUI mesh for the shared pixel atlas. Coordinates are top-left, in 384 x 216 pixels.
public sealed class MoonlitGraphic : MaskableGraphic, IPointerMoveHandler, IPointerClickHandler, IPointerExitHandler
{
    [Serializable] private class Region { public string id; public int x, y, w, h; }
    [Serializable] private class Node
    {
        public string screen, id, action, hot, value, fill;
        public int x, y;
        public bool desktop;
    }
    [Serializable] private class Layout
    {
        public Region[] frames;
        public Node[] nodes;
        public int[] idle, bob;
    }

    private readonly Dictionary<string, Region> regions = new();
    private readonly Dictionary<string, string> values = new();
    private readonly List<Node> visible = new();
    private readonly List<Node> controls = new();
    private Layout layout;
    private Texture2D atlas;
    private string focus;
    private float hp, xp, bossHealth;
    private bool overtime;
    public void SetBoss(float amount, bool phaseTwo)
    {
        bossHealth = Mathf.Clamp01(amount);
        overtime = phaseTwo;
        SetVerticesDirty();
    }
    private int tick;
    private float elapsed;
    public string ScreenName { get; private set; }
    public event Action<string> Activated;
    public override Texture mainTexture => atlas;

    public void Initialize(Texture2D texture, TextAsset definition)
    {
        atlas = texture;
        layout = JsonUtility.FromJson<Layout>(definition.text);
        foreach (var region in layout.frames) regions.Add(region.id, region);
        SetAllDirty();
    }

    public void Show(string screen)
    {
        ScreenName = screen;
        visible.Clear();
        controls.Clear();
        foreach (var node in layout.nodes)
        {
            if (node.screen != screen || (node.desktop && Application.platform == RuntimePlatform.WebGLPlayer)) continue;
            visible.Add(node);
            if (!string.IsNullOrEmpty(node.action)) controls.Add(node);
        }
        focus = screen == "playing" || controls.Count == 0 ? null : controls[0].action;
        SetVerticesDirty();
    }

    public void SetValue(string key, string text)
    {
        if (values.TryGetValue(key, out var old) && old == text) return;
        values[key] = text;
        SetVerticesDirty();
    }

    public void SetBars(float health, float experience)
    {
        hp = Mathf.Clamp01(health);
        xp = Mathf.Clamp01(experience);
        SetVerticesDirty();
    }

    private void Update()
    {
        if (ScreenName != "menu") return;
        elapsed += Time.unscaledDeltaTime;
        int next = Mathf.FloorToInt(elapsed * 10f);
        if (next == tick) return;
        tick = next;
        SetVerticesDirty();
    }

    private void Focus(string action)
    {
        if (action == focus) return;
        focus = action;
        SetVerticesDirty();
    }

    public void Navigate(int direction)
    {
        if (controls.Count == 0) return;
        int index = controls.FindIndex(n => n.action == focus);
        Focus(controls[(index + controls.Count + direction) % controls.Count].action);
    }

    public void Submit()
    {
        if (focus != null) Activated?.Invoke(focus);
    }

    private string Hit(Vector2 position)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, position, null, out Vector2 local)) return null;
        local.x += 192;
        local.y = 108 - local.y;
        foreach (var control in controls)
        {
            var region = regions[control.id];
            if (new Rect(control.x, control.y, region.w, region.h).Contains(local)) return control.action;
        }
        return null;
    }

    public bool IsButton(Vector2 position) => Hit(position) != null;

    public void OnPointerMove(PointerEventData eventData)
    {
        string action = Hit(eventData.position);
        if (action != null || ScreenName == "playing") Focus(action);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ScreenName == "playing") Focus(null);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        var action = Hit(eventData.position);
        if (action != null && action == Hit(eventData.pressPosition)) Activated?.Invoke(action);
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        foreach (var node in visible)
        {
            if (!string.IsNullOrEmpty(node.value))
            {
                if (!values.TryGetValue(node.value, out var text)) continue;
                int x = node.x - 3 * text.Length;
                foreach (char ch in text)
                {
                    if (regions.TryGetValue("digit" + ch, out var glyph)) Quad(mesh, glyph, x, node.y, 1);
                    x += 6;
                }
                continue;
            }
            bool hot = focus != null && focus == node.action;
            string id = hot ? node.hot : node.id;
            if (node.action == "sound" && AudioListener.pause) id = hot ? "muteOn" : "mute";
            if (id == "witch0") id = "witch" + layout.idle[tick % layout.idle.Length];
            int dy = id == "ghost" ? layout.bob[tick % layout.bob.Length] : 0;
            Quad(mesh, regions[id], node.x, node.y + dy, node.fill == "hp" ? hp : node.fill == "xp" ? xp : 1);
        }
        if (bossHealth > 0 && ScreenName == "playing")
        {
            Quad(mesh, regions[overtime ? "bossII" : "bossI"], 120, 192, 1);
            Quad(mesh, regions["bossBar"], 126, 206, bossHealth);
        }
    }

    private void Quad(VertexHelper mesh, Region sprite, int x, int y, float fill)
    {
        int width = Mathf.RoundToInt(sprite.w * fill);
        if (width == 0) return;
        int start = mesh.currentVertCount;
        float left = x - 192, top = 108 - y;
        float u = (float)sprite.x / atlas.width, v = 1f - (float)sprite.y / atlas.height;
        float du = (float)width / atlas.width, dv = (float)sprite.h / atlas.height;
        mesh.AddVert(new Vector3(left, top), color, new Vector2(u,v));
        mesh.AddVert(new Vector3(left + width, top), color, new Vector2(u + du,v));
        mesh.AddVert(new Vector3(left + width, top - sprite.h), color, new Vector2(u + du,v - dv));
        mesh.AddVert(new Vector3(left, top - sprite.h), color, new Vector2(u,v - dv));
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
