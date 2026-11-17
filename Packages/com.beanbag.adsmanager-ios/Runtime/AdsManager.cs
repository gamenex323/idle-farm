using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

#if FirebaseRemoteConfig
using Firebase.RemoteConfig;
#endif

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;

    #region Enums

    public enum Account
    {
        GooglePlay,
        AppStore,
        Amazon,
        None
    }
    
    public enum AdmobRectBannerPlacement
    {
        TopLeft,
        TopCenter,
        TopRight,
        Center,
        BottomLeft,
        BottomCenter,
        BottomRight,
        Custom
    }

    public enum SplashSceneSwitcher
    {
        Enable,
        Disable
    }

    public enum BannerPlacement
    {
        Top,
        Bottom
    }

    public enum BannerInitState
    {
        AutoInitialize,
        ManualInitialize,
        Disable
    }
    
    public enum BannerType
    {
        Adaptive,
        Banner
    }

    public enum NetworkType
    {
        None,
        
#if Admob
        Admob,
#endif

#if Applovin
        Applovin,
#endif

#if IronSource
        IronSource
#endif
        
#if YodoAds
        YodoAds,
#endif
    }
    
    public enum NetworkPriorityType
    {
        None,
        
#if Admob
        Admob,
#endif

#if Applovin
        Applovin,
#endif

#if IronSource
        IronSource
#endif
        
#if YodoAds
        YodoAds,
#endif
    }

    public enum UserConsent
    {
        ShowConsent,
        None
    }

    #endregion

    #region AdNetwork Specific Attributes

#if Admob
    public enum AdmobAdPlacements
    {
        AppOpenPlacement,
        RewardedPlacement,
        AllPlacements,
        None
    }

    public string admobBannerID;
    public string admobRectBannerID;
    public List<string> admobInterstitialID;
    public List<string> admobStaticInterstitialID;
    public List<string> admobRewardedID;
    public string admobNativeID;
    public List<string> admobAppOpenID = new List<string>();
    public AdmobAdPlacements admobAdPlacement = AdmobAdPlacements.None;
    public AdmobRectBannerPlacement admobRectBannerPlacement = AdmobRectBannerPlacement.TopCenter;
    public Vector2 admobRectBannerCustomPosition;
    public bool activeAdmobAdapter;
    public bool enableAdmobTestAds;
#endif

#if UnityAds
    public string unityAdGameID;
    public bool enableTestAds;
#endif

#if AdApptr
    public bool enableAdApptrTestAds;
#endif

#if YodoAds
    public enum YodoAdsGooglePlayPrivacyPolicyAccount
    {
        FidgetToysDev,
        AntiStressMobileDev,
        KitchenTales,
        AddManually
    }
    
    public enum YodoAdsAppStorePrivacyPolicyAccount
    {
        Account1,
        Account2,
        Account3,
        AddManually
    }

    [Header("Privacy Policy Link")]
    public YodoAdsGooglePlayPrivacyPolicyAccount yodoAdGooglePlayPrivacyPolicyAccount =
 YodoAdsGooglePlayPrivacyPolicyAccount.FidgetToysDev;

    [Header("Privacy Policy Link")]
    public YodoAdsAppStorePrivacyPolicyAccount yodoAdAppStorePrivacyPolicyAccount =
 YodoAdsAppStorePrivacyPolicyAccount.Account1;
    public string customYodoAdPrivacyPolicy;
    public bool enableYodoTestAds;
#endif

#if CrossPromotion
    public enum CrossPromotionGooglePlay
    {
        FidgetToysDev,
        AntiStressMobileDev,
        KitchenTales
    }
    
    public enum CrossPromotionIOS
    {
        Account1,
        Account2,
        Account3
    }

    public CrossPromotionGooglePlay crossPromotionGooglePlay = CrossPromotionGooglePlay.FidgetToysDev;
    public CrossPromotionIOS crossPromotionIOS = CrossPromotionIOS.Account1;

#endif

#if IronSource
    public string ironSourceAppKey;
    public string ironSourcePlacementID;
    public enum TargetAudience
    {
        Normal,
        Child
    }

    public TargetAudience targetAudience = TargetAudience.Normal;
#endif

