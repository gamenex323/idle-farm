using IdleChef;
using UnityEngine;
using UnityEngine.AI;


namespace IdleChef
{ 
    public class Worker : StackHandler
{
    [SerializeField] private AiStates.ShelverStates shelverStates;

    [SerializeField] private ItemPlacementRacks itemPlacementRacks;
    [SerializeField] private StoreRack storeRack;

    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private Transform target, idleWaitPoint;

    [SerializeField] private float stackExchangeTime, currentTime;

    [SerializeField] private AnimationsControlls animationsControlls;

    [SerializeField] private CharactersUpgrades charactersUpgrades;
    
    
    private void OnEnable()
    {
        shelverStates = AiStates.ShelverStates.Idle;
        
        charactersUpgrades.onUpgrade += UpgradeValue;
    }

    private void OnDisable()
    {
        charactersUpgrades.onUpgrade -= UpgradeValue;
    }
    
    private void Start()
    {
        GetRack();
        UpgradeValue();
    }

    private void Update()
    {
        Movement();
        AiControls();
        ControlAnimation();
    }

    void GetRack()
    {
        itemPlacementRacks = TheGameManager.Instance.GetItemRackForShelverOnLowStack();
        storeRack = TheGameManager.Instance.GetWareHouse(itemPlacementRacks.stackItemNames);
        
        if (itemPlacementRacks && storeRack)
        {
            itemPlacementRacks.shelverOnRack = true;
            SetStackItems(itemPlacementRacks.stackItemNames, itemPlacementRacks.requiredStackItemNames);
            shelverStates = AiStates.ShelverStates.Collecting;
            target = storeRack.ShelverPoint;
        }
        else
        {
            itemPlacementRacks = null;
            storeRack = null;
            target = idleWaitPoint;
        }
    }

    void Movement()
    {
        if(target) agent.SetDestination(target.position);
    }

    void AiControls()
    {
        if (shelverStates == AiStates.ShelverStates.Idle && itemPlacementRacks == null)
        {
            currentTime += Time.deltaTime;
            if (currentTime >= .5f)
            {
                GetRack();
                currentTime = 0;
            }
        }

        if (IsStopped())
        {
            if (shelverStates == AiStates.ShelverStates.Collecting && storeRack.CurrentStackCount > 0)
            {
                currentTime += Time.deltaTime;
                if (currentTime >= stackExchangeTime)
                {
                    AddStack(storeRack.GetLastChildPosition());
                    storeRack.RemoveStack(storeRack.stackItemNames);
                    
                    if (CurrentStackCount >= MaxStackCount || storeRack.CurrentStackCount == 0)
                    {
                        shelverStates = AiStates.ShelverStates.Deploying;

                        target = itemPlacementRacks.ShelverPoint;
                    }
                   
                    currentTime = 0;
                }
            }
            else if (shelverStates == AiStates.ShelverStates.Deploying)
            {
                currentTime += Time.deltaTime;
                if (currentTime >= stackExchangeTime)
                {
                    itemPlacementRacks.AddStack(GetLastChildPosition());
                    
                    RemoveStack(stackItemNames);
                    
                    if (CurrentStackCount <= 0)
                    {
                        target = idleWaitPoint;

                        itemPlacementRacks.shelverOnRack = false;
                        
                        itemPlacementRacks = null;
                        storeRack = null;
                        
                        shelverStates = AiStates.ShelverStates.Idle;
                    }
                    
                    currentTime = 0;
                }
            }
        }
    }

    void ControlAnimation()
    {
        animationsControlls.SetBool("walk", !IsStopped());
        animationsControlls.SetBool("carry", CurrentStackCount > 0);
    }

    public bool IsStopped()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    void UpgradeValue()
    {
        SetMaxStack(charactersUpgrades.GetCapacity() <= 0 ? 1 : charactersUpgrades.GetCapacity());
        agent.speed = charactersUpgrades.GetSpeed() <= 0 ? 2.85f : charactersUpgrades.GetSpeed();
    }
}




}