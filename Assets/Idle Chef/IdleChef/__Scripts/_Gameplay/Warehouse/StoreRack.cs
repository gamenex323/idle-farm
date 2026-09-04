using IdleChef;
using System.Collections;
using TMPro;
using UnityEngine;

namespace IdleChef
{ 
    public class StoreRack : StackHandler
{
    
    [Space(10)] [SerializeField] private Transform shelverPoint;

    #region Property

    public Transform ShelverPoint => shelverPoint;

    #endregion
    
    private void OnEnable()
    {
        onStackRemove += OnStackRemove;
    }

    private void OnDisable()
    {
        onStackRemove -= OnStackRemove;
    }

    private void Start()
    {
        //InitStack();
        
        TheGameManager.Instance.AddWareHouseRack(this);
    }

    void InitStack()
    {
        for (int i = 0; i < MaxStackCount; i++)
        {
            AddStack();
        }
    }

    void OnStackRemove()
    {
        //StartCoroutine(AddStackWithDelay());
        
        if (CurrentStackCount <= 0)
        {
            IdleChefOnboarding.Instance.UpdateStep(8);
        }
    }

    IEnumerator AddStackWithDelay()
    {
        yield return new WaitForSeconds(2f);
        AddStack();
    }
    
}

}