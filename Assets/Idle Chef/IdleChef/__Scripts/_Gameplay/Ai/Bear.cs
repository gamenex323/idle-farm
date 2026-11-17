using System;
using System.Collections.Generic;
using System.Linq;
using IdleChef;
using UnityEngine;
using UnityEngine.AI;

public class Bear : MonoBehaviour
{
    [SerializeField] private List<GameCashStack> gameCashStacks = new List<GameCashStack>();

    [SerializeField] private GameCashStack currentCashStack;

    [SerializeField] private Animator animationsControls;

    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private AiStates.BearStates aiState;

    [SerializeField] private float currentTime;

    [SerializeField] private Transform idlePoint;

    private void Start()
    {
        GetCashStack();
    }

    private void Update()
    {
        Controls();
    }
    
    

    void Controls()
    {
        ControlAnimation();

        if (currentCashStack && currentCashStack.CurrentStackCount > 0)
        {
            agent.SetDestination(currentCashStack.transform.position);
        }
        else
        {
            agent.SetDestination(idlePoint.position);
        }

        if (IsStopped())
        {
            if (currentCashStack && aiState == AiStates.BearStates.Collecting)
            {
                currentCashStack.RemoveAllStack();
                EconomyManager.Instance.AddCash(currentCashStack.RewardAmount, true); // sales cash
                currentCashStack = null;
                aiState = AiStates.BearStates.Idle;
            }
        }

        if (!currentCashStack && aiState == AiStates.BearStates.Idle)
        {
            currentTime += Time.deltaTime;
            if (currentTime >= .25f)
            {
                GetCashStack();
            }
        }
    }
    
    void ControlAnimation()
    {
        animationsControls.SetBool("walk", !IsStopped());
    }

    void GetCashStack()
    {
        if (aiState == AiStates.BearStates.Idle)
        {
            currentCashStack = gameCashStacks.FirstOrDefault(x => x.CurrentStackCount > 0);
            if(currentCashStack) aiState = AiStates.BearStates.Collecting;
        }
    }
    
    public bool IsStopped()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    private void OnDisable()
    {
        currentCashStack = null;
        currentTime = 0;
        aiState = AiStates.BearStates.Idle;
    }
}
