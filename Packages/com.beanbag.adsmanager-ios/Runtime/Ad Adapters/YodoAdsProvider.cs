using System;
using UnityEngine;

#if YodoAds
using Yodo1.MAS;

public class YodoAdsProvider : MonoBehaviour, IAdsProvider
{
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

    //Yodo Ads variables
    private Yodo1U3dBannerAdView _bannerAdView;
    private Yodo1U3dAppOpenAd _appOpenAd;

    //Local Variable
    private int _yodoUserAge;
    private string _privacyPolicyLink;
    private bool _isAdUnitShowing = false;
    private bool _checkFirstTimeAppOpen = false;
    private bool _checkBannerStateForManual = false;
    private bool _firstTimeAppOpenAdShow;
    private int _retryInterstitialAttempt = 0;
    private int _retryAppOpenAdAttempt = 0;
    private int _retryRewardAdAttempt;

    private int Age
    {
        get => _yodoUserAge;
        set => _yodoUserAge = value;
    }

    #region Initialization

    public void Initialize()
    {
        if (AdsManager.Instance.accountName == AdsManager.Account.None) return;

        Yodo1U3dRewardAd.GetInstance().autoDelayIfLoadFail = true;

        #region Setup Account Privacy Policy

        switch (AdsManager.Instance.accountName)
        {
            case AdsManager.Account.GooglePlay:
                _privacyPolicyLink = AdsManager.Instance.yodoAdGooglePlayPrivacyPolicyAccount switch
                {
                    AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount.FidgetToysDev =>
                        "https://fidgettoysdev.blogspot.com/p/fidget-toys-dev-privacy-policy-we.html",
                    AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount.AntiStressMobileDev =>
                        "https://fidgettoysantistresskit.blogspot.com/p/fidget-toys-3d-calming-games-anti.html",
                    AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount.KitchenTales =>
                        "https://kitchentalegamesblog.blogspot.com/2021/12/user-privacy.html",
                    AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount.AddManually => AdsManager.Instance
                        .customYodoAdPrivacyPolicy,
                    _ => _privacyPolicyLink
                };
                break;
            case AdsManager.Account.AppStore:
                _privacyPolicyLink = AdsManager.Instance.yodoAdAppStorePrivacyPolicyAccount switch
                {
                    AdsManager.YodoAdsAppStorePrivacyPolicyAccount.Account1 =>
                        "https://satisfyinggamesios.blogspot.com/p/privacy-policy.html",
                    AdsManager.YodoAdsAppStorePrivacyPolicyAccount.Account2 => "",
                    AdsManager.YodoAdsAppStorePrivacyPolicyAccount.Account3 => "",
                    AdsManager.YodoAdsAppStorePrivacyPolicyAccount.AddManually => AdsManager.Instance
                        .customYodoAdPrivacyPolicy,
                    _ => _privacyPolicyLink
                };
                break;
        }

        #endregion

        //Ad Privacy Policy Config
        var buildConfig = new Yodo1AdBuildConfig();
        buildConfig.enableUserPrivacyDialog(true).privacyPolicyUrl(_privacyPolicyLink);
        Yodo1U3dMas.SetAdBuildConfig(buildConfig);

        //Ad Initialization CallBack
        Yodo1U3dMasCallback.OnSdkInitializedEvent += OnYodoAdsInitialized;

#if !UNITY_EDITOR
        //Trigger the scene switch case for age
        InvokeRepeating(nameof(SceneSwitchCase), 0.1f, 0.2f);
#endif
        
#if UNITY_EDITOR
        //Start Loading Next Scene
        AdsManager.Instance.StartLoadingNextScene?.Invoke();
#endif

        //Initialize the MAS Sdk
        Yodo1U3dMas.InitializeMasSdk();
    }

    private void OnYodoAdsInitialized(bool success, Yodo1U3dAdError error)
    {
        if (success)
        {
            Debug.Log($"{Yodo1U3dMas.TAG} NoCode The initialization has succeeded");

            //Initialize the Ad Placements
            //Banner Ad
            InitializeBannerAd();

            //AppOpen Ad
            InitializeAppOpenAd();

            //Rewarded Ad
            InitializeRewardedAds();

            //Interstitial
            InitializeInterstitialAd();

            if (AdsManager.Instance.enableYodoTestAds)
            {
                Yodo1U3dMas.ShowDebugger();
            }

            AdsManager.Instance.OnAdsInitialized += OnAdInitializedFirebaseEvent;
        }
        else
        {
            Debug.Log("Failed to Initialize  Yodo AD");
        }
    }

