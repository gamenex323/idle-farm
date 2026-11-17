using IdleChef;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IdleChef
{
    
public class CustomersHandler : SingletonBase<CustomersHandler>
{
    [Space(10)]
    [SerializeField] private float spawnDelay;

    [Space(10)]
    [SerializeField] private Transform spawnPoint, checkOutPoint;

    [Space(10)] [SerializeField] private bool canSpawn;

    [SerializeField] private List<GameObject> skins = new List<GameObject>();

    private int skinNumber;
    
    #region Properties

    public bool CanSpawn
    {
        get => canSpawn;
        set => canSpawn = value;
    }

    public Transform CheckOutPoint => checkOutPoint;

    #endregion
    
    void Start()
    {
        StartCoroutine(SpawnCustomer());
    }
    

    IEnumerator SpawnCustomer()
    {
        // [ABTest] NewGameplay: customers come a bit more often (AB_CustomerSpawnDelayX, default 0.8)
        // [Customers] NewGameplay: each newly unlocked item brings customers ~12% faster (down to half the delay)
        float flow = 1f;
        if (ABTestConfig.NewGameplay && TheGameManager.Instance)
            flow = Mathf.Max(.5f, 1f - .12f * Mathf.Max(0, TheGameManager.Instance.RackCount - 1));
        yield return new WaitForSeconds(spawnDelay * ABTestConfig.CustomerSpawnDelayMultiplier * flow);
        Spawn();
    }

    void Spawn()
    {
        if (canSpawn && TheGameManager.Instance.CanSpawnCustomer())
        {
            PoolingManager.Instance.Spawn(ItemsNames.Customer, spawnPoint.position, Quaternion.identity);
            IdleChefEventController.onCustomerSpawn?.Invoke();
        }
        
        StartCoroutine(SpawnCustomer());
    }

    public GameObject GetSkin()
    {
        skinNumber++;
        return Instantiate(skins[skinNumber % skins.Count]);
    }
}

}