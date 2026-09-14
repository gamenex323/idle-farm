

using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;

namespace AlNasrReactors.Modules.Analytics
{
    public sealed class AnalyticsHandler : MonoBehaviour
    {
        //===================================================
        // FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] bool _isFirebaseReady = false;
        
        //===================================================
        // PROPERTIES
        //===================================================
        internal bool IsFirebaseReady => _isFirebaseReady;

        //===================================================
        // METHODS
        //===================================================
        internal void Init()
        {
            GameAnalytics.Initialize();
            GameAnalyticsILRD.SubscribeMaxImpressions();
            FirebaseInit();
#if Adjust
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnMaxAdRevenuePaidEvent;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnMaxAdRevenuePaidEvent;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnMaxAdRevenuePaidEvent;
            MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent += OnMaxAdRevenuePaidEvent;
            MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent += OnMaxAdRevenuePaidEvent;
#endif
        }//Init() end

#if Adjust
        private void OnMaxAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
        {
            if (impressionData == null) return;
            AdjustSdk.AdjustAdRevenue adjustAdRevenue = new AdjustSdk.AdjustAdRevenue("applovin_max_sdk");
            adjustAdRevenue.SetRevenue(impressionData.Revenue, "USD");
            adjustAdRevenue.AdRevenueNetwork = impressionData.NetworkName;
            adjustAdRevenue.AdRevenueUnit = impressionData.AdUnitIdentifier;
            adjustAdRevenue.AdRevenuePlacement = impressionData.Placement;

            AdjustSdk.Adjust.TrackAdRevenue(adjustAdRevenue);
        }
#endif

        private void FirebaseInit()
        {  
            AlNasrLogs.ShowMessage("Initializing Firebase!");
            
            Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    Firebase.FirebaseApp app = Firebase.FirebaseApp.DefaultInstance;
                    AlNasrLogs.ShowMessage("Firebase is ready!");
                    _isFirebaseReady = true;
                }//if end
                else
                {
                    AlNasrLogs.ShowError(System.String.Format("Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                }//else end
            });
        }//FirebaseInit() end

        internal void GameStartAnalytics(int levelNo, string mode = null) =>
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, mode ?? "Levels", $"Level_{levelNo}");

        internal void GameFailAnalytics(int levelNo, string mode = null) =>
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, mode ?? "Levels", $"Level_{levelNo}");

        internal void GameCompleteAnalytics(int levelNo, string mode = null) =>
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, mode ?? "Levels", $"Level_{levelNo}");

    }//class end
    
}//namespace end
