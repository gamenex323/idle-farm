using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace IdleChef 
{ 
    public class GameCustomer : StackHandler
    {
        
    public AiStates.CustomerAiStates states;

    [SerializeField] private AnimationsControlls animationsControlls;

    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private Transform target;

    [SerializeField] private int orderCount;

    public int lineNumber;

    private ItemPlacementRacks _placementRacks;
    private CustomerRackStandingPoint _customerRackStandingPoint;
    private InGameCashCounter _inGameCashCounter;

    private bool skinLoaded;

    private float buyingTime, currentTime;

    [SerializeField] private float waitTime, currentWaitTime;

    [SerializeField] private Transform happyPOpUp, sadPopUp;

    [SerializeField] private GameObject customerCanvas;

    [SerializeField] private Image fillBar;

    [SerializeField] private List<Image> itemIcons = new List<Image>();

    [SerializeField] private ItemsNames itemName;

    public float itemsCost;

    public int OrderCount => orderCount;

    #region UNITY

    private void OnEnable()
    {
        _placementRacks = null;
        _inGameCashCounter = null;

        orderCount = TheGameManager.Instance.GetRandomItemBuyCount();
        
        SetMaxStack(orderCount);
        
        states = AiStates.CustomerAiStates.Spawned;
        
        DisableAllSprites();
        
        GetTarget();

        buyingTime = .25f;
        currentTime = 0;
        currentWaitTime = 0;
        itemsCost = 0;

        onStackAdd += OnStackAdd;
        
        ControllFill();

        customerCanvas.SetActive(true);
    }

    private void OnDisable()
    {
        onStackAdd -= OnStackAdd;
    }

    private void Start()
    {
        LoadSkin();
    }

    private void Update()
    {
        SetDestination();
        ControlAnimation();
        OnCustomerStop();
    }

    #endregion

    #region Controls

    // void SetItemsToBuy()
    // {
    //     itemsToBuy.Clear();
    //     (int currentCount, int maxCount) = TheGameManager.Instance.GetRacksCounts();
    //     for (int i = 0; i < orderCount; i++)
    //     {
    //         itemsToBuy.Add(TheGameManager.Instance.GetItem(currentCount % maxCount));
    //         LoadItemsIcons(i);
    //         currentCount++;
    //     }
    // }
    
    void DisableAllSprites()
    {
        foreach (var s in itemIcons)
        {
            s.gameObject.SetActive(false);
        }
    }
    
    void LoadItemsIcons(int count)
    {
        itemIcons[count].sprite = InconsHandler.Instance.GetSprite(itemName.ToString().ToLower());
        itemIcons[count].gameObject.SetActive(true);
    }
    
    void GetTarget()
    {
        switch (states)
        {
            case AiStates.CustomerAiStates.Spawned:
                _customerRackStandingPoint = TheGameManager.Instance.GetCustomerPoint();
                if (_customerRackStandingPoint)
                {
                    _placementRacks = _customerRackStandingPoint.GetComponentInParent<ItemPlacementRacks>();
                    _placementRacks.AddCustomer(this);
                    SetStackItems(_placementRacks.stackItemNames, _placementRacks.requiredStackItemNames);
                    itemName = _placementRacks.stackItemNames;
                    LoadItemsIcons(0);
                    target = _customerRackStandingPoint.transform;
                    SetDestination();
                    states = AiStates.CustomerAiStates.MovingToPurchase;
                }
                else
                {
                    IdleChefEventController.onCustomerDeSpawn?.Invoke();
                    PoolingManager.Instance.DeSpawn(ItemsNames.Customer,gameObject);
                }
                break;
        }
    }
    
    void GetTargetOnPurchase()
    {
        states = AiStates.CustomerAiStates.Spawned;
        
        switch (states)
        {
            case AiStates.CustomerAiStates.Spawned:
                _customerRackStandingPoint = TheGameManager.Instance.GetCustomerPoint();
                if (_customerRackStandingPoint)
                {
                    _placementRacks = _customerRackStandingPoint.GetComponentInParent<ItemPlacementRacks>();

                    if (_placementRacks.stackItemNames == itemName)
                    {
                        _customerRackStandingPoint.inUse = false;
                       MoveTowardsCashCounter();
                       return;
                    }
                    
                    _placementRacks.AddCustomer(this);
                    SetStackItems(_placementRacks.stackItemNames, _placementRacks.requiredStackItemNames);
                    itemName = _placementRacks.stackItemNames;
                    LoadItemsIcons(0);
                    target = _customerRackStandingPoint.transform;
                    SetDestination();
                    states = AiStates.CustomerAiStates.MovingToPurchase;
                }
                else
                {
                    MoveTowardsCashCounter();
                }
                break;
        }
    }

    void OnCustomerStop()
    {
        if (IsStopped())
        {
            switch (states)
            {
                case AiStates.CustomerAiStates.MovingToPurchase:
                    BuyItem();
                    break;
                case AiStates.CustomerAiStates.CheckOut:
                    RemoveAllStack();
                    //RemoveStack(stackItemNames);
                    PoolingManager.Instance.DeSpawn(ItemsNames.Customer, gameObject);
                    break;
            }

            if (states != AiStates.CustomerAiStates.CheckOut)
            {
                if (_placementRacks)
                {
                    LookAtRotation(_placementRacks.transform);
                }
                if (_inGameCashCounter)
                {
                    LookAtRotation(_inGameCashCounter.transform);
                }
            }
        }
    }

    void BuyItem()
    {
        if(!_placementRacks)
            return;
        
        if (( _placementRacks.HasStack(stackItemNames) && HasSpace()) || _placementRacks.autoDealing)
        {
            currentTime += Time.deltaTime;
            
            if (currentTime >= buyingTime)
            {
                AddStack(_placementRacks.GetLastChildPosition(), _placementRacks.GetLastChildRotation());
                _placementRacks.RemoveStack(stackItemNames);
                
                _customerRackStandingPoint.inUse = false;
                _placementRacks.RemoveCustomer();
                _placementRacks = null;

                currentTime = 0;
                
                sadPopUp.gameObject.SetActive(false);
                PlayPopUp(happyPOpUp);
            }
        }
        else if (_placementRacks && !_placementRacks.HasStack(stackItemNames) && HasSpace())
        {
            currentTime += Time.deltaTime;

            currentWaitTime += Time.deltaTime;
            
            if (currentTime >= 2.5f)
            {
                PlayPopUp(sadPopUp);
                happyPOpUp.gameObject.SetActive(false);
                currentTime = 0;
            }

            if (currentWaitTime >= waitTime)
            {
                _customerRackStandingPoint.inUse = false;
                _placementRacks.RemoveCustomer();
                _placementRacks = null;
                CheckOutOnNoItem();
            }
            
            ControllFill();
        }
    }

    void ControllFill()
    {
        fillBar.fillAmount = Mathf.Clamp(1 - currentWaitTime / waitTime, 0, 1);
    }

    void OnStackAdd()
    {
        itemsCost += DataFileHandler.GetItemPrice(stackItemNames.ToString());
        
        if (CurrentStackCount >= MaxStackCount)
        {
            MoveTowardsCashCounter();
        }
        else
        {
            GetTargetOnPurchase();
        }
        
        IdleChefOnboarding.Instance.UpdateStep(9);
    }

    public void OnCashCounter()
    {
        IdleChefEventController.onCustomerDeSpawn?.Invoke();
        
        target = CustomersHandler.Instance.CheckOutPoint;
        
        SetDestination();
        
        SoundsHandler.Instance.PlaySfx("cashcounter");
        
        customerCanvas.SetActive(false);
        
        IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.DealCustomers, 1);

        states = AiStates.CustomerAiStates.CheckOut;
    }

    void MoveTowardsCashCounter()
    {
        _inGameCashCounter = TheGameManager.Instance.GetCashCounterPoint();
        target = _inGameCashCounter.GetDestination();
        lineNumber = _inGameCashCounter.CustomersOnThiRack;
        _inGameCashCounter.AddCustomer(this);
        customerCanvas.SetActive(false);
        states = AiStates.CustomerAiStates.MovingToCashPay;
    }

    public void CheckOutOnNoItem()
    {
        IdleChefEventController.OnCustomerLose?.Invoke();
        
        if (CurrentStackCount > 0)
        {
            MoveTowardsCashCounter();
        }
        else
        {
            IdleChefEventController.onCustomerDeSpawn?.Invoke();
            target = CustomersHandler.Instance.CheckOutPoint;
            SetDestination();
            customerCanvas.SetActive(false);
            states = AiStates.CustomerAiStates.CheckOut;
        }
    }

    void ControlAnimation()
    {
        animationsControlls.SetBool("walk", !IsStopped());
        animationsControlls.SetBool("carry", CurrentStackCount>0);
    }

    void SetDestination()
    {
        if (target && agent.enabled)
        {
            if (states == AiStates.CustomerAiStates.MovingToCashPay)
            {
                agent.SetDestination(target.position + (new Vector3(0,0,1f) * lineNumber));
            }
            else
            {
                agent.SetDestination(target.position);
            }
        }
    }
    
    public bool IsStopped()
    {
         return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    void LookAtRotation(Transform t)
    {
        Vector3 relativePos = t.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation,rotation, Time.deltaTime * 10f);
        transform.eulerAngles =new Vector3(0, transform.eulerAngles.y,0);
    }

    public void LoadSkin()
    {
        if (!skinLoaded)
        {
            var skin = CustomersHandler.Instance.GetSkin();
            skin.transform.parent = transform;
            skin.transform.localPosition = Vector3.zero;
            skin.transform.localRotation = Quaternion.identity;
            skin.SetActive(true);
            animationsControlls.SetAnimator(skin.GetComponent<Animator>());
            skinLoaded = true;
        }
    }

    void PlayPopUp(Transform popUp)
    {
        if (!DOTween.IsTweening(popUp))
        {
            var startPos = popUp.localPosition;
            popUp.gameObject.SetActive(true);
            popUp.DOMoveY(2, 1f).SetEase(Ease.Linear).SetRelative(true).OnComplete(() =>
            {
                popUp.gameObject.SetActive(false);
                popUp.localPosition = startPos;
            });
        }
    }
    
    
    #endregion
}

}