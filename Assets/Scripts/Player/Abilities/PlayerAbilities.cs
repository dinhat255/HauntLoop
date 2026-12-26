using System.Collections.Generic;
using UnityEngine;

// All abilities of the current run. Forwards combat events to them.
public class PlayerAbilities
{
    private readonly List<Ability> owned = new List<Ability>();
    // Copy of every picked asset.
    private readonly Dictionary<Ability, Ability> copies = new Dictionary<Ability, Ability>();
    private AbilityContext context;

    public IReadOnlyList<Ability> Owned => owned;
    public int PickCount { get; private set; }

    public void Initialize(AbilityContext newContext)
    {
        context = newContext;
    }

    public int GetLevel(Ability asset)
    {
        return copies.TryGetValue(asset, out var copy) ? copy.Level : 0;
    }

    public void Add(Ability asset)
    {
        if (!copies.TryGetValue(asset, out var ability))
        {
            ability = Object.Instantiate(asset);
            copies.Add(asset, ability);
            owned.Add(ability);
        }
        PickCount++;
        ability.LevelUp(context);
    }

    public void OnHit(ref HitInfo hit)
    {
        foreach (var ability in owned) ability.OnHit(ref hit);
    }

    public void OnAttack(AttackInfo attack)
    {
        foreach (var ability in owned) ability.OnAttack(attack);
    }

    public void OnKill(KillInfo kill)
    {
        foreach (var ability in owned) ability.OnKill(kill);
    }

    public void OnExplosionKill(KillInfo kill)
    {
        foreach (var ability in owned) ability.OnExplosionKill(kill);
    }

    public void OnGemCollected(int gemCount)
    {
        foreach (var ability in owned) ability.OnGemCollected(gemCount);
    }

    public void Tick(float dt)
    {
        foreach (var ability in owned) ability.OnTick(dt);
    }

    public void Stop()
    {
        foreach (var ability in owned) ability.OnStop();
    }

    public void Clear()
    {
        foreach (var ability in owned) Object.Destroy(ability);
        owned.Clear();
        copies.Clear();
    }
}