    private void OnAdInitializedFirebaseEvent()
    {
#if FirebaseRemoteConfig
        AnalyticsManager.TriggerFirebaseEvent("Yodo_Initialized_Successfully");
#endif
        
        AdsManager.Instance.OnAdsInitialized -= OnAdInitializedFirebaseEvent;
    }

    private void SceneSwitchCase()
    {
        if (Age > 0)
        {
            Debug.Log("[Yodo1 Mas] Age is already defined...");
            Time.timeScale = 1;
            return;
        }

        //Switch the scene from AdsManager
        Age = Yodo1U3dMas.GetUserAge();

        Debug.Log($"[Yodo1 Mas] Getting the age : {Age}");
       
        if (Age <= 0) return;

        Debug.Log("[Yodo1 Mas] Cancelling the invoke method...");
        CancelInvoke(nameof(SceneSwitchCase));
        
        //Start Loading Next Scene
        AdsManager.Instance.StartLoadingNextScene?.Invoke();
    }

    #endregion

    #region Banner Ad

    private void InitializeBannerAd()
    {
        //Banner is not set to Yodo
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.YodoAds)
            return;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        Debug.Log("Loading YODO Banner ad...");
        
        var bannerAdPosition = AdsManager.Instance.bannerPlacement == AdsManager.BannerPlacement.Top
            ? Yodo1U3dBannerAdPosition.BannerTop
            : Yodo1U3dBannerAdPosition.BannerBottom;

        _bannerAdView = new Yodo1U3dBannerAdView(Yodo1U3dBannerAdSize.Banner,
            bannerAdPosition | Yodo1U3dBannerAdPosition.BannerHorizontalCenter);

        // Ad Events
        _bannerAdView.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        _bannerAdView.OnAdFailedToLoadEvent += OnBannerAdFailedToLoadEvent;
        _bannerAdView.OnAdOpenedEvent += OnBannerAdOpenedEvent;
        _bannerAdView.OnAdFailedToOpenEvent += OnBannerAdFailedToOpenEvent;
        _bannerAdView.OnAdClosedEvent += OnBannerAdClosedEvent;

