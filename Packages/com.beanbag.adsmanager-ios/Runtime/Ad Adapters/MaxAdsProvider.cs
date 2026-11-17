using System;
using UnityEngine;

#if Adjust
using AdjustSdk;
// ReSharper disable AccessToStaticMemberViaDerivedType
#endif

#if Applovin
public class MaxAdsProvider : MonoBehaviour , IAdsProvider
{
    //Banner AD Callback
    private Action<string> _onCompleteBannerAdCallBack;
    private Action<string> _onFailedBannerAdCallBack;
    private Action<string> _onSkippedBannerAdCallBack;
    
    //Interstitial AD Callback
    private Action<string> _onCompleteInterstitialAdCallBack;
    private Action<string> _onFailedInterstitialAdCallBack;
    
    //Reward AD Callback
    private Action<string> _onCompleteRewardedAdCallBack;
    private Action<string> _onFailedRewardedAdCallBack;
    private Action<string> _onSkippedRewardedAdCallBack; // [AdsFix2] closed without reward
    private bool _rewardEarned;                           // [AdsFix2]
    
    private int _interstitialRetryAttempt;
    private int _rewardedRetryAttempt;
    private int _rewardedInterstitialRetryAttempt;
    // private bool _isReadyToShowAppOpen = true;
    private bool _appOpenCheckForColdStart = true;
    private bool _bannerIsHiddenForAppOpen;
    private bool _checkBannerStateForManual;
    private bool _isBannerLoaded;
    private bool _isBannerCreated; // [AdsFix] create the MAX banner view only once (MAX auto-refreshes/retries it)

    public bool maxSdkInitializedSuccessfully;

    // [AdsFix] Skip ad units that were never configured (empty or "ENTER_..._HERE" placeholders)
    private static bool IsValidAdUnitId(string adUnitId)
    {
        return !string.IsNullOrEmpty(adUnitId) && !adUnitId.StartsWith("ENTER_");
    }
    
    public async void Initialize()
    {
        MaxSdkCallbacks.OnSdkInitializedEvent += _ =>
        {
            // Applovin SDK is initialized, configure and start loading ads.
            Debug.Log("MAX Applovin: MAX SDK Initialized");
            if (!AdsManager.Instance.CheckIsRemoveAdsBought()) 
            {
                InitializeInterstitialAd();
                InitializeBannerAd();
                InitializeMRecAds();
                InitializeAppOpenAd();
            }
            
            maxSdkInitializedSuccessfully = true;
            InitializeRewardedAd();
            
            if (AdsManager.Instance.enableApplovinTestAds)
            {
                MaxSdk.ShowMediationDebugger();
            }
        };

        //Start Loading the Next Scene
        //AdsManager.Instance.StartLoadingNextScene.Invoke();
        
        MaxSdk.SetSdkKey(AdsManager.Instance.maxSdkKey);
        MaxSdk.InitializeSdk();
    }
    
    #region BannerAD

