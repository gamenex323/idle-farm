using IdleChef;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace IdleChef
{ 
    public class ItemPlacementRacks : StackHandler
{

    [Space(10)] [SerializeField] private int numberOfCustomerPoints;
    
    [Space(10)] [SerializeField] private List<CustomerRackStandingPoint> customerPoints = new List<CustomerRackStandingPoint>();
    [Space(10)] [SerializeField] private CustomerQueueHandler customerQueue = new CustomerQueueHandler();
    
    [Space(10)] [SerializeField] private Vector3 customerStandingDirection;
    
    [Space(10)] [SerializeField] private Transform shelverPoint;

    [Space(10)] public bool shelverOnRack;

    [Space(10)] [SerializeField] private string stackKey;

    public bool autoDealing;


    #region Properties

    public int CustomersOnThiRack => customerQueue.customers.Count;
    public float InventoryStockPercentage => (float)CurrentStackCount / MaxStackCount;
    
    public Transform ShelverPoint => shelverPoint;

    #endregion

    private void OnEnable()
    {
        onStackAdd += SaveStack;
    }

    private void OnDisable()
    {
        onStackAdd -= SaveStack;
    }

    private void Start()
    {
        AddMeInRacks();
        
        CustomersHandler.Instance.CanSpawn = true;

        // int count = GetStackSavedProgress(stackKey);
        //
        // for (int i = 0; i < count; i++)
        // {
        //     AddStack();
        // }

        if (IdleChefStoreSettings.Instance.testingMode && !autoDealing)
        {
            for (int i = 0; i < MaxStackCount; i++)
            {
                AddStack();
            }
        }
    }

    void AddMeInRacks()
    {
        TheGameManager.Instance.AddItemRack(this);
    }

    public CustomerRackStandingPoint GetDestination()
    {
        foreach (var p in customerPoints)
        {
            if (!p.inUse)
            {
                p.inUse = true;
                return p;
            }
        }

        return null;
    }

    void InitCustomerPoint()
    {
        for (int i = 0; i < numberOfCustomerPoints; i++)
        {
            var p = Instantiate(customerPoints[0], customerPoints[0].transform.parent);
            customerPoints.Add(p);
            p.transform.localPosition = customerStandingDirection * (1 + i);
        }
    }

    public void AddCustomer(GameCustomer c)
    {
        customerQueue.AddCustomer(c);
    }

    public void RemoveCustomer()
    {
        customerQueue.RemoveCustomer();
    }


    void SaveStack()
    {
        //SaveStackProgress(stackKey);
    }
    
    
}

}