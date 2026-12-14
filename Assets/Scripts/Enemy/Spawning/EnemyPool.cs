using UnityEngine;
using System.Collections.Generic;

public class EnemyPool
{
    private readonly Transform staging;

    public EnemyPool()
    {
        var root = new GameObject("Inactive enemy staging");
        root.SetActive(false);
        staging = root.transform;
    }

    private readonly Dictionary<GameObject, Queue<EnemyAgent>> pools = new Dictionary<GameObject, Queue<EnemyAgent>>();
    private readonly Dictionary<EnemyAgent, GameObject> instanceToPrefab = new Dictionary<EnemyAgent, GameObject>();

    public void Prewarm(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0)
        {
            return;
        }

        EnsurePoolExists(prefab);

        for (int i = 0; i < count; i++)
        {
            EnemyAgent enemy = CreatePooledEnemy(prefab);
            if (enemy != null)
            {
                pools[prefab].Enqueue(enemy);
            }
        }
    }

    public EnemyAgent Rent(GameObject prefab)
    {
        if (prefab == null)
        {
            return null;
        }

        EnsurePoolExists(prefab);
        Queue<EnemyAgent> pool = pools[prefab];

        while (pool.Count > 0)
        {
            EnemyAgent pooledEnemy = pool.Dequeue();
            if (pooledEnemy != null)
            {
                return pooledEnemy;
            }
        }

        return CreatePooledEnemy(prefab);
    }

    public void Return(EnemyAgent enemy)
    {
        if (enemy == null)
        {
            return;
        }

        if (!instanceToPrefab.TryGetValue(enemy, out GameObject prefab) || prefab == null)
        {
            Object.Destroy(enemy.gameObject);
            return;
        }

        EnsurePoolExists(prefab);
        enemy.gameObject.SetActive(false);
        pools[prefab].Enqueue(enemy);
    }

    private void EnsurePoolExists(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new Queue<EnemyAgent>();
        }
    }

    private EnemyAgent CreatePooledEnemy(GameObject prefab)
    {
        GameObject enemyObj = Object.Instantiate(prefab, staging);
        enemyObj.SetActive(false);
        enemyObj.transform.SetParent(null, false);

        EnemyAgent enemy = enemyObj.GetComponent<EnemyAgent>();
        if (enemy == null)
        {
            Object.Destroy(enemyObj);
            return null;
        }

        instanceToPrefab[enemy] = prefab;
        return enemy;
    }
}
