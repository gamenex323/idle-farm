
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using IdleChef;
public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance;

    private StoreController storeController;
      public bool removeAds;
    public InAppPurchaseScriptable InAppProduct;
    private int totalCoins = 0;


    // Product IDs (match Catalog)
    public static bool IsInitialized
    {
        get; private set;
    } = false;
    void Start()
    {
    }
    
    private async void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        await InitializeIAP();
    }
    private async Task InitializeIAP()
    {
        try

        {
            var options = new InitializationOptions().SetEnvironmentName("production");
            await UnityServices.InitializeAsync(options);

            storeController = UnityIAPServices.StoreController();
            storeController.OnStoreDisconnected += OnStoreDisconnected;
            storeController.OnProductsFetched += OnProductsFetched;
            storeController.OnProductsFetchFailed += OnProductsFetchFailed;
            storeController.OnPurchasesFetched += OnPurchasesFetched;
            storeController.OnPurchasesFetchFailed += OnPurchasesFetchFailed;

            storeController.OnPurchasePending += OnPurchasePending;
            storeController.OnPurchaseConfirmed += OnPurchaseConfirmed;
            storeController.OnPurchaseFailed += OnPurchaseFailed;

            storeController.OnPurchaseDeferred += OnPurchaseDeferred;

            await storeController.Connect();
            var InitialProductToFetch = BuildProductDefinitions();
            storeController.FetchProducts(InitialProductToFetch);


        }
        catch (System.Exception e)
        {
            Debug.LogError("IAP initialization failed: " + e);
        }
    }
    private List<ProductDefinition> BuildProductDefinitions()
    {
        // [IAP fix] fetch every product in the catalog (the No Ads product, index 3, was never fetched,
        // so "Remove Ads" purchases could not start)
        var products = new List<ProductDefinition>();
        foreach (var p in InAppProduct.products)
            products.Add(new ProductDefinition(p.productId, p.productType));
        return products;
    }
    void OnProductsFetched(List<Product> products)
    {
        Debug.Log("Products fetched: " + products.Count);
        storeController.FetchPurchases(); // get previous purchases

        foreach (var product in products)
        {
            // if (product.definition.id == UNLOCK_ALL)
            // {
               
              

            // }
            // else if (product.definition.id == REMOVE_ADS)
            // {
                
            // }

            string price = product.metadata.localizedPrice + " " + product.metadata.isoCurrencyCode;
            print($"Product available: {product.definition.id}, Price: {price}");
        }
    }

    void OnProductsFetchFailed(ProductFetchFailed error)
    {
        Debug.LogError("Products fetch failed: " + error);
    }
