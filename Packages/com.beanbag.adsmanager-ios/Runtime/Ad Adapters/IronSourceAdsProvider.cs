using System;
using System.Collections.Generic;
using UnityEngine;

#if IronSource

public class IronSourceAdsProvider : MonoBehaviour, IAdsProvider

{
#if IronSource

    //Banner AD Callback
    private Action<string> _onCompleteBannerAdCallBack;
    private Action<string> _onFailedBannerAdCallBack;
    private Action<string> _onSkippedBannerAdCallBack;

    //Interstitial AD Callback
    private Action<string> _onCompleteInterstitialAdCallBack;
    private Action<string> _onFailedInterstitialAdCallBack;
    private Action<string> _onSkippedInterstitialAdCallBack;

    //Reward AD Callback
    private Action<string> _onCompleteRewardedAdCallBack;
    private Action<string> _onFailedRewardedAdCallBack;
    private Action<string> _onSkippedRewardedAdCallBack;

    private bool _isBannerAdLoaded;
    private bool _isInterstitialAdLoaded;

    public void Initialize()
    {
        IronSource.Agent.validateIntegration();
        Debug.Log("IronSource: Initializing ironSource...");
        if (AdsManager.Instance.targetAudience == AdsManager.TargetAudience.Child)
        {
            IronSource.Agent.setMetaData("is_deviceid_optout", "true");
            IronSource.Agent.setMetaData("is_child_directed", "true");
        }

        //Start Loading Next Scene
        AdsManager.Instance.StartLoadingNextScene?.Invoke();

        // SDK init
        IronSource.Agent.init(AdsManager.Instance.ironSourceAppKey);
#if AdQuality
        IronSourceAdQuality.Initialize(AdsManager.Instance.ironSourceAppKey);
#endif
    }

    private void OnEnable()
    {
        Debug.Log("IronSource: Registering ironSource callbacks...");

        //Add Init Event
        IronSourceEvents.onSdkInitializationCompletedEvent += SdkInitializationCompletedEvent;
        
        //Add AdInfo Banner Events
        IronSourceBannerEvents.onAdLoadedEvent += BannerOnAdLoadedEvent;
        IronSourceBannerEvents.onAdLoadFailedEvent += BannerOnAdLoadFailedEvent;
        IronSourceBannerEvents.onAdClickedEvent += BannerOnAdClickedEvent;
        IronSourceBannerEvents.onAdScreenPresentedEvent += BannerOnAdScreenPresentedEvent;
        IronSourceBannerEvents.onAdScreenDismissedEvent += BannerOnAdScreenDismissedEvent;
        IronSourceBannerEvents.onAdLeftApplicationEvent += BannerOnAdLeftApplicationEvent;

        //Add AdInfo Interstitial Events
        IronSourceInterstitialEvents.onAdReadyEvent += InterstitialOnAdReadyEvent;
        IronSourceInterstitialEvents.onAdLoadFailedEvent += InterstitialOnAdLoadFailed;
        IronSourceInterstitialEvents.onAdOpenedEvent += InterstitialOnAdOpenedEvent;
        IronSourceInterstitialEvents.onAdClickedEvent += InterstitialOnAdClickedEvent;
        IronSourceInterstitialEvents.onAdShowSucceededEvent += InterstitialOnAdShowSucceededEvent;
        IronSourceInterstitialEvents.onAdShowFailedEvent += InterstitialOnAdShowFailedEvent;
        IronSourceInterstitialEvents.onAdClosedEvent += InterstitialOnAdClosedEvent;

        //Add AdInfo Rewarded Video Events
        IronSourceRewardedVideoEvents.onAdOpenedEvent += RewardedVideoOnAdOpenedEvent;
        IronSourceRewardedVideoEvents.onAdClosedEvent += RewardedVideoOnAdClosedEvent;
        IronSourceRewardedVideoEvents.onAdAvailableEvent += RewardedVideoOnAdAvailable;
        IronSourceRewardedVideoEvents.onAdUnavailableEvent += RewardedVideoOnAdUnavailable;
        IronSourceRewardedVideoEvents.onAdShowFailedEvent += RewardedVideoOnAdShowFailedEvent;
        IronSourceRewardedVideoEvents.onAdRewardedEvent += RewardedVideoOnAdRewardedEvent;
        IronSourceRewardedVideoEvents.onAdClickedEvent += RewardedVideoOnAdClickedEvent;


    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return false;
        
        Debug.Log("IronSource: Showing Interstitial Ad!");

        _onCompleteBannerAdCallBack = onCompleteCallBack;
        _onSkippedBannerAdCallBack = onSkippedCallBack;
        _onFailedBannerAdCallBack = onFailedCallBack;
        LoadBannerAD();
        return true;
    }

    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (AdsManager.Instance.interstitialNetworkType != AdsManager.NetworkType.IronSource) return false;

