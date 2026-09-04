namespace IdleChef
{
using IdleChef;
using Sirenix.OdinInspector;
using UnityEngine;

public class GetStackFromPlayer : MonoBehaviour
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
            mainPlayerStack.SetStackGetter(this);
        }
        else
        {
            mainPlayerStack = other.GetComponent<MainPlayerStack>();
            mainPlayerStack.SetStackGetter(this);
        }
        
        mainPlayerStack.SetStackItems(stackHandler.stackItemNames, stackHandler.requiredStackItemNames);
    }

    void OnPlayerExit()
    {
        if (mainPlayerStack)
        {
            mainPlayerStack.SetStackGetter(null);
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