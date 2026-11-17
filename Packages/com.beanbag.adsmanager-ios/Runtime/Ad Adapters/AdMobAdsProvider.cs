using System;

#if Adjust
using AdjustSdk;
#endif

#if Admob
using GoogleMobileAds.Api;
using UnityEngine;

public class AdMobAdsProvider : MonoBehaviour,IAdsProvider
{
    //Banner AD Callback
    private Action<string> _onCompleteBannerAdCallBack;
    private Action<string> _onFailedBannerAdCallBack;
    private Action<string> _onSkippedBannerAdCallBack;
    
    //Interstitial AD Callback
    private Action<string> _onCompleteInterstitialAdCallBack;
    private Action<string> _onFailedInterstitialAdCallBack;
    
    //Static Interstitial AD Callback
    private Action<string> _onCompleteStaticInterstitialAdCallBack;
    private Action<string> _onFailedStaticInterstitialAdCallBack;
    
    //Reward AD Callback
    private Action<string> _onCompleteRewardedAdCallBack;
    private Action<string> _onFailedRewardedAdCallBack;
    private Action<string> _onSkippedRewardedAdCallBack;
    
    private BannerView _bannerView;
    private BannerView _rectBannerView;
    private InterstitialAd _interstitialAd;
    private InterstitialAd _staticInterstitialAd;
    private RewardedAd _rewardedAd;
    private AppOpenAd _appOpenAd;

    private bool _showAppOpenOnFirstOpen;
    private int _appOpenTierIndex;
    private int _interstitialTierIndex;
    private int _staticInterstitialTierIndex;
    private int _bannerTierIndex;
    private int _rewardTierIndex;

    private bool _isBannerLoaded;
    private bool _rectBannerLoaded = false;
    private bool _isInitialized;
    private bool _isNativeAdLoaded;
    private bool _checkBannerStateForManual;
    private bool _firstTimeAppOpenAdShow;
    private float _interstitialRetryAttempt;
    private float _staticInterstitialRetryAttempt;
    private float _rewardRetryAttempt;
    private float _appOpenRetryAttempt;

    public void Initialize()
    {
        if (AdsManager.Instance.enableAdmobTestAds)
            Debug.Log("<color=red> Test Ads Enabled for Admob</color>");
        InitializeAds();
    }