#if Applovin
    public string maxSdkKey = "ENTER_MAX_SDK_KEY_HERE";
    public string bannerAdUnitId = "ENTER_BANNER_AD_UNIT_ID_HERE";
    public string interstitialAdUnitId = "ENTER_INTERSTITIAL_AD_UNIT_ID_HERE";
    public string rewardedAdUnitId = "ENTER_REWARD_AD_UNIT_ID_HERE";
    public string appOpenAdUnitId = "ENTER_AppOpen_AD_UNIT_ID_HERE";
    public string mRecAdUnitId = "ENTER_MRec_AD_UNIT_ID_HERE";
    public bool enableApplovinTestAds;
    public MRecBanner mRecBanner;
#endif

    #endregion

    #region Local Variables

    public Account accountName = Account.None;

    //Banner Fields
    [Tooltip("Select Banner shown state")] public BannerInitState bannerInitState = BannerInitState.AutoInitialize;

    [Tooltip("Select Banner Placement where banner needs to be shown")]
    public BannerPlacement bannerPlacement = BannerPlacement.Bottom;

    [Tooltip("Select Banner Placement where banner needs to be shown")]
    public BannerType bannerType = BannerType.Banner;
    
    [Tooltip("Select Banner type to be Shown")]
    public NetworkType bannerNetworkType = NetworkType.None;

    //Interstitial Fields
    [Tooltip("Select Interstitial type to be Shown")]
    public NetworkType interstitialNetworkType = NetworkType.None;

    //Rewarded Fields
    [Tooltip("Select Rewarded type to be Shown")]
    public NetworkType rewardedNetworkType = NetworkType.None;

    //AppOpen Fields
    [Tooltip("Select AppOpen type to be Shown")]
    public NetworkType appOpenNetworkType = NetworkType.None;

    public bool isReadyToShowAppOpen = true;
    public bool isSceneSwitchedForAppOpen;
    public Action OnLoadSceneOnAppOpenCloseOnStart;
    public Action StartLoadingNextScene;
    public Action OnAdsInitialized;

    private bool _checkSceneIsAlreadyInLoading;
    
    //Ad network priority Set
    [Tooltip("This variable is used to show ad for other adapter if one adapter ad failed to show")]
    public bool enableAdCheck;

    //Splash Scene
    public SplashSceneSwitcher splashSceneSwitch = SplashSceneSwitcher.Disable;
    [Range(4, 12)] public int splashSceneSwitchTime = 9;
    public GameObject noRewardAdPanel;

    private readonly List<IAdsProvider> _adsProviders = new List<IAdsProvider>();
    private int _userAge;
    private bool _isAllAdsProviderAdded;

    #endregion

    #region RemoteConfig Variables

#if FirebaseRemoteConfig
    public string bannerRemoteConfigId = "banner";
    public string interstitialRemoteConfigId = "interstitial";
    public string rewardRemoteConfigId = "reward";
    public string appOpenRemoteConfigId = "appOpen";
    public string internetConnectivity = "internetConnectivity";
    public bool internetConnectivityState;
    public GameObject internetConnectivityPanelPrefab;
    public string activeAdmobAdapterConfigId = "AdmobActiveState";
    public string gameVersion = "GameVersion";
    private GameObject _internetConnectivityPanel;
    public FirebaseRemoteConfig FirebaseRemoteConfigObject;
    private bool _isAlreadyTimeScaleDown;
#endif

    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
#if ADMOB_TEST_IDS && Admob
            // [AdsFix] TEST BUILDS ONLY: the ADMOB_TEST_IDS define (set for Android test APKs, never for release)
            // serves every format from AdMob with Google's official test ad units, so ads can be checked on a device.
            enableAdmobTestAds = true;
            activeAdmobAdapter = true;
            admobAdPlacement = AdmobAdPlacements.AllPlacements;
            bannerNetworkType = NetworkType.Admob;
            interstitialNetworkType = NetworkType.Admob;
            rewardedNetworkType = NetworkType.Admob;
            appOpenNetworkType = NetworkType.Admob;
            Debug.Log("<color=red>AdsManager: ADMOB_TEST_IDS build - Google test ads on all formats</color>");
#endif
#if FirebaseRemoteConfig
            RemoteConfigManager.FirebaseRemoteConfigLoadedEvent += OnFirebaseRemoteConfigLoaded;        
            RemoteConfigManager.FirebaseRemoteConfigUpdatedEvent += OnFirebaseRemoteConfigUpdated;
#else
        InitializingAds();
