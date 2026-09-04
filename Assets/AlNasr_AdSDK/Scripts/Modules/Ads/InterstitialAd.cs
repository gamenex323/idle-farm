

using System;
using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;
using System.Threading.Tasks;
using AlNasrReactors.Data;
using AlNasrReactors.Modules.Events;

#if UNITY_IOS || UNITY_IPHONE
using UnityEngine.iOS;
#endif

namespace AlNasrReactors.Modules.Ads
{
    public sealed class InterstitialAd : MonoBehaviour
    {
        //===================================================
        // PRIVATE FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] string _interstitialAdId = string.Empty;

        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private string   _adFailedMessage             = "null";
        private CallBack _interstitialSuccessCallBack = null;
        private CallBack _interstitialFailCallBack    = null;
        private int      _retryAttempt                = 0;

        //===================================================
        // METHODS
        //===================================================
        internal void Init(string interstitialAdId)
        {
            _interstitialAdId = interstitialAdId;
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent        += OnInterstitialLoadedEvent;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent    += OnInterstitialLoadFailedEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent     += OnInterstitialDisplayedEvent;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent        += OnInterstitialHiddenEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent       += OnInterstitialAdClickedEventEvent;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent   += InterstitialOnOnAdRevenuePaidEventAsync;
            LoadInterstitial();
        }//Init() end

        private void LoadInterstitial()
        {
            if(string.IsNullOrEmpty(_interstitialAdId))
            {
                AlNasrLogs.ShowWarning("Interstitial Ad not Initialized!");
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, "noInterstitialAvailable", _adFailedMessage);
                return;
            }//if end
                
            MaxSdk.LoadInterstitial(_interstitialAdId);
            GameAnalytics.NewAdEvent(GAAdAction.Request, GAAdType.Interstitial, null, null);
            AlNasrLogs.ShowMessage("HDK~Interstitial Requested");
        }//LoadInterstitial() end

        internal bool IsInterstitialReady()
        {
            if(string.IsNullOrEmpty(_interstitialAdId))
            {
                AlNasrLogs.ShowWarning("Interstitial Ad not Initialized!");
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, "noInterstitialAvailable", _adFailedMessage);
                return false;
            }//if end

            if(MaxSdk.IsInterstitialReady(_interstitialAdId) is false)
            {
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, "noInterstitialAvailable", _adFailedMessage);
                AlNasrLogs.ShowMessage("HDK~Interstitial No Ad Available");
            }//if end

            return MaxSdk.IsInterstitialReady(_interstitialAdId);
        }//IsInterstitialAvailable() end

        internal void ShowInterstitialAd(InterPlacement placement, CallBack successCallback, CallBack failCallback)
        {
            if (string.IsNullOrEmpty(_interstitialAdId))
            {
                AlNasrLogs.ShowWarning("Interstitial Ad not Initialized!");
                failCallback?.Invoke();
                LoadInterstitial();
                return;
            }//if end

            if (AlNasrAdsManager.Instance.RemoveAd)
                return;

            _interstitialSuccessCallBack = successCallback;
            _interstitialFailCallBack    = failCallback;
            
            if (IsInterstitialReady())
            {
                AlNasrLogs.ShowMessage("HDK~Interstitial Show Ad");
                MaxSdk.ShowInterstitial(_interstitialAdId, placement.ToString());
            }//if end
            else
            {
                _interstitialFailCallBack?.Invoke();
                _interstitialFailCallBack = null;
                LoadInterstitial();
            }//else end
        }//ShowInterstitial() end

        //===================================================
        // CALLBACK METHODS
        //===================================================
        private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Loaded, GAAdType.Interstitial, adInfo.NetworkName, adInfo.Placement);
            _retryAttempt = 0;
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad Loaded : " + adInfo);
        }//OnInterstitialLoadedEvent() end

        private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            _retryAttempt++;
            _adFailedMessage = errorInfo.Message;
            double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
            Invoke(nameof(LoadInterstitial), (float) retryDelay);
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad Load Failed : " + errorInfo);
        }//OnInterstitialLoadFailedEvent() end

        private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Interstitial, adInfo.NetworkName, adInfo.Placement);
        }//OnInterstitialDisplayedEvent() end

        private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, adInfo.NetworkName, adInfo.Placement);
            _interstitialFailCallBack?.Invoke();
            _interstitialFailCallBack = null;
            LoadInterstitial();
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad Failed to Display : " + adInfo);
        }//OnInterstitialAdFailedToDisplayEvent() end

        private void OnInterstitialAdClickedEventEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Interstitial, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad Clicked");
        }//OnInterstitialAdClickedEventEvent() end

        private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            _interstitialSuccessCallBack?.Invoke();
            _interstitialSuccessCallBack = null;
            LoadInterstitial();
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad Hidden : " + adInfo);
        }//OnInterstitialHiddenEvent() end

        private async void InterstitialOnOnAdRevenuePaidEventAsync(string adUnitId, MaxSdkBase.AdInfo impressionData)
        {
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.Interstitial, impressionData.NetworkName, impressionData.Placement);

            while(AlNasrAdsManager.Instance.IsFirebaseReady is false)
            {
                await Task.Delay(1000);
            }//loop end

            FirebaseEvents.RevenuePaidEvent(impressionData);
            AlNasrLogs.ShowMessage("HDK~Interstitial Ad RevenuePaid : " + adUnitId);
        }//InterstitialOnOnAdRevenuePaidEvent() end

    }//class end
    
}//namespace end