    private void InitializeBannerAd()
    {
        if (!CheckBannerToShow()) return;

        // Attach Callbacks
        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerAdRevenuePaidEvent;
        
        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.AutoInitialize)
            LoadBannerAD();
    }
    
    public void LoadBannerAD()
    {
        if (!CheckBannerToShow()) return;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
        if (!IsValidAdUnitId(AdsManager.Instance.bannerAdUnitId)) return; // [AdsFix]

        // [AdsFix] Banner view already exists: just make sure it is visible instead of re-creating it
        // (re-creating reset the banner and its refresh cycle each time ShowBanner() ran before a fill).
        if (_isBannerCreated)
        {
            ShowBannerAd();
            return;
        }

        var bannerPlacement = MaxSdkBase.BannerPosition.Centered;

        switch (AdsManager.Instance.bannerPlacement)
        {
            case AdsManager.BannerPlacement.Top:
                bannerPlacement = MaxSdkBase.BannerPosition.TopCenter;
                break;
            case AdsManager.BannerPlacement.Bottom:
                bannerPlacement = MaxSdkBase.BannerPosition.BottomCenter;
                break;
        }
        // Banners are automatically sized to 320x50 on phones and 728x90 on tablets.
        // You may use the utility method `MaxSdkUtils.isTablet()` to help with view sizing adjustments.
        MaxSdk.CreateBanner(AdsManager.Instance.bannerAdUnitId, bannerPlacement);
        _isBannerCreated = true; // [AdsFix]

        // Set background or background color for banners to be fully functional.
        MaxSdk.SetBannerBackgroundColor(AdsManager.Instance.bannerAdUnitId, Color.black);

        MaxSdk.SetBannerExtraParameter(AdsManager.Instance.bannerAdUnitId, "adaptive_banner",
            AdsManager.Instance.bannerType == AdsManager.BannerType.Adaptive ? "true" : "false");

        ShowBannerAd();
    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if (!CheckBannerToShow()) return false;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;

        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
            _checkBannerStateForManual = true;
        
        MaxSdk.ShowBanner(AdsManager.Instance.bannerAdUnitId);
        return true;
    }
    
    public void HideBanner()
    {
        // if (!CheckBannerToShow()) return;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
            _checkBannerStateForManual = false;
        
        MaxSdk.HideBanner(AdsManager.Instance.bannerAdUnitId);
    }
    
    public void DestroyBanner()
    {
        // if (!CheckBannerToShow()) return;

        MaxSdk.DestroyBanner(AdsManager.Instance.bannerAdUnitId);
        _isBannerCreated = false; // [AdsFix] allow re-creation (e.g. ShowBannerAtTop/Bottom)
        _isBannerLoaded = false;
    }
    
    public bool CheckBannerIsAvailable()
    {
        if (!CheckBannerToShow()) return false;

        return _isBannerLoaded;
    }
    
    private bool CheckBannerToShow()
    {
        return AdsManager.Instance.bannerNetworkType == AdsManager.NetworkType.Applovin;
    }
    
    public void ShowHideBanner()
    {
        ShowBannerAd();
    }
    
    private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Banner ad is ready to be shown.
        // If you have already called MaxSdk.ShowBanner(BannerAdUnitId) it will automatically be shown on the next ad refresh.
        _isBannerLoaded = true;
        Debug.Log("MAX Applovin: Banner ad loaded");
    }

    private void OnBannerAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Banner ad failed to load. MAX will automatically try loading a new ad internally.
        _isBannerLoaded = false;
        Debug.Log("MAX Applovin: Banner ad failed to load with error code: " + errorInfo.Code);
    }

    private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("MAX Applovin: Banner ad clicked");
        
#if SolarEngine
        SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
        {
            ad_platform = "applovin",
            ad_type = 5,
            ad_id = AdsManager.Instance.bannerAdUnitId,
            mediation_platform = "Max"
        });
#endif
    }

    private void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Banner ad revenue paid. Use this callback to track user revenue.
        Debug.Log("MAX Applovin: Banner ad revenue paid");

        // Ad revenue
        var revenue = adInfo.Revenue;
        
        // Miscellaneous data
        var countryCode = MaxSdk.GetSdkConfiguration().CountryCode; 
        var networkName = adInfo.NetworkName; // Display name of the network that showed the ad (e.g. "AdColony")
        var adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        var placement = adInfo.Placement; // The placement this ad's post-backs are tied to
        Debug.Log(
            $"MAX Applovin: Interstitial Data : Revenue: {revenue} CountryCode: {countryCode} Network Name: {networkName} adUnitIdentifier: {adUnitIdentifier} Placement:{placement}");
#if Adjust
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;

        Adjust.TrackAdRevenue(adRevenue);
#endif

