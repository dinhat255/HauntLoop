using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerCombat), typeof(SpriteRenderer))]
public sealed class UpgradeFeedback : MonoBehaviour
{
    private readonly Queue<PixelClip> pending = new();
    private PlayerCombat combat;
    private SpriteRenderer icon;
    private PixelClip current;
    private float age;

    private void Awake()
    {
        combat = GetComponent<PlayerCombat>();
        icon = new GameObject("Upgrade sigil").AddComponent<SpriteRenderer>();
        icon.transform.SetParent(transform, false);
        icon.transform.localPosition = new Vector3(0, 10f / 16f);
        icon.sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
        icon.sortingLayerName = "FX";
        icon.sortingOrder = 5;
    }

    private void OnEnable() => combat.UpgradeApplied += Enqueue;

    private void OnDisable()
    {
        combat.UpgradeApplied -= Enqueue;
        pending.Clear();
        current = null;
        icon.sprite = null;
    }

    private void Enqueue(PlayerCombat.Upgrade reward)
    {
        string clip = reward switch
        {
            PlayerCombat.Upgrade.Damage => "damage",
            PlayerCombat.Upgrade.Speed => "speed",
            PlayerCombat.Upgrade.Health => "health",
            _ => null
        };
        if (clip != null) pending.Enqueue(PixelClip.Get(clip));
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        if (current == null)
        {
            if (pending.Count == 0) return;
            current = pending.Dequeue();
            age = 0;
        }
        if (age >= current.Duration)
        {
            current = null;
            icon.sprite = null;
            return;
        }
        icon.sprite = current.Sample(age);
        age += Time.deltaTime;
    }
}
