

using UnityEngine;
using UnityEngine.Purchasing;
using System.Collections.Generic;
using AlNasrReactors.Base;
using AlNasrReactors.InApp.Data;
using AlNasrReactors.Modules.Settings;

namespace AlNasrReactors.Modules.InApp
{
    public sealed class InAppManager : AlNasrModuleSingleton<InAppManager>, IStoreListener
    { 
        //===================================================
        // PRIVATE FIELDS
        //===================================================
        bool _canPurchase = false;

        CallBack _initCallBack;
        CallBack _success;
        CallBack _fail;

        InAppProduct product = null;

        IStoreController storeController = null;


        //===================================================
        // PROPERTIES
        //===================================================
        public bool IsInitialized => storeController == null ? false : true;

        

        #region Storelistner Callbacks

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            AlNasrLogs.ShowError("IAP Initialized Failed due to => " + error);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            AlNasrLogs.ShowError("IAP Initialized Failed due to => " + error + " " + message);
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            AlNasrLogs.ShowError("Purchase Failed due to => " + failureReason);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            var product = purchaseEvent.purchasedProduct;
            AlNasrLogs.ShowMessage("Product Purchsed with id => " + product.definition.id);
            this._success?.Invoke();

            return PurchaseProcessingResult.Complete;
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extension)
        {
            storeController = controller;

            this._initCallBack?.Invoke();   

            _canPurchase = true;

            AlNasrLogs.ShowMessage("SDK~InApp Manager Initialized");
        }

        #endregion


        //===================================================
        // METHODS
        //===================================================
        internal void Init(CallBack callBack)
        {
            AlNasrLogs.ShowMessage("Initializing IAP");

            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            List<InAppProduct> products = new();
            AlNasrSDKSettings.Instance.GetInApps.ForEach(x => products.Add(x));
            if (products != null)
            {
                foreach (var id in products)
                {
                    if (string.IsNullOrEmpty(id.ID))
                    {
                        AlNasrLogs.ShowError("SDK~In App IDs not defined!");
                        return;
                    }//if end
                    else
                    {
                        builder.AddProduct(id.ID, id.productType);
                    }
                }//loop end

                UnityPurchasing.Initialize(this, builder);
            }//if end
            else
            {
                AlNasrLogs.ShowError("SDK~In App IDs not defined!");
            }//esle end
            this._initCallBack = callBack;
        }//Init end


        internal void BuyInApp(int id, CallBack success, CallBack failCallback = null)
        {
            if (!IsInAppIdIsInRange(id))
            {
                AlNasrLogs.ShowError("SDK~In App is ID not in range!");
                return;
            }//if end
            string inAppId = AlNasrSDKSettings.Instance.GetInApps[id].ID;
            AlNasrLogs.ShowMessage("SDK~Buying In App" + id);

#if UNITY_EDITOR
            success?.Invoke();
#endif

            if (_canPurchase is false)
                return;

            product = GetProduct(id);
            if (product is not null)
            {
                storeController.InitiatePurchase(product.ID);
                this._success = success;
                this._fail = failCallback;
            }//if end
        }//BuyInApp end

        internal void RestorePurchases(int id, IAPCallBackRestore callback)
        {
            if (!IsInAppIdIsInRange(id))
            {
                AlNasrLogs.ShowError("SDK~In App ID is not in range!");
                return;
            }//if end

            if (_canPurchase is false)
                return;

            _canPurchase = false;

            if (storeController != null)
            {
                var product = storeController.products.WithID(GetProduct(id).ID);
                if (product != null)
                {
                    if (product.hasReceipt)
                        callback?.Invoke();
                }//if end
            }// if end
        }//RestorePurchases end


        private InAppProduct GetProduct(int id)
        {
            return AlNasrSDKSettings.Instance.GetInApps[id];
        }//GetProduct end

        private bool IsInAppIdIsInRange(int id)
        {
            return id > 0 && id < AlNasrSDKSettings.Instance.GetInApps.Count;
        }//IsInAppIdIsInRange end

    }
}


    