#if FirebaseRemoteConfig
        
        var impressionParameters = new[] {
            new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenues are sent in USD
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
#endif

    }

    #endregion

    #region Interstitial

    private void InitializeInterstitialAd()
    {
        // if(!AdsManager.Instance.enableAdCheck)
        //     if (!CheckInterstitialToShow()) return;
        
        // Attach callbacks
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += InterstitialFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialDismissedEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaidEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialAdClickedEvent;
        
        LoadInterstitialAD();
    }

    public void LoadInterstitialAD()
    {
        // if(!AdsManager.Instance.enableAdCheck)
        //     if (!CheckInterstitialToShow()) return;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        // Load the first interstitial
        MaxSdk.LoadInterstitial(AdsManager.Instance.interstitialAdUnitId);
    }
    
    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckInterstitialToShow()) return false;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;

        if (MaxSdk.IsInterstitialReady(AdsManager.Instance.interstitialAdUnitId))
        {
            _onCompleteInterstitialAdCallBack = onCompleteCallBack;
            _onFailedInterstitialAdCallBack = onFailedCallBack;
            AdsManager.Instance.isReadyToShowAppOpen = false;
            MaxSdk.ShowInterstitial(AdsManager.Instance.interstitialAdUnitId);
            return true;
        }

        Debug.Log("MAX Applovin: Interstitial Not ready Yet!");
        return false;
    }
    
    public bool CheckInterstitialIsAvailable()
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckInterstitialToShow()) return false;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;

        return MaxSdk.IsInterstitialReady(AdsManager.Instance.interstitialAdUnitId);
    }
    
    private bool CheckInterstitialToShow()
    {
        return AdsManager.Instance.interstitialNetworkType == AdsManager.NetworkType.Applovin;
    }
    
    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is ready to be shown. MaxSdk.IsInterstitialReady(interstitialAdUnitId) will now return 'true'
        Debug.Log("MAX Applovin: Interstitial loaded");
        
        // Reset retry attempt
        _interstitialRetryAttempt = 0;
    }

    private void OnInterstitialFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        _interstitialRetryAttempt++;
        // [AdsFix2] AppLovin's recommended backoff (2..64 s): hammering every 8 s on no-fill adds empty requests
        var retryDelay = Math.Pow(2, Math.Min(6, _interstitialRetryAttempt));
        Debug.Log("MAX Applovin: Interstitial failed to load with error code: " + errorInfo.Code);
        // [AdsFix2] a LOAD failure is not a show failure: the old code fired the callbacks of the previous ad here
        Invoke(nameof(LoadInterstitialAD), (float) retryDelay);
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
    }

    private void InterstitialFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad failed to display. We recommend loading the next ad
        Debug.Log("MAX Applovin: Interstitial failed to display with error code: " + errorInfo.Code);
        var failed = _onFailedInterstitialAdCallBack;
        _onCompleteInterstitialAdCallBack = null; _onFailedInterstitialAdCallBack = null; // [AdsFix2]
        failed?.Invoke("Interstitial failed to display");
        Invoke(nameof(ChangeAppOpenStatusToShow), 1); // [AdsFix] don't leave app-open blocked for the session
        LoadInterstitialAD();
    }

    private void OnInterstitialDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Preload the next ad
        Debug.Log("MAX Applovin: Interstitial dismissed");
        var done = _onCompleteInterstitialAdCallBack;
        _onCompleteInterstitialAdCallBack = null; _onFailedInterstitialAdCallBack = null; // [AdsFix2] one call per ad
        done?.Invoke("Interstitial Shown");
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
        LoadInterstitialAD();
    }

    private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad revenue paid. Use this callback to track user revenue.
        Debug.Log("MAX Applovin: Interstitial revenue paid");

        // Ad revenue
        var revenue = adInfo.Revenue;
        
        // Miscellaneous data
        var countryCode = MaxSdk.GetSdkConfiguration().CountryCode; 
        var networkName = adInfo.NetworkName; // Display name of the network that showed the ad (e.g. "AdColony")
        var adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        var placement = adInfo.Placement; // The placement this ad's post-backs are tied to

        Debug.Log(
            $"MAX Applovin: Interstitial Data : Revenue: {revenue} CountryCode: {countryCode} Network Name: {networkName} adUnitIdentifier: {adUnitIdentifier} Placement:{placement}");
        
