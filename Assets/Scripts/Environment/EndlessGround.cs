using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

// Repeats one ground texture around the camera and places random props on a grid.
// A cell keeps its props during a run, so the player can come back to them.
[DefaultExecutionOrder(10002)]
public class EndlessGround : MonoBehaviour
{
    [Serializable]
    private struct Prop
    {
        [Tooltip("Empty for an invisible obstacle")]
        public Sprite sprite;
        public Vector2 position;
        [Tooltip("0 for no collision")]
        [Min(0)] public float radius;
        [Min(0)] public float lightRadius;
    }

    [Serializable]
    private struct PropGroup
    {
        [Tooltip("How many of 100 cells get this group")]
        [Range(0, 100)] public int percent;
        public Prop[] props;
    }

    private class Cell
    {
        public Vector2 Center;
        public Prop[] Props;
    }

    private struct PropLight
    {
        public Vector2 Position;
        public float Radius;
    }

    // The size of a cell in units. Props are moved up to this distance from its center.
    private const float CellSize = 18;
    private const float MaxPropOffset = 2;
    // The ground sprite is repeated this often in both directions.
    private const int GroundTiles = 3;
    // Height of the flame of a lit prop in pixels.
    private const int FlameHeight = 20;

    private static EndlessGround active;

    [SerializeField] private Transform player;
    [SerializeField] private SpriteRenderer ground;
    [Tooltip("Sprite with a circle collider")]
    [SerializeField] private SpriteRenderer propPrefab;
    [Tooltip("Props have to stay inside their cell")]
    [SerializeField] private PropGroup[] propGroups;

    [Header("Obstacles")]
    [Tooltip("Enemies start to walk around an obstacle at this distance")]
    [SerializeField] private float steerRange = 1.8f;
    [Tooltip("Free space around pumpkins")]
    [SerializeField] private float propGap = 2.5f;

    private readonly Dictionary<Vector2Int, Cell> cells = new Dictionary<Vector2Int, Cell>();
    private readonly List<PropLight> lights = new List<PropLight>();
    private PrefabPool<SpriteRenderer> propPool;
    private Transform cameraTransform;
    private Vector2 startPosition;
    private Vector2Int centerIndex;
    private Vector2Int cellsInView;

    private void Awake()
    {
        active = this;
        startPosition = player.position;
        cameraTransform = Camera.main.transform;
        ground.size = ground.sprite.bounds.size * GroundTiles;
        propPool = new PrefabPool<SpriteRenderer>(propPrefab, 0, transform);
        FollowCamera();
    }

    private void OnDestroy()
    {
        active = null;
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        foreach (var propLight in lights) LightMap.AddLight(propLight.Position, propLight.Radius, LightColors.Fire, 0.9f);
    }

    private void LateUpdate()
    {
        FollowCamera();
    }

    public static bool IsNearObstacle(Vector2 position)
    {
        if (!active) return false;
        var cell = active.GetCell(active.GetCellIndex(position));
        foreach (var prop in cell.Props)
        {
            if (prop.radius > 0 && Vector2.Distance(cell.Center + prop.position, position) < active.propGap) return true;
        }
        return false;
    }

    // Turns the direction to the side when an obstacle is in front.
    public static Vector2 SteerAroundObstacles(Vector2 position, Vector2 direction)
    {
        if (!active) return direction;
        var cell = active.GetCell(active.GetCellIndex(position));
        foreach (var prop in cell.Props)
        {
            Vector2 offset = cell.Center + prop.position - position;
            if (prop.radius <= 0 || offset.magnitude > active.steerRange || Vector2.Dot(direction, offset) <= 0) continue;
            Vector2 tangent = Vector2.Perpendicular(offset.normalized);
            float side = Vector2.Dot(direction, tangent);
            // The direction already goes past the obstacle.
            if (Mathf.Abs(side) > 0.78f) continue;
            return tangent * (side < 0 ? -direction.magnitude : direction.magnitude);
        }
        return direction;
    }

    private Prop[] PickProps()
    {
        int roll = Random.Range(0, 100);
        foreach (var group in propGroups)
        {
            roll -= group.percent;
            if (roll < 0) return group.props;
        }
        return Array.Empty<Prop>();
    }

    private void FollowCamera()
    {
        Vector2 cameraPosition = cameraTransform.position;
        Vector2 tileSize = ground.sprite.bounds.size;
        float groundX = Mathf.Round(cameraPosition.x / tileSize.x) * tileSize.x;
        float groundY = Mathf.Round(cameraPosition.y / tileSize.y) * tileSize.y;
        ground.transform.position = new Vector2(groundX, groundY);

        Vector2Int newCenter = GetCellIndex(cameraPosition);
        // Look a little outside the view because some props are tall.
        Vector2 extent = PixelView.Current.HalfSize + new Vector2(2, 4);
        Vector2Int newCellsInView = Vector2Int.CeilToInt(extent / CellSize);
        if (newCenter == centerIndex && newCellsInView == cellsInView) return;
        centerIndex = newCenter;
        cellsInView = newCellsInView;
        SpawnProps();
    }

    private void SpawnProps()
    {
        propPool.ReleaseAll();
        lights.Clear();
        for (int y = -cellsInView.y; y <= cellsInView.y; y++)
        {
            for (int x = -cellsInView.x; x <= cellsInView.x; x++)
            {
                var cell = GetCell(centerIndex + new Vector2Int(x, y));
                foreach (var prop in cell.Props) SpawnProp(prop, cell.Center + prop.position);
            }
        }
    }

    private void SpawnProp(Prop prop, Vector2 position)
    {
        var spriteRenderer = propPool.Get(position);
        spriteRenderer.sprite = prop.sprite;
        var obstacle = spriteRenderer.GetComponent<CircleCollider2D>();
        obstacle.enabled = prop.radius > 0;
        obstacle.radius = prop.radius;
        if (prop.lightRadius <= 0) return;
        Vector2 flame = position + (Vector2)PixelGrid.ToUnits(0, FlameHeight);
        lights.Add(new PropLight { Position = flame, Radius = prop.lightRadius });
    }

    private Vector2Int GetCellIndex(Vector2 position)
    {
        return Vector2Int.RoundToInt((position - startPosition) / CellSize);
    }

    private Cell GetCell(Vector2Int index)
    {
        if (!cells.TryGetValue(index, out var cell))
        {
            cell = CreateCell(index);
            cells.Add(index, cell);
        }
        return cell;
    }

    private Cell CreateCell(Vector2Int index)
    {
        float offsetX = PixelGrid.Snap(Random.Range(-MaxPropOffset, MaxPropOffset));
        float offsetY = PixelGrid.Snap(Random.Range(-MaxPropOffset, MaxPropOffset));
        // The start position stays free.
        bool isEmpty = index == Vector2Int.zero || !WaveSchedule.Instance.spawnObstacles;
        return new Cell
        {
            Center = startPosition + (Vector2)index * CellSize + new Vector2(offsetX, offsetY),
            Props = isEmpty ? Array.Empty<Prop>() : PickProps()
        };
    }
}
