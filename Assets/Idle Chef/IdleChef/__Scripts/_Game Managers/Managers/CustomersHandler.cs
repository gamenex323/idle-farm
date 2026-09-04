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
        yield return new WaitForSeconds(spawnDelay);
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