        if (!CheckInterstitialIsAvailable()) return false;
        
        Debug.Log("IronSource: Showing Interstitial Ad!");

        _onCompleteInterstitialAdCallBack = onCompleteCallBack;
        _onSkippedInterstitialAdCallBack = onSkippedCallBack;
        _onFailedInterstitialAdCallBack = onFailedCallBack;

        //App Open Ad Check
        AdsManager.Instance.isReadyToShowAppOpen = false;
        
        IronSource.Agent.showInterstitial(AdsManager.Instance.ironSourcePlacementID);
        return true;
    }

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (AdsManager.Instance.rewardedNetworkType != AdsManager.NetworkType.IronSource) return false;

        if (!CheckRewardIsAvailable())
        {
            Debug.Log("IronSource: Rewarded Ad Failed To Load!");
        }
        _onCompleteRewardedAdCallBack = onCompleteCallBack;
        _onSkippedRewardedAdCallBack = onSkippedCallBack;
        _onFailedRewardedAdCallBack = onFailedCallBack;

        //App Open Ad Check
        AdsManager.Instance.isReadyToShowAppOpen = false;

        IronSource.Agent.showRewardedVideo(AdsManager.Instance.ironSourcePlacementID);
        return true;
    }

    public void LoadBannerAD()
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return;

        Debug.Log("IronSource: loading banner ad...");
        
        var bannerType = AdsManager.Instance.bannerType == AdsManager.BannerType.Adaptive
            ? IronSourceBannerSize.SMART
            : IronSourceBannerSize.BANNER;
        
        IronSource.Agent.loadBanner(bannerType,
            AdsManager.Instance.bannerPlacement == AdsManager.BannerPlacement.Bottom
                ? IronSourceBannerPosition.BOTTOM
                : IronSourceBannerPosition.TOP);
    }

    public void LoadInterstitialAD()
    {
        if (AdsManager.Instance.interstitialNetworkType != AdsManager.NetworkType.IronSource) return;
        Debug.Log("IronSource: loading interstitial ad...");

        IronSource.Agent.loadInterstitial();
    }

    public void LoadRewardedAD()
    {
        if (AdsManager.Instance.rewardedNetworkType != AdsManager.NetworkType.IronSource) return;

        Debug.Log("IronSource: loading reward ad...");

        IronSource.Agent.loadRewardedVideo();
    }

    public void LoadAppOpenAD()
    {

    }

    public bool CheckRewardIsAvailable()
    {
        if (AdsManager.Instance.rewardedNetworkType != AdsManager.NetworkType.IronSource) return false;

        return IronSource.Agent.isRewardedVideoAvailable();
    }

    public bool CheckInterstitialIsAvailable()
    {
        if (AdsManager.Instance.interstitialNetworkType != AdsManager.NetworkType.IronSource) return false;

        return IronSource.Agent.isInterstitialReady();
    }

    public bool CheckBannerIsAvailable()
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return false;

        return _isBannerAdLoaded;
    }

    public void HideBanner()
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return;

        IronSource.Agent.hideBanner();
    }

    public void ShowHideBanner()
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return;

        IronSource.Agent.displayBanner();
    }

    public void DestroyBanner()
    {
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.IronSource) return;

        IronSource.Agent.destroyBanner();
    }

    #region CallBack

    #region Init callback handlers

    private void SdkInitializationCompletedEvent()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
        Debug.Log("IronSource: Initialized ironSource successfully...");

        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.AutoInitialize)
            LoadBannerAD();
        LoadInterstitialAD();
        LoadRewardedAD();
    }

    #endregion

    #region Rewarded Video CallBack

    private static void RewardedVideoOnAdOpenedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got RewardedVideoOnAdOpenedEvent With AdInfo " + adInfo);
    }

    private void RewardedVideoOnAdClosedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got RewardedVideoOnAdClosedEvent With AdInfo " + adInfo);
        
        //App Open Ad Check
        Invoke(nameof(ChangeAppOpenCheck),1f);
    }

    private void RewardedVideoOnAdAvailable(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: reward ad loaded...");
    }

    private void RewardedVideoOnAdUnavailable()
    {
        Debug.Log("IronSource: I got RewardedVideoOnAdUnavailable");
    }

    private static void RewardedVideoOnAdShowFailedEvent(IronSourceError ironSourceError, IronSourceAdInfo adInfo)
    {
        Debug.Log(
            "IronSource: I got RewardedVideoAdOpenedEvent With Error" + ironSourceError + "And AdInfo " + adInfo);
    }

    private void RewardedVideoOnAdRewardedEvent(IronSourcePlacement ironSourcePlacement, IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: Reward user Rewarded AD");
        _onCompleteRewardedAdCallBack?.Invoke("Reward User");

        _onCompleteRewardedAdCallBack = null;
        _onSkippedRewardedAdCallBack = null;
        _onFailedRewardedAdCallBack = null;

#if AdQuality
        var impressionData = adInfo.revenue;
        if (impressionData != null)
        {
            var customMediationRevenue = new ISAdQualityCustomMediationRevenue
            {
                MediationNetwork = ISAdQualityMediationNetwork.ADMOB,
                AdType = ISAdQualityAdType.REWARDED_VIDEO,
                Revenue = impressionData.Value/1000000f
            };
            
            IronSourceAdQuality.SendCustomMediationRevenue(customMediationRevenue);
        }
#endif
    }

    private static void RewardedVideoOnAdClickedEvent(IronSourcePlacement ironSourcePlacement, IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got RewardedVideoOnAdClickedEvent With Placement" + ironSourcePlacement +
                  "And AdInfo " + adInfo);
    }

    #endregion

    #region Interstitial CallBack

    private void InterstitialOnAdReadyEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: Interstitial Ad loaded...");

        _isInterstitialAdLoaded = true;
    }

    private static void InterstitialOnAdLoadFailed(IronSourceError ironSourceError)
    {
        Debug.Log("IronSource: I got InterstitialOnAdLoadFailed With Error " + ironSourceError);
    }

    private static void InterstitialOnAdOpenedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got InterstitialOnAdOpenedEvent With AdInfo " + adInfo);
    }

    private static void InterstitialOnAdClickedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got InterstitialOnAdClickedEvent With AdInfo " + adInfo);
    }

    private static void InterstitialOnAdShowSucceededEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got InterstitialOnAdShowSucceededEvent With AdInfo " + adInfo);
    }

    private void InterstitialOnAdShowFailedEvent(IronSourceError ironSourceError, IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got InterstitialOnAdShowFailedEvent With AdInfo " + adInfo);

        _isInterstitialAdLoaded = false;

        _onFailedInterstitialAdCallBack?.Invoke("Interstitial Failed");
        _onCompleteInterstitialAdCallBack = null;
        _onSkippedInterstitialAdCallBack = null;
        _onFailedInterstitialAdCallBack = null;
        LoadInterstitialAD();
    }

    private void InterstitialOnAdClosedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got InterstitialOnAdClosedEvent With AdInfo " + adInfo);

        _isInterstitialAdLoaded = false;
        _onCompleteInterstitialAdCallBack?.Invoke("Interstitial Closed");
        _onCompleteInterstitialAdCallBack = null;
        _onSkippedInterstitialAdCallBack = null;
        _onFailedInterstitialAdCallBack = null;
        
        //App Open Ad Check
        Invoke(nameof(ChangeAppOpenCheck),1f);
        
        LoadInterstitialAD();
    }


    #endregion

    #region Banner CallBack

    private void BannerOnAdLoadedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: Banner Ad successfully...");

        _isBannerAdLoaded = true;
    }

    private static void BannerOnAdLoadFailedEvent(IronSourceError ironSourceError)
    {
        Debug.Log("IronSource: I got BannerOnAdLoadFailedEvent With Error " + ironSourceError);
    }

    private static void BannerOnAdClickedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got BannerOnAdClickedEvent With AdInfo " + adInfo);
    }

    private static void BannerOnAdScreenPresentedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got BannerOnAdScreenPresentedEvent With AdInfo " + adInfo);
    }

    private static void BannerOnAdScreenDismissedEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got BannerOnAdScreenDismissedEvent With AdInfo " + adInfo);
    }

    private static void BannerOnAdLeftApplicationEvent(IronSourceAdInfo adInfo)
    {
        Debug.Log("IronSource: I got BannerOnAdLeftApplicationEvent With AdInfo " + adInfo);
    }

    #endregion

    #region ImpressionSuccess callback handler

    private void ImpressionSuccessEvent(IronSourceImpressionData impressionData)
    {
        Debug.Log("unity - script: I got ImpressionSuccessEvent ToString(): " + impressionData);
        Debug.Log("unity - script: I got ImpressionSuccessEvent allData: " + impressionData.allData);
    }

    private void ImpressionDataReadyEvent(IronSourceImpressionData impressionData)
    {
        Debug.Log("unity - script: I got ImpressionDataReadyEvent ToString(): " + impressionData);
        Debug.Log("unity - script: I got ImpressionDataReadyEvent allData: " + impressionData.allData);
    }

    #endregion

    #endregion

#endif
    
    private void ChangeAppOpenCheck()
    {
        Debug.Log($"IronSource: Activating App Open Check");
        AdsManager.Instance.isReadyToShowAppOpen = true;
    }
}
#endif
