

using System;
using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;
using System.Threading.Tasks;
using AlNasrReactors.Modules.Events;
using AlNasrReactors.Base;

#if UNITY_IOS || UNITY_IPHONE
using UnityEngine.iOS;
#endif

// AppLovin MAX for App Open Ads
// using AppLovinMax.Scripts.AppLovinMax;
// using AppLovinMax.Scripts.MaxSdk;

namespace AlNasrReactors.Modules.Ads
{
    /// <summary>
    /// App Open Ad handler using AppLovin MAX instead of Google Mobile Ads directly.
    /// This eliminates compatibility issues between Google Mobile Ads and AppLovin MAX mediation.
    /// </summary>
    public sealed class AppOpenAd : MonoBehaviour
    {
        //===================================================
        // FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] string _appOpenAdID = null;

        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private bool _isAdLoading = false;
        private bool _isAdLoaded = false;
        private CallBack _initCallback = null;

        //===================================================
        // METHODS
        //===================================================
        internal void Init(string appOpenId, CallBack callBack)
        {
            _appOpenAdID = appOpenId;
            _initCallback = callBack;

            if(string.IsNullOrEmpty(_appOpenAdID))
            {
                AlNasrLogs.ShowWarning("HDK~App Open Ad ID not configured!");
                callBack?.Invoke();
                return;
            }//if end

            AlNasrLogs.ShowMessage("HDK~Initializing App Open Ad with AppLovin MAX");
            
            // Wait for MAX to be initialized before proceeding
            if(MaxSdk.IsInitialized())
            {
                RegisterAppOpenEventHandlers();
                LoadAppOpenAd(callBack);
            }
            else
            {
                AlNasrLogs.ShowWarning("HDK~MAX SDK not initialized yet. App Open Ad will be ready when MAX initializes.");
                // The main initialization will call LoadAppOpenAd after MAX is ready
                RegisterAppOpenEventHandlers();
                callBack?.Invoke();
            }//else end
        }//Init() end

        #region App Open Ad
        private void LoadAppOpenAd(CallBack callBack = null)
        {
            if(string.IsNullOrEmpty(_appOpenAdID))
            {
                AlNasrLogs.ShowWarning("HDK~App Open Ad ID not set!");
                callBack?.Invoke();
                return;
            }//if end

            // if(Application.isEditor)
            // {
            //     AlNasrLogs.ShowMessage("HDK~Skipping App Open Ad load in editor");
            //     callBack?.Invoke();
            //     return;
            // }//if end

            if(_isAdLoading)
            {
                AlNasrLogs.ShowMessage("HDK~App Open Ad is already loading");
                return;
            }//if end

            _isAdLoading = true;
            _isAdLoaded = false;

            AlNasrLogs.ShowMessage("HDK~Loading App Open Ad with ID: " + _appOpenAdID);
            MaxSdk.LoadAppOpenAd(_appOpenAdID);
            
            callBack?.Invoke();
        }//LoadAppOpenAd() end

        internal void ShowAppOpenAd()
        {
            print("HDK~App OpenHDK");
            if(string.IsNullOrEmpty(_appOpenAdID))
            {
                print("HDK~App OpenHDK");
                AlNasrLogs.ShowWarning("HDK~App Open Ad ID not initialized!");
                return;
            }//if end
            print("HDK~App OpenHDK");

            if (!MaxSdk.IsAppOpenAdReady(_appOpenAdID))
            {
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.AppOpen, "MAX", null);
                AlNasrLogs.ShowWarning("HDK~App Open Ad is not ready yet");
                
                // Reload the ad if it's not ready
                if(!_isAdLoading)
                    LoadAppOpenAd();
                
                return;
            }//if end
            print("HDK~App OpenHDK");

            AlNasrLogs.ShowMessage("HDK~Showing App Open Ad");
            MaxSdk.ShowAppOpenAd(_appOpenAdID);
        }//ShowAppOpenAd() end

        private void RegisterAppOpenEventHandlers()
        {
            // Raised when the app open ad is loaded
            MaxSdkCallbacks.AppOpen.OnAdLoadedEvent += (string adUnitId, MaxSdkBase.AdInfo adInfo) =>
            {
                _isAdLoading = false;
                _isAdLoaded = true;
                AlNasrLogs.ShowMessage("HDK~App Open Ad loaded: " + adInfo);
            };

            // Raised when the app open ad load fails
            MaxSdkCallbacks.AppOpen.OnAdLoadFailedEvent += (string adUnitId, MaxSdkBase.ErrorInfo errorInfo) =>
            {
                _isAdLoading = false;
                _isAdLoaded = false;
                AlNasrLogs.ShowError("HDK~App Open Ad failed to load: " + errorInfo.Message);
                
                // Retry loading after a delay
                Invoke(nameof(RetryLoadAppOpenAd), 30f);
            };

            // Raised when the app open ad display failed
            MaxSdkCallbacks.AppOpen.OnAdDisplayFailedEvent += (string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo) =>
            {
                AlNasrLogs.ShowError("HDK~App Open Ad failed to display: " + errorInfo.Message);
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.AppOpen, "MAX", adInfo.NetworkName);
                
                // Reload for next time
                if(!_isAdLoading)
                    LoadAppOpenAd();
            };

            // Raised when the app open ad is closed
            MaxSdkCallbacks.AppOpen.OnAdHiddenEvent += (string adUnitId, MaxSdkBase.AdInfo adInfo) =>
            {
                AlNasrLogs.ShowMessage("HDK~App Open Ad closed");
                
                // Reload for next time
                if(!_isAdLoading)
                    LoadAppOpenAd();
            };

            // Raised when the app open ad generates revenue
            MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent += OnAppOpenAdRevenuePaid;

            // Raised when the app open ad is displayed
            MaxSdkCallbacks.AppOpen.OnAdDisplayedEvent += (string adUnitId, MaxSdkBase.AdInfo adInfo) =>
            {
                GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.AppOpen, adInfo.NetworkName, null);
                AlNasrLogs.ShowMessage("HDK~App Open Ad displayed from: " + adInfo.NetworkName);
            };

            // Raised when the app open ad is clicked
            MaxSdkCallbacks.AppOpen.OnAdClickedEvent += (string adUnitId, MaxSdkBase.AdInfo adInfo) =>
            {
                GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.AppOpen, adInfo.NetworkName, null);
                AlNasrLogs.ShowMessage("HDK~App Open Ad clicked");
            };
        }//RegisterAppOpenEventHandlers() end

        private async void OnAppOpenAdRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AlNasrLogs.ShowMessage("HDK~App Open Ad revenue paid: " + adInfo.Revenue);
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.AppOpen, adInfo.NetworkName, null);

            // Wait for Firebase to be ready
            while(AlNasrAdsManager.Instance.IsFirebaseReady is false)
            {
                await Task.Delay(1000);
            }//loop end

            FirebaseEvents.RevenuePaidEvent(adInfo);
        }//OnAppOpenAdRevenuePaid() end

        private void RetryLoadAppOpenAd()
        {
            if(!_isAdLoaded && !_isAdLoading)
            {
                LoadAppOpenAd();
            }//if end
        }//RetryLoadAppOpenAd() end

        #endregion

    }//class end
    
}//namespace end
