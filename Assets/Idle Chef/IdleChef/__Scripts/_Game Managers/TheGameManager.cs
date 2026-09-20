using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace IdleChef
{


public class TheGameManager : SingletonBase<TheGameManager>
{

   [SerializeField] private List<ItemPlacementRacks> itemRacks = new List<ItemPlacementRacks>();
   [SerializeField] private List<StoreRack> warehouseRacks = new List<StoreRack>();
   [SerializeField] private List<InGameCashCounter> cashCounters = new List<InGameCashCounter>();

   [SerializeField] private AcheivementsManager achievementsManager;

   [SerializeField] private GameObject bear;
   
   [SerializeField] private int currentCustomerInStore;

   private int currentAssignedRack;
   private int currentAssignedCashCounter;
   private int currentAssignedWareHouse;
   private int losingCustomers;
   private int shelverRackOnLowStack;
   
    public GameObject martSwitcher;
   
   [ShowInInspector] public string DataKey => IdleChefGameData.id;

   #region Properties

   public int StoreCapacity => itemRacks.Count * 3;

   #endregion
   

   private void OnEnable()
   {
      IdleChefEventController.onCustomerSpawn += OnCustomerSpawn;
      IdleChefEventController.onCustomerDeSpawn += OnCustomerDeSpawn;
      IdleChefEventController.OnBearHire += OnBearHire;
      IdleChefEventController.OnBearHireComplete += OnBearTimeComplete;
      IdleChefEventController.OnCustomerLose += OnCustomerLose;
   }

   private void OnDisable()
   {
      IdleChefEventController.onCustomerSpawn -= OnCustomerSpawn;
      IdleChefEventController.onCustomerDeSpawn -= OnCustomerDeSpawn;
      IdleChefEventController.OnBearHire -= OnBearHire;
      IdleChefEventController.OnBearHireComplete -= OnBearTimeComplete;
      IdleChefEventController.OnCustomerLose -= OnCustomerLose;
   }

   private void Start()
   {
      DataFileHandler.LoadItemPrices();
   }

   private void Update()
   {
      PlayerPrefs.SetFloat("GameTime",  PlayerPrefs.GetFloat("GameTime") + Time.deltaTime);
      //print("Game Time: " + PlayerPrefs.GetFloat("GameTime"));
      if (PlayerPrefs.GetFloat("GameTime") >= RemoteConfigController.Instance.timeToSwitchMartButtonActive)
      {
         martSwitcher.SetActive(true);
      }
      else
      {
         martSwitcher.SetActive(false);
      }
   }

   
   #region Controls
   
   #region Racks Addition

   public void AddCashCounter(InGameCashCounter c)
   {
      cashCounters.Add(c);
   }

   public void RemoveCashCounter(InGameCashCounter c)
   {
      cashCounters.Remove(c);
   }

   public void AddItemRack(ItemPlacementRacks r)
   {
      itemRacks.Add(r);
   }

   public void RemoveItemRack(ItemPlacementRacks r)
   {
      itemRacks.Remove(r);
   }

   public void AddWareHouseRack(StoreRack r)
   {
      warehouseRacks.Add(r);
   }
   
   public void RemoveWareHouseRack(StoreRack r)
   {
      warehouseRacks.Remove(r);
   }

   public int GetRandomItemBuyCount()
   {
      return Mathf.Clamp(itemRacks.Count, 1, 3);
   }

   public (int, int) GetRacksCounts()
   {
      return (Random.Range(0, itemRacks.Count),itemRacks.Count);
   }
   
   public ItemsNames GetItem(int count)
   {
      return itemRacks[count].stackItemNames;
   }

   #endregion

   #region Modules

   public bool CanSpawnCustomer()
   {
      return currentCustomerInStore < StoreCapacity;
   }

   public CustomerRackStandingPoint GetCustomerPoint()
   {
      CustomerRackStandingPoint p = itemRacks[currentAssignedRack % itemRacks.Count].GetDestination();
      currentAssignedRack++;
      return p;
   }
   
   public CustomerRackStandingPoint GetCustomerPoint(ItemsNames itemsNames)
   {
      return itemRacks.FirstOrDefault(x => x.stackItemNames == itemsNames)?.GetDestination();
   }

   public InGameCashCounter GetCashCounterPoint()
   {
      InGameCashCounter c = cashCounters[currentAssignedCashCounter % cashCounters.Count];
      currentAssignedCashCounter++;
      return c;
   }

   public ItemPlacementRacks GetItemRackForShelver()
   {
      float lowestValue = itemRacks.Min(item => item.InventoryStockPercentage);
      ItemPlacementRacks placementRacks = itemRacks.FirstOrDefault(item => item.InventoryStockPercentage == lowestValue && item.shelverOnRack == false);
      return placementRacks;
   }
   
   public ItemPlacementRacks GetItemRackForShelverOnLowStack()
   {
      shelverRackOnLowStack++;
      ItemPlacementRacks placementRacks = itemRacks[shelverRackOnLowStack % itemRacks.Count];
      return placementRacks;
   }

   public StoreRack GetWareHouse(ItemsNames itemNames)
   {
      return warehouseRacks.FirstOrDefault(x => x.stackItemNames == itemNames && x.CurrentStackCount > 0);
   }

   public void OnCustomerSpawn()
   {
      currentCustomerInStore++;
   }

   public void OnCustomerDeSpawn()
   {
      if (currentCustomerInStore > 0) currentCustomerInStore--;
   }

   public void OnBearHire()
   {
      bear.SetActive(true);
   }

   void OnBearTimeComplete()
   {
      bear.SetActive(false);
   }

   public void SwitchToSecondMart()
   {
      achievementsManager.OnChangeScene();
      DOVirtual.DelayedCall(.1f, () =>
      {
         SceneManager.LoadScene(2);
      });
   }

   public void SwitchToFirstMart()
   {
      achievementsManager.OnChangeScene();
      DOVirtual.DelayedCall(.1f, () =>
      {
         SceneManager.LoadScene(1);
      });
   }

   void OnCustomerLose()
   {
      losingCustomers++;
      if (losingCustomers % 5 == 0)
      {
         IdleChefEventController.PlayAlarm?.Invoke("You Are Losing Customers");

         if (GetHiring() < 3)
         {
            DOVirtual.DelayedCall(120f, () =>
            {
               if (GetHiring() < 3)
               {
                  PlayAlarm("Hire Worker");
               }
            });
         }
      }
   }

   public void PlayAlarm(string msg)
   {
      IdleChefEventController.PlayAlarm?.Invoke(msg);
   }

   int GetHiring()
   {
      return IdleChefGameData.GetInt("HiredShelvers");
   }
   

   #endregion
   
   #endregion
   
}

}