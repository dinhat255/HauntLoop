using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public sealed class MoonlitMapWindow : EditorWindow
{
    private int seed = MoonlitLayout.DefaultSeed;
    private int density = MoonlitLayout.DefaultDensity;
    private int spacing = MoonlitLayout.DefaultSpacing;

    [MenuItem("Tools/HauntLoop/Moonlit Hollow")]
    private static void Open() => GetWindow<MoonlitMapWindow>("Moonlit Hollow");

    private void OnGUI()
    {
        seed = EditorGUILayout.IntField("Seed", seed);
        density = EditorGUILayout.IntSlider("Edge density (%)", density, 0, 100);
        spacing = EditorGUILayout.IntSlider("Min spacing (cells)", spacing, 1, 4);
        EditorGUILayout.HelpBox("Replaces generated tiles in GamePlayScene. Use Undo to revert before saving.", MessageType.Info);
        var scene = SceneManager.GetActiveScene();
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                                            scene.path != "Assets/Scenes/GamePlayScene.unity"))
        {
            if (GUILayout.Button("Scatter edge details")) Bake(scene, false);
            if (GUILayout.Button("Rebuild terrain and details")) Bake(scene, true);
        }
    }

    private void Bake(Scene scene, bool terrain)
    {
        var foreground = GameObject.Find("Grid/Foreground")?.GetComponent<Tilemap>();
        var grass = GameObject.Find("Grid/Grass")?.GetComponent<Tilemap>();
        if (!foreground || !grass || foreground.gameObject.scene != scene || grass.gameObject.scene != scene)
        {
            Debug.LogError("Moonlit Hollow needs Grid/Grass and Grid/Foreground in the active scene.");
            return;
        }

        var props = Resolve(MoonlitLayout.Scenery(seed, density, spacing));
        var floor = terrain ? Resolve(MoonlitLayout.Ground(seed)) : null;
        if (props == null || (terrain && floor == null)) return;

        Undo.RegisterCompleteObjectUndo(foreground, "Scatter edge details");
        foreground.SetTilesBlock(Area, props);
        if (terrain)
        {
            Undo.RegisterCompleteObjectUndo(grass, "Rebuild terrain");
            grass.SetTilesBlock(Area, floor);
        }
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static readonly BoundsInt Area = new BoundsInt(-14, -14, 0, 40, 28, 1);

    private static TileBase[] Resolve(Dictionary<(int x, int y), string> layout)
    {
        var tiles = new TileBase[Area.size.x * Area.size.y];
        var cache = new Dictionary<string, TileBase>();
        foreach (var entry in layout)
        {
            if (!cache.TryGetValue(entry.Value, out var tile))
            {
                string path = $"Assets/Tilemap/Moonlit/{entry.Value}.asset";
                tile = AssetDatabase.LoadAssetAtPath<TileBase>(path);
                if (!tile)
                {
                    Debug.LogError("Missing tile " + path);
                    return null;
                }
                cache.Add(entry.Value, tile);
            }
            tiles[(entry.Key.y - Area.yMin) * Area.size.x + entry.Key.x - Area.xMin] = tile;
        }
        return tiles;
    }
}
