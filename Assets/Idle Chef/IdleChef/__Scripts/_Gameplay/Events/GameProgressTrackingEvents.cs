using UnityEngine;
using System.Collections.Generic;
using IdleChef;

// using GameAnalyticsSDK;
// using Firebase;
// using Firebase.Analytics;
// using Firebase.Extensions;

public class GameProgressTrackingEvents : SingletonBase<GameProgressTrackingEvents>
{
    private bool firebaseInitialized = false;

    [SerializeField] private bool canSendEvent;

    void Start()
    {
        // Initialize GameAnalytics
        // GameAnalytics.Initialize();
        //
        // // Initialize Firebase
        //
        // FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        // {
        //     if (task.Result == DependencyStatus.Available)
        //     {
        //         FirebaseApp app = FirebaseApp.DefaultInstance;
        //         firebaseInitialized = true;
        //         Debug.Log("Firebase is ready.");
        //     }
        //     else
        //     {
        //         Debug.LogError($"Could not resolve all Firebase dependencies: {task.Result}");
        //     }
        // });
    }

    public void LogProgressionEvent(string progressionName, float areaPrice, float playerRemainingCash)
    {
        if(!canSendEvent)
            return;
        
        // Prepare event details
        SetCount("ProgressionEventDetails");
        var eventDetails = new Dictionary<string, object>
        {
            {"Level_Id", GetCount("ProgressionEventDetails").ToString()},
            { "Progression_Name", progressionName},
            {"Area_Price", areaPrice.ToString("F0")},
            { "Player_Cash", playerRemainingCash.ToString("F0")}
        };
        
        // Log event to GameAnalytics
        
       // GameAnalytics.NewDesignEvent("Game_Progression", eventDetails);
       //
       //  // Log event to Firebase
       //  
       //  if (firebaseInitialized)
       //  {
       //      Parameter[] firebaseParams = new Parameter[eventDetails.Count];
       //      int index = 0;
       //      foreach (var detail in eventDetails)
       //      {
       //          firebaseParams[index++] = new Parameter(detail.Key, detail.Value.ToString());
       //      }
       //      FirebaseAnalytics.LogEvent("Game_Progression", firebaseParams);
       //  }
       //  else
       //  {
       //      Debug.LogWarning("Firebase is not initialized. Event not logged.");
       //  }
#if UNITY_EDITOR
        foreach (var key in eventDetails)
        {
            Debug.Log($"{key} : {key.Value}");
        }
#endif
        
    }
    
    public void UpgradeEvent(string upgradeName, string upgradeType, float upgradePrice, float playerRemainingCash, string upgradeUsingAd)
    {
        if(!canSendEvent)
            return;
        // Prepare event details
        SetCount("UpgradeEvent" + upgradeName);
        
        var eventDetails = new Dictionary<string, object>
        {
            {"Level_Id", GetCount("ProgressionEventDetails").ToString()},
            {"Upgrade_count", GetCount("UpgradeEvent" + upgradeName).ToString()},
            {"Player", upgradeName},
            {"Upgrade_Type", upgradeType},
            {"Upgrade_Price", upgradePrice.ToString("F0")},
            {"Player_Cash", playerRemainingCash.ToString("F0")},
            {"Upgrade_With", upgradeUsingAd}
        };
        
        // Log event to GameAnalytics
        // GameAnalytics.NewDesignEvent("Upgrade_Event", eventDetails);
        //
        // // Log event to Firebase
        // if (firebaseInitialized)
        // {
        //     Parameter[] firebaseParams = new Parameter[eventDetails.Count];
        //     int index = 0;
        //     foreach (var detail in eventDetails)
        //     {
        //         firebaseParams[index++] = new Parameter(detail.Key, detail.Value.ToString());
        //     }
        //     FirebaseAnalytics.LogEvent("Upgrade_Event", firebaseParams);
        // }
        // else
        // {
        //     Debug.LogWarning("Firebase is not initialized. Event not logged.");
        // }
#if UNITY_EDITOR
        foreach (var key in eventDetails)
        {
            Debug.Log($"{key} : {key.Value}");
        }
#endif
        
    }
    public void CustomerServeEvent()
    {
        if(!canSendEvent)
            return;
        // Prepare event details
        SetCount("CustomerServe");
        var eventDetails = new Dictionary<string, object>
        {
            { "Customer_Serve", "Customer_Served"},
            { "Total_Customers_Served", GetCount("CustomerServe").ToString()}
        };
        
        // Log event to GameAnalytics
        // GameAnalytics.NewDesignEvent("Customer_Serve", eventDetails);
        //
        // // Log event to Firebase
        // if (firebaseInitialized)
        // {
        //     Parameter[] firebaseParams = new Parameter[eventDetails.Count];
        //     int index = 0;
        //     foreach (var detail in eventDetails)
        //     {
        //         firebaseParams[index++] = new Parameter(detail.Key, detail.Value.ToString());
        //     }
        //     FirebaseAnalytics.LogEvent("Customer_Serve", firebaseParams);
        // }
        // else
        // {
        //     Debug.LogWarning("Firebase is not initialized. Event not logged.");
        // }
#if UNITY_EDITOR
        foreach (var key in eventDetails)
        {
            Debug.Log($"{key} : {key.Value}");
        }
#endif
        
    }
    
