using System;
using UnityEngine;

#if AdApptr
public class AdApptrAdsProvider : MonoBehaviour, IAdsProvider
{
    private bool _isAdApptrInitialized;
    private bool _adApptrFullscreenAdPresented;
    private const string AdApptrBannerPlacement = "BannerPlacement";
    private const string AdApptrInterstitialPlacement = "FullscreenPlacement";
    private const string AdApptrRewardedPlacement = "RewardedPlacement";
    private bool _adApptrRewardAvailable;
    private bool _isAdApptrInterstitialLoaded;
    private bool _isAdApptrBannerLoaded;
    private int _testID;

    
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
    
    public void Initialize()
    {
        if (_isAdApptrInitialized) return;
        
        _testID = AdsManager.Instance.enableAdApptrTestAds ? 74 : 0;
        
        var configuration = new AATKitConfiguration
        {
            TestModeAccountId = _testID,
            Consent = new AATKitConsent
            {
                Type = AATKitConsent.ConsentTypes.ManagedCMPGoogle
            },
            OnReportsSentDelegate = reports => { Debug.Log("AATKit Demo onReportsSent reports: " + reports); } 
        };

        RegisterAatKitDelegates();
        AATKitBinding.Init(configuration);
        AATKitBinding.SetDebugEnabled();
        AATKitBinding.EditConsent();
        
        //Loading AdApptr AD
        if (AdsManager.Instance.initializeBannerOnStart && AdsManager.Instance.bannerState != AdsManager.BannerState.CpBanner)
            LoadBannerAD();
        LoadInterstitialAD();
        LoadInterstitialAD();
        
        _isAdApptrInitialized = true;
    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if (_isAdApptrBannerLoaded)
        {
            return true;
        }

        LoadBannerAD();
        return false;
    }

    public bool ShowInterstitial(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        _onCompleteInterstitialAdCallBack = onCompleteCallBack;
        
        if(AATKitBinding.HasAdForPlacement(AdApptrInterstitialPlacement))
        {
            _adApptrFullscreenAdPresented = true;
            AATKitBinding.ShowPlacement(AdApptrInterstitialPlacement);
            return true;
        }
        return false;
    }

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if (AATKitBinding.HasAdForPlacement(AdApptrRewardedPlacement))
        {
            _onCompleteRewardedAdCallBack = onCompleteCallBack;
            AATKitBinding.ShowPlacement(AdApptrRewardedPlacement);
            return true;
        }

        return false;
    }

    public void LoadBannerAD()
    {
        var size =
            AATKitBinding.CreatePlacement(AdApptrBannerPlacement, AATKitBinding.PlacementSize.BannerAuto, new StatisticsListener(AdApptrBannerPlacement));
        AATKitBinding.StartPlacementAutoReload (AdApptrBannerPlacement);

        switch (AdsManager.Instance.bannerAlignment)
        {
            case AdsManager.Vertical.BannerTop:
                AATKitBinding.SetPlacementAlignment(AdApptrBannerPlacement, AATKitBinding.BannerAlignment.TopCenter);
                break;
            case AdsManager.Vertical.BannerBottom:
                AATKitBinding.SetPlacementAlignment(AdApptrBannerPlacement, AATKitBinding.BannerAlignment.BottomCenter);
                break;
            case AdsManager.Vertical.BannerVerticalCenter:
                break;
        }
        AATKitBinding.SetImpressionAction(AdApptrBannerPlacement, (impression) => {
            Debug.Log("ImpressionAction bannerPlacement impression: " + impression + " network: " + impression.AdNetwork);
        });
        Debug.Log("Banner size: " + size.x + " x " + size.y);
    }

    public void LoadInterstitialAD()
    {
        var size2 = AATKitBinding.CreatePlacement(AdApptrInterstitialPlacement, AATKitBinding.PlacementSize.Fullscreen, new StatisticsListener(AdApptrInterstitialPlacement));
        AATKitBinding.StartPlacementAutoReload (AdApptrInterstitialPlacement);
        AATKitBinding.SetImpressionAction(AdApptrInterstitialPlacement, (impression) => {
            Debug.Log("ImpressionAction interstitialPlacement impression: " + impression + " network: " + impression.AdNetwork);
        });
        Debug.Log("Fullscreen size: " + size2.x + " x " + size2.y);
    }

    public void LoadRewardedAD()
    {
        AATKitBinding.CreatePlacement(AdApptrRewardedPlacement, AATKitBinding.PlacementSize.Rewarded);
        AATKitBinding.StartPlacementAutoReload(AdApptrRewardedPlacement);
        
        AATKitBinding.SetImpressionAction(AdApptrRewardedPlacement, (impression) => {
            Debug.Log("ImpressionAction rewardedPlacement impression: " + impression + " network: " + impression.AdNetwork);
        });
    }

    public void LoadAppOpenAD()
    {
        
    }

    public bool CheckRewardIsAvailable()
    {
        return _adApptrRewardAvailable;
    }

    public bool CheckInterstitialIsAvailable()
    {
        return _isAdApptrInterstitialLoaded;
    }

    public bool CheckBannerIsAvailable()
    {
        return _isAdApptrBannerLoaded;
    }

    public void DestroyBanner()
    {
        AATKitBinding.RemovePlacementFromView(AdApptrBannerPlacement);
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus && _adApptrFullscreenAdPresented)
        {
            _adApptrFullscreenAdPresented = false;
            //Handle logic after closing the ad
            OnInterstitialAdClose();
        }
    }
    
    private void OnInterstitialAdClose()
    {
        _onCompleteInterstitialAdCallBack?.Invoke("Interstitial completed");
        _onCompleteInterstitialAdCallBack = null;
        if (_isAdApptrBannerLoaded) return;
        
        LoadBannerAD();
        LoadInterstitialAD();
        CrossPromotionManager.Instance.ShowCrossPromotionBannerAD();
    }
    
    private void RegisterAatKitDelegates()
    {
        AATKitBinding.OnHaveAdDelegate += OnHaveAd;
        AATKitBinding.OnHaveAdOnMultiSizeBannerDelegate += OnHaveAdOnMultiSizeBanner;
        AATKitBinding.OnNoAdDelegate += OnNoAd;
        AATKitBinding.OnPauseForAdDelegate += OnPauseForAd;
        AATKitBinding.OnResumeAfterAdDelegate += OnResumeAfterAd;
        AATKitBinding.OnShowingEmptyDelegate += OnShowingEmpty;
        AATKitBinding.OnUserEarnedIncentiveDelegate += OnUserEarnedIncentive;
        AATKitBinding.OnObtainedAdRulesDelegate += OnObtainedAdRules;
        AATKitBinding.OnManagedConsentNeedsUserInterfaceDelegate += OnManagedConsentNeedsUserInterface;
        AATKitBinding.OnManagedConsentCMPFinishedDelegate += OnManagedConsentCMPFinished;
        AATKitBinding.OnManagedConsentCMPFailedToLoadDelegate += OnManagedConsentCMPFailedToLoad;
        AATKitBinding.OnManagedConsentCMPFailedToShowDelegate += OnManagedConsentCMPFailedToShow;
    }
    
    #region AdApptr Callbacks

