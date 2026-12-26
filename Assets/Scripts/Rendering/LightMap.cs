using UnityEngine;

// Renders all lights of a frame into a small texture that the lit materials read.
// Runs after the camera has moved.
[DefaultExecutionOrder(10001)]
public class LightMap : MonoBehaviour
{
    // Same number as in the shader.
    private const int MaxLights = 48;
    // Extra border so camera shake does not show the edge.
    private const int Border = 16;

    private static readonly int LightPositionsId = Shader.PropertyToID("_LightPositions");
    private static readonly int LightColorsId = Shader.PropertyToID("_LightColors");
    private static readonly int LightCountId = Shader.PropertyToID("_LightCount");
    private static readonly int LightAreaId = Shader.PropertyToID("_LightArea");
    private static readonly int MapId = Shader.PropertyToID("_LightMapTex");
    private static readonly int MapRectId = Shader.PropertyToID("_LightMapRect");

    private static LightMap instance;

    [SerializeField] private Material lightMaterial;

    // Position, radius and intensity of every light.
    private readonly Vector4[] lights = new Vector4[MaxLights];
    private readonly Vector4[] colors = new Vector4[MaxLights];
    private int lightCount;
    private RenderTexture map;
    private Transform cameraTransform;
    // Size of the map in units.
    private Vector2 mapSize;

    private void Awake()
    {
        instance = this;
        cameraTransform = Camera.main.transform;
        UpdateMapSize();
    }

    private void OnDestroy()
    {
        // An empty rect turns the lighting off in other scenes.
        Shader.SetGlobalVector(MapRectId, Vector4.zero);
        instance = null;
        ReleaseMap();
    }

    private void LateUpdate()
    {
        if (Time.timeScale > 0) RenderMap();
        lightCount = 0;
    }

    // Lights only last one frame. Call this every frame.
    public static void AddLight(Vector2 position, float radius, Color color, float intensity = 1)
    {
        if (instance) instance.Add(position, radius, color, intensity);
    }

    private void Add(Vector2 position, float radius, Color color, float intensity)
    {
        if (lightCount == MaxLights || intensity <= 0) return;
        Vector2 offset = position - (Vector2)cameraTransform.position;
        bool isVisible = Mathf.Abs(offset.x) < mapSize.x / 2 + radius && Mathf.Abs(offset.y) < mapSize.y / 2 + radius;
        if (!isVisible) return;
        lights[lightCount] = new Vector4(position.x, position.y, radius, intensity);
        colors[lightCount] = color;
        lightCount++;
    }

    private void RenderMap()
    {
        UpdateMapSize();
        float left = PixelGrid.Snap(cameraTransform.position.x) - mapSize.x / 2;
        float bottom = PixelGrid.Snap(cameraTransform.position.y) - mapSize.y / 2;
        lightMaterial.SetVectorArray(LightPositionsId, lights);
        lightMaterial.SetVectorArray(LightColorsId, colors);
        lightMaterial.SetInt(LightCountId, lightCount);
        lightMaterial.SetVector(LightAreaId, new Vector4(left, bottom, mapSize.x, mapSize.y));
        Graphics.Blit(null, map, lightMaterial);
        Shader.SetGlobalTexture(MapId, map);
        Shader.SetGlobalVector(MapRectId, new Vector4(left, bottom, 1 / mapSize.x, 1 / mapSize.y));
    }

    // The map has one pixel per pixel of the view.
    private void UpdateMapSize()
    {
        Vector2Int pixels = PixelView.Current.Size + Vector2Int.one * (Border * 2);
        if (map && map.width == pixels.x && map.height == pixels.y) return;
        ReleaseMap();
        mapSize = (Vector2)pixels / PixelGrid.PixelsPerUnit;
        map = new RenderTexture(pixels.x, pixels.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        map.filterMode = FilterMode.Point;
        map.wrapMode = TextureWrapMode.Clamp;
    }

    private void ReleaseMap()
    {
        if (!map) return;
        map.Release();
        Destroy(map);
    }
}