    public void HireWorker(string hiredWith)
    {
        if(!canSendEvent)
            return;
        // Prepare event details
        SetCount("WorkerHired");
        var eventDetails = new Dictionary<string, object>
        {
            {"Level_Id", GetCount("ProgressionEventDetails").ToString()},
            {"Hired", "Worker"},
            {"Total_Workers", GetCount("WorkerHired").ToString()},
            {"Hired_With",hiredWith}
        };
        
        // Log event to GameAnalytics
        // GameAnalytics.NewDesignEvent("Worker_Hired", eventDetails);
        //
        // // Log event to Firebase
        // if (firebaseInitialized)
        // {
        //    Parameter[] firebaseParams = new Parameter[eventDetails.Count];
        //     int index = 0;
        //     foreach (var detail in eventDetails)
        //     {
        //         firebaseParams[index++] = new Parameter(detail.Key, detail.Value.ToString());
        //     }
        //     FirebaseAnalytics.LogEvent("Worker_Hired", firebaseParams);
        // }
        // else
        // {
        //     Debug.LogWarning("Firebase is not initialized. Event not logged.");
        // }
#if UNITY_EDITOR
        foreach (var key in eventDetails)
        {
            Debug.Log($"{key} : {key.Value}");
        }
#endif
        
    }
    
    public void PowerUp(string name)
    {
        if(!canSendEvent)
            return;
        var eventDetails = new Dictionary<string, object>
        {
            {"Level_Id", GetCount("ProgressionEventDetails").ToString()},
            {"PowerUp", name},
        };
        
        // Log event to GameAnalytics
        // GameAnalytics.NewDesignEvent("Power_Up", eventDetails);
        //
        // // Log event to Firebase
        // if (firebaseInitialized)
        // {
        //     Parameter[] firebaseParams = new Parameter[eventDetails.Count];
        //     int index = 0;
        //     foreach (var detail in eventDetails)
        //     {
        //         firebaseParams[index++] = new Parameter(detail.Key, detail.Value.ToString());
        //     }
        //     FirebaseAnalytics.LogEvent("Power_Up", firebaseParams);
        // }
        // else
        // {
        //     Debug.LogWarning("Firebase is not initialized. Event not logged.");
        // }
#if UNITY_EDITOR
        foreach (var key in eventDetails)
        {
            Debug.Log($"{key} : {key.Value}");
        }
#endif
        
    }


    #region Data

    void SetCount(string key)
    {
        IdleChefGameData.SetInt(key, GetCount(key) + 1);
    }

    int GetCount(string key)
    {
        return IdleChefGameData.GetInt(key);
    }
    
    

    #endregion
}
