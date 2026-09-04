using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using UnityEngine;

public class RemoteConfigManager : MonoBehaviour
{
    public static event Action<FirebaseRemoteConfig> FirebaseRemoteConfigLoadedEvent;

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    async void Start()
    {
        await InitializeFirebase();
    }

    async Task InitializeFirebase()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            Debug.Log("Firebase Initialized");

            await FetchRemoteConfig();
        }
        else
        {
            Debug.LogError("Firebase Dependency Error: " + dependencyStatus);

            FirebaseRemoteConfigLoadedEvent?.Invoke(null);
        }
    }

    async Task FetchRemoteConfig()
    {
        try
        {
            // Fetch immediately for testing
            await FirebaseRemoteConfig.DefaultInstance
                .FetchAsync(TimeSpan.Zero);

            // Activate fetched values
            await FirebaseRemoteConfig.DefaultInstance
                .ActivateAsync();

            Debug.Log("Remote Config Fetched Successfully");

            FirebaseRemoteConfigLoadedEvent?.Invoke(
                FirebaseRemoteConfig.DefaultInstance);
        }
        catch (Exception e)
        {
            Debug.LogError("Remote Config Fetch Failed: " + e);

            FirebaseRemoteConfigLoadedEvent?.Invoke(null);
        }
    }
}