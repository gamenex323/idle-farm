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

   // [Customers] NewGameplay: the start stays calm (3 customers); from the 2nd shelf on, 2 more at once
   // [Customers] NewGameplay: the store grows with every new item: 3 customers with 1 item, 5 with 2, then +1
   // per extra item (max 9). Previous gameplay unchanged.
   // [Customers] RC "customerCount" (3/4/5, default 5) sets the start; 3 = the previous v10 flow
   public int StoreCapacity => ABTestConfig.NewGameplay
      ? (itemRacks.Count <= 1 ? ABTestConfig.CustomerCount : Mathf.Min(9, ABTestConfig.CustomerCount + itemRacks.Count))
      : itemRacks.Count * 3;
   public int RackCount => itemRacks.Count;

   public IReadOnlyList<ItemPlacementRacks> ItemRacks => itemRacks; // [Pickups] reward scaling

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
      bool showMart;
      if (ABTestConfig.Mart2NeedsProgress)
         showMart = Mart2Unlocked();
      else
         showMart = PlayerPrefs.GetFloat("GameTime") >= RemoteConfigController.Instance.timeToSwitchMartButtonActive;
      if (martSwitcher.activeSelf != showMart)
      {
         martSwitcher.SetActive(showMart);
         if (showMart) { martSwitcher.transform.localScale = Vector3.zero; martSwitcher.transform.DOScale(1f, .5f).SetEase(Ease.OutBack); }
      }
   }

   // [Mart2] new installs: mart 2 opens only after 75% of mart 1's unlockable areas are unlocked
   // (then stays open, also inside mart 2 to come back)
   const string Mart2OpenKey = "NF_Mart2Open";
   const float Mart2Share = .75f;
   GameItemsUnlocker[] _unlockers;
   float _martCheck;

   bool Mart2Unlocked()
   {
      if (PlayerPrefs.GetInt(Mart2OpenKey, 0) == 1) return true;
      if (!UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("1")) return true; // already in mart 2
      _martCheck -= Time.unscaledDeltaTime;
      if (_martCheck > 0) return false;
      _martCheck = 1f;
      if (_unlockers == null) _unlockers = FindObjectsByType<GameItemsUnlocker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
      if (_unlockers.Length == 0) return false;
      int done = 0;
      foreach (var u in _unlockers) if (u && u.IsUnlocked) done++;
      if (done < Mathf.CeilToInt(_unlockers.Length * Mart2Share)) return false;
      PlayerPrefs.SetInt(Mart2OpenKey, 1);
      GameProgressTrackingEvents.Instance?.LogProgressionEvent("Mart2_Opened", done, EconomyManager.Instance.GameEconomy);
      return true;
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
      if (!ABTestConfig.NewGameplay)
         return Mathf.Clamp(Mathf.Max(itemRacks.Count, ABTestConfig.CustomerMinItems), 1, 3); // previous gameplay, unchanged
      // [Fix] customers used to order one item per shelf owned, so with 2 shelves (burger + popcorn) EVERY
      // customer bought 2. Now each customer buys 1, and 1 in 4 (AB_CustomerExtraItemChance) buys 2 once a
      // 2nd shelf is open.
      var count = ABTestConfig.CustomerMinItems;
      if (itemRacks.Count >= 2 && ABTestConfig.CustomerExtraItemChance > 0f && Random.value < ABTestConfig.CustomerExtraItemChance) count++;
      return Mathf.Clamp(count, 1, 3);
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
   
   // [PathFix] next free standing point on a rack the customer has not visited yet (round-robin start keeps
   // customers spread over the racks). Returns null when every rack was visited or has no free spot.
   public CustomerRackStandingPoint GetCustomerPointExcluding(ICollection<ItemPlacementRacks> visited)
   {
      int n = itemRacks.Count;
      for (int k = 0; k < n; k++)
      {
         var rack = itemRacks[(currentAssignedRack + k) % n];
         if (!rack || (visited != null && visited.Contains(rack))) continue;
         var p = rack.GetDestination();
         if (p)
         {
            currentAssignedRack += k + 1;
            return p;
         }
      }
      return null;
   }

   public CustomerRackStandingPoint GetCustomerPoint(ItemsNames itemsNames)
   {
      return itemRacks.FirstOrDefault(x => x.stackItemNames == itemsNames)?.GetDestination();
   }

   // [QueueFix] Before: strict round-robin, so half the customers went to a counter with nobody serving it and
   // waited there. Now: a counter that is being served (cashier or player there) is always preferred; among
   // those, the shortest line wins. With nobody serving anywhere, the main (first) counter is used.
   public InGameCashCounter GetCashCounterPoint()
   {
      InGameCashCounter best = null;
      int bestScore = int.MaxValue;
      for (int i = 0; i < cashCounters.Count; i++)
      {
         var c = cashCounters[i];
         if (!c || !c.isActiveAndEnabled) continue;
         int score = c.CustomersOnThiRack + (c.IsServed ? 0 : 1000) + i; // + i: ties go to the first counter
         if (score < bestScore) { bestScore = score; best = c; }
      }
      if (!best) best = cashCounters[currentAssignedCashCounter % cashCounters.Count];
      currentAssignedCashCounter++;
      return best;
   }

   public ItemPlacementRacks GetItemRackForShelver()
   {
      float lowestValue = itemRacks.Min(item => item.InventoryStockPercentage);
      ItemPlacementRacks placementRacks = itemRacks.FirstOrDefault(item => item.InventoryStockPercentage == lowestValue && item.shelverOnRack == false);
      return placementRacks;
   }
   
   public ItemPlacementRacks GetItemRackForShelverOnLowStack()
   {
      if (itemRacks.Count == 0) return null; // no shelf unlocked yet (was a divide-by-zero)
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