#endif
            return;
        }

        Destroy(gameObject);
    }

    private void InitializingAds()
    {
        Debug.Log("Initializing Ads Manager...");
        //For App open
        isReadyToShowAppOpen = true;
        LoadMainScene();
        // StartLoadingNextScene += LoadMainScene;
        OnLoadSceneOnAppOpenCloseOnStart += LoadSceneOnAppOpenCloseOnStart;

        InitializeAds();
    }
    
    private void InitializeAds()
    {
        if (!_isAllAdsProviderAdded)
        {
#if YodoAds
            if (!gameObject.TryGetComponent<YodoAdsProvider>(out var yodoAds))
                _adsProviders.Add(gameObject.AddComponent<YodoAdsProvider>());
#endif
            
#if Applovin
#if UNITY_ANDROID
            // [AdsFix2] was > 2048 MB: phones sold as "2 GB" report ~1.8 GB, so MAX (and all its bidders) never ran
            // on them. MAX runs fine on 2 GB; only very low-memory (Android Go, <= 1 GB) devices skip it.
            if (SystemInfo.systemMemorySize > 1024)
#endif
            {
                if (!gameObject.TryGetComponent<MaxAdsProvider>(out _))
                    _adsProviders.Add(gameObject.AddComponent<MaxAdsProvider>());
            }
#endif

#if Admob
            if (!gameObject.TryGetComponent<AdMobAdsProvider>(out _))
                if (activeAdmobAdapter)
                    _adsProviders.Add(gameObject.AddComponent<AdMobAdsProvider>());
#endif

#if IronSource
        _adsProviders.Add(gameObject.AddComponent<IronSourceAdsProvider>());
#endif

#if Kidoz
        _adsProviders.Add(gameObject.AddComponent<KidozAdsProvider>());
#endif

            _isAllAdsProviderAdded = true;

            StartCoroutine(InitializeAdapters());
        }
    }

    private IEnumerator InitializeAdapters()
    {
        // Initialize the ads from all the Ads provider
        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.Initialize();
            yield return new WaitForSeconds(3);
        }
    }

    public void MRecBannerState(bool state)
    {
#if Applovin

        if (!MRecBanner.Instance) return;
        
        if (!state)
            MRecBanner.Instance.HideMRecBanner();
        else
            MRecBanner.Instance.ShowHideBanner();
#endif

    }

    #region Scene Switch

    private void LoadMainScene()
    {
        if (_checkSceneIsAlreadyInLoading)
        {
            return;
        }

        _checkSceneIsAlreadyInLoading = true;

        //Switch the splash scene
        if (splashSceneSwitch == SplashSceneSwitcher.Enable)
        {
            Invoke(nameof(LoadScene), splashSceneSwitchTime);
        }
    }

    private void LoadScene()
    {
        if (!isSceneSwitchedForAppOpen)
        {
            Debug.Log("Next Scene Loaded...");
            if (SceneManager.sceneCountInBuildSettings > 1)
                SceneManager.LoadScene(sceneBuildIndex: 1);
            isSceneSwitchedForAppOpen = true;
        }

#if Admob
        if (TryGetComponent<AdMobAdsProvider>(out var admobProvider))
        {
            admobProvider.LoadAdsPlacements();
        }
#endif

#if YodoAds
        if (TryGetComponent<YodoAdsProvider>(out var yodoProvider))
        {
            yodoProvider.EnableAppOpenAdSceneSwitch();
        }
#endif
        
#if FirebaseRemoteConfig
        //Check Internet Connectivity
        if(internetConnectivityPanelPrefab)
            _internetConnectivityPanel = Instantiate(internetConnectivityPanelPrefab, transform);
        else
        {
            Debug.Log("<color=red>'No Internet panel' is not assigned...</color>");
        }
        //StartCoroutine(CheckInternetConnectivity());
#endif
        
    }
    
    public void LoadSceneOnAppOpenCloseOnStart()
    {
        if (splashSceneSwitch != SplashSceneSwitcher.Enable) return;

        CancelInvoke(nameof(LoadScene));
        //isSceneSwitchedForAppOpen = true;
        LoadScene();
    }

    #endregion

    #region Banner

    public void ShowBanner(Action<string> onComplete = null, Action<string> onSkipped = null,
        Action<string> onFailed = null)
    {
        if (CheckIsRemoveAdsBought())
        {
            Debug.Log("Remove Ad Bought");
            return;
        }

        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

        foreach (var adsProvider in _adsProviders)
        {
            if (adsProvider.CheckBannerIsAvailable())
            {
                adsProvider.ShowBannerAd(onComplete, onSkipped, onFailed);
                Debug.Log($"AdsManager : Showing Banner Ad... {adsProvider}");
                break;
            }
            else
            {
                adsProvider.LoadBannerAD();
                Debug.Log($"AdsManager : loading Banner Ad... {adsProvider}");
            }
        }
    }
    
    public void LoadBannerAd(IAdsProvider adProvider)
    {
        foreach (var adsProvider in _adsProviders)
        {
            if (adsProvider == adProvider)
            {
                Debug.Log($"discarding the banner for  : {adsProvider}");
                continue;
            }

            if (bannerInitState == BannerInitState.AutoInitialize)
                adsProvider.LoadBannerAD();
        }
    }

    private void DestroyBanner()
    {
        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.DestroyBanner();
        }

        Debug.Log("Destroy Banner");
    }

    public void HideBanner()
    {
        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.HideBanner();
        }
    }

    public void ShowHideBanner()
    {
        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.ShowHideBanner();
        }
    }
    
    public bool CheckBannerIsAvailable(IAdsProvider adProvider = null)
    {
        foreach (var adsProvider in _adsProviders)
        {
            if (adsProvider == adProvider) continue;

            if (adsProvider.CheckBannerIsAvailable())
                return true;
        }

        return false;
    }
    
    public void ShowBannerAtTop()
    {
        //Destroy the old banner
        DestroyBanner();

        //change the banner placement
        bannerPlacement = BannerPlacement.Top;

        //Show the new banner
        ShowBanner();
    }

    public void ShowBannerAtBottom()
    {
        //Destroy the old banner
        DestroyBanner();

        //change the banner placement
        bannerPlacement = BannerPlacement.Bottom;

        //Show the new banner
        ShowBanner();
    }

    #endregion

    #region Interstitial

    public void ShowInterstitial(Action<string> onComplete = null, Action<string> onSkipped = null,
        Action<string> onFailed = null, string ironSourcePlacement = null)
    {
        if (CheckIsRemoveAdsBought()) return;

        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }
#if IronSource
        this.ironSourcePlacementID = ironSourcePlacement;
#endif
        foreach (var adsProvider in _adsProviders.Where(adsProvider => adsProvider.CheckInterstitialIsAvailable()))
        {
            if (adsProvider.ShowInterstitialAd(onComplete, onSkipped, onFailed))
            {
                return;
            }
        }

        LoadInterstitialAd();
        
        Debug.Log("Unable To Show Interstitial Ad...");

#if CrossPromotion
        CrossPromotionManager.Instance.ShowCrossPromotionInterstitialAD(onComplete, onSkipped,
            onFailed);
#endif
    }
    
    public bool CheckInterstitialIsAvailable()
    {
        if (accountName != Account.None)
        {
            foreach (var adsProvider in _adsProviders)
            {
                if(adsProvider.CheckInterstitialIsAvailable())
                    return true;
            }

            LoadInterstitialAd();
            return false;
        }

        return false;
    }

    // [AdsFix] Read-only readiness check: unlike CheckInterstitialIsAvailable() it never triggers a load,
    // so it is safe to poll (providers already reload/retry on their own).
    public bool IsInterstitialReady()
    {
        if (accountName == Account.None) return false;
        if (CheckIsRemoveAdsBought()) return false;

        foreach (var adsProvider in _adsProviders)
        {
            if (adsProvider.CheckInterstitialIsAvailable())
                return true;
        }

        return false;
    }

    private void LoadInterstitialAd()
    {
        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.LoadInterstitialAD();
        }
    }

    #endregion
    
    #region StaticInterstitial

    public void ShowStaticInterstitial(Action<string> onComplete = null, Action<string> onSkipped = null,
        Action<string> onFailed = null, string ironSourcePlacement = null)
    {
        if (CheckIsRemoveAdsBought()) return;

        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }
#if IronSource
        this.ironSourcePlacementID = ironSourcePlacement;
#endif
        foreach (var adsProvider in _adsProviders.Where(adsProvider => adsProvider.CheckStaticInterstitialIsAvailable()))
        {
            if (adsProvider.ShowStaticInterstitialAd(onComplete, onSkipped, onFailed))
            {
                return;
            }
        }

        LoadStaticInterstitialAd();
        
        Debug.Log("Unable To Show Interstitial Ad...");