#if AdApptr
    private void OnHaveAd(string placementName) 
    {
        if(placementName.Equals(AdApptrBannerPlacement))
        {
            _isAdApptrBannerLoaded = true;
        }
        
        if(placementName.Equals(AdApptrInterstitialPlacement))
        {
            _isAdApptrInterstitialLoaded = true;
        }
        
        if(placementName.Equals(AdApptrRewardedPlacement))
        {
            _adApptrRewardAvailable = true;
        }
    }

    private static void OnHaveAdOnMultiSizeBanner(string placementName) 
    {
        Debug.Log("onHaveAdOnMultiSizeBanner event: " + placementName);
    }
	
    private static void OnNoAd(string placementName) 
    {
        Debug.Log("onNoAd event: " + placementName);
    }
	
    private static void OnPauseForAd(string placementName) 
    {
        Debug.Log("onPauseForAd event: " + placementName);
        
        switch (placementName)
        {
            case AdApptrBannerPlacement:
                break;
            case AdApptrInterstitialPlacement:
                break;
            case AdApptrRewardedPlacement:
                break;
        }
    }
	
    private static void OnResumeAfterAd(string placementName) 
    {
        Debug.Log("onResumeAfterAd event: " + placementName);
    }
	
    private static void OnShowingEmpty(string placementName) 
    {
        Debug.Log("onShowingEmpty event: " + placementName);
    }

    private void OnUserEarnedIncentive(AATKitIncentiveData incentiveData) 
    {
        Debug.Log("onUserEarnedIncentive event: " + incentiveData);
        _onCompleteRewardedAdCallBack?.Invoke("Reward Completed");
        Debug.Log("Reward received");
        _onCompleteRewardedAdCallBack = null;
    }

    private static void OnObtainedAdRules(bool fromTheServer) 
    {
        Debug.Log("onObtainedAdRules event: " + fromTheServer);
    }

    private static void OnManagedConsentNeedsUserInterface()
    {
        Debug.Log("onManagedConsentNeedsUserInterface");
        AATKitBinding.ShowConsentDialogIfNeeded();
    }

    private static void OnManagedConsentCMPFinished(AATKitBinding.ManagedConsentState state)
    {
        Debug.Log("onManagedConsentCMPFinished state: " + state);
    }

    private static void OnManagedConsentCMPFailedToLoad(string error)
    {
        Debug.Log("onManagedConsentCMPFailedToLoad error: " + error);
    }

    private static void OnManagedConsentCMPFailedToShow(string error)
    {
        Debug.Log("onManagedConsentCMPFailedToShow error: " + error);
    }
#endif
    #endregion

    private class StatisticsListener : IAATKitStatisticsListener
    {
        private string _placementName;

        public StatisticsListener(string placementName)
        {
            _placementName = placementName;
        }

        public void CountedAdSpace()
        {
            Debug.Log("[StatisticsListener] CountedAdSpace placementName:" + _placementName);
        }

        public void CountedClick(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedClick placementName:" + _placementName + " adNetwork: " + adNetwork);
        }

        public void CountedDirectDealImpression(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedDirectDealImpression placementName:" + _placementName + " adNetwork: " + adNetwork);
        }

        public void CountedImpression(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedImpression placementName:" + _placementName + " adNetwork: " + adNetwork);
        }

        public void CountedRequest(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedRequest placementName:" + _placementName + " adNetwork: " + adNetwork);
        }

        public void CountedResponse(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedResponse placementName:" + _placementName + " adNetwork: " + adNetwork);
        }

        public void CountedVimpression(AATKitBinding.AdNetwork adNetwork)
        {
            Debug.Log("[StatisticsListener] CountedVimpression placementName:" + _placementName + " adNetwork: " + adNetwork);
        }
    }
}
#endif