using System;
using System.Collections.Generic;
using UnityEngine;

// Immutable, shared frame sequences. Animation time belongs to each pooled actor.
public sealed class PixelClip
{
    [Serializable] private class Frame { public string id; public int x, y, w, h; }
    [Serializable] private class Sequence { public string id; public int[] ms; }
    [Serializable] private class Sheet { public Frame[] frames; public Sequence[] clips; }

    private static readonly Dictionary<string, PixelClip> Library = new();
    private readonly Sprite[] frames;
    private readonly int[] ends;
    public float Duration => ends[^1] * .001f;

    private PixelClip(Texture2D texture, Dictionary<string, Frame> regions, Sequence sequence)
    {
        frames = new Sprite[sequence.ms.Length];
        ends = new int[frames.Length];
        int elapsed = 0;
        for (int i = 0; i < frames.Length; i++)
        {
            var f = regions[sequence.id + i];
            var rect = new Rect(f.x, texture.height - f.y - f.h, f.w, f.h);
            frames[i] = Sprite.Create(texture, rect, Vector2.one * .5f, 16, 0, SpriteMeshType.FullRect);
            frames[i].name = f.id;
            ends[i] = elapsed += sequence.ms[i];
        }
    }

    public Sprite Sample(float seconds)
    {
        int ms = Mathf.FloorToInt(seconds * 1000) % ends[^1];
        for (int i = 0; i < ends.Length; i++)
            if (ms < ends[i]) return frames[i];
        return frames[^1];
    }

    public static PixelClip Get(string id)
    {
        if (Library.TryGetValue(id, out var existing) && existing.frames[0]) return existing;
        var data = JsonUtility.FromJson<Sheet>(Resources.Load<TextAsset>("MoonlitUI/WorldClips").text);
        var texture = Resources.Load<Texture2D>("MoonlitUI/World");
        var regions = new Dictionary<string, Frame>();
        foreach (var frame in data.frames) regions.Add(frame.id, frame);
        foreach (var clip in data.clips) Library[clip.id] = new PixelClip(texture, regions, clip);
        return Library[id];
    }
}
