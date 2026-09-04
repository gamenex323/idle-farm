using IdleChef;
using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace IdleChef
{


public class MainPlayerStack : StackHandler
{
   [Space(10)] [ReadOnly] [SerializeField] private GiveStackToPlayer giveStackToPlayer;
   [Space(10)] [ReadOnly] [SerializeField] private GetStackFromPlayer getStackFromPlayer;

   [Space(10)] [ReadOnly] [SerializeField] private IdleChefStoreSettings idleChefStoreSettings;

   [SerializeField] [ReadOnly] private float currentTime;

   private int _currentStackCount;
   
   #region UNITY

   private void OnEnable()
   {
      onStackAdd += OnStackAdd;
      onStackRemove += OnStackRemove;
      IdleChefEventController.OnStackBooster += OnStackBoost;
      IdleChefEventController.OnStackBoosterComplete += OnStackBoostComplete;
   }

   private void OnDisable()
   {
      onStackAdd -= OnStackAdd;
      onStackRemove -= OnStackRemove;
      IdleChefEventController.OnStackBooster -= OnStackBoost;
      IdleChefEventController.OnStackBoosterComplete -= OnStackBoostComplete;
   }

   private void Start()
   {
      GetStoreInformation();
   }

   private void Update()
   {
      if(Input.GetMouseButton(0))
         return;
      
      GetStack();
      GiveStack();
   }

   #endregion

   #region Control

   void GetStoreInformation()
   {
      idleChefStoreSettings = IdleChefStoreSettings.Instance;
   }

   public void SetStackGiver(GiveStackToPlayer giveStackToPlayer)
   {
      this.giveStackToPlayer = giveStackToPlayer;
   }

   public void SetStackGetter(GetStackFromPlayer getStackFromPlayer)
   {
      this.getStackFromPlayer = getStackFromPlayer;
   }

   void GetStack()
   {
      if (giveStackToPlayer)
      {
         currentTime += Time.deltaTime;
         
         if (currentTime >= idleChefStoreSettings.stackExchangeTime)
         {
            if (giveStackToPlayer.StackHandler.HasStack(stackItemNames) && HasSpace())
            {
               AddStack(giveStackToPlayer.StackHandler.GetLastChildPosition(), giveStackToPlayer.StackHandler.GetLastChildRotation());
               giveStackToPlayer.StackHandler.RemoveStack(stackItemNames);
               SoundsHandler.Instance.PlaySfx("pick");
            }
            currentTime = 0;
         }
      }
   }

   void GiveStack()
   {
      if (getStackFromPlayer)
      {
         currentTime += Time.deltaTime;
         if (currentTime >= idleChefStoreSettings.stackExchangeTime)
         {
            if (HasStack(getStackFromPlayer.StackHandler.requiredStackItemNames) && getStackFromPlayer.StackHandler.HasSpace())
            {
               getStackFromPlayer.StackHandler.AddStack(GetLastChildPosition(), GetLastChildRotation());
               RemoveStack(requiredStackItemNames);
               SoundsHandler.Instance.PlaySfx("drop");
            }
            else if (!getStackFromPlayer.StackHandler.HasSpace())
            {
               //RemoveStack(requiredStackItemNames);
            }
            currentTime = 0;
         }
      }
   }

   void OnStackAdd()
   {
      if (CurrentStackCount >= MaxStackCount-1)
      {
         IdleChefOnboarding.Instance.UpdateStep(6);
      }
   }

   void OnStackRemove()
   {
      if (CurrentStackCount <= 0)
      {
         IdleChefOnboarding.Instance.UpdateStep(7);
      }
   }

   void OnStackBoost()
   {
      _currentStackCount = MaxStackCount;
      SetMaxStack(_currentStackCount * 2);
   }

   void OnStackBoostComplete()
   {
      SetMaxStack(_currentStackCount);
   }

   #endregion

   #region Testing


   [Button("Add Stack")]
   public void AddStackOnClick()
   {
      AddStack();
   }

   #endregion
   
}

}