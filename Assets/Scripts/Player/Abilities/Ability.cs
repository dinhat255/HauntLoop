using System;
using UnityEngine;

public enum AbilityType { Normal, Fusion, Bonus, Relic }

public enum WeaponRequirement { Any, Melee, Ranged }

// Base class for all upgrades. A run works on a copy of the asset.
// An ability that only changes stats needs no code.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Stats only", order = 0)]
public class Ability : ScriptableObject
{
    [Serializable]
    public class LevelData
    {
        [Tooltip("Up to two short lines. Leave empty to show the stat changes")]
        [TextArea(2, 2)] public string description = "";
        public StatChange[] statChanges = Array.Empty<StatChange>();
    }

    private const float NeverTriggered = -100;

    [Header("Card")]
    public string title;
    [Tooltip("34 x 34 icon on the card")]
    public Sprite icon;
    [Tooltip("18 x 18 icon in the ability bar")]
    public Sprite hudIcon;
    public Color color = Color.white;

    [Header("Rules")]
    public AbilityType type;
    [Tooltip("Only heroes with this type of weapon get the card")]
    public WeaponRequirement weaponRequirement;
    [Tooltip("One entry per level")]
    public LevelData[] levels = { new LevelData() };

    private int chargeCount;

    // Names are shown in capital letters like the menu.
    public string DisplayName => title.ToUpperInvariant();
    public int MaxLevel => levels.Length;
    public bool IsRare => type == AbilityType.Fusion || type == AbilityType.Relic;

    public int Level { get; private set; }
    // Progress from 0 to 1, shown on the HUD icon.
    public float Charge { get; protected set; } = 1;
    public float LastTriggerTime { get; private set; } = NeverTriggered;

    protected AbilityContext Context { get; private set; }

    public void LevelUp(AbilityContext context)
    {
        Context = context;
        Level++;
        foreach (var change in GetLevelData(Level).statChanges)
        {
            context.Stats.ApplyChange(change.stat, change.amount);
            if (change.stat == Stat.MaxHearts && change.amount > 0)
                context.Health.Heal(change.amount * PlayerStats.HealthPerHeart);
        }
        OnLevelUp();
    }

    public virtual void OnHit(ref HitInfo hit) { }

    public virtual void OnAttack(AttackInfo attack) { }

    public virtual void OnKill(KillInfo kill) { }

    public virtual void OnExplosionKill(KillInfo kill) { }

    public virtual void OnGemCollected(int gemCount) { }

    public virtual void OnTick(float dt) { }

    // Called when the player dies.
    public virtual void OnStop() { }

    // Bonuses have no maximum level, so the last entry repeats.
    public LevelData GetLevelData(int level)
    {
        return levels[Mathf.Min(level, levels.Length) - 1];
    }

    public string GetDescription(int level)
    {
        var levelData = GetLevelData(level);
        if (levelData.description.Length > 0) return levelData.description;
        return string.Join("\n", levelData.statChanges);
    }

    public bool IsUsableWith(WeaponData weapon)
    {
        switch (weaponRequirement)
        {
            case WeaponRequirement.Melee: return !weapon.IsRanged;
            case WeaponRequirement.Ranged: return weapon.IsRanged;
            default: return true;
        }
    }

    protected virtual void OnLevelUp() { }

    // Returns the value for the current level from a list with one value per level.
    protected T GetLevelValue<T>(T[] values)
    {
        return values[Mathf.Min(Level, values.Length) - 1];
    }

    protected void NotifyTriggered()
    {
        LastTriggerTime = Time.time;
    }

    // Returns true when the counter reaches its maximum.
    protected bool AddCharge(int needed)
    {
        chargeCount++;
        bool isFull = chargeCount >= needed;
        if (isFull)
        {
            chargeCount = 0;
            NotifyTriggered();
        }
        Charge = (float)chargeCount / needed;
        return isFull;
    }

    // Damages all enemies around the position of a kill. The damage is based on the killing hit.
    protected void Explode(SpriteClip clip, Color lightColor, KillInfo source, float radius, float damageMultiplier, bool isIce = false)
    {
        radius *= Context.Stats[Stat.AttackRange];
        Context.WeaponEffects.PlayExplosion(clip, source.Position, radius, lightColor);
        Context.PlayerEffects.ShakeCamera(2);
        if (AudioManager.Instance) AudioManager.Instance.PlayExplosionSfx(isIce);
        var killedEnemies = Context.HitDetector.DamageArea(source.Position, radius, source.Damage * damageMultiplier);
        foreach (var enemy in killedEnemies)
            Context.Abilities.OnExplosionKill(new KillInfo(enemy.transform.position, source.Damage, false));
    }
}
