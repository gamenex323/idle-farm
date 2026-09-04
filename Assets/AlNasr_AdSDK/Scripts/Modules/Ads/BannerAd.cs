

using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;
using System.Threading.Tasks;
using AlNasrReactors.Base;
using AlNasrReactors.Data;
using AlNasrReactors.Modules.Events;
using AlNasrReactors.Modules.Settings;

#if UNITY_IOS || UNITY_IPHONE
using UnityEngine.iOS;
#endif

namespace AlNasrReactors.Modules.Ads
{
    public sealed class BannerAd : AlNasrModuleSingleton<BannerAd>
    {
        //===================================================
        // FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] string _bannerAdID = null;

        //===================================================
        // METHODS
        //===================================================
        internal void Init(string bannerAdId)
        {
            _bannerAdID = bannerAdId;
            MaxSdk.CreateBanner(_bannerAdID, GetBannerPosition());
            MaxSdk.SetBannerExtraParameter(_bannerAdID, "adaptive_banner", "false");

            if (AlNasrSDKSettings.Instance.UseBannerBackgroundColor)
                MaxSdk.SetBannerBackgroundColor(_bannerAdID, AlNasrSDKSettings.Instance.BannerColor == BannerColor.Black ? Color.black : Color.white);   

            MaxSdk.SetBannerExtraParameter(_bannerAdID, "adaptive_banner", "false");
            MaxSdkCallbacks.Banner.OnAdLoadedEvent      += OnBannerAdLoadedEvent;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent  += OnBannerAdLoadFailedEvent;
            MaxSdkCallbacks.Banner.OnAdClickedEvent     += OnBannerAdClickedEvent;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerAdRevenuePaidEvent;
        }//InitializeBannerAd() end

        private MaxSdkBase.BannerPosition GetBannerPosition() => AlNasrSDKSettings.Instance.BannerPosition;

        internal void ShowBanner()
        {
            if(string.IsNullOrEmpty(_bannerAdID))
            {
                AlNasrLogs.ShowWarning("Banner Ad not Initialized!");
                return;
            }//if end

            MaxSdk.ShowBanner(_bannerAdID);
        }//ShowBannerAd() end

        internal void HideBanner()
        {
            if(string.IsNullOrEmpty(_bannerAdID))
            {
                AlNasrLogs.ShowWarning("Banner Ad not Initialized!");
                return;
            }//if end

            MaxSdk.HideBanner(_bannerAdID);
        }//HideBannerAd() end
        
        internal void DestroyBanner()
        {
            if(string.IsNullOrEmpty(_bannerAdID))
            {
                AlNasrLogs.ShowWarning("Banner Ad not Initialized!");
                return;
            }//if end

            MaxSdk.DestroyBanner(_bannerAdID);
        }//DestroyBannerAd() end

        //===================================================
        // CALLBACK METHODS
        //===================================================
        private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Loaded, GAAdType.Banner, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("Banner Ad Loaded : " + adInfo);
        }//OnBannerAdLoadedEvent() end

        private void OnBannerAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Banner, "failedToLoad", errorInfo.Message);
            AlNasrLogs.ShowMessage("HDK~Banner Ad Load Failed : " + errorInfo);
        }//OnBannerAdLoadFailedEvent() end

        private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Banner, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("HDK~Banner Ad Clicked : " + adInfo);
        }//OnBannerAdClickedEvent() end

        private async void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Banner, impressionData.NetworkName, impressionData.Placement);
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.Banner, impressionData.NetworkName, impressionData.Placement);

            // Keep waiting until Firebase is Initialized.
            while(AlNasrAdsManager.Instance.IsFirebaseReady is false)
            {
                await Task.Delay(1000);
            }//loop end

            FirebaseEvents.RevenuePaidEvent(impressionData);
        }//OnBannerAdRevenuePaidEvent() end

    }//class end
    
}//namespace end
