using System.Collections.Generic;
using UnityEngine;

public enum ObjectiveType { Pumpkin, Chest, Elite }

// Position of an objective for the pointers of the HUD.
public struct ObjectiveMarker
{
    public ObjectiveType Type;
    public Vector2 Position;
}

public class ObjectiveManager : MonoBehaviour
{
    private const int MaxAttempts = 24;

    [SerializeField] private EnemyManager enemies;
    [SerializeField] private Transform player;
    [SerializeField] private SpriteEffect effectPrefab;

    [Header("Pumpkins")]
    [SerializeField] private PumpkinLantern pumpkinPrefab;
    [SerializeField] private int maxPumpkins = 2;
    [Tooltip("Time of the first pumpkin in seconds")]
    [SerializeField] private float firstPumpkinTime = 22;
    [SerializeField] private float pumpkinInterval = 45;
    [Tooltip("Distance to the player")]
    [SerializeField] private float minDistance = 13;
    [SerializeField] private float maxDistance = 18;
    [Tooltip("Pumpkins farther away than this are removed")]
    [SerializeField] private float removeDistance = 45;

    [Header("Chests")]
    [SerializeField] private RelicChest chestPrefab;
    [Tooltip("Played where an elite enemy dies")]
    [SerializeField] private SpriteClip chestDropClip;

    private readonly List<PumpkinLantern> pumpkins = new List<PumpkinLantern>();
    private readonly List<RelicChest> chests = new List<RelicChest>();
    private EffectPool effects;
    private float pumpkinTimer;

    private void Awake()
    {
        effects = new EffectPool(effectPrefab, 6);
        pumpkinTimer = firstPumpkinTime;
    }

    private void OnEnable()
    {
        enemies.ChestDropped += DropChest;
    }

    private void OnDisable()
    {
        enemies.ChestDropped -= DropChest;
    }

    private void Update()
    {
        pumpkinTimer -= Time.deltaTime;
        // No new pumpkins during the boss fight.
        if (pumpkinTimer > 0 || enemies.CurrentBoss) return;
        pumpkinTimer = pumpkinInterval;
        RemoveDistantPumpkins();
        if (pumpkins.Count < maxPumpkins) SpawnPumpkin();
    }

    public void GetMarkers(List<ObjectiveMarker> markers)
    {
        markers.Clear();
        foreach (var pumpkin in pumpkins)
        {
            if (!pumpkin.IsLit) AddMarker(ObjectiveType.Pumpkin, pumpkin);
        }
        foreach (var chest in chests)
        {
            if (!chest.IsOpened) AddMarker(ObjectiveType.Chest, chest);
        }
        if (enemies.CurrentElite) AddMarker(ObjectiveType.Elite, enemies.CurrentElite);

        void AddMarker(ObjectiveType type, Component target)
        {
            markers.Add(new ObjectiveMarker { Type = type, Position = target.transform.position });
        }
    }

    private void SpawnPumpkin()
    {
        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            Vector2 position = (Vector2)player.position + direction * Random.Range(minDistance, maxDistance);
            if (EndlessGround.IsNearObstacle(position)) continue;
            var pumpkin = Instantiate(pumpkinPrefab, position, Quaternion.identity, transform);
            pumpkin.Initialize(effects);
            pumpkin.BurnedOut += RemovePumpkin;
            pumpkins.Add(pumpkin);
            return;
        }
    }

    private void RemoveDistantPumpkins()
    {
        for (int i = pumpkins.Count - 1; i >= 0; i--)
        {
            float distance = Vector2.Distance(pumpkins[i].transform.position, player.position);
            if (!pumpkins[i].IsLit && distance > removeDistance) RemovePumpkin(pumpkins[i]);
        }
    }

    private void RemovePumpkin(PumpkinLantern pumpkin)
    {
        pumpkins.Remove(pumpkin);
        Destroy(pumpkin.gameObject);
    }

    private void DropChest(Vector2 position)
    {
        effects.Play(new EffectInfo(chestDropClip, position) { LightRadius = 5, LightColor = LightColors.Magic });
        var chest = Instantiate(chestPrefab, position, Quaternion.identity, transform);
        chest.Initialize(effects);
        chest.Closed += RemoveChest;
        chests.Add(chest);
    }

    private void RemoveChest(RelicChest chest)
    {
        chests.Remove(chest);
        Destroy(chest.gameObject);
    }
}
