using System;
using UnityEngine;

#if UnityAds
using UnityEngine.Advertisements;

public class UnityAdsProvider : MonoBehaviour,IAdsProvider, IUnityAdsInitializationListener,IUnityAdsLoadListener,IUnityAdsShowListener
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
    
    private bool _isBannerAdLoaded;
    private bool _isInterstitialAdLoaded;
    private bool _isRewardedAdLoaded;
    
    //Banner
    private const string AndroidBannerAdUnitId = "Banner_Android";
    private const string IosBannerAdUnitId = "Banner_iOS";
    private string _bannerAdUnitId;
    
    //Interstitial
    private const string AndroidInterstitialAdUnitId = "Interstitial_Android";
    private const string IosInterstitialAdUnitId = "Interstitial_iOS";
    private string _interstitialAdUnitId;
    
    //Reward
    private const string AndroidRewardedAdUnitId = "Rewarded_Android";
    private const string IosRewardedAdUnitId = "Rewarded_iOS";
    private string _rewardedAdUnitId;
    
    public void Initialize()
    {
        var gameId = AdsManager.Instance.unityAdGameID;
        Advertisement.Initialize(gameId, AdsManager.Instance.enableTestAds, this);
    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        LoadBannerAD();
        return true;
    }

    public bool ShowInterstitial(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        _onCompleteInterstitialAdCallBack = onCompleteCallBack;
        _onFailedInterstitialAdCallBack = onFailedCallBack;
        _onSkippedInterstitialAdCallBack = onSkippedCallBack;
        
        _isInterstitialAdLoaded = false;
        Debug.Log("Showing Ad: " + _interstitialAdUnitId);
        Advertisement.Show(_interstitialAdUnitId, this);
        return true;
    }

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        _onCompleteRewardedAdCallBack = onCompleteCallBack;
        _onFailedRewardedAdCallBack = onFailedCallBack;
        _onSkippedRewardedAdCallBack = onSkippedCallBack;
        
        _isRewardedAdLoaded = false;
        Debug.Log("Showing Ad: " + _rewardedAdUnitId);
        Advertisement.Show(_rewardedAdUnitId, this);
        return true;
    }

    public void LoadBannerAD()
    {
        _interstitialAdUnitId = (Application.platform == RuntimePlatform.IPhonePlayer)
            ? IosInterstitialAdUnitId
            : AndroidInterstitialAdUnitId;
        
        var bannerPosition = BannerPosition.BOTTOM_CENTER;
        
        switch (AdsManager.Instance.bannerPlacement)
        {
            case AdsManager.BannerPlacement.Top:
                bannerPosition = BannerPosition.TOP_CENTER;
                break;
            case AdsManager.BannerPlacement.Bottom:
                bannerPosition = BannerPosition.BOTTOM_CENTER;
                break;
        }
        
        // Set the banner position
        Advertisement.Banner.SetPosition(bannerPosition);
        
        // Set up options to notify the SDK of load events:
        var options = new BannerLoadOptions
        {
            loadCallback = OnBannerLoaded,
            errorCallback = OnBannerError
        };
 
        // Load the Ad Unit with banner content:
        Advertisement.Banner.Load(_bannerAdUnitId, options);
    }

    public void LoadInterstitialAD()
    {
        _interstitialAdUnitId = (Application.platform == RuntimePlatform.IPhonePlayer)
            ? IosInterstitialAdUnitId
            : AndroidInterstitialAdUnitId;
        
        Debug.Log("Loading Ad: " + _interstitialAdUnitId);
        Advertisement.Load(_interstitialAdUnitId, this);
    }

    public void LoadRewardedAD()
    {
        _rewardedAdUnitId = (Application.platform == RuntimePlatform.IPhonePlayer)
            ? IosRewardedAdUnitId
            : AndroidRewardedAdUnitId;
        
        Debug.Log("Loading Ad: " + _rewardedAdUnitId);
        Advertisement.Load(_rewardedAdUnitId, this);
    }

    public void LoadAppOpenAD()
    {
        Debug.Log("Unity App Open AD Not supported in current Release Yet!");
    }

    public bool CheckRewardIsAvailable()
    {
        return _isRewardedAdLoaded;
    }

    public bool CheckInterstitialIsAvailable()
    {
        return _isInterstitialAdLoaded;
    }

    public bool CheckBannerIsAvailable()
    {
        return _isBannerAdLoaded;
    }

    public void DestroyBanner()
    {
        Debug.Log("Destroying Banner AD");
        _isBannerAdLoaded = false;
        Advertisement.Banner.Hide();
    }

    #region CallBacks

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
        if (AdsManager.Instance.gameBanner == AdsManager.GameBanner.AutoInitialize)
            LoadBannerAD();
        LoadInterstitialAD();
        LoadRewardedAD();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }
    
    public void OnUnityAdsAdLoaded(string placementId)
    {
        switch (placementId)
        {
            case AndroidInterstitialAdUnitId:
                _isInterstitialAdLoaded = true;
                Debug.Log("Unity Interstitial AD Loaded!");
                break;
            case AndroidRewardedAdUnitId:
                Debug.Log("Unity Interstitial AD Loaded!");
                _isRewardedAdLoaded = true;
                break;
        }
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Error loading Ad Unit: {placementId} - {error.ToString()} - {message}");
        
        if (placementId == AndroidInterstitialAdUnitId)
        {
            LoadInterstitialAD();
        }

        if (placementId == AndroidRewardedAdUnitId)
        {
            LoadRewardedAD();
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Error showing Ad Unit {placementId}: {error.ToString()} - {message}");
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        Debug.Log($"Showing Ad unit {placementId}");
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        Debug.Log($"Clicked Ad unit {placementId}");
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId == AndroidInterstitialAdUnitId)
        {
            _onCompleteInterstitialAdCallBack?.Invoke("Interstitial Completed");
            _onCompleteInterstitialAdCallBack = null;
            _onFailedInterstitialAdCallBack = null;
            _onSkippedRewardedAdCallBack = null;
            
            LoadInterstitialAD();
            
            if (AdsManager.Instance.gameBanner != AdsManager.GameBanner.AutoInitialize)
                AdsManager.Instance.ShowBanner();
        }
        
        switch (showCompletionState)
        {
            case UnityAdsShowCompletionState.SKIPPED:
                Debug.Log($"Skipped Ad unit {placementId}");
                if (placementId == AndroidRewardedAdUnitId)
                {
                    _onSkippedRewardedAdCallBack?.Invoke("Rewarded AD Skipped");
                    _onCompleteRewardedAdCallBack = null;
                    _onSkippedRewardedAdCallBack = null;
                    _onFailedRewardedAdCallBack = null;
                    _isRewardedAdLoaded = false;
                    Advertisement.Load(_rewardedAdUnitId, this);
                }
                break;
            case UnityAdsShowCompletionState.COMPLETED:
                Debug.Log($"Completed Ad unit {placementId}");
                if (placementId == AndroidRewardedAdUnitId)
                {
                    _onCompleteRewardedAdCallBack?.Invoke("Rewarded AD Completed");
                    _onCompleteRewardedAdCallBack = null;
                    _onSkippedRewardedAdCallBack = null;
                    _onFailedRewardedAdCallBack = null;
                    Debug.Log("Unity Ads Rewarded Ad Completed");
                    _isRewardedAdLoaded = false;
                    LoadRewardedAD();
                }
                break;
            case UnityAdsShowCompletionState.UNKNOWN:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(showCompletionState), showCompletionState, null);
        }
    }
    
    
    private void OnBannerError(string message)
    {
        Debug.Log($"Banner Error: {message}");
        LoadBannerAD();
    }

    private void OnBannerLoaded()
    {
        _isBannerAdLoaded = true;
        
        var options = new BannerOptions
        {
            clickCallback = OnBannerClicked,
            hideCallback = OnBannerHidden,
            showCallback = OnBannerShown
        };
 
        // Show the loaded Banner Ad Unit:
        Advertisement.Banner.Show(_bannerAdUnitId, options);
        
        AdsManager.Instance.DestroyBannerAdapters(this);
    }

    private static void OnBannerClicked() { }
    private static void OnBannerShown() { }

    private void OnBannerHidden()
    {
        _isBannerAdLoaded = false;
    }
    
    #endregion
}

#endif