#if Adjust
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;

        Adjust.TrackAdRevenue(adRevenue);
#endif
        
#if FirebaseRemoteConfig

        var impressionParameters = new[] {
            new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenues are sent in USD
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
#endif
    }
    
    private void OnInterstitialAdClickedEvent(string arg1, MaxSdkBase.AdInfo arg2)
    {
#if SolarEngine
        SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
        {
            ad_platform = "applovin",
            ad_type = 3,
            ad_id = arg2.AdUnitIdentifier,
            mediation_platform = "Max"
        });
#endif

    }
    #endregion
    
    #region StaticInterstitial
    
    public void LoadStaticInterstitialAD()
    {
        Debug.Log("Applovin does not have static Interstitial.");
    }
    
    public bool ShowStaticInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        Debug.Log("MAX Applovin: Applovin Does not have Static Interstitial!");
        return false;
    }
    
    public bool CheckStaticInterstitialIsAvailable()
    {
        return false;
    }
    
    #endregion

    #region Rewarded AD

    private void InitializeRewardedAd()
    {
        // if(!AdsManager.Instance.enableAdCheck)
        //     if (!CheckRewardToShow()) return;
        
        // Attach callbacks
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdDismissedEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        
        LoadRewardedAD();
    }
    
    public void LoadRewardedAD()
    {
        // if(!AdsManager.Instance.enableAdCheck)
        //     if (!CheckRewardToShow()) return;

        // Load the first RewardedAd
        MaxSdk.LoadRewardedAd(AdsManager.Instance.rewardedAdUnitId);
    }
    
    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckRewardToShow()) return false;

        if (MaxSdk.IsRewardedAdReady(AdsManager.Instance.rewardedAdUnitId))
        {
            _onCompleteRewardedAdCallBack = onCompleteCallBack;
            _onFailedRewardedAdCallBack = onFailedCallBack;
            _onSkippedRewardedAdCallBack = onSkippedCallBack;
            _rewardEarned = false;
            AdsManager.Instance.isReadyToShowAppOpen = false;
            MaxSdk.ShowRewardedAd(AdsManager.Instance.rewardedAdUnitId);
            return true;
        }

        Debug.Log("MAX Applovin: Reward not ready yet!");
        return false;
    }
    
    public bool CheckRewardIsAvailable()
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckRewardToShow()) return false;

        return MaxSdk.IsRewardedAdReady(AdsManager.Instance.rewardedAdUnitId);
    }

    private bool CheckRewardToShow()
    {
        return AdsManager.Instance.rewardedNetworkType == AdsManager.NetworkType.Applovin;
    }
    
    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready to be shown. MaxSdk.IsRewardedAdReady(rewardedAdUnitId) will now return 'true'
        Debug.Log("MAX Applovin: Rewarded ad loaded");
        
        // Reset retry attempt
        _rewardedRetryAttempt = 0;
    }

    private void OnRewardedAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        _rewardedRetryAttempt++;
        var retryDelay = Math.Pow(2, Math.Min(6, _rewardedRetryAttempt));
        
        Debug.Log("MAX Applovin: Rewarded ad failed to load with error code: " + errorInfo.Code);
        // [AdsFix2] no stale "failed" callback of the previous rewarded ad on a background load failure
        Invoke(nameof(LoadRewardedAD), (float) retryDelay);
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. We recommend loading the next ad
        Debug.Log("MAX Applovin: Rewarded ad failed to display with error code: " + errorInfo.Code);
        var failed = _onFailedRewardedAdCallBack;
        ClearRewardedCallbacks(); // [AdsFix2]
        failed?.Invoke("Rewarded failed to display");
        Invoke(nameof(ChangeAppOpenStatusToShow), 1); // [AdsFix] don't leave app-open blocked for the session
        LoadRewardedAD();
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("MAX Applovin: Rewarded ad displayed");
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("MAX Applovin: Rewarded ad clicked");
#if SolarEngine
        SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
        {
            ad_platform = "applovin",
            ad_type = 1,
            ad_id = adInfo.AdUnitIdentifier,
            mediation_platform = "Max"
        });
