//Copyright © 2024 Hub Reactors. All rights reserved.
using Sirenix.Serialization;

namespace IdleChef
{
using IdleChef;
using Sirenix.OdinInspector;
using UnityEngine;

public class GiveStackToPlayer : MonoBehaviour
{
    [SerializeField] [ReadOnly] private MainPlayerStack mainPlayerStack;
    [SerializeField] [ReadOnly] private StackHandler stackHandler;
    public StackHandler StackHandler => stackHandler;
    
    private void Start()
    {
        stackHandler = GetComponent<StackHandler>();
    }

    void OnPlayerEnter(Collider other)
    {
        if (mainPlayerStack)
        {
            mainPlayerStack.SetStackGiver(this);
        }
        else
        {
            mainPlayerStack = other.GetComponent<MainPlayerStack>();
            mainPlayerStack.SetStackGiver(this);
        }
        
        mainPlayerStack.SetStackItems(stackHandler.stackItemNames, stackHandler.requiredStackItemNames);
    }

    void OnPlayerExit()
    {
        if (mainPlayerStack)
        {
            mainPlayerStack.SetStackGiver(null);
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerEnter(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerExit();
        }
    }
}

}