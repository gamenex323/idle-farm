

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
        }//Init() end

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
