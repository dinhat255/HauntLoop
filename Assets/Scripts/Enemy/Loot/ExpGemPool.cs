using UnityEngine;

// Drops EXP gems and limits how many lie on the ground.
public class ExpGemPool
{
    // Above this number, a new drop is merged into the nearest gem.
    private const int MaxGemsOnGround = 40;
    private const float MergeRadius = 4;

    private readonly PrefabPool<ExpGemPickup> pool;
    private readonly Transform player;
    // EXP of gems that were left behind. It is added to the next drop.
    private int pendingAmount;

    public ExpGemPool(ExpGemPickup prefab, Transform player, int prewarmCount)
    {
        this.player = player;
        pool = new PrefabPool<ExpGemPickup>(prefab, prewarmCount, null, SubscribeToGem);
    }

    public void Spawn(Vector2 position, int amount)
    {
        amount += pendingAmount;
        pendingAmount = 0;
        var nearestGem = pool.ActiveItems.Count >= MaxGemsOnGround ? FindNearestGem(position) : null;
        if (nearestGem) nearestGem.Add(amount);
        else pool.Get(position).Launch(player, amount);
    }

    private void SubscribeToGem(ExpGemPickup gem)
    {
        gem.Collected += OnCollected;
        gem.LeftBehind += OnLeftBehind;
    }

    private void OnCollected(ExpGemPickup gem)
    {
        pool.Release(gem);
    }

    private void OnLeftBehind(ExpGemPickup gem)
    {
        pendingAmount += gem.Amount;
        pool.Release(gem);
    }

    private ExpGemPickup FindNearestGem(Vector2 position)
    {
        ExpGemPickup nearest = null;
        float nearestDistance = MergeRadius;
        foreach (var gem in pool.ActiveItems)
        {
            float distance = Vector2.Distance(gem.transform.position, position);
            if (!gem.IsOnGround || distance >= nearestDistance) continue;
            nearestDistance = distance;
            nearest = gem;
        }
        return nearest;
    }
}
