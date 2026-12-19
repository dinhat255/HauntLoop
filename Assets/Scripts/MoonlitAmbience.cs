using UnityEngine;

// Environment only. Lamp anchors are the scene's existing 2D lights.
public sealed class MoonlitAmbience : MonoBehaviour
{
    [SerializeField] private Material unlit;
    [SerializeField] private Transform[] lamps;
    private const float Ppu = 16;
    private const int EmberCount = 4;
    private readonly SpriteRenderer[] fireflies = new SpriteRenderer[55];
    private SpriteRenderer[] flames, glows, embers;
    private PixelClip fire;

    private SpriteRenderer Create(Transform parent, string clip, int order)
    {
        var item = new GameObject(clip).AddComponent<SpriteRenderer>();
        item.transform.SetParent(parent, false);
        item.sharedMaterial = unlit;
        item.sortingLayerName = "Characters";
        item.sortingOrder = order;
        item.sprite = PixelClip.Get(clip).Sample(0);
        return item;
    }

    private void Awake()
    {
        fire = PixelClip.Get("flare");
        flames = new SpriteRenderer[lamps.Length];
        glows = new SpriteRenderer[lamps.Length];
        embers = new SpriteRenderer[lamps.Length * EmberCount];
        for (int i = 0; i < lamps.Length; i++)
        {
            flames[i] = Create(lamps[i], "flare", -3);
            glows[i] = Create(lamps[i], "warmth", -2);
            for (int j = 0; j < EmberCount; j++)
                embers[i * EmberCount + j] = Create(lamps[i], "ember", -1);
        }
        for (int i = 0; i < fireflies.Length; i++)
            fireflies[i] = Create(transform, i % 2 == 0 ? "ember" : "glint", -1);
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        float time = Time.timeSinceLevelLoad;
        for (int i = 0; i < lamps.Length; i++)
        {
            float phase = Mathf.Round((lamps[i].position.x + 14) * Ppu);
            flames[i].sprite = fire.Sample(time + phase);
            glows[i].color = new Color(1, 1, 1, .88f + .12f * Mathf.Sin(time * 6 + phase));
            for (int j = 0; j < EmberCount; j++)
            {
                float t = Mathf.Repeat(time * .5f + j / (float)EmberCount, 1);
                embers[i * EmberCount + j].transform.localPosition =
                    new Vector3(Mathf.Round(Mathf.Sin(t * 7 + j) * 5), Mathf.Round(30 * t)) / Ppu;
            }
        }
        for (int i = 0; i < fireflies.Length; i++)
        {
            var dot = fireflies[i];
            dot.enabled = Mathf.Sin(time * 2 + i) > .48f;
            if (!dot.enabled) continue;
            float x = i * 173 % 639 + Mathf.Round(Mathf.Sin(time + i) * 4);
            float y = i * 73 % 444 + Mathf.Round(Mathf.Cos(time + i) * 4);
            dot.transform.localPosition = new Vector3(x / Ppu - 14, 14 - y / Ppu);
        }
    }
}