        if (AdsManager.Instance.bannerInitState != AdsManager.BannerInitState.Disable)
            LoadBannerAD();
    }
    
    public void LoadBannerAD()
    {
        //Banner is not set to Yodo
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.YodoAds) return;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        // Load banner ads, the banner ad will be displayed automatically after loaded
        _bannerAdView.LoadAd();
    }
    
    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        //Banner is not set to Yodo
        if (AdsManager.Instance.bannerNetworkType != AdsManager.NetworkType.YodoAds) return false;

        if (_bannerAdView != null)
        {
            Debug.Log("[Yodo1 Mas] Showing already loaded banner.");
            _bannerAdView.Show();
            return true;
        }

        LoadBannerAD();
        return false;
    }
    
    public bool CheckBannerIsAvailable()
    {
        return _bannerAdView != null;
    }

    public void HideBanner()
    {
        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
        {
            _checkBannerStateForManual = false;
        }

        _bannerAdView?.Hide();
    }

    public void ShowHideBanner()
    {
        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
        {
            _checkBannerStateForManual = true;
        }
        
        _bannerAdView?.Show();
    }

    public void DestroyBanner()
    {
        _bannerAdView?.Destroy();
        _bannerAdView = null;
    }

    #region Banner Ad Callback Events

    private void OnBannerAdLoadedEvent(Yodo1U3dBannerAdView adView)
    {
        // Banner ad is ready to be shown.
        Debug.Log("[Yodo1 Mas] OnBannerAdLoadedEvent event received");

        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
        {
            _checkBannerStateForManual = true;
            _bannerAdView?.Hide();
        }
    }

    private void OnBannerAdFailedToLoadEvent(Yodo1U3dBannerAdView adView, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnBannerAdFailedToLoadEvent event received with error: " + adError);
        Invoke(nameof(LoadBannerAD), 2);
    }

    private void OnBannerAdOpenedEvent(Yodo1U3dBannerAdView adView)
    {
        Debug.Log("[Yodo1 Mas] OnBannerAdOpenedEvent event received");
    }

    private void OnBannerAdFailedToOpenEvent(Yodo1U3dBannerAdView adView, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnBannerAdFailedToOpenEvent event received with error: " + adError);
        Invoke(nameof(LoadBannerAD), 2);
    }

    private void OnBannerAdClosedEvent(Yodo1U3dBannerAdView adView)
    {
        Debug.Log("[Yodo1 Mas] OnBannerAdClosedEvent event received");
    }

    #endregion

    #endregion

    #region Interstitial Ad
    
    private void InitializeInterstitialAd()
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        Debug.Log("[Yodo1 Mas] Initializing Interstitial Ad...");
        
        // Instantiate
        Yodo1U3dInterstitialAd.GetInstance();

        // Ad Events
        Yodo1U3dInterstitialAd.GetInstance().OnAdLoadedEvent += OnInterstitialAdLoadedEvent;
        Yodo1U3dInterstitialAd.GetInstance().OnAdLoadFailedEvent += OnInterstitialAdLoadFailedEvent;
        Yodo1U3dInterstitialAd.GetInstance().OnAdOpenedEvent += OnInterstitialAdOpenedEvent;
        Yodo1U3dInterstitialAd.GetInstance().OnAdOpenFailedEvent += OnInterstitialAdOpenFailedEvent;
        Yodo1U3dInterstitialAd.GetInstance().OnAdClosedEvent += OnInterstitialAdClosedEvent;

        LoadInterstitialAD();
    }
    
    public void LoadInterstitialAD()
    {
        //Interstitial is not set to Yodo
        if(!AdsManager.Instance.enableAdCheck)
            if (AdsManager.Instance.interstitialNetworkType != AdsManager.NetworkType.YodoAds)
                return;

        Debug.Log("[Yodo1 Mas] Loading Interstitial Ad...");

        if (Yodo1U3dInterstitialAd.GetInstance().IsLoaded())
        {
            Debug.Log("[Yodo1 Mas] Interstitial Ad already loaded you can show now...");
            return;
        }
        
        Yodo1U3dInterstitialAd.GetInstance().LoadAd();
    }

    public bool CheckInterstitialIsAvailable()
    {
        var isLoaded = Yodo1U3dInterstitialAd.GetInstance().IsLoaded();
        Debug.Log($"[Yodo1 Mas] Checking Interstitial Load Status is : {isLoaded}...");
        return isLoaded;
    }
    
    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (_isAdUnitShowing)
        {
            Debug.Log("[Yodo1 Mas] Interstitial is not available other ad placement being in review.");
            return false;
        }
        
        //Interstitial is not set to Yodo
        if (AdsManager.Instance.interstitialNetworkType != AdsManager.NetworkType.YodoAds) return false;

        var isLoaded = Yodo1U3dInterstitialAd.GetInstance().IsLoaded();

        if (!isLoaded)
        {
            Debug.Log("[Yodo1 Mas] Interstitial is not loaded.");
            return false;
        }

        //Clear out the previous callback
        _onCompleteRewardedAdCallBack = null;
        _onSkippedRewardedAdCallBack = null;
        _onFailedRewardedAdCallBack = null;

        //Setting the callback for interstitial ad
        _onCompleteInterstitialAdCallBack = onCompleteCallBack;
        _onSkippedInterstitialAdCallBack = onSkippedCallBack;
        _onFailedInterstitialAdCallBack = onFailedCallBack;

        //Ad unit showing check enabled for AppOpen ad
        _isAdUnitShowing = true;
        Debug.Log("[Yodo1 Mas] Showing Interstitial Ad...");

        Yodo1U3dInterstitialAd.GetInstance().ShowAd();

        return true;
    }

    #region Interstitial Ad Callbacks

    private void OnInterstitialAdLoadedEvent(Yodo1U3dInterstitialAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnInterstitialAdLoadedEvent event received");
        _retryInterstitialAttempt = 0;
    }

    private void OnInterstitialAdLoadFailedEvent(Yodo1U3dInterstitialAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnInterstitialAdLoadFailedEvent event received with error: " + adError.ToString());
        _retryInterstitialAttempt++;
        var retryDelay = Math.Pow(2, Math.Min(4, _retryInterstitialAttempt));
        Invoke(nameof(LoadInterstitialAD), (float) retryDelay);
    }

    private void OnInterstitialAdOpenedEvent(Yodo1U3dInterstitialAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnInterstitialAdOpenedEvent event received");
    }

    private void OnInterstitialAdOpenFailedEvent(Yodo1U3dInterstitialAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnInterstitialAdOpenFailedEvent event received with error: " + adError.ToString());
        // Load the next ad
        LoadInterstitialAD();

        _onFailedInterstitialAdCallBack?.Invoke("Interstitial Ads Open Failed!");
    }

    private void OnInterstitialAdClosedEvent(Yodo1U3dInterstitialAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnInterstitialAdClosedEvent event received");

        //Calling the interstitial callback for game
        _onCompleteInterstitialAdCallBack?.Invoke("Interstitial Ads Shown Successfully!");

        //disabling the Ad unit open check for AppOpen Ad
        Invoke(nameof(AdUnitIsShown), 1);

        // Load the next ad
        LoadInterstitialAD();
    }

    #endregion

    #endregion

    #region Rewarded AD

    private void InitializeRewardedAds()
    {
        // Instantiate
        Yodo1U3dRewardAd.GetInstance();

        // Ad Events
        Yodo1U3dRewardAd.GetInstance().OnAdLoadedEvent += OnRewardAdLoadedEvent;
        Yodo1U3dRewardAd.GetInstance().OnAdLoadFailedEvent += OnRewardAdLoadFailedEvent;
        Yodo1U3dRewardAd.GetInstance().OnAdOpenedEvent += OnRewardAdOpenedEvent;
        Yodo1U3dRewardAd.GetInstance().OnAdOpenFailedEvent += OnRewardAdOpenFailedEvent;
        Yodo1U3dRewardAd.GetInstance().OnAdClosedEvent += OnRewardAdClosedEvent;
        Yodo1U3dRewardAd.GetInstance().OnAdEarnedEvent += OnRewardAdEarnedEvent;

        //Load Rewarded Ad
        LoadRewardedAD();
    }
    
    public void LoadRewardedAD()
    {
        //Reward is not set to Yodo
        if(!AdsManager.Instance.enableAdCheck)
            if (AdsManager.Instance.rewardedNetworkType != AdsManager.NetworkType.YodoAds) return;
        
        var isLoaded = Yodo1U3dRewardAd.GetInstance().IsLoaded();

        if (!isLoaded)
            Yodo1U3dRewardAd.GetInstance().LoadAd();
    }
    
    public bool CheckRewardIsAvailable()
    {
        var isLoaded = Yodo1U3dRewardAd.GetInstance().IsLoaded();
        return isLoaded;
    }
    
    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (_isAdUnitShowing)
        {
            Debug.Log("[Yodo1 Mas] Reward is not available other ad placement being in review.");
            return false;
        }
        
        if(!AdsManager.Instance.enableAdCheck)
            //Reward is not set to Yodo
            if (AdsManager.Instance.rewardedNetworkType != AdsManager.NetworkType.YodoAds) return false;

        //Clear out the previous callback
        _onCompleteRewardedAdCallBack = null;
        _onSkippedRewardedAdCallBack = null;
        _onFailedRewardedAdCallBack = null;

        //Rewarded ad callbacks
        _onCompleteRewardedAdCallBack = onCompleteCallBack;
        _onSkippedRewardedAdCallBack = onSkippedCallBack;
        _onFailedRewardedAdCallBack = onFailedCallBack;

        //Ad unit showing check enabled for AppOpen ad
        _isAdUnitShowing = true;

        Yodo1U3dRewardAd.GetInstance().ShowAd();

        return true;
    }

    #region Rewarded Ad Callback

    private void OnRewardAdLoadedEvent(Yodo1U3dRewardAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdLoadedEvent event received");
        _retryRewardAdAttempt = 0;
    }
    
    private void OnRewardAdLoadFailedEvent(Yodo1U3dRewardAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdLoadFailedEvent event received with error: " + adError.ToString());
        _retryRewardAdAttempt++;
        var retryDelay = Math.Pow(2, Math.Min(5, _retryRewardAdAttempt));
        Invoke(nameof(LoadRewardedAD), (float) retryDelay);
    }

    private void OnRewardAdOpenedEvent(Yodo1U3dRewardAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdOpenedEvent event received");
    }

    private void OnRewardAdOpenFailedEvent(Yodo1U3dRewardAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdOpenFailedEvent event received with error: " + adError.ToString());
       
        // Load the next ad
        LoadRewardedAD();
    }

    private void OnRewardAdClosedEvent(Yodo1U3dRewardAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdClosedEvent event received");

        //disabling the Ad unit open check for AppOpen Ad
        Invoke(nameof(AdUnitIsShown), 1);
        
        // Load the next ad
        LoadRewardedAD();
    }

    private void OnRewardAdEarnedEvent(Yodo1U3dRewardAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnRewardAdEarnedEvent event received");

        //Calling the Reward callback for game
        _onCompleteRewardedAdCallBack?.Invoke("Rewarded Ad Open Failed!");
    }

    #endregion

    #endregion

    #region AppOpen Ad

    private void InitializeAppOpenAd()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        // Ad Events
        Yodo1U3dAppOpenAd.GetInstance().OnAdLoadedEvent += OnAppOpenAdLoadedEvent;
        Yodo1U3dAppOpenAd.GetInstance().OnAdLoadFailedEvent += OnAppOpenAdLoadFailedEvent;
        Yodo1U3dAppOpenAd.GetInstance().OnAdOpenedEvent += OnAppOpenAdOpenedEvent;
        Yodo1U3dAppOpenAd.GetInstance().OnAdOpenFailedEvent += OnAppOpenAdOpenFailedEvent;
        Yodo1U3dAppOpenAd.GetInstance().OnAdClosedEvent += OnAppOpenAdClosedEvent;

        //Load AppOpen Ad
        LoadAppOpenAD();
    }

    public void LoadAppOpenAD()
    {
        //AppOpen is not set to Yodo
        if (AdsManager.Instance.appOpenNetworkType != AdsManager.NetworkType.YodoAds) return;

        //Load AppOpen Ad
        Yodo1U3dAppOpenAd.GetInstance().LoadAd();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        //AppOpen is not set to Yodo
        if (AdsManager.Instance.appOpenNetworkType != AdsManager.NetworkType.YodoAds) return;

        try
        {
            if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
            
            //Show AppOpen Ad on context switch
            if (hasFocus && !_isAdUnitShowing && _checkFirstTimeAppOpen)
            {
                Debug.Log("[Yodo1 Mas] Loading and showing AppOpen from Context Switch.");

                if (Yodo1U3dAppOpenAd.GetInstance().IsLoaded())
                {
                    _isAdUnitShowing = true;
                    
                    //Hide the game banner
                    _bannerAdView?.Hide();
                    
                    _retryAppOpenAdAttempt = 0;
                    Yodo1U3dAppOpenAd.GetInstance().ShowAd();
                }
            }
        }
        catch (Exception exception)
        {
            Debug.Log(exception);
        }
    }

    private void AdUnitIsShown()
    {
        _isAdUnitShowing = false;
    }

    #region AppOpen Ad Callbacks

    private void OnAppOpenAdLoadedEvent(Yodo1U3dAppOpenAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnAppOpenAdLoadedEvent event received");
        
        if (_checkFirstTimeAppOpen || AdsManager.Instance.isSceneSwitchedForAppOpen)
        {
            AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;
            Debug.Log("Switching scene which discarding the AppOpen Ad for first time");
            return;
        }

        _retryAppOpenAdAttempt = 0;
        _isAdUnitShowing = true;
        Yodo1U3dAppOpenAd.GetInstance().ShowAd();
        _checkFirstTimeAppOpen = true;
        
        //Hide the game banner
        HideBanner();
    }

    public void EnableAppOpenAdSceneSwitch()
    {
        _checkFirstTimeAppOpen = true;
    }

    private void OnAppOpenAdLoadFailedEvent(Yodo1U3dAppOpenAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnAppOpenAdLoadFailedEvent event received with error: " + adError.ToString());
        
        _retryAppOpenAdAttempt++;
        var retryDelay = Math.Pow(2, Math.Min(5, _retryAppOpenAdAttempt));
        Invoke(nameof(LoadAppOpenAD), (float) retryDelay);
    }

    private void OnAppOpenAdOpenedEvent(Yodo1U3dAppOpenAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnAppOpenAdOpenedEvent event received");
    }

    private void OnAppOpenAdOpenFailedEvent(Yodo1U3dAppOpenAd ad, Yodo1U3dAdError adError)
    {
        Debug.Log("[Yodo1 Mas] OnAppOpenAdOpenFailedEvent event received with error: " + adError.ToString());
        LoadAppOpenAD();
    }

    private void OnAppOpenAdClosedEvent(Yodo1U3dAppOpenAd ad)
    {
        Debug.Log("[Yodo1 Mas] OnAppOpenAdClosedEvent event received");

        Invoke(nameof(AdUnitIsShown), 1);
        
        switch (AdsManager.Instance.bannerInitState)
        {
            //Hide the game banner
            case AdsManager.BannerInitState.AutoInitialize:
                ShowBannerAd();
                break;
            case AdsManager.BannerInitState.ManualInitialize:
                if(_checkBannerStateForManual && _firstTimeAppOpenAdShow)
                    ShowHideBanner();
                _firstTimeAppOpenAdShow = true;
                break;
        }

        //Loading the main scene if the app open is shown for the first time
        AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart?.Invoke();
        AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;

        LoadAppOpenAD();
    }

    #endregion

    #endregion
}
#endif