    private void InitializeAds()
    {
         #region Admob

         if (_isInitialized)
         {
             Debug.Log("Admob is already initialized");
             return;
         }

         //Start Loading the Next Scene
         //AdsManager.Instance.StartLoadingNextScene?.Invoke();
         
        // On Android, Unity is paused when displaying interstitial or rewarded video.
        // This setting makes iOS behave consistently with Android.
        MobileAds.SetiOSAppPauseOnBackground(true);

        // When true, all events raised by GoogleMobileAds will be raised
        // on the Unity main thread. The default value is false.
        // https://developers.google.com/admob/unity/quick-start#raise_ad_events_on_the_unity_main_thread
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        // Configure TagForChildDirectedTreatment and test device IDs.
        var requestConfiguration =
            new RequestConfiguration();
        
        MobileAds.SetRequestConfiguration(requestConfiguration);

        // Initialize the Google Mobile Ads SDK.
        Debug.Log("Google Mobile Ads Initializing.");
        MobileAds.Initialize(initStatus =>
        {
            if (initStatus == null)
            {
                Debug.LogError("Google Mobile Ads initialization failed.");
                return;
            }

            _isInitialized = true;
            Debug.Log("Google Mobile Ads initialization complete.");

            //Loading ADs Placements
            switch (AdsManager.Instance.admobAdPlacement)
            {
                case AdsManager.AdmobAdPlacements.AppOpenPlacement:
                    if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
                    LoadAppOpenAD();
                    break;
                case AdsManager.AdmobAdPlacements.AllPlacements:
                    LoadRewardedAD();
                    if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
                    LoadInterstitialAD();
                    LoadStaticInterstitialAD();
                    LoadAppOpenAD();
                    LoadRectBanner();
                    break;
                case AdsManager.AdmobAdPlacements.None:
                    break;
                case AdsManager.AdmobAdPlacements.RewardedPlacement:
                    LoadRewardedAD();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        });

        #endregion
    }
    
    public void LoadAdsPlacements()
    {
        if (!_isInitialized) return;
        
        //Loading ADs Placements
        switch (AdsManager.Instance.admobAdPlacement)
        {
            case AdsManager.AdmobAdPlacements.AllPlacements:
                if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
                if (AdsManager.Instance.bannerInitState != AdsManager.BannerInitState.Disable)
                    LoadBannerAD();
                break;
        }
    }
    
    private static AdRequest CreateAdRequest()
    {
        return new AdRequest();
    }

    #region BannerAD

    public void LoadBannerAD()
    {
        if (!CheckBannerToShow()) return;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        // [AdsFix] No AdMob banner ID configured: don't request (it failed and retried every 2 s forever)
        if (!AdsManager.Instance.enableAdmobTestAds && string.IsNullOrEmpty(AdsManager.Instance.admobBannerID))
        {
            Debug.Log("Admob: Banner ID is empty...");
            return;
        }

        //Check Whether the test check is enabled
        var bannerId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/6300978111"
            : AdsManager.Instance.admobBannerID;
        
        _bannerView?.Destroy();
        var adPosition = AdPosition.Bottom;
        
        switch (AdsManager.Instance.bannerPlacement)
        {
            case AdsManager.BannerPlacement.Top:
                adPosition = AdPosition.Top;
                break;
            case AdsManager.BannerPlacement.Bottom:
                adPosition = AdPosition.Bottom;
                break;
        }
        
        var adaptiveSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
        var bannerSize = AdsManager.Instance.bannerType == AdsManager.BannerType.Adaptive
            ? adaptiveSize
            : AdSize.Banner;
        
        _bannerView = new BannerView(bannerId, bannerSize, adPosition);
        RegisterBannerEventHandlers();

        // Load a banner ad
        Debug.Log("Loading banner ad.");
        _bannerView.LoadAd(CreateAdRequest());
    }
    
    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if (!CheckBannerToShow()) return false;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;
        
        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
            _checkBannerStateForManual = true;
        
        if (_bannerView == null)
        {
            Debug.Log("Banner Ad is not loaded now loading...");
            LoadBannerAD();
            return false;
        }
        
        Debug.Log("Showing banner Ad now ....");
        _bannerView.Show();
        return true;
    }

    public void HideBanner()
    {
        // if (!CheckBannerToShow()) return;

        if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
            _checkBannerStateForManual = false;
        
        _bannerView?.Hide();
    }

    public void ShowHideBanner()
    {
        if (!CheckBannerToShow()) return;
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        _bannerView?.Show();
    }

    public void DestroyBanner()
    {
        // if (!CheckBannerToShow()) return;

        _isBannerLoaded = false;
        
        _bannerView?.Destroy();
        _bannerView = null;
        
        if (_bannerView == null)
        {
            Debug.Log("Banner is destroyed");
        }
    }
    
    public bool CheckBannerIsAvailable()
    {
        if (!CheckBannerToShow()) return false;

        return _isBannerLoaded;
    }

    private bool CheckBannerToShow()
    {
        return AdsManager.Instance.bannerNetworkType == AdsManager.NetworkType.Admob;
    }

    #region BannerCallbacks
    
    /// <summary>
    /// Listen to events the banner may raise.
    /// </summary>
    private void RegisterBannerEventHandlers()
    {
        // Raised when an ad is loaded into the banner view.
        _bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                      + _bannerView.GetResponseInfo());
            
            if (AdsManager.Instance.bannerInitState == AdsManager.BannerInitState.ManualInitialize)
            {
                Debug.Log("Hide Banner on load for manual initialization...");
                _bannerView.Hide();
            }
            
            _isBannerLoaded = true;
        };
        // Raised when an ad fails to load into the banner view.
        _bannerView.OnBannerAdLoadFailed += error =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
            Invoke(nameof(LoadBannerAD), 2f);
        };
        // Raised when the ad is estimated to have earned money.
        _bannerView.OnAdPaid += adValue =>
        {
            Debug.Log($"Banner view paid {adValue.Value} {adValue.CurrencyCode}.");
#if Adjust
            var loadedAdapterResponseInfo = _bannerView.GetResponseInfo().GetLoadedAdapterResponseInfo();
            // send ad revenue info to Adjust
            var adRevenue = new AdjustAdRevenue("admob_sdk");
            adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
            adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
            Adjust.TrackAdRevenue(adRevenue);
#endif

        };
        // Raised when an impression is recorded for an ad.
        _bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        _bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
            
