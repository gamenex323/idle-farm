using IdleChef;
using System.Collections.Generic;
using UnityEngine;

namespace IdleChef
{ 
    public class PoolingManager : SingletonBase<PoolingManager>
{
    public List<Pool> pools;
    public Dictionary<ItemsNames, Queue<GameObject>> poolDictionary;
    
    void Start()
    {
        InitPool();
    }

    void InitPool()
    {
        poolDictionary = new Dictionary<ItemsNames, Queue<GameObject>>();
        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();
            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.transform.parent = transform;
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }
            poolDictionary.Add(pool.key, objectPool);
        }
    }

    public GameObject Spawn(ItemsNames key, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(key))
        {
            Debug.LogWarning("Pool with tag " + tag + " doesn't exist.");
            return null;
        }

        if (poolDictionary[key].Count == 0)
        {
            Debug.LogWarning("Pool with tag " + tag + " is empty. Extending the pool...");
            ExtendPool(key);
        }

        GameObject objectToSpawn = poolDictionary[key].Dequeue();

        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;
        
        objectToSpawn.SetActive(true);

        return objectToSpawn;
    }
    
    public void DeSpawn(ItemsNames key, GameObject objectToDeSpawn)
    {
        objectToDeSpawn.SetActive(false);
        objectToDeSpawn.transform.parent = transform;
        objectToDeSpawn.transform.localScale = Vector3.one;
        poolDictionary[key].Enqueue(objectToDeSpawn);
    }

    private void ExtendPool(ItemsNames key)
    {
        Pool pool = pools.Find(p => p.key == key);
        if (pool != null)
        {
            GameObject prefab = pool.prefab;
            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(prefab);
                obj.SetActive(false);
                obj.transform.parent = transform;
                poolDictionary[key].Enqueue(obj);
            }
        }
    }

}

[System.Serializable]
public class Pool
{
    public ItemsNames key;
    public GameObject prefab;
    public int size;
}
}