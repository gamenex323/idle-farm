

using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;
using System.Threading.Tasks;
using AlNasrReactors.Modules.Events;
using AlNasrReactors.Modules.Settings;

#if UNITY_IOS || UNITY_IPHONE
using UnityEngine.iOS;
#endif

namespace AlNasrReactors.Modules.Ads
{
    public sealed class MRecAd : MonoBehaviour
    {
        //===================================================
        // FIELDS
        //===================================================
        [DisplayAsString]
        [SerializeField] string _mrecAdId = null;

        //===================================================
        // METHODS
        //===================================================
        internal void Init(string mrecId)
        {
            _mrecAdId = mrecId;
            MaxSdk.CreateMRec(_mrecAdId, GetMrecPosition());
            MaxSdkCallbacks.MRec.OnAdLoadedEvent      += OnMRecAdLoadedEvent;
            MaxSdkCallbacks.MRec.OnAdLoadFailedEvent  += OnMRecAdLoadFailedEvent;
            MaxSdkCallbacks.MRec.OnAdClickedEvent += MRecOnOnAdClickedEvent;
            MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent += MRecOnOnAdRevenuePaidEvent;
        }//InitializeMRecAds() end

        private MaxSdkBase.AdViewPosition GetMrecPosition() => AlNasrSDKSettings.Instance.MRecPosition;

        internal void ShowMRec()
        {
            if(string.IsNullOrEmpty(_mrecAdId))
            {
                AlNasrLogs.ShowWarning("MRec Ad not Initialized!");
                return;
            }//if end

            MaxSdk.ShowMRec(_mrecAdId);
        }//ShowMRec() end

        internal void HideMRec()
        {
            if(string.IsNullOrEmpty(_mrecAdId))
            {
                AlNasrLogs.ShowWarning("MREC Ad not Initialized!");
                return;
            }//if end

            MaxSdk.HideMRec(_mrecAdId);
        }//HideMRec() end

        internal void DestroyMRec()
        {
            if(string.IsNullOrEmpty(_mrecAdId))
            {
                AlNasrLogs.ShowWarning("MREC Ad not Initialized!");
                return;
            }//if end

            MaxSdk.DestroyMRec(_mrecAdId);
        }//DestroyMRec() end

        //===================================================
        // CALLBACK METHODS
        //===================================================
        internal void OnMRecAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Loaded, GAAdType.Undefined, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("HDK~MREC Ad Loaded : " + adInfo);
        }//OnMRecAdLoadedEvent() end

        internal void OnMRecAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo error)
        {
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Undefined, "failedToLoad", error.Message);
            AlNasrLogs.ShowError("HDK~MREC Ad Load Failed : " + error);
        }//OnMRecAdLoadFailedEvent() end
        
        private void MRecOnOnAdClickedEvent(string arg1, MaxSdkBase.AdInfo adInfo)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Undefined, adInfo.NetworkName, adInfo.Placement);
            AlNasrLogs.ShowMessage("HDK~MREC Ad Clicked : " + adInfo);
        }//MRecOnOnAdClickedEvent() end
        
        private async void MRecOnOnAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
        {
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Undefined, impressionData.NetworkName, impressionData.Placement);
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.Undefined, impressionData.NetworkName, impressionData.Placement);

            while(AlNasrAdsManager.Instance.IsFirebaseReady is false)
            {
                await Task.Delay(1000);
            }//loop end
            
            FirebaseEvents.RevenuePaidEvent(impressionData);
            AlNasrLogs.ShowMessage("HDK~MREC Ad RevenuePaid : " + adUnitId);
        }//MRecOnOnAdRevenuePaidEvent() end

    }//class end
    
}//namespace end