#if SolarEngine
            SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
            {
                ad_platform = "admob",
                ad_type = 5,
                ad_id = AdsManager.Instance.admobBannerID,
                mediation_platform = "Admob"
            });
#endif
        };
        // Raised when an ad opened full-screen content.
        _bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full-screen content.
        _bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }

    #endregion

    #endregion

    #region InterstitialAD

    public void LoadInterstitialAD()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            Debug.Log("Admob: Interstitial Ad already loaded and ready to show...");
            return;
        }
        
        // var adUnitId = AdsManager.Instance.admobInterstitialID;
        _interstitialAd?.Destroy();

        Debug.Log("Admob: Loading interstitial ad.");
        
        if (AdsManager.Instance.admobInterstitialID.Count <= 0)
        {
            Debug.Log("Admob: Interstitial ID is empty...");
            return;
        }
        
        //Check whether test ads are enabled
        var interstitialId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/1033173712"
            : AdsManager.Instance.admobInterstitialID[_interstitialTierIndex];
        
        // Send the request to load the ad.
        InterstitialAd.Load( interstitialId, CreateAdRequest(), (ad, error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.LogError($"Admob: Interstitial ad failed to load an ad with error : {error}");
                _interstitialTierIndex++;
                if (_interstitialTierIndex < AdsManager.Instance.admobInterstitialID.Count)
                {
                    //LoadInterstitialAD();
                }
                else
                {
                    _interstitialTierIndex = 0;
                }
                
                _interstitialRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(3, _interstitialRetryAttempt));
                Debug.Log($"Admob: Retrying to Load Interstitial Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadInterstitialAD), (float)retryDelay);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.LogError("Admob: Unexpected error: Interstitial load event fired with null ad and null error.");
                _interstitialTierIndex++;
                if (_interstitialTierIndex < AdsManager.Instance.admobInterstitialID.Count)
                {
                    //LoadInterstitialAD();
                }
                else
                {
                    _interstitialTierIndex = 0;
                }

                _interstitialRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(3, _interstitialRetryAttempt));
                Debug.Log($"Admob: Retrying to Load Interstitial Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadInterstitialAD), (float)retryDelay);
                return;
            }
            // The operation completed successfully.
            Debug.Log("Admob: Interstitial ad loaded with response : " + ad.GetResponseInfo());
            _interstitialAd = ad;

            // Register to Ad events to extend functionality.
            RegisterInterstitialEventHandlers(ad);
        });
    }
    
    public bool CheckInterstitialIsAvailable()
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckInterstitialToShow()) return false;

        return _interstitialAd != null && _interstitialAd.CanShowAd();
    }
    
    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckInterstitialToShow())
            {
                Debug.Log("Admob: Interstitial set to something else...");
                return false;
            }
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;

        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _onCompleteInterstitialAdCallBack = onCompleteCallBack;
            _onFailedInterstitialAdCallBack = onFailedCallBack;
            
            AdsManager.Instance.isReadyToShowAppOpen = false;

            Debug.Log("Admob: Showing Interstitial AD");
            _interstitialAd.Show();
            return true;
        }
        
        Debug.Log("Admob: Interstitial AD is not available...");
        return false;
    }
    
    private bool CheckInterstitialToShow()
    {
        return AdsManager.Instance.interstitialNetworkType == AdsManager.NetworkType.Admob;
    }

    #region InterstitialAdCallBack

    private void RegisterInterstitialEventHandlers(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += adValue =>
        {
            Debug.Log($"Interstitial ad paid {adValue.Value} {adValue.CurrencyCode}.");
#if Adjust
            var loadedAdapterResponseInfo = _interstitialAd.GetResponseInfo().GetLoadedAdapterResponseInfo();
            // send ad revenue info to Adjust
            var adRevenue = new AdjustAdRevenue("admob_sdk");
            adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
            adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
            Adjust.TrackAdRevenue(adRevenue);
#endif

        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
            
#if SolarEngine
            SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
            {
                ad_platform = "admob",
                ad_type = 3,
                ad_id = AdsManager.Instance.admobInterstitialID[_interstitialTierIndex] ?? "",
                mediation_platform = "Admob"
            });
#endif

        };
        // Raised when an ad opened full-screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full-screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            _onCompleteInterstitialAdCallBack?.Invoke("Interstitial Shown");
            
            _onCompleteInterstitialAdCallBack = null;
            _onFailedInterstitialAdCallBack = null;
            
            Invoke(nameof(EnableAppOpenCheck), 1f);
            Invoke(nameof(LoadInterstitialAD), 1f);
        };
        // Raised when the ad failed to open full-screen content.
        ad.OnAdFullScreenContentFailed += error =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : "
                           + error);
            _onFailedInterstitialAdCallBack?.Invoke("Interstitial Failed To Show");
            
            _onCompleteInterstitialAdCallBack = null;
            _onFailedInterstitialAdCallBack = null;
            
            Invoke(nameof(EnableAppOpenCheck), 1f); // [AdsFix] don't leave app-open blocked for the session
            Invoke(nameof(LoadInterstitialAD), 1f);
        };
    }

    #endregion
    
    #endregion
    
    #region StaticInterstitialAD

    public void LoadStaticInterstitialAD()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        if (_staticInterstitialAd != null && _staticInterstitialAd.CanShowAd())
        {
            Debug.Log("Interstitial Ad already loaded and ready to show...");
            return;
        }
        
        // var adUnitId = AdsManager.Instance.admobInterstitialID;
        _staticInterstitialAd?.Destroy();

        Debug.Log("Loading interstitial ad.");
        
        if (AdsManager.Instance.admobStaticInterstitialID.Count <= 0 ||
            (!AdsManager.Instance.enableAdmobTestAds &&
             string.IsNullOrEmpty(AdsManager.Instance.admobStaticInterstitialID[_staticInterstitialTierIndex]))) // [AdsFix] empty ID
        {
            Debug.Log("Interstitial ID is empty...");
            return;
        }
        
        //Check whether test ads are enabled
        var staticInterstitialId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/1033173712"
            : AdsManager.Instance.admobStaticInterstitialID[_staticInterstitialTierIndex];
        
        // Send the request to load the ad.
        InterstitialAd.Load( staticInterstitialId, CreateAdRequest(), (ad, error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.LogError($"Interstitial ad failed to load an ad with error : {error}");
                _staticInterstitialTierIndex++;
                if (_staticInterstitialTierIndex < AdsManager.Instance.admobStaticInterstitialID.Count)
                {
                    //LoadInterstitialAD();
                }
                else
                {
                    _staticInterstitialTierIndex = 0;
                }
                
                _staticInterstitialRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(3, _staticInterstitialRetryAttempt));
                Debug.Log($"Retrying to Load Interstitial Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadStaticInterstitialAD), (float)retryDelay);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                _staticInterstitialTierIndex++;
                if (_staticInterstitialTierIndex < AdsManager.Instance.admobStaticInterstitialID.Count)
                {
                    //LoadInterstitialAD();
                }
                else
                {
                    _staticInterstitialTierIndex = 0;
                }

                _staticInterstitialRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(3, _staticInterstitialRetryAttempt));
                Debug.Log($"Retrying to Load Interstitial Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadStaticInterstitialAD), (float)retryDelay);
                return;
            }
            // The operation completed successfully.
            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
            _staticInterstitialAd = ad;

            // Register to Ad events to extend functionality.
            RegisterStaticInterstitialEventHandlers(ad);
        });
    }
    
    public bool CheckStaticInterstitialIsAvailable()
    {
        return _staticInterstitialAd != null && _staticInterstitialAd.CanShowAd();
    }
    
    public bool ShowStaticInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return false;

        if (_staticInterstitialAd != null && _staticInterstitialAd.CanShowAd())
        {
            _onCompleteStaticInterstitialAdCallBack = onCompleteCallBack;
            _onFailedStaticInterstitialAdCallBack = onFailedCallBack;
            
            AdsManager.Instance.isReadyToShowAppOpen = false;

            Debug.Log("Showing Interstitial AD");
            _staticInterstitialAd.Show();
            return true;
        }
        
        Debug.Log("Interstitial AD is not available...");
        return false;
    }
    
    private bool CheckStaticInterstitialToShow()
    {
        return AdsManager.Instance.interstitialNetworkType == AdsManager.NetworkType.Admob;
    }

    #region InterstitialAdCallBack

    private void RegisterStaticInterstitialEventHandlers(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += adValue =>
        {
            Debug.Log($"Interstitial ad paid {adValue.Value} {adValue.CurrencyCode}.");
#if Adjust
            var loadedAdapterResponseInfo = _staticInterstitialAd.GetResponseInfo().GetLoadedAdapterResponseInfo();
            // send ad revenue info to Adjust
            var adRevenue = new AdjustAdRevenue("admob_sdk");
            adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
            adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
            Adjust.TrackAdRevenue(adRevenue);
#endif

        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full-screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full-screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            _onCompleteStaticInterstitialAdCallBack?.Invoke("Interstitial Shown");
            
            _onCompleteStaticInterstitialAdCallBack = null;
            _onFailedStaticInterstitialAdCallBack = null;
            
            Invoke(nameof(EnableAppOpenCheck), 1f);
            Invoke(nameof(LoadStaticInterstitialAD), 1f);
        };
        // Raised when the ad failed to open full-screen content.
        ad.OnAdFullScreenContentFailed += error =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : "
                           + error);
            _onFailedStaticInterstitialAdCallBack?.Invoke("Interstitial Failed To Show");
            
            _onCompleteStaticInterstitialAdCallBack = null;
            _onFailedStaticInterstitialAdCallBack = null;
            
            Invoke(nameof(LoadStaticInterstitialAD), 1f);
        };
    }

    #endregion
    
    #endregion

    #region RewardedAD

    public void LoadRewardedAD()
    {
        // if(!AdsManager.Instance.enableAdCheck)
        //     if (!CheckRewardToShow()) return;
        
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            Debug.Log("Rewarded Ad already loaded and ready to show...");
            return;
        }
        //var adUnitId = AdsManager.Instance.admobRewardedID;
        
        // Clean up the old ad before loading a new one.
        if (_rewardedAd != null)
        {
            Debug.Log("Destroying rewarded ad.");
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }
        
        Debug.Log("Loading rewarded ad.");
        
        if (AdsManager.Instance.admobRewardedID.Count <= 0)
        {
            Debug.Log("Rewarded ID is empty...");
            return;
        }
        
        //Check whether test ads are enabled
        var rewardId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/5224354917"
            : AdsManager.Instance.admobRewardedID[_rewardTierIndex];
        
        // Send the request to load the ad.
        RewardedAd.Load(rewardId, CreateAdRequest(), (ad, error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
                _rewardTierIndex++;
                if (_rewardTierIndex < AdsManager.Instance.admobRewardedID.Count)
                {
                    LoadRewardedAD();
                }
                else
                {
                    _rewardTierIndex = 0;
                }
                
                _rewardRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(4, _rewardRetryAttempt));
                Debug.Log($"Retrying to Load Rewarded Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadRewardedAD), (float)retryDelay);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.LogError("Unexpected error: Rewarded load event fired with null ad and null error.");
                _rewardTierIndex++;
                if (_rewardTierIndex < AdsManager.Instance.admobRewardedID.Count)
                {
                    //LoadRewardedAD();
                }
                else
                {
                    _rewardTierIndex = 0;
                }
                
                _rewardRetryAttempt++;
                var retryDelay = Math.Pow(2, Math.Min(4, _rewardRetryAttempt));
                Debug.Log($"Retrying to Load Rewarded Ad after ...{retryDelay} seconds...");
                Invoke(nameof(LoadRewardedAD), (float)retryDelay);
                return;
            }
            
            // The operation completed successfully.
            Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
            _rewardedAd = ad;
            // Register to Ad events to extend functionality.
            RegisterRewardedADEventHandlers(ad);
            
        });
    }
    
    public bool CheckRewardIsAvailable()
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckRewardToShow()) return false;

        return _rewardedAd != null && _rewardedAd.CanShowAd();
    }
    
    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        if(!AdsManager.Instance.enableAdCheck)
            if (!CheckRewardToShow()) return false;

        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            AdsManager.Instance.isReadyToShowAppOpen = false;

            _rewardedAd.Show(_ =>
            {
                onCompleteCallBack?.Invoke("Rewarded Completed");
                // [AdsFix] reload + app-open re-enable moved to OnAdFullScreenContentClosed,
                // which also fires when the player skips (before, a skip left AdMob rewarded dead for the session).
            });
            
            return true;
        }

        Debug.LogError("Rewarded ad is not ready yet.");
        return false;
    }
    
    private bool CheckRewardToShow()
    {
        return AdsManager.Instance.rewardedNetworkType == AdsManager.NetworkType.Admob;
    }

    #region RewardedCallback

    private void RegisterRewardedADEventHandlers(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += adValue =>
        {
            Debug.Log($"Rewarded ad paid {adValue.Value} {adValue.CurrencyCode}.");
#if Adjust
            var loadedAdapterResponseInfo = _rewardedAd.GetResponseInfo().GetLoadedAdapterResponseInfo();
            // send ad revenue info to Adjust
            var adRevenue = new AdjustAdRevenue("admob_sdk");
            adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
            adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
            Adjust.TrackAdRevenue(adRevenue);
#endif

        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
            
#if SolarEngine
            SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
            {
                ad_platform = "admob",
                ad_type = 1,
                ad_id = AdsManager.Instance.admobRewardedID[_rewardTierIndex] ?? "",
                mediation_platform = "Admob"
            });
#endif
        };
        // Raised when the ad opened full-screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full-screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
            Invoke(nameof(EnableAppOpenCheck), 1f); // [AdsFix]
            Invoke(nameof(LoadRewardedAD), 1f);     // [AdsFix] preload the next rewarded (completed or skipped)
        };
        // Raised when the ad failed to open full-screen content.
        ad.OnAdFullScreenContentFailed += error =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content with error : "
                           + error);
            Invoke(nameof(EnableAppOpenCheck), 1f); // [AdsFix]
            Invoke(nameof(LoadRewardedAD), 2f);
        };
    }

    #endregion
    
    #endregion
    
    #region AppOpenAD

    public void LoadAppOpenAD()
    {
        // if (!CheckAppOpenToShow()) return;
        
        // Clean up the old ad before loading a new one.
        if (_appOpenAd != null)
        {
            _appOpenAd.Destroy();
            _appOpenAd = null;
        }

        Debug.Log("Loading app open ad.");
        
        if (AdsManager.Instance.admobAppOpenID.Count <= 0)
        {
            Debug.Log("App Open ID is empty...");
            return;
        }

        //Check Whether the test check is enabled
        var appOpenId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/9257395921"
            : AdsManager.Instance.admobAppOpenID[_appOpenTierIndex];
        
        // Send the request to load the ad.
        AppOpenAd.Load(appOpenId, CreateAdRequest(), (appOpenAd, error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    Debug.LogError("App open ad failed to load an ad with error : "
                                   + error);
                    
                    _appOpenTierIndex++;
                    if (_appOpenTierIndex < AdsManager.Instance.admobAppOpenID.Count)
                    {
                        // LoadAppOpenAD();
                    }
                    else
                    {
                        _appOpenTierIndex = 0;
                    }
                    
                    _appOpenRetryAttempt++;
                    var retryDelay = Math.Pow(2, Math.Min(4, _appOpenRetryAttempt));
                    Debug.Log($"Retrying to Load App Open Ad after ...{retryDelay} seconds...");
                    Invoke(nameof(LoadAppOpenAD), (float)retryDelay);
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (appOpenAd == null)
                {
                    Debug.LogError("Unexpected error: App open ad load event fired with " +
                                   " null ad and null error.");
                    
                    _appOpenTierIndex++;
                    if (_appOpenTierIndex < AdsManager.Instance.admobAppOpenID.Count)
                    {
                        // LoadAppOpenAD();
                    }
                    else
                    {
                        _appOpenTierIndex = 0;
                    }
                    
                    _appOpenRetryAttempt++;
                    var retryDelay = Math.Pow(2, Math.Min(4, _appOpenRetryAttempt));
                    Debug.Log($"Retrying to Load App Open Ad after ...{retryDelay} seconds...");
                    Invoke(nameof(LoadAppOpenAD), (float)retryDelay);
                    return;
                }
                // The operation completed successfully.
                Debug.Log("App open ad loaded with response : " + appOpenAd.GetResponseInfo());
                _appOpenAd = appOpenAd;
                _appOpenTierIndex++;
                if (_appOpenTierIndex >= AdsManager.Instance.admobAppOpenID.Count)
                    _appOpenTierIndex = 0;
                // Register to Ad events to extend functionality.
                RegisterAppOpenADEventHandlers(appOpenAd);

                if (_showAppOpenOnFirstOpen || AdsManager.Instance.isSceneSwitchedForAppOpen)
                {
                    AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;
                    return;
                }
                
                _showAppOpenOnFirstOpen = true;
                
                //Show App Open AD for first open
                Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
            });
    }
    
    private void ShowAppOpenAD()
    {
        if (!CheckAppOpenToShow()) return;

        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        if (AdsManager.Instance.isReadyToShowAppOpen && _appOpenAd != null && _appOpenAd.CanShowAd())
        {
            AdsManager.Instance.isReadyToShowAppOpen = false;

            Debug.Log("Showing App Open AD");
            AdsManager.Instance.HideBanner();
            _appOpenAd.Show();

            AdsManager.Instance.MRecBannerState(false);
        }
        else
        {
            LoadAppOpenAD();
            Debug.LogError("App open ad is not ready yet.");
        }
    }
    
    private bool CheckAppOpenToShow()
    {
        return AdsManager.Instance.appOpenNetworkType == AdsManager.NetworkType.Admob;
    }
    
    private void RegisterAppOpenADEventHandlers(AppOpenAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += adValue =>
        {
            Debug.Log($"App open ad paid {adValue.Value} {adValue.CurrencyCode}.");
#if Adjust
            var loadedAdapterResponseInfo = _appOpenAd.GetResponseInfo().GetLoadedAdapterResponseInfo();
            // send ad revenue info to Adjust
            var adRevenue = new AdjustAdRevenue("admob_sdk");
            adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
            adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
            Adjust.TrackAdRevenue(adRevenue);
#endif
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("App open ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("App open ad was clicked.");
            
#if SolarEngine
            SolarEngineManager.Instance.TrackAdClick(new AdClickAttributes
            {
                ad_platform = "admob",
                ad_type = 2,
                ad_id = AdsManager.Instance.admobAppOpenID[_appOpenTierIndex] ?? "",
                mediation_platform = "Admob"
            });
#endif
        };
        // Raised when an ad opened full-screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("App open ad full screen content opened.");
        };
        // Raised when the ad closed full-screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("App open ad full screen content closed.");

            // It may be useful to load a new ad when the current one is complete.
            Invoke(nameof(EnableAppOpenCheck), 1f);
            
            //Loading the main scene if the app open is shown for the first time
            AdsManager.Instance.LoadSceneOnAppOpenCloseOnStart();//?.Invoke();
            AdsManager.Instance.OnLoadSceneOnAppOpenCloseOnStart = null;
            
            LoadAppOpenAD();
            
            AdsManager.Instance.MRecBannerState(true);
        };
        // Raised when the ad failed to open full-screen content.
        ad.OnAdFullScreenContentFailed += error =>
        {
            Debug.LogError("App open ad failed to open full screen content with error : "
                           + error);
            // [AdsFix] ShowAppOpenAD() had already hidden the banner and blocked app-open; restore both and reload
            Invoke(nameof(EnableAppOpenCheck), 1f);
            AdsManager.Instance.MRecBannerState(true);
            LoadAppOpenAD();
        };
    }
    
    private bool _hasAppBeenLaunchedOnce;
    
    private void OnApplicationFocus(bool hasFocus)
    {
#if UNITY_ANDROID
        if (hasFocus && AdsManager.Instance.isReadyToShowAppOpen)
        {
            Debug.Log("Admob: Inside Application pause...");
            if (!_hasAppBeenLaunchedOnce)
            {
                _hasAppBeenLaunchedOnce = true;
                Debug.Log("Admob: Inside Application pause first launch...");
                return;
            }

            Debug.Log("Admob: Inside Application pause Showing with delay...");

            Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
        }
#endif
    }

    private void OnApplicationPause(bool pauseStatus)
    {
#if UNITY_IOS
        
        if (!pauseStatus && AdsManager.Instance.isReadyToShowAppOpen)
        {
            Debug.Log("Admob: Inside Application pause...");
            if (!_hasAppBeenLaunchedOnce)
            {
                _hasAppBeenLaunchedOnce = true;
                Debug.Log("Admob: Inside Application pause first launch...");
                return;
            }

            Debug.Log("Admob: Inside Application pause Showing with delay...");

            Invoke(nameof(SafelyTryShowAppOpenAd), 0.5f);
        }
#endif
    }
    
    private void SafelyTryShowAppOpenAd()
    {
        try
        {
            if (AdsManager.Instance == null || !AdsManager.Instance.isReadyToShowAppOpen)
            {
                Debug.Log("Admob: App open not ready yet...");
                return;
            }

            if (_appOpenAd != null && _appOpenAd.CanShowAd())
            {
                Debug.Log("Admob: Showing App open...");

                ShowAppOpenAD();
            }
            else
            {
                Debug.Log("Admob: AppOpenAd not ready.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[AdMob] Error trying to show AppOpenAd: {e.Message}");
        }
    }
    
    private void EnableAppOpenCheck()
    {
        Debug.Log($"MY LOG: Activating App Open Check");
        
        AdsManager.Instance.isReadyToShowAppOpen = true;
        
        if (AdsManager.Instance.admobAdPlacement != AdsManager.AdmobAdPlacements.AllPlacements)
        {
            return;
        }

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
    }

    #endregion
    
    #region RectBanner

    private void LoadRectBanner()
    {
        if (string.IsNullOrEmpty(AdsManager.Instance.admobRectBannerID) && !AdsManager.Instance.enableAdmobTestAds)
        {
            Debug.Log("Rect Banner ID is empty");
            return;
        }
        
        Debug.Log("Creating Rect banner view");

        // If we already have a banner, destroy the old one.
        if (_rectBannerView != null)
        {
            Debug.Log("Destroying Rect banner view.");
            _rectBannerView.Destroy();
            _rectBannerView = null;
        }

        var rectBannerId = AdsManager.Instance.enableAdmobTestAds
            ? "ca-app-pub-3940256099942544/9214589741"
            : AdsManager.Instance.admobRectBannerID;
        AdPosition rectBannerPosition;
        switch (AdsManager.Instance.admobRectBannerPlacement)
        {
            case AdsManager.AdmobRectBannerPlacement.TopLeft:
                rectBannerPosition = AdPosition.TopLeft;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.TopCenter:
                rectBannerPosition = AdPosition.Top;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.TopRight:
                rectBannerPosition = AdPosition.TopRight;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.Center:
                rectBannerPosition = AdPosition.Center;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.BottomLeft:
                rectBannerPosition = AdPosition.BottomLeft;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.BottomCenter:
                rectBannerPosition = AdPosition.Bottom;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.BottomRight:
                rectBannerPosition = AdPosition.BottomRight;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, rectBannerPosition);
                break;
            case AdsManager.AdmobRectBannerPlacement.Custom:
                var customVectorPosition = AdsManager.Instance.admobRectBannerCustomPosition;
                _rectBannerView = new BannerView(rectBannerId, AdSize.MediumRectangle, (int)customVectorPosition.x,
                    (int)customVectorPosition.y);
                break;
            default:
                Debug.Log("No ad view found");
                break;
        }

        RegisterRectBannerEventHandlers();
    }

    public void ShowRectBanner()
    {
        try
        {
            if (_rectBannerLoaded)
            {
                Debug.Log("Showing Loaded Rect banner ad.");

                _rectBannerView.Show();
                return;
            }
        
            // create our request used to load the ad.
            var adRequest = new AdRequest();

            // send the request to load the ad.
            Debug.Log("Loading Rect banner ad.");
            _rectBannerView?.LoadAd(adRequest);
        }
        catch (NullReferenceException exception)
        {
            Debug.Log(exception.Message);
        }
    }

    public void HideRectBanner()
    {
        try
        {
            _rectBannerView?.Hide();
        }
        catch (NullReferenceException exception)
        {
            Debug.Log(exception.Message);
        }
    }
    
    private void RegisterRectBannerEventHandlers()
    {
        // Raised when an ad is loaded into the banner view.
        _rectBannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                      + _rectBannerView.GetResponseInfo());
            _rectBannerLoaded = true;
        };
        // Raised when an ad fails to load into the banner view.
        _rectBannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : "
                           + error);
        };
        // Raised when the ad is estimated to have earned money.
        _rectBannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Banner view paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
#if Adjust
                    var loadedAdapterResponseInfo = _rectBannerView.GetResponseInfo().GetLoadedAdapterResponseInfo();
                    // send ad revenue info to Adjust
                    var adRevenue = new AdjustAdRevenue("admob_sdk");
                    adRevenue.SetRevenue(adValue.Value / 1000000f, adValue.CurrencyCode);
                    adRevenue.AdRevenueNetwork = loadedAdapterResponseInfo.AdSourceName;
                    Adjust.TrackAdRevenue(adRevenue);
#endif
        };
        // Raised when an impression is recorded for an ad.
        _rectBannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        _rectBannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        _rectBannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        _rectBannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }

    #endregion
}
#endif