#endif
    }

    private void OnRewardedAdDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Preload the next ad
        Debug.Log("MAX Applovin: Rewarded ad dismissed");
        // [AdsFix] Re-enable app-open also when the player closed the ad without earning the reward
        // (only the reward callback did this before, so a skip blocked app-open for the rest of the session).
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
        // [AdsFix2] closed without the reward: tell the game (it was left waiting before). MAX can send the reward
        // event a moment AFTER the hidden event, so decide a little later and never drop a real reward.
        Invoke(nameof(FinishRewarded), .75f);
        LoadRewardedAD();
    }

    private void FinishRewarded()
    {
        if (!_rewardEarned) _onSkippedRewardedAdCallBack?.Invoke("Rewarded skipped");
        ClearRewardedCallbacks();
    }

    private void ClearRewardedCallbacks()
    {
        _onCompleteRewardedAdCallBack = null;
        _onFailedRewardedAdCallBack = null;
        _onSkippedRewardedAdCallBack = null;
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad was displayed and user should receive the reward
        Debug.Log("MAX Applovin: Rewarded ad received reward");
        if (_rewardEarned) return; // [AdsFix2] never grant twice for one ad
        _rewardEarned = true;
        _onCompleteRewardedAdCallBack?.Invoke("Reward Received.");
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad revenue paid. Use this callback to track user revenue.
        Debug.Log("MAX Applovin: Rewarded ad revenue paid");

        // Ad revenue
        var revenue = adInfo.Revenue;
        
        // Miscellaneous data
        var countryCode = MaxSdk.GetSdkConfiguration().CountryCode; 
        var networkName = adInfo.NetworkName; // Display name of the network that showed the ad (e.g. "AdColony")
        var adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        var placement = adInfo.Placement; // The placement this ad's post-backs are tied to
        
        Debug.Log(
            $"MAX Applovin: Interstitial Data : Revenue: {revenue} CountryCode: {countryCode} Network Name: {networkName} adUnitIdentifier: {adUnitIdentifier} Placement:{placement}");
        
#if Adjust
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;

        Adjust.TrackAdRevenue(adRevenue);
#endif
        
#if FirebaseRemoteConfig

        var impressionParameters = new[] {
            new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenues are sent in USD
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
#endif
    }

    #endregion

    #region AppOpen AD

    private void InitializeAppOpenAd()
    {
        // if (!CheckAppOpenToShow()) return;
        if (!IsValidAdUnitId(AdsManager.Instance.appOpenAdUnitId)) return; // [AdsFix] no MAX app-open unit (app open is served by AdMob)
        
        MaxSdkCallbacks.AppOpen.OnAdHiddenEvent += OnAppOpenDismissedEvent;
        MaxSdkCallbacks.AppOpen.OnAdLoadedEvent += OnAppOpenLoaded;
        MaxSdkCallbacks.AppOpen.OnAdClickedEvent += OnAppOpenClickEvent;
        MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent += OnAppOpenRevenuePaidEvent;
        
        LoadAppOpenAD();
    }
    
    public void LoadAppOpenAD()
    {
        // if (!CheckAppOpenToShow()) return;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
        if (!IsValidAdUnitId(AdsManager.Instance.appOpenAdUnitId)) return; // [AdsFix]

        MaxSdk.LoadAppOpenAd(AdsManager.Instance.appOpenAdUnitId);
    }

    private void OnAppOpenLoaded(string arg1, MaxSdkBase.AdInfo arg2)
    {
        if (!_appOpenCheckForColdStart || AdsManager.Instance.isSceneSwitchedForAppOpen)
        {
            AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;
            return;
        }
        
        _appOpenCheckForColdStart = false;
        
        Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
    }

    private void OnAppOpenDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Invoke(nameof(ChangeAppOpenStatusToShow), 1);
        MaxSdk.LoadAppOpenAd(AdsManager.Instance.appOpenAdUnitId);
            Debug.Log("OnDismiss App Open Ad...");
            AdsManager.Instance.LoadSceneOnAppOpenCloseOnStart();//?.Invoke();

        // AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart?.Invoke();
        AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;
        
        //Show the MRec Banner if showing any
        AdsManager.Instance.MRecBannerState(true);
    }

    private void OnAppOpenRevenuePaidEvent(string arg1, MaxSdkBase.AdInfo adInfo)
    {
        // Ad revenue
        var revenue = adInfo.Revenue;

        // Miscellaneous data
        var countryCode =
            MaxSdk.GetSdkConfiguration().CountryCode;
        var networkName = adInfo.NetworkName; // Display name of the network that showed the ad (e.g. "AdColony")
        var adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        var placement = adInfo.Placement; // The placement this ad's post-backs are tied to

        Debug.Log(
            $"MAX Applovin: Applovin Data : Revenue: {revenue} CountryCode: {countryCode} Network Name: {networkName} adUnitIdentifier: {adUnitIdentifier} Placement:{placement}");

#if Adjust
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;

        Adjust.TrackAdRevenue(adRevenue);
#endif      
        
#if FirebaseRemoteConfig
        var impressionParameters = new[] {
            new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenues are sent in USD
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
#endif
    }

    private void OnAppOpenClickEvent(string arg1, MaxSdkBase.AdInfo arg2)
    {
#if SolarEngine
        SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
        {
            ad_platform = "applovin",
            ad_type = 2,
            ad_id = arg2.AdUnitIdentifier,
            mediation_platform = "Max"
        });
#endif
    }
    
    private void ShowAppOpenIfReady()
    {
        if (!CheckAppOpenToShow()) return;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        if (MaxSdk.IsAppOpenAdReady(AdsManager.Instance.appOpenAdUnitId))
        {
            AdsManager.Instance.isReadyToShowAppOpen = false;
            MaxSdk.ShowAppOpenAd(AdsManager.Instance.appOpenAdUnitId);
            _bannerIsHiddenForAppOpen = true;
            
            //Hide Banner
            AdsManager.Instance.HideBanner();
            
            //Hide the MRec Banner if showing any
            AdsManager.Instance.MRecBannerState(false);
        }
        else
        {
            MaxSdk.LoadAppOpenAd(AdsManager.Instance.appOpenAdUnitId);
        }
    }
    
    private void ChangeAppOpenStatusToShow()
    {
        AdsManager.Instance.isReadyToShowAppOpen = true;

        if (_bannerIsHiddenForAppOpen)
        {
            switch (AdsManager.Instance.bannerInitState)
            {
                case AdsManager.BannerInitState.AutoInitialize:
                    AdsManager.Instance.ShowBanner();
                    break;
                case AdsManager.BannerInitState.ManualInitialize:
                    if(_checkBannerStateForManual)
                        ShowHideBanner();
                    break;
            }
            _bannerIsHiddenForAppOpen = false;
        }
    }
    
    private bool _hasAppBeenLaunchedOnce;

    private void OnApplicationFocus(bool hasFocus)
    {
#if UNITY_ANDROID
        if (!CheckAppOpenToShow()) return;
        
        if (hasFocus && AdsManager.Instance.isReadyToShowAppOpen)
        {
            if (!_hasAppBeenLaunchedOnce) return;

            _hasAppBeenLaunchedOnce = true;
            
            Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
        }
#endif
    }

    private void OnApplicationPause(bool pauseStatus)
    {
#if UNITY_IOS
        
        if (!pauseStatus && AdsManager.Instance.isReadyToShowAppOpen)
        {
            Debug.Log("showing App open");

            if (!_hasAppBeenLaunchedOnce)
            {
                _hasAppBeenLaunchedOnce = true;
                return;
            }

            Debug.Log("showing App open");
            
            Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
        }
#endif     
    }

    private void SafelyTryShowAppOpenAd()
    {
        try
        {
            if (!CheckAppOpenToShow())
                return;

            if (AdsManager.Instance == null || !AdsManager.Instance.isReadyToShowAppOpen)
                return;

            if (MaxSdk.IsAppOpenAdReady(AdsManager.Instance.appOpenAdUnitId))
            {
                ShowAppOpenIfReady();
            }
            else
            {
                Debug.Log("MAX AppOpenAd not ready.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[MAX] Error trying to show AppOpenAd: {e.Message}");
        }
    }
    
    private bool CheckAppOpenToShow()
    {
        return AdsManager.Instance.appOpenNetworkType == AdsManager.NetworkType.Applovin;
    }
    
    #endregion
    
    #region MREC

    private bool _isMRecLoaded;
    
    private void InitializeMRecAds()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
        // [AdsFix] MRec unit is still the "ENTER_MRec_AD_UNIT_ID_HERE" placeholder: it failed and retried every 5 s all session.
        if (!IsValidAdUnitId(AdsManager.Instance.mRecAdUnitId)) return;
        
        MaxSdkCallbacks.MRec.OnAdLoadedEvent += OnMRecAdLoadedEvent;
        MaxSdkCallbacks.MRec.OnAdLoadFailedEvent  += OnMRecAdLoadFailedEvent;
        MaxSdkCallbacks.MRec.OnAdClickedEvent  += OnMRecAdClickEvent;
        MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent += OnMRecAdRevenuePaidEvent;

        LoadMRecBanner();
    }

    private void LoadMRecBanner()
    {
        if (_isMRecLoaded)
        {
            //MRec Already Loaded.
            return;
        }
        
        MaxSdk.CreateMRec(AdsManager.Instance.mRecAdUnitId, MaxSdkBase.AdViewPosition.TopCenter);
    }

    private void OnMRecAdRevenuePaidEvent(string arg1, MaxSdkBase.AdInfo adInfo)
    {
        // Ad revenue
        var revenue = adInfo.Revenue;

        // Miscellaneous data
        var countryCode =
            MaxSdk.GetSdkConfiguration().CountryCode;
        var networkName = adInfo.NetworkName; // Display name of the network that showed the ad (e.g. "AdColony")
        var adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        var placement = adInfo.Placement; // The placement this ad's post-backs are tied to

        Debug.Log(
            $"MAX Applovin: MRec Data : Revenue: {revenue} CountryCode: {countryCode} Network Name: {networkName} adUnitIdentifier: {adUnitIdentifier} Placement:{placement}");

#if Adjust
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;

        Adjust.TrackAdRevenue(adRevenue);
#endif
        
#if FirebaseRemoteConfig

        var impressionParameters = new[] {
            new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenues are sent in USD
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
#endif
    }

    private void OnMRecAdClickEvent(string arg1, MaxSdkBase.AdInfo arg2)
    {
#if SolarEngine
        SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
        {
            ad_platform = "applovin",
            ad_type = 10,
            ad_id = arg2.AdUnitIdentifier,
            mediation_platform = "Max"
        });
#endif
    }

    private void OnMRecAdLoadFailedEvent(string arg1, MaxSdkBase.ErrorInfo arg2)
    {
        Debug.Log("MRec Failed to load..");
        _isMRecLoaded = false;
        Invoke(nameof(LoadMRecBanner), 5);
    }

    private void OnMRecAdLoadedEvent(string arg1, MaxSdkBase.AdInfo arg2)
    {
        Debug.Log("MRec Loaded...");
        _isMRecLoaded = true;
    }

    #endregion
}
#endif