void OnPurchasesFetched(Orders purchases)
{
    IsInitialized = true;

    // Unity IAP v5: confirmed purchases are already resolved
    foreach (var order in purchases.ConfirmedOrders)
    {
        if (order?.Info?.PurchasedProductInfo == null)
            continue;

        foreach (var product in order.Info.PurchasedProductInfo)
        {
            Debug.Log("Restored product: " + product.productId);
            //ApplyEntitlement(product.productId);
        }
    }
    if(isManualRestore)
    {
       loadingOff();
        PurchaseUIManager.ins.purchaseSucessfullPanel.SetActive(false);
        PurchaseUIManager.ins.purchaseRestoreSucessfullPanel.SetActive(true);
        isManualRestore = false;
    }
}
    void OnPurchasesFetchFailed(PurchasesFetchFailureDescription error)
    {
        Debug.LogError("Purchases fetch failed: " + error);
        if(isManualRestore)
        {
            loadingOff();
            PurchaseUIManager.ins.purchaseRestoreFailedPanel.SetActive(true);
            isManualRestore = false;
            
        }
    }
    void OnPurchaseFailed(FailedOrder order)
    {
        loadingOff();
        PurchaseUIManager.ins.purchaseFailedPanel.SetActive(true); 
        if (order?.Info?.PurchasedProductInfo == null || order.Info.PurchasedProductInfo.Count == 0)
        {

            Debug.LogWarning($"Purchase failed: Unknown product, Reason: {order?.FailureReason}");
            return;

        }
        string id = order.Info.PurchasedProductInfo[0].productId;
        Debug.LogWarning($"Purchase failed: {id}, Reason: {order.FailureReason}, Message: {order.Details}");

    }
    public void BuyProduct(string productId)
    {
        
        try
        {
            storeController.PurchaseProduct(productId);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Purchase failed to start: " + e);
        }

    }
     public void PurchaseProduct(InAppPurchaseScriptable.ProductInfo productInfo)
    {
        PurchaseUIManager.ins.loadingPurchase.SetActive(true);
       // Invoke(nameof(loadingOff),3f);
        if (storeController != null)
        {
            try
        {
                Debug.Log($"Purchasing product: {productInfo.productId}");
                 storeController.PurchaseProduct(productInfo.productId);
                
            }
            catch (System.Exception e)
        {
            Debug.LogError("Purchase failed to start: " + e);
        }
        }
        else
        {
            Debug.LogError("Store controller is not initialized.");
            PurchaseUIManager.ins.loadingPurchase.SetActive(false);
            PurchaseUIManager.ins.failedToretrievePanel.SetActive(true);
            loadingOff();
        }
    }
    public void loadingOff()
    {
        if(PurchaseUIManager.ins)
        PurchaseUIManager.ins.loadingPurchase.SetActive(false);
    }
    void OnPurchasePending(PendingOrder order)
    {
        Debug.Log("Purchase pending: " + order);
        storeController.ConfirmPurchase(order);
    }
    void OnPurchaseDeferred(DeferredOrder order)
    {
        Debug.Log($"Purchase deferred for product: {order?.Info}");
    }

    void OnStoreDisconnected(StoreConnectionFailureDescription storeConnectionFailureDescription)
    {
        Debug.LogError("Store disconnected: " + storeConnectionFailureDescription);
    }

    void OnPurchaseConfirmed(Order order)
    {
        loadingOff();
        Debug.Log("Purchase completed: " + order);
        if (order?.Info?.PurchasedProductInfo != null && order.Info.PurchasedProductInfo.Count > 0)
        {
            foreach (var product in order.Info.PurchasedProductInfo)
            {
                ApplyEntitlement(product.productId);
            }
           
        }
            PurchaseUIManager.ins.purchaseSucessfullPanel.SetActive(true);

    }
    public bool IsTesting=false;
    void ApplyEntitlement(string productId)
{
                           //PurchaseUIManager.ins.purchaseSucessfullPanel.SetActive(true);

   foreach (var productInfo in InAppProduct.products)
            {
                if (productId == productInfo.productId)
                {
                    ProcessPurchase(productInfo);
                    loadingOff();
                  //  PurchaseUIManager.ins.purchaseSucessfullPanel.SetActive(true);
                    
                    
                }
            }
    }
      private void ProcessPurchase(InAppPurchaseScriptable.ProductInfo productInfo)
    {
        Debug.Log($"Processing purchase for: {productInfo.productId}");

        switch (productInfo.productType)
        {
            case ProductType.Consumable:
                ProcessConsumablePurchase(productInfo);
                break;
            case ProductType.NonConsumable:
                ProcessNonConsumablePurchase(productInfo);
                break;
            case ProductType.Subscription:
              //  ProcessSubscriptionPurchase(productInfo);
                break;
        }
    }
    // [Economy] cash inside the 3 packs follows the active economy (1000/2000/3000, or 1/3 with newLowEconomy)
    public static float PackCash(int pack) { return ABTestConfig.Price(1000f * (pack + 1)); }

      private void ProcessConsumablePurchase(InAppPurchaseScriptable.ProductInfo productInfo)
    {
        Debug.Log($"Consumable purchased: {productInfo.productId}. Reward: {productInfo.rewardMessage}");

        switch (productInfo.productId)
        {
           
            case "com.idlechef.gems1":
               EconomyManager.Instance.AddCash(PackCash(0));
               EconomyManager.Instance.AddGems(10);
               MainPlayer.Instance.PlayCashAddEffect(PackCash(0));
               //EconomyManager.Instance
                break;
            case "com.idlechef.gems2":
                EconomyManager.Instance.AddCash(PackCash(1));
                EconomyManager.Instance.AddGems(20);
               MainPlayer.Instance.PlayCashAddEffect(PackCash(1));              
                break;
            case "com.idlechef.gems3":
               EconomyManager.Instance.AddCash(PackCash(2));
               EconomyManager.Instance.AddGems(30);
               MainPlayer.Instance.PlayCashAddEffect(PackCash(2));               
                break;
            default:
                Debug.LogWarning($"No specific logic for InGameID: {productInfo.productId}");
                break;
        }
    }

    private void ProcessNonConsumablePurchase(InAppPurchaseScriptable.ProductInfo productInfo)
    {
        Debug.Log($"Non-consumable purchased: {productInfo.productId}. Reward: {productInfo.rewardMessage}");

        switch (productInfo.productId)
        {
            case "com.idlechef.noads":
                removeAds = true;
         
            PlayerPrefs.SetInt("RemoveAds", 1);
                AdsManager.Instance.OnRemoveADBought();
            if(PurchaseUIManager.ins)
                PurchaseUIManager.ins.removeAdsBtn.SetActive(false);

            //if banner is active and user bought remove ads the banner will automatically hide
            // HideBanner();
        
       
               // Advertisements.Instance.RemoveAds(true);//adeel
                Debug.Log("Ads removed.");
                break;
            default:
                Debug.LogWarning($"No specific logic for InGameID: {productInfo.productId}");
                break;
        }
    }
    public void AddCoins(int amount)
    {
       print("Amount to purchase"+amount);
        totalCoins += amount;
      //  BgsGameManagerAndroid.instance.GData.coins += amount;
        Debug.Log("TotalCoins: " + totalCoins);
    }
    bool isManualRestore = false;
public void RestorePurchases()
{
    PurchaseUIManager.ins.loadingPurchase.SetActive(true);

    if (!IsInitialized)
    {
            PurchaseUIManager.ins.loadingPurchase.SetActive(false);
             PurchaseUIManager.ins.purchaseRestoreFailedPanel.SetActive(true);

        Debug.LogWarning("IAP not initialized yet.");
        return;
    }

    try
    {
        isManualRestore = true;
        storeController.FetchPurchases();
        Debug.Log("Restore process started.");
    }
    catch (System.Exception e)
    {
         PurchaseUIManager.ins.loadingPurchase.SetActive(false);
            PurchaseUIManager.ins. purchaseRestoreFailedPanel.SetActive(true);
        Debug.LogError("Restore failed: " + e);
    }
}

}