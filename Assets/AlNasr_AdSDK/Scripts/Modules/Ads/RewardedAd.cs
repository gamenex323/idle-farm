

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
    public sealed class RewardedAd : MonoBehaviour
    {
        //===================================================
        // FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] string _rewardedAdId = string.Empty;

        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private int      _retryAttempt    = 0;   
        private string   _adFailedMessage = "null";
        private CallBack _rewardSuccess   = null;
        private CallBack _rewardFailed    = null;

        //===================================================
        // METHODS
        //===================================================
        internal void Init(string rewardedAdId)
        {
            _rewardedAdId = rewardedAdId;
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent         += OnRewardedAdLoadedEvent;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent     += OnRewardedAdLoadFailedEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent      += OnRewardedAdDisplayedEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent  += OnRewardedAdFailedToDisplayEvent;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent        += OnRewardedAdClickedEvent;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent         += OnRewardedAdHiddenEvent;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent    += OnRewardedAdRevenuePaidEvent; 
            LoadRewardedAd();
        }//Init() end

        private void LoadRewardedAd()
        {
            if(string.IsNullOrEmpty(_rewardedAdId))
            {
                AlNasrLogs.ShowWarning("Rewarded Ad not Initialized!");
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "noRewardedAdAvailable", _adFailedMessage);
                return;
            }//if end

            MaxSdk.LoadRewardedAd(_rewardedAdId);
            GameAnalytics.NewAdEvent(GAAdAction.Request, GAAdType.RewardedVideo, null, null);
        }//LoadRewardedAd() end
        
        internal bool IsRewardedAdReady()
        {
            if(string.IsNullOrEmpty(_rewardedAdId))
            {
                AlNasrLogs.ShowWarning("Rewarded Ad not Initialized!");
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "noRewardedAdAvailable", _adFailedMessage);
                return false;
            }//if end

            if (MaxSdk.IsRewardedAdReady(_rewardedAdId))
                return true;
            else
            {
                GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "noRewardedAdAvailable", _adFailedMessage);
                return false;
            }//else end
        }//IsRewardedAvailable() end

        internal void ShowRewardedAd(RewardedPlacement placement, CallBack rewardSuccess, CallBack noVideoAvailable)
        {
            if(string.IsNullOrEmpty(_rewardedAdId))
            {
                AlNasrLogs.ShowWarning("Rewarded Ad not Initialized!");
                noVideoAvailable?.Invoke();
                LoadRewardedAd();
                return;
            }//if end

            _rewardSuccess = rewardSuccess;
            _rewardFailed  = noVideoAvailable;

            if (IsRewardedAdReady())
            {
                AlNasrLogs.ShowMessage("HDK~Rewarded Ad Displayed");
                MaxSdk.ShowRewardedAd(_rewardedAdId, placement.ToString());
            }//if end
            else
            {
                _rewardFailed?.Invoke();
                _rewardFailed = null;
                LoadRewardedAd();
            }//else end
        }//ShowRewardedAd() end

        //===================================================
        // CALLBACK METHODS
        //===================================================
        private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Loaded, GAAdType.RewardedVideo, adInfo.NetworkName, adInfo.NetworkPlacement);
            _retryAttempt = 0;
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Loaded: NetworkName->"+adInfo.NetworkName + " Placement->" + adInfo.Placement+" NetworkPlacement->" + adInfo.NetworkPlacement + " adInfo->" + adInfo);
        }//OnRewardedAdLoadedEvent() end

        private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            _adFailedMessage = errorInfo.Message;
            _retryAttempt++;
            double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
            Invoke(nameof(LoadRewardedAd), (float) retryDelay);
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Load Failed: " + errorInfo.Message);
        }//OnRewardedAdLoadFailedEvent() end

        private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, adInfo.NetworkName, adInfo.Placement);
        }//OnRewardedAdDisplayedEvent() end

        private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Clicked : " + adInfo);
        }//OnRewardedAdClickedEvent() end

        private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, adInfo.NetworkName, adInfo.Placement);
            _rewardFailed?.Invoke();
            _rewardFailed = null;
            LoadRewardedAd();
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Failed To Display : " + adInfo);
        }//OnRewardedAdFailedToDisplayEvent() end

        private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            _rewardSuccess?.Invoke();
            _rewardSuccess = null;
            LoadRewardedAd();
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Hidden : " + adInfo);
        }//OnRewardedAdHiddenEvent() end

        private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo) => 
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Received Reward : " + adInfo);

        private async void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
        {
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, impressionData.NetworkName, impressionData.Placement);

            while(AlNasrAdsManager.Instance.IsFirebaseReady is false)
            {
                await Task.Delay(1000);
            }//loop end
            
            FirebaseEvents.RevenuePaidEvent(impressionData);
            AlNasrLogs.ShowMessage("HDK~Rewarded Ad Revenue Paid : "+ adUnitId);
        }//OnRewardedAdRevenuePaidEvent() end

    }//class end
    
}//namespace end
