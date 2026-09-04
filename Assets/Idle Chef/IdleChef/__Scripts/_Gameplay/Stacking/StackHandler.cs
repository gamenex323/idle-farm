//Copyright © 2024 Hub Reactors. All rights reserved.
using IdleChef;
using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace IdleChef
{
    [RequireComponent(typeof(StackPositionsController))]
public class StackHandler : MonoBehaviour
{
    #region VAR

    public ItemsNames stackItemNames, requiredStackItemNames;
    
    [Space(10)]
    public IdleChefStoreSettings.TweenType tweenType;
    
    [Space(10)]
    [ReadOnly][SerializeField] private StackPositionsController formationController;
    
    [Space(10)]
    [SerializeField] private int maxStackCount;
    [Space(10)]
    
   
    public Dictionary<ItemsNames, List<GameObject>> itemsStack = new Dictionary<ItemsNames, List<GameObject>>();

    #region Events

    public Action onStackAdd, onStackRemove, onStackFull;
    
    #endregion
    
    
    #region Properties
    public int MaxStackCount => maxStackCount;
    public StackPositionsController FormationController => formationController;
    
    [ShowInInspector][DisplayAsString]
    public int CurrentStackCount
    {
        get
        {
            int totalCount = 0;
            foreach (var keyValuePair in itemsStack.Values)
            {
                totalCount += keyValuePair.Count;
            }

            return totalCount;
        }
    }

    #endregion

    #endregion

    #region UNITY

    private void OnValidate()
    {
        if (!formationController)
            formationController = GetComponent<StackPositionsController>();
    }

    #endregion

    #region Controls

    public void SetStackItems(ItemsNames itemNames, ItemsNames requiredStackItemNames)
    {
        stackItemNames = itemNames;
        this.requiredStackItemNames = requiredStackItemNames;
    }

    public void AddStack(Vector3 spawnPosition = default, Vector3 spawnRotation = default)
    {
        //Check if Stack is Full than Return => Start
        if (CurrentStackCount >= maxStackCount)
        {
            onStackFull?.Invoke();
            return;
        }
        //Check if Stack is Full than Return => End
        
        //Spawn Stack Item => Start
        var item = PoolingManager.Instance.Spawn(stackItemNames, formationController.StackPoint.position,
            formationController.StackPoint.rotation);
        
        item.transform.parent = formationController.StackPoint;
        
        //Spawn Stack Item => End
        
        //Stack Add Animation Or Positioning => Start
        if (spawnPosition != default)
        {
            if (formationController.listStack)
            {
                item.transform.PlayTween(tweenType, spawnPosition, formationController.DesiredPosition(CurrentStackCount), OnStackAdd,1.5f,0,formationController.Scale);
            }
            else
            {
                item.transform.PlayLocalTween(tweenType, spawnPosition, formationController.DesiredPosition(CurrentStackCount), OnStackAdd,1.5f,0,formationController.Scale);
            }
            item.transform.eulerAngles = spawnRotation;
            item.transform.DOLocalRotate(formationController.StackObjectRotationRotation,
                IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.Linear);
        }
        else
        {
            OnStackAdd();
        }
        //Stack Add Animation Or Positioning => End
        
        //Add Stack in Queue => Start
        if (!itemsStack.ContainsKey(stackItemNames))
        {
            List<GameObject> list = new List<GameObject>();
            list.Add(item);
            itemsStack.Add(stackItemNames, list);
        }
        else
        {
            itemsStack[stackItemNames].Add(item);
        }
        //Add Stack in Queue => End
    }

    public void OnStackAdd()
    {
        formationController.ArrangeFormation();
        onStackAdd?.Invoke();
    }
    
    public void RemoveStack(ItemsNames itemNames)
    {
        if (HasStack(itemNames))
        {
            var removeItem = itemsStack[itemNames][0];
            itemsStack[itemNames].Remove(removeItem);
            PoolingManager.Instance.DeSpawn(itemNames, removeItem);
            formationController.ArrangeFormation();
            onStackRemove?.Invoke();
        }
    }

    public bool HasStack(ItemsNames itemNames)
    {
        if (itemsStack.ContainsKey(itemNames))
        {
            return itemsStack[itemNames] != null && itemsStack[itemNames].Count > 0 && CurrentStackCount > 0;
        }
        return false;
    }

    public bool HasSpace()
    {
        return CurrentStackCount < maxStackCount;
    }
    
    public Vector3 GetLastChildPosition()
    {
        return formationController.GetLastObjectFromStackPoint().transform.position;
    }

    public Vector3 GetLastChildRotation()
    {
        return formationController.GetLastObjectFromStackPoint().transform.eulerAngles;
    }

    public Transform GetLastChild()
    {
        return formationController.GetLastObjectFromStackPoint().transform;
    }

    public void RemoveAllStack()
    {
        var stackCount = CurrentStackCount;
        if (stackCount > 0)
        {
            foreach (var key in itemsStack)
            {
                for (int i = 0; i < key.Value.Count; i++)
                {
                    RemoveStack(key.Key);
                }
            }
        }
    }

    public void RemoveAllCash()
    {
        var stackCount = CurrentStackCount;
        if (stackCount > 0)
        {
            for (int i = 0; i < stackCount; i++)
            {
                RemoveStack(stackItemNames);
            }
        }
    }

    public void SaveStackProgress(string key)
    {
        IdleChefGameData.SetInt(key, CurrentStackCount);
    }

    public int GetStackSavedProgress(string key)
    {
        return IdleChefGameData.GetInt(key);
    }

    public void SetMaxStack(int capacity)
    {
        maxStackCount = capacity;
    }

    public  void UpdateRackFormation(int max, int clm)
    {
        SetMaxStack(max);
        formationController.Columns = clm;
        formationController.InitGridIndexes();
        formationController.ArrangeFormation();
    }

    [Button("SetName")]
    public void SetName()
    {
        gameObject.name = stackItemNames.ToString();
    }
    
    public bool LastChildIsTweening()
    {
        return DOTween.IsTweening(GetLastChild());
    }

    #endregion
}

}