#if CrossPromotion
        CrossPromotionManager.Instance.ShowCrossPromotionInterstitialAD(onComplete, onSkipped,
            onFailed);
#endif
    }
    
    public bool CheckStaticInterstitialIsAvailable()
    {
        if (accountName != Account.None)
        {
            foreach (var adsProvider in _adsProviders)
            {
                if(adsProvider.CheckStaticInterstitialIsAvailable())
                    return true;
            }

            LoadStaticInterstitialAd();
            return false;
        }

        return false;
    }

    private void LoadStaticInterstitialAd()
    {
        foreach (var adsProvider in _adsProviders)
        {
            adsProvider.LoadStaticInterstitialAD();
        }
    }

    #endregion

    #region Reward

    public void ShowRewardAd(Action<string> onComplete, Action<string> onSkipped = null, Action<string> onFailed = null,
        string ironSourcePlacement = null)
    {
        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

#if IronSource
        this.ironSourcePlacementID = ironSourcePlacement;
#endif
        foreach (var adsProvider in _adsProviders.Where(adsProvider => adsProvider.CheckRewardIsAvailable()))
        {
            adsProvider.ShowRewardedAd(onComplete, onSkipped, onFailed);
            return;
        }
        
        // [AdsFix2] no rewarded ad anywhere: tell the caller right away (it used to wait for nothing)
        onFailed?.Invoke("No rewarded ad available");

        //Show No Reward Ad Panel
        if (noRewardAdPanel == null) return;
        
        var noReward = Instantiate(noRewardAdPanel, transform);
        Destroy(noReward, 1.5f);
    }
    
    public bool CheckRewardIsAvailable()
    {
        if (accountName != Account.None)
        {
            foreach (var adsProvider in _adsProviders)
            {
                if (adsProvider.CheckRewardIsAvailable())
                    return true;
            }

            return false;
        }

        Debug.LogError("No Account Selected!");
        return false;
    }

    #endregion

    #region IAP

    public bool CheckIsRemoveAdsBought()
    {
        return PlayerPrefs.GetInt("RemoveAds", 0) > 0;
    }

    public void OnRemoveADBought()
    {
        PlayerPrefs.SetInt("RemoveAds", 1);
        DestroyBanner();
    }

    #endregion

    #region Consent

    public void OnConsentUser(bool consentStatus, int userAge)
    {
        if (!consentStatus) return;

        if (accountName == Account.None)
        {
            Debug.LogError("No Account Selected!");
            return;
        }

        PlayerPrefs.SetInt("consent", 1);
        _userAge = userAge;
        InitializeAds();
    }

    public int GetUserCurrentAge()
    {
        return _userAge;
    }

    #endregion

    #region RemoteConfig
    
#if FirebaseRemoteConfig

    //Callback
    private void OnFirebaseRemoteConfigLoaded(FirebaseRemoteConfig firebaseRemoteConfig)
    {
        FirebaseRemoteConfigObject = firebaseRemoteConfig;
    
#if Admob    
        if (firebaseRemoteConfig != null)
            activeAdmobAdapter = firebaseRemoteConfig.GetValue(activeAdmobAdapterConfigId).BooleanValue;
#endif
        Debug.Log("Remote Config: Remote config callback in firebase...");
    
        SetAdNetworkValues(firebaseRemoteConfig);
        InternetConnectivity(firebaseRemoteConfig);
    }
    
    private void OnFirebaseRemoteConfigUpdated(FirebaseRemoteConfig firebaseRemoteConfig)
    {
#if Admob    
        if (firebaseRemoteConfig != null)
            activeAdmobAdapter = firebaseRemoteConfig.GetValue(activeAdmobAdapterConfigId).BooleanValue;
#endif

        Debug.Log("OnRemote Config Data...");
        SetAdNetworkValues(firebaseRemoteConfig);
        InternetConnectivity(firebaseRemoteConfig);
    }

    private void SetAdNetworkValues(FirebaseRemoteConfig firebaseRemoteConfig)
    {
        Debug.Log("Remote Config: Setting Values for Ads...");

        //Banner State
        long? bannerState = default;
        if (firebaseRemoteConfig != null)
        {
            if (firebaseRemoteConfig.Keys.Contains(bannerRemoteConfigId))
            {
                bannerState = firebaseRemoteConfig.GetValue(bannerRemoteConfigId).LongValue;
            }
        }

        bannerNetworkType = bannerState switch
        {
            0 => NetworkType.None,
#if Admob
            1 => activeAdmobAdapter ? NetworkType.Admob : 
#if Applovin
                NetworkType.Applovin,
#else
                NetworkType.None,
#endif
#endif
#if Applovin
            2 => NetworkType.Applovin,
#endif
            _ => bannerNetworkType
        };

        //Interstitial
        long? interstitialState = default;
        if (firebaseRemoteConfig != null)
        {
            if (firebaseRemoteConfig.Keys.Contains(interstitialRemoteConfigId))
                interstitialState = firebaseRemoteConfig.GetValue(interstitialRemoteConfigId).LongValue;
        }
        
        interstitialNetworkType = interstitialState switch
        {
            0 => NetworkType.None,
#if Admob
            1 => activeAdmobAdapter ? NetworkType.Admob : 
#if Applovin
                NetworkType.Applovin,
#else
                NetworkType.None,
#endif
#endif
            
#if Applovin
            2 => NetworkType.Applovin,
#endif

#if IronSource
            3 => NetworkType.IronSource,
#endif
            
#if YodoAds
            4 => NetworkType.YodoAds,
#endif
            _ => interstitialNetworkType
        };

        //Rewarded
        long? rewardedState = default;
        if (firebaseRemoteConfig != null)
        {
            if (firebaseRemoteConfig.Keys.Contains(rewardRemoteConfigId))
                rewardedState = firebaseRemoteConfig.GetValue(rewardRemoteConfigId).LongValue;
        }

        rewardedNetworkType = rewardedState switch
        {
            0 => NetworkType.None,
#if Admob
            1 => activeAdmobAdapter ? NetworkType.Admob :
#if Applovin
                NetworkType.Applovin,
#else
                NetworkType.None,
#endif
#endif
            
#if Applovin
            2 => NetworkType.Applovin,
#endif

#if IronSource
            3 => NetworkType.IronSource,
#endif
            
#if YodoAds
            4 => NetworkType.YodoAds,
#endif
            _ => rewardedNetworkType
        };

        //App Open
        long? appOpenState = default;
        if (firebaseRemoteConfig != null)
        {
            if (firebaseRemoteConfig.Keys.Contains(appOpenRemoteConfigId))
                appOpenState = firebaseRemoteConfig.GetValue(appOpenRemoteConfigId).LongValue;
        }
        appOpenNetworkType = appOpenState switch
        {
            0 => NetworkType.None,
#if Admob
            1 => activeAdmobAdapter ? NetworkType.Admob : 
#if Applovin
                NetworkType.Applovin,
#else
                NetworkType.None,
#endif
#endif
            
#if Applovin
            2 => NetworkType.Applovin,
#endif

#if IronSource
            3 => NetworkType.IronSource,
#endif
            
#if YodoAds
            4 => NetworkType.YodoAds,
#endif
            _ => appOpenNetworkType
        };
        
        //initialize Ads
        InitializingAds();
    }

    private void InternetConnectivity(FirebaseRemoteConfig firebaseRemoteConfig)
    {
        if (firebaseRemoteConfig == null) return;
        
        if (firebaseRemoteConfig.Keys.Contains(internetConnectivity))
            internetConnectivityState = firebaseRemoteConfig.GetValue(internetConnectivity).BooleanValue;
    }

    public void CheckInternetConnectionStatus()
    {
        if (!internetConnectivityState) return;
        
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Invoke(nameof(ShowInternetConnectivityPanel), 1);
        }
    }

    private void ShowInternetConnectivityPanel()
    {
        if(_internetConnectivityPanel)
            _internetConnectivityPanel.SetActive(true);
        else
        {
            Debug.Log("<color=red>'No Internet panel' is not assigned...</color>");
        }
    }

#endif

    #endregion

    #region AdmobRectBanner

#if Admob
    public void ShowRectBanner()
    {
        try
        {
            if (TryGetComponent<AdMobAdsProvider>(out var adMobAdsProvider))
            {
                adMobAdsProvider.ShowRectBanner();
            }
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
            if (!gameObject.activeInHierarchy) return;
        
            if (TryGetComponent<AdMobAdsProvider>(out var adMobAdsProvider))
            {
                adMobAdsProvider.HideRectBanner();
            }
        }
        catch (NullReferenceException exception)
        {
            Debug.Log(exception.Message);
        }
    }
#endif


    #endregion
}