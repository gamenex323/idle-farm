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

    // [QueueFix] customers line up from customerPoint AWAY from the cashier (was: world +Z, which on a rotated
    // counter ran the line through the counter onto the cashier's spot).
    [SerializeField] private float queueSpacing = 1f;
    [Tooltip("Optional. Leave zero to use the direction from the cashier spot to the customer spot.")]
    [SerializeField] private Vector3 queueDirectionOverride = Vector3.zero;
    [Tooltip("Seconds customers wait at a counter nobody serves before moving to a served counter.")]
    [SerializeField] private float rerouteAfter = 4f;
    private float _unservedTime;
    
    #region Propeties

    public int CustomersOnThiRack => customerQueue.Count;

    public bool IsServed => playerInArea || cashierInArea;

    public Vector3 QueueDirection
    {
        get
        {
            Vector3 d = queueDirectionOverride;
            if (d.sqrMagnitude < 0.0001f && inGameCashier && inGameCashier.CashierPoint && customerPoint)
                d = customerPoint.position - inGameCashier.CashierPoint.position;
            d.y = 0;
            return d.sqrMagnitude < 0.0001f ? Vector3.forward : d.normalized;
        }
    }

    public Vector3 GetQueuePosition(int line)
    {
        return customerPoint.position + QueueDirection * (queueSpacing * Mathf.Max(0, line));
    }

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
        RerouteIfUnserved();
    }

    // [QueueFix] nobody at this counter but another one is served -> waiting customers walk over there
    void RerouteIfUnserved()
    {
        if (IsServed || customerQueue.Count == 0 || indealing) { _unservedTime = 0; return; }
        _unservedTime += Time.deltaTime;
        if (_unservedTime < rerouteAfter) return;
        _unservedTime = 0;

        var other = TheGameManager.Instance.GetCashCounterPoint();
        if (!other || other == this || !other.IsServed) return;

        var moving = new List<GameCustomer>(customerQueue);
        customerQueue.Clear();
        _currentGameCustomerInDeal = null;
        currentTime = 0;
        foreach (var c in moving)
            if (c && c.gameObject.activeSelf) c.ReassignCashCounter(other);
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
                    
                    var pay = _currentGameCustomerInDeal.itemsCost * IncomeBoost.Multiplier; // [2x] income boost
                    for (int i = 0; i < 5; i++)
                    {
                        gameCashStack.AddStackAndReward(_currentGameCustomerInDeal.transform.position,  pay / 5f);
                    }

                    _currentGameCustomerInDeal.OnCashCounter();
                    // [Tutorial] count the first paying customers (no interstitials until 3 have paid)
                    if (PlayerPrefs.GetInt("NF_CustomersPaid", 0) < 3) PlayerPrefs.SetInt("NF_CustomersPaid", PlayerPrefs.GetInt("NF_CustomersPaid", 0) + 1);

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