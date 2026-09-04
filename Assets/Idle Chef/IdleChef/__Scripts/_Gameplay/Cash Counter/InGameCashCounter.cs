using System.Collections.Generic;
using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class InGameCashCounter : MonoBehaviour
{
    [SerializeField] private List<GameCustomer> customerQueue = new List<GameCustomer>();

    [SerializeField] private GameCashStack gameCashStack;
    
    [SerializeField] private Transform customerPoint;

    [SerializeField] private float dealingTime, currentTime;
    
    [SerializeField] private bool playerInArea, cashierInArea;

    [SerializeField] private GameCustomer _currentGameCustomerInDeal;

    [SerializeField] private Transform basketPoint;

    private bool indealing;

    [SerializeField] private InGameCashier inGameCashier;
    
    #region Propeties

    public int CustomersOnThiRack => customerQueue.Count;

    public bool CashierInArea
    {
        get => cashierInArea;
        set => cashierInArea = value;
    }

    #endregion
    
    void Start()
    {
        TheGameManager.Instance.AddCashCounter(this);
    }

    private void Update()
    {
        DealCustomer();
    }

    void DealCustomer()
    {
        if ((playerInArea || cashierInArea) && customerQueue.Count > 0 && !indealing)
        {
            if (_currentGameCustomerInDeal == null)
            {
                _currentGameCustomerInDeal = customerQueue[0];
                if (!_currentGameCustomerInDeal.gameObject.activeSelf)
                {
                    customerQueue.Remove(_currentGameCustomerInDeal);
                    _currentGameCustomerInDeal = null;
                    return;
                }
            }

            if (_currentGameCustomerInDeal)
            {
                currentTime += Time.deltaTime;
            }

            if (currentTime >= dealingTime)
            {
                if (!_currentGameCustomerInDeal.gameObject.activeSelf)
                {
                    customerQueue.Remove(_currentGameCustomerInDeal);
                    _currentGameCustomerInDeal = null;
                    currentTime = 0;
                    return;   
                }
                
                if (_currentGameCustomerInDeal.IsStopped())
                {
                    indealing = true;
                    
                    for (int i = 0; i < 5; i++)
                    {
                        gameCashStack.AddStackAndReward(_currentGameCustomerInDeal.transform.position,  _currentGameCustomerInDeal.itemsCost / 5f);
                    }

                    _currentGameCustomerInDeal.OnCashCounter();

                    RemoveCustomer(_currentGameCustomerInDeal);

                    if (cashierInArea)
                    {
                        inGameCashier.OnDealCustomer();
                    }
                    
                    IdleChefOnboarding.Instance.UpdateStep(10);
                }
                currentTime = 0;
            }
        }
    }

    public Transform GetDestination()
    {
        return customerPoint;
    }

    public void AddCustomer(GameCustomer c)
    {
        customerQueue.Add(c);
    }

    public void RemoveCustomer(GameCustomer customer)
    {
        customerQueue.Remove(customer);
        _currentGameCustomerInDeal = null;

        foreach (var c in customerQueue)
        {
            c.lineNumber--;
        }

        indealing = false;
        
    }

    #region Controls


    void OnPlayerEnter()
    {
        playerInArea = true;
    }

    void OnPlayerExit()
    {
        playerInArea = false;
    }
    

    #endregion
    
    #region Triggers

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerEnter();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerExit();
        }
    }

    #endregion
    
}

}