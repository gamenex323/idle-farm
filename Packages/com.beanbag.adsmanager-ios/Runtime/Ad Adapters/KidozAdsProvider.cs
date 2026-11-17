using System;
using UnityEngine;

#if Kidoz
using KidozSDK;

public class KidozAdsProvider : MonoBehaviour,IAdsProvider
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
    
    //Local Variable
    private bool _isBannerIsLoaded;
    private bool _isInterstitialIsLoaded;
    private bool _isRewardIsLoaded;

    #region Initialization

    public void Initialize()
    {
        Kidoz.SetiOSAppPauseOnBackground(true);
        
        //Delegates
        Kidoz.initSuccess += OnSDKInit;
        Kidoz.initError += OnSDKInitFailed;

        Kidoz.onInterstitialLoaded += OnInterstitialLoaded;
        Kidoz.onInterstitialFailedToLoad += OnInterstitialFailedToLoad;
        Kidoz.onInterstitialShown += OnInterstitialShown;
        Kidoz.onInterstitialFailedToShow += OnInterstitialFailedToShow;
        Kidoz.onInterstitialImpression += OnInterstitialImpression;
        Kidoz.onInterstitialClosed += OnInterstitialClosed;


        Kidoz.onRewardedLoaded += OnRewardedLoaded;
        Kidoz.onRewardedFailedToLoad += OnRewardedFailedToLoad;
        Kidoz.onRewardedShown += OnRewardedShown;
        Kidoz.onRewardedFailedToShow += OnRewardedFailedToShow;
        Kidoz.onRewardedImpression += OnRewardedImpression;
        Kidoz.onRewardedReceived += OnRewardedReceived;
        Kidoz.onRewardedClosed += OnRewardedClosed;

        Kidoz.onBannerLoaded += OnBannerLoaded;
        Kidoz.onBannerFailedToLoad += OnBannerFailedToLoad;
        Kidoz.onBannerShown += OnBannerShown;
        Kidoz.onBannerFailedToShow += OnBannerFailedToShow;
        Kidoz.onBannerImpression += OnBannerImpression;
        Kidoz.onBannerClosed += OnBannerClosed;
        
        AdsManager.Instance.SceneLoad?.Invoke();
    }
    
    private void OnSDKInit(string value)
    {
        Debug.Log("Kidoz: SDK initialized. Loading placements...");
        
        //Loading the ad placements
        LoadBannerAD();
        LoadInterstitialAD();
        LoadRewardedAD();
    }

    private void OnSDKInitFailed(string error)
    {
        Debug.Log($"Kidoz: SDK failed to initialized with error : {error}");
    }
    
    #endregion

    #region Banner Ad

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        Kidoz.showBanner();
        return _isBannerIsLoaded;
    }
    
    public void LoadBannerAD()
    {
        Debug.Log("Kidoz: Loading banner ad");

        var bannerPlacement = AdsManager.Instance.bannerPlacement == AdsManager.BannerPlacement.Bottom
            ? Kidoz.BANNER_POSITION.BOTTOM_CENTER
            : Kidoz.BANNER_POSITION.TOP_CENTER;
        
        Kidoz.loadBanner(true, bannerPlacement);
    }
    
    public void HideBanner()
    {
        Debug.Log("Kidoz: hide banner ad");
        Kidoz.hideBanner();
    }

    public void ShowHideBanner()
    {
        Kidoz.showBanner();
    }

    public void DestroyBanner()
    {
        Debug.Log("Kidoz: destroy banner ad");
        Kidoz.hideBanner();
    }
    
    public bool CheckBannerIsAvailable()
    {
        return _isBannerIsLoaded;
    }

    #region Banner Callbacks

    private void OnBannerLoaded(string value)
    {
        Debug.Log("Kidoz: Banner Loaded");
        _isBannerIsLoaded = true;
    }

    private void OnBannerFailedToLoad(string value)
    {
        Debug.Log("Kidoz: Banner Failed to Load:: " + value);
        _isBannerIsLoaded = false;
    }

    private void OnBannerShown(string value)
    {
        Debug.Log("Kidoz: Banner Shown");
    }

    private void OnBannerFailedToShow(string value)
    {
        Debug.Log("Kidoz: Banner Failed to Show:: " + value);
    }

    private void OnBannerImpression(string value)
    {
        Debug.Log("Kidoz: Banner Impression " + value);
    }

    private void OnBannerClosed(string value)
    {
        Debug.Log("Kidoz: Banner Closed");
    }

    #endregion

    #endregion

    #region Interstitial Ad

    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (!_isInterstitialIsLoaded)
        {
            Debug.Log("Kidoz: Interstitial ad is not available.");
            LoadInterstitialAD();
            return false;
        }

        //Clearing callbacks
        _onCompleteInterstitialAdCallBack = null;
        _onSkippedInterstitialAdCallBack = null;
        _onSkippedInterstitialAdCallBack = null;

        _onCompleteInterstitialAdCallBack = onCompleteCallBack;
        _onSkippedInterstitialAdCallBack = onSkippedCallBack;
        _onSkippedInterstitialAdCallBack = onFailedCallBack;
        
        Debug.Log("Kidoz: Show Interstitial Ad");
        Kidoz.showInterstitial();
        return true;
    }
    
    public void LoadInterstitialAD()
    {
        Debug.Log("Kidoz: Loading Interstitial Ad.");
        Kidoz.loadInterstitialAd(false);
    }
    
    public bool CheckInterstitialIsAvailable()
    {
        return _isInterstitialIsLoaded;
    }

    #region Interstitial Callback

    private void OnInterstitialLoaded(string value)
    {
        Debug.Log("Kidoz: Interstitial Loaded");
        _isInterstitialIsLoaded = true;
    }

    private void OnInterstitialFailedToLoad(string value)
    {
        Debug.Log("Kidoz: Interstitial Failed to Load:: " + value);
        _isInterstitialIsLoaded = false;
        Kidoz.loadInterstitialAd(false);
    }

    private void OnInterstitialShown(string value)
    {
        Debug.Log("Kidoz: Interstitial Shown");
    }

    private void OnInterstitialFailedToShow(string value)
    {
        Debug.Log("Kidoz: Interstitial Failed to Show:: " + value);
    }

    private void OnInterstitialImpression(string value)
    {
        Debug.Log("Kidoz: Interstitial Impression");
    }

    private void OnInterstitialClosed(string value)
    {
        Debug.Log("Kidoz: Interstitial Closed");
        _onCompleteInterstitialAdCallBack?.Invoke("Interstitial Ad Shown Successfully!");
        
        Kidoz.loadInterstitialAd(false);
    }

    #endregion

    #endregion

    #region Rewarded Ad

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if (!_isRewardIsLoaded)
        {
            Debug.Log("Kidoz: reward ad is not available.");
            LoadRewardedAD();
            return false;
        }

        //Clearing the callbacks
        _onCompleteRewardedAdCallBack = null;
        _onSkippedRewardedAdCallBack = null;
        _onFailedRewardedAdCallBack = null;
        
        _onCompleteRewardedAdCallBack = onCompleteCallBack;
        _onSkippedRewardedAdCallBack = onSkippedCallBack;
        _onFailedRewardedAdCallBack = onFailedCallBack;
        
        Debug.Log("Kidoz: Show reward ad");
        Kidoz.showRewarded();
        return true;
    }

    public void LoadRewardedAD()
    {
        Debug.Log("Kidoz: Loading reward ad");
        Kidoz.loadRewardedAd(false);
    }

    public bool CheckRewardIsAvailable()
    {
        return _isRewardIsLoaded;
    }

    #region Reward Callback

    private void OnRewardedLoaded(string value)
    {
        Debug.Log("Kidoz: Rewarded Loaded");
        _isRewardIsLoaded = true;
    }

    private void OnRewardedFailedToLoad(string value)
    {
        Debug.Log("Kidoz: Rewarded Failed to Load:: " + value);
        LoadRewardedAD();
    }

    private void OnRewardedShown(string value)
    {
        Debug.Log("Kidoz: Rewarded Shown");
    }

    private void OnRewardedFailedToShow(string value)
    {
        Debug.Log("Kidoz: Rewarded Failed to Show:: " + value);
    }

    private void OnRewardedImpression(string value)
    {
        Debug.Log("Kidoz: Rewarded Impression " + value);
    }

    private void OnRewardedReceived(string value)
    {
        Debug.Log("Kidoz: Reward Received");
        _onCompleteRewardedAdCallBack?.Invoke("Rewarded Received successfully!");
        LoadRewardedAD();
    }

    private void OnRewardedClosed(string value)
    {
        Debug.Log("Kidoz: Rewarded Closed");
    }

    #endregion
    
    #endregion
    
    public void LoadAppOpenAD()
    {
        
    }
}

#endif