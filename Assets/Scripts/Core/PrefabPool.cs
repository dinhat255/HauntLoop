using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

public class PrefabPool<T> where T : Component
{
    private readonly ObjectPool<T> pool;
    private readonly List<T> activeItems = new List<T>();

    public IReadOnlyList<T> ActiveItems => activeItems;

    // onCreate is called once for every new copy, for example to subscribe to its events.
    public PrefabPool(T prefab, int prewarmCount = 0, Transform parent = null, Action<T> onCreate = null)
    {
        pool = new ObjectPool<T>(Create, actionOnRelease: item => item.gameObject.SetActive(false));
        Prewarm(prewarmCount);

        T Create()
        {
            T item = Object.Instantiate(prefab, parent);
            onCreate?.Invoke(item);
            return item;
        }
    }

    public T Get(Vector2 position)
    {
        T item = pool.Get();
        item.transform.position = position;
        item.gameObject.SetActive(true);
        activeItems.Add(item);
        return item;
    }

    public void Release(T item)
    {
        if (activeItems.Remove(item)) pool.Release(item);
    }

    public void ReleaseAll()
    {
        foreach (T item in activeItems)
        {
            // The objects are already destroyed when the scene is closed.
            if (item) pool.Release(item);
        }
        activeItems.Clear();
    }

    // Creates objects while the scene loads instead of during the fight.
    private void Prewarm(int count)
    {
        var items = new T[count];
        for (int i = 0; i < count; i++) items[i] = pool.Get();
        foreach (T item in items) pool.Release(item);
    }
}
