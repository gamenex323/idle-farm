using AlNasrReactors.Base;
using AlNasrReactors.Data;
using AlNasrReactors.Modules.Ads;
using AlNasrReactors.Modules.Analytics;
using AlNasrReactors.Modules.Dialogs;
using AlNasrReactors.Modules.InApp;
using AlNasrReactors.Modules.Settings;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using UnityEngine.SceneManagement;
using AppOpenAd      = AlNasrReactors.Modules.Ads.AppOpenAd;
using InterstitialAd = AlNasrReactors.Modules.Ads.InterstitialAd;
using RewardedAd     = AlNasrReactors.Modules.Ads.RewardedAd;
using GoogleMobileAds.Api;

namespace AlNasrReactors.Modules
{
	using AppOpenAd = Ads.AppOpenAd;
	using InterstitialAd = Ads.InterstitialAd;
	using RewardedAd = Ads.RewardedAd;

	public sealed class AlNasrAdsManager : MonoBehaviour
	{
		[SerializeField] Image _loadingBarFill = null;
		[SerializeField] Text _versionText = null;
		[SerializeField] GameObject noRewardedVideoAvailable = null;
		[Space]
		[InfoBox("Your callback will be called before activating next scene!")]
		[DisableInPlayMode]
		[SerializeField] UnityEvent _loadCallback = null;

		private static AlNasrAdsManager _instance        = null;
		
		private bool              _isAppOpenInit   = false;
		private bool              _isAppOpenReady  = false;
		private bool		      _isInAppReady	   = false;
		private bool              _loadComplete    = false;
		private bool _admobBannerLoaded = false;
		private bool _admobInterstitialLoaded = false;
		private bool _admobRewardedLoaded = false;
		
		private AsyncOperation    _async           = null;
		private StoreReview		  _reviewManager   = null;
		private PrivacyPolicy     _privacyPolicy   = null;
		private InternetChecker   _internetChecker = null;
		private AnalyticsHandler  _analyticsHandler = null;
		private AppOpenAd         _appOpenAd        = null;
		private BannerAd          _bannerAd         = null;
		private MRecAd            _mrecAd           = null;
		private InterstitialAd    _interstitialAd   = null;
		private RewardedAd        _rewardedAd       = null;
		private InAppManager	  _inAppManager		= null;

		// AdMob Fields
		private GoogleMobileAds.Api.AppOpenAd _admobAppOpenAd = null;
		private GoogleMobileAds.Api.BannerView _admobBanner = null;
		private GoogleMobileAds.Api.InterstitialAd _admobInterstitial = null;
		private GoogleMobileAds.Api.RewardedAd _admobRewarded = null;

		public static AlNasrAdsManager Instance    => _instance;
		public bool RemoveAd { get; private set; } = false;
		public bool   IsFirebaseReady        => _analyticsHandler.IsFirebaseReady;
		public static bool InternetAvailable => InternetChecker.InternetAvailable || !AlNasrSDKSettings.Instance.InternetRequired;

		#region Unity Methods

		private void Awake()
		{
			Screen.sleepTimeout         = SleepTimeout.NeverSleep;
			Application.targetFrameRate = 60;

			if(_instance == null)
			{	
				_instance = GetComponent<AlNasrAdsManager>();
				DontDestroyOnLoad(this);
			}
			else
			{
				if(this != _instance)
					Destroy(gameObject);
			}
		}
		private void Start()
		{
			AlNasrLogs.ShowMessage($"HDKv{AlNasrBase.SDK_Version}\n{Application.productName} v{AlNasrSDKSettings.Instance.Version} ({AlNasrSDKSettings.Instance.BuildNumber})\nDevice Serial:{SystemInfo.deviceUniqueIdentifier}");
			_versionText.text = $"Version: {AlNasrSDKSettings.Instance.Version} [{AlNasrSDKSettings.Instance.BuildNumber}]";
			_loadingBarFill.fillAmount = 0;
			RemoveAd = AlNasrPrefsHandler.SDKRemoveAd;
			InternetCheckerInit(Init);
		}
		private T CreateSDKObject<T>() where T : MonoBehaviour
		{
			GameObject obj = new($"HDK~{typeof(T).Name}");
			obj.transform.SetParent(transform);
			return obj.AddComponent<T>();
		}
		private void InternetCheckerInit(CallBack callBack)
		{
			if (AlNasrSDKSettings.Instance.InternetRequired)
			{
				if (_internetChecker == null)
				{
					_internetChecker = Instantiate(Resources.Load<InternetChecker>("HDK~Internet Checker"), transform);
					_internetChecker.Init(callBack);
				}
			}
			else
				callBack?.Invoke();
		}

		#endregion
		
		#region Initilization

		private void Init()
		{
			// Initialize AdMob
			if (!string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				MobileAds.Initialize(initStatus => 
				{
					AlNasrLogs.ShowMessage("AdMob SDK Initialized");
					RequestAdMobAds();
				});
			}

			MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) => 
			{
			
#if UNITY_IOS || UNITY_IPHONE
				if (MaxSdkUtils.CompareVersions(UnityEngine.iOS.Device.systemVersion, "14.5") != MaxSdkUtils.VersionComparisonResult.Lesser)
				{
#if !UNITY_EDITOR
					//iOS.AdSettings.SetAdvertiserTrackingEnabled(true);	
#endif
				}//if end
#endif

				
				if (AlNasrSDKSettings.Instance.InternalLogs)
				{
					// if(AlNasrSDKSettings.Instance.DebugConsole)
					// 	DebugConsole.MakeDebugConsole();

					if(AlNasrSDKSettings.Instance.MaxMediationDebugger)
					{
						MaxSdk.ShowMediationDebugger();
						MaxSdk.SetVerboseLogging(true);
					}//if end
				}//if end
				else
					MaxSdk.SetVerboseLogging(false);

				MaxSdk.SetHasUserConsent(true);
				// MaxSdk.SetIsAgeRestrictedUser(false);
				_isAppOpenInit  = false;
				_isAppOpenReady = false;
				_isInAppReady	= false;
				if (_analyticsHandler == null)
					_analyticsHandler = CreateSDKObject<AnalyticsHandler>();
				
				_analyticsHandler.Init();
				RequestMaxAds();
				LoadScene();
			};//OnSdkInitializedEvent callback end

			MaxSdk.SetSdkKey(AlNasrBase.AppLovinSDKKey);
			MaxSdk.InitializeSdk();
			AlNasrLogs.ShowMessage("HDK~MAX SDK Initialized");
		}

		#endregion

		#region LoadScene

		private async void LoadScene()
		{
			if(!await Tasks.Delay(1f))
				return;
			
			_async = SceneManager.LoadSceneAsync((int)RemoteConfigController.Instance.martIndex);
			_async.allowSceneActivation = false;
		}
		private void Update()
		{
			if (_async != null && !_async.isDone)
			{
				if (_loadingBarFill.fillAmount < 0.8f)
				{
					_loadingBarFill.fillAmount = Mathf.Lerp(_loadingBarFill.fillAmount, _async.progress, Time.deltaTime);
				}
				else if (_loadingBarFill.fillAmount >= 0.8f && _loadingBarFill.fillAmount != 1f)
				{
					if (_async.progress >= 0.9f && !_loadComplete)
					{
						_loadComplete = true;
						ActivateScene();
					}
				}
			}
		}
		private async void ActivateScene()
		{
			while (!(_isAppOpenReady && _isInAppReady))
			{
				if(!await Tasks.Delay(0.1f))
					break;

				_loadingBarFill.fillAmount = Mathf.Lerp(_loadingBarFill.fillAmount, 1f, Time.deltaTime);

				if(_loadingBarFill.fillAmount >= 0.98f)
					break;
			}
			if (AlNasrSDKSettings.Instance.AppOpenAdEnabled && _isAppOpenInit)
			{
				ShowAppOpenAd();
			}
			else
			{
				print("App Open Ad Disabled");
			}

			_loadingBarFill.fillAmount = 1.0f;
			
			if(!await Base.Tasks.Delay(0.5f))
				return;

			_loadCallback?.Invoke();
			_async.allowSceneActivation = true;
		}//LoadScene() end

		#endregion

		#region Request Ads

		private void RequestMaxAds()
		{
			AlNasrLogs.ShowMessage("Initializing Ads");

			if(!MaxSdk.IsInitialized())
			{
				AlNasrLogs.ShowWarning("MAX not initialized!");
				return;
			}//if end

			if(AlNasrSDKSettings.Instance.AppOpenAdEnabled)
			{
				_isAppOpenInit = AlNasrSDKSettings.Instance.AppOpenAdEnabled;
				_appOpenAd = _appOpenAd != null ? _appOpenAd : CreateSDKObject<AppOpenAd>();
				_appOpenAd.Init(AlNasrSDKSettings.Instance.GameIds.AppOpenAdIDMax, ()=>_isAppOpenReady = true);
			}//if end
			else
				_isAppOpenReady = true;

			if (AlNasrSDKSettings.Instance.IAPEnabled && AlNasrSDKSettings.Instance.GetInApps.Count > 0)
			{
				_isInAppReady = AlNasrSDKSettings.Instance.IAPEnabled;
				_inAppManager = _inAppManager != null ? _inAppManager : CreateSDKObject<InAppManager>();
				_inAppManager.Init(() => _isInAppReady = true);
			}
			else
				_isInAppReady = true;

			if (!RemoveAd)
			{
				if (AlNasrSDKSettings.Instance.BannerAdEnabled)
				{
					_bannerAd = _bannerAd != null ? _bannerAd : CreateSDKObject<BannerAd>();
					_bannerAd.Init(AlNasrSDKSettings.Instance.GameIds.BannerAdID);
				}//if end

				if (AlNasrSDKSettings.Instance.MRecAdEnabled)
				{
					_mrecAd = _mrecAd != null ? _mrecAd : CreateSDKObject<MRecAd>();
					_mrecAd.Init(AlNasrSDKSettings.Instance.GameIds.MRECAdID);
				}//if end

				if (AlNasrSDKSettings.Instance.InterstitialAdEnabled)
				{
					_interstitialAd = _interstitialAd != null ? _interstitialAd : CreateSDKObject<InterstitialAd>();
					_interstitialAd.Init(AlNasrSDKSettings.Instance.GameIds.InterstitialAdID);
				}//if end
			}

			if(AlNasrSDKSettings.Instance.RewardedAdEnabled)
			{
				_rewardedAd = _rewardedAd != null ? _rewardedAd : CreateSDKObject<RewardedAd>();
				_rewardedAd.Init(AlNasrSDKSettings.Instance.GameIds.RewardedVideoAdID);
			}//if end

		}//RequestAds() end

		private void RequestAdMobAds()
		{
			if (!string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowMessage("Initializing AdMob Ads");

				// Load AdMob AppOpen Ad
				if (!string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppOpenAdID))
				{
					LoadAdMobAppOpenAd();
				}

				// Load AdMob Banner Ad
				if (!RemoveAd && !string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobBannerAdID))
				{
					LoadAdMobBanner();
				}

				// Load AdMob Interstitial Ad
				if (!string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobInterstitialAdID))
				{
					LoadAdMobInterstitial();
				}

				// Load AdMob Rewarded Ad
				if (!string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobRewardedAdID))
				{
					LoadAdMobRewarded();
				}
			}
		}//RequestAdMobAds() end

		private void LoadAdMobAppOpenAd()
		{
			AdRequest request = new AdRequest();
			GoogleMobileAds.Api.AppOpenAd.Load(AlNasrSDKSettings.Instance.GameIds.AdmobAppOpenAdID, request,
				(GoogleMobileAds.Api.AppOpenAd ad, LoadAdError error) =>
				{
					// Failed
					if (error != null || ad == null)
					{
						Debug.LogError("App Open Ad failed to load: " + error);
						return;
					}

					// Success
					Debug.Log("App Open Ad loaded successfully");

					_admobAppOpenAd = ad;
#if Adjust
					_admobAppOpenAd.OnAdPaid += TrackAdMobPaidAd;
#endif
				});
		}//LoadAdMobAppOpenAd() end

		private void LoadAdMobBanner()
		{
			_admobBanner = new GoogleMobileAds.Api.BannerView(AlNasrSDKSettings.Instance.GameIds.AdmobBannerAdID, 
				AdSize.Banner, AdPosition.Bottom);
			
#if Adjust
			_admobBanner.OnAdPaid += TrackAdMobPaidAd;
#endif
			_admobBanner.OnBannerAdLoaded += () =>
			{
				_admobBannerLoaded = true;
				AlNasrLogs.ShowMessage("AdMob Banner Ad Loaded");
			};

			_admobBanner.OnBannerAdLoadFailed += error =>
			{
				_admobBannerLoaded = false;
				AlNasrLogs.ShowWarning($"AdMob Banner Ad Failed to Load: {error.GetMessage()}");
			};

			AdRequest request = new AdRequest();
			_admobBanner.LoadAd(request);
			HideBanner();
		}

		private void LoadAdMobInterstitial()
		{
			AdRequest request = new AdRequest();
			GoogleMobileAds.Api.InterstitialAd.Load(AlNasrSDKSettings.Instance.GameIds.AdmobInterstitialAdID, request,
				(GoogleMobileAds.Api.InterstitialAd ad, LoadAdError error) =>
				{
					// Failed to load
					if (error != null || ad == null)
					{
						Debug.LogError("Interstitial ad failed to load: " + error);
						return;
					}

					Debug.Log("Interstitial ad loaded successfully");
					_admobInterstitialLoaded = true;
					// Save reference
					_admobInterstitial = ad;
#if Adjust
					_admobInterstitial.OnAdPaid += TrackAdMobPaidAd;
#endif
				});
		}

		private void LoadAdMobRewarded()
		{
			AdRequest request = new AdRequest();
			GoogleMobileAds.Api.RewardedAd.Load(AlNasrSDKSettings.Instance.GameIds.AdmobRewardedAdID, request,
				(GoogleMobileAds.Api.RewardedAd ad, LoadAdError error) =>
				{
					// Failed
					if (error != null || ad == null)
					{
						Debug.LogError("Rewarded ad failed to load: " + error);
						return;
					}

					Debug.Log("Rewarded ad loaded successfully");

					_admobRewarded = ad;
					_admobRewardedLoaded = true;
#if Adjust
					_admobRewarded.OnAdPaid += TrackAdMobPaidAd;
#endif
				});
		}//LoadAdMobRewarded() end

#if Adjust
		private void TrackAdMobPaidAd(GoogleMobileAds.Api.AdValue adValue)
		{
			if (adValue == null) return;
			AdjustSdk.AdjustAdRevenue adjustAdRevenue = new AdjustSdk.AdjustAdRevenue("admob_sdk");
			adjustAdRevenue.SetRevenue(adValue.Value / 1000000.0, adValue.CurrencyCode);
			AdjustSdk.Adjust.TrackAdRevenue(adjustAdRevenue);
		}
#endif

		#endregion

		#region ShowAds

		public void ShowAppOpenAd()
		{
			Debug.Log("Showing App Open");
			if(RemoveAd)
				{
					Debug.Log("Add Purchased");
					return;
				}
			if (_admobAppOpenAd != null)
			{
				_admobAppOpenAd.Show();
			}
			else if (_appOpenAd != null)
			{
				_appOpenAd.ShowAppOpenAd();
			}
			else
			{
				Debug.Log("App open Ad is not loaded");
			}
			LoadAdMobAppOpenAd();
		}
		public void ShowBanner()
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				return;
			}

			if(RemoveAd || AlNasrSDKSettings.Instance.BannerAdEnabled is false)
				return;

			// Try MAX Banner first
			if (_bannerAd != null/* &&  _bannerAd.IsBannerReady()*/)
			{
				AlNasrLogs.ShowMessage("Showing Admob Banner!");
				_bannerAd.ShowBanner();
			}
			// Fall back to AdMob Banner
			else if (_admobBanner != null && _admobBannerLoaded)
			{
				AlNasrLogs.ShowMessage("Showing Max Banner!");
				_admobBanner.Show();
			}
		}
		public void HideBanner()
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				return;
			}

			if(AlNasrSDKSettings.Instance.BannerAdEnabled is false)
				return;

			// Hide MAX Banner
			if (_bannerAd != null)
			{
				_bannerAd.HideBanner();
			}
			// Hide AdMob Banner
			else if (_admobBanner != null)
			{
				_admobBanner.Hide();
			}
		}
		public void DestroyBannerAd()
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				return;
			}

			if(AlNasrSDKSettings.Instance.BannerAdEnabled is false)
				return;

			// Destroy MAX Banner
			if (_bannerAd != null)
			{
				BannerAd.Instance.DestroyBanner();
			}
			// Destroy AdMob Banner
			if (_admobBanner != null)
			{
				_admobBanner.Destroy();
				_admobBanner = null;
				_admobBannerLoaded = false;
			}
		}
		public void ShowMRec()
		{
			if(!MaxSdk.IsInitialized())
			{
				AlNasrLogs.ShowWarning("MAX not initialized!");
				return;
			}

			if (RemoveAd || AlNasrSDKSettings.Instance.MRecAdEnabled is false || _mrecAd == null)
				return;	
			_mrecAd.ShowMRec();
		}
		public void HideMRec()
		{
			if(!MaxSdk.IsInitialized())
			{
				AlNasrLogs.ShowWarning("MAX not initialized!");
				return;
			}

			if(AlNasrSDKSettings.Instance.MRecAdEnabled is false || _mrecAd == null)
				return;
			_mrecAd.HideMRec();
		}
		public bool IsInterstitialReady()
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				return false;
			}

			if (RemoveAd || AlNasrSDKSettings.Instance.InterstitialAdEnabled is false)
				return false;
			
			// Check MAX Interstitial first
			if (_interstitialAd != null && _interstitialAd.IsInterstitialReady())
				return true;

			// Fall back to AdMob Interstitial
			if (_admobInterstitial != null && _admobInterstitialLoaded)
				return true;

			return false;
		}
		public void ShowInterstitialAd(InterPlacement placement = InterPlacement.LevelComplete, CallBack successCallback = null, CallBack failCallback= null)
		{
			if(!MaxSdk.IsInitialized())
			{
				failCallback?.Invoke();
				return;
			}
			if (RemoveAd || AlNasrSDKSettings.Instance.InterstitialAdEnabled is false)
			{
				failCallback?.Invoke();
				return;
			}
			// Try MAX Interstitial first
			if (_interstitialAd != null && _interstitialAd.IsInterstitialReady())
			{
				AppInTheBackground();
				_interstitialAd.ShowInterstitialAd(placement, successCallback, failCallback);
			}
			// Fall back to AdMob Interstitial
			else if (_admobInterstitial != null && _admobInterstitialLoaded && _admobInterstitial.CanShowAd())
			{
				if (_admobInterstitial.CanShowAd())
				{
					AppInTheBackground();
					_admobInterstitial.Show();
					successCallback?.Invoke();
					_admobInterstitialLoaded = false;
					LoadAdMobInterstitial(); 
				}
			}
			else
			{
				failCallback?.Invoke();
			}
		}
		public bool IsRewardedAdReady()
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				return false;
			}

			if(AlNasrSDKSettings.Instance.RewardedAdEnabled is false)
				return false;

			if (_rewardedAd != null && _rewardedAd.IsRewardedAdReady())
				return true;

			if (_admobRewarded != null && _admobRewardedLoaded)
				return true;

			return false;
		}
		public void ShowRewardedVideoAd(RewardedPlacement placement, CallBack successCallBack, CallBack noVideoCallBack = null)
		{
			if(!MaxSdk.IsInitialized() && string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GameIds.AdmobAppID))
			{
				AlNasrLogs.ShowWarning("MAX or AdMob not initialized!");
				noVideoCallBack?.Invoke();
				noRewardedVideoAvailable.SetActive(true);
				return;
			}
			if(AlNasrSDKSettings.Instance.RewardedAdEnabled is false)
			{
				noVideoCallBack?.Invoke();
				noRewardedVideoAvailable.SetActive(true);
				return;
			}
			if (_rewardedAd != null && _rewardedAd.IsRewardedAdReady())
			{
				AppInTheBackground();
				_rewardedAd.ShowRewardedAd(placement, successCallBack, noVideoCallBack);
			}
			else if (_admobRewarded != null && _admobRewardedLoaded && _admobRewarded.CanShowAd())
			{
				print("Admob Rewarded Shown");
				if (_admobRewarded.CanShowAd())
				{
					AppInTheBackground();
					_admobRewarded.Show((Reward reward) =>
					{
						print("Admob Rewarded Shown");
						successCallBack?.Invoke();
					});
				}
				_admobRewardedLoaded = false;
				LoadAdMobRewarded(); // Reload for next use
			}
			else
			{
				noVideoCallBack?.Invoke();
				noRewardedVideoAvailable.SetActive(true);
			}
		}

		#endregion

		#region Misc
		public string GetInAppPrice(int id, string defaultPrice)
		{
			if (MaxSdk.IsInitialized() && InAppManager.Instance.IsInitialized && AlNasrSDKSettings.Instance.GetInApps.Count > 0)
				return string.IsNullOrEmpty(AlNasrSDKSettings.Instance.GetInApps[id].PriceString) ? defaultPrice : AlNasrSDKSettings.Instance.GetInApps[id].PriceString;
			else
			{
				AlNasrLogs.ShowWarning("In Apps not enabled or In App ID not defined");
				return defaultPrice;
			}
		}
		public void BuyInApp(int id, CallBack success, CallBack failCallBack = null)
		{
			if (Application.isEditor)
			{
				success?.Invoke();
				return;
			}

			if(MaxSdk.IsInitialized() && InAppManager.Instance.IsInitialized && AlNasrSDKSettings.Instance.GetInApps.Count > 0)
            {
				if (id < AlNasrSDKSettings.Instance.GetInApps.Count)
					InAppManager.Instance.BuyInApp(id, success, failCallBack);
			}
		}
		public void RestoreInApp(int id, IAPCallBackRestore success)
		{
			if (MaxSdk.IsInitialized() && InAppManager.Instance.IsInitialized && AlNasrSDKSettings.Instance.GetInApps.Count > 0)
				InAppManager.Instance.RestorePurchases(id, success);
			else
				AlNasrLogs.ShowWarning("In Apps not enabled or In App ID not defined");
		}
		public void GameStartAnalytics(int levelNo, string mode = null) => _analyticsHandler.GameStartAnalytics(levelNo);
		public void GameFailAnalytics(int levelNo, string mode = null) => _analyticsHandler.GameFailAnalytics(levelNo);
		public void GameCompleteAnalytics(int levelNo, string mode = null) => _analyticsHandler.GameCompleteAnalytics(levelNo);
		public void ShowPrivacyPolicy()
		{
			AlNasrLogs.ShowMessage("Showing privacy options form.");
			
			if(MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography == MaxSdkBase.ConsentFlowUserGeography.Gdpr)
			{
				MaxCmpService cmpService = MaxSdk.CmpService;
				cmpService.ShowCmpForExistingUser(error =>
				{ 
					if(error == null)
						AlNasrLogs.ShowMessage("Google CMP Shown!");
					else
						AlNasrLogs.ShowError(error.Message);
				});
			}
			else
				InternalPrivacyPolicyDialog();
		}
		public void ShowMaxDebugger() => MaxSdk.ShowMediationDebugger();
		public void ShowRateUs()
		{
			if (_reviewManager == null)
				_reviewManager = new GameObject("HDK~Store Review").AddComponent<StoreReview>();

			_reviewManager.RateUs();
		}
		private void InternalPrivacyPolicyDialog()
		{
			if(_privacyPolicy == null)
				_privacyPolicy = Instantiate(Resources.Load<PrivacyPolicy>("PrivacyPolicy"), transform);
			
			//_privacyPolicy.OpenDialog();
		}
		public void RemoveAllAds()
		{
			Debug.Log("Removing Ads...");
			AlNasrPrefsHandler.SDKRemoveAd = true;
			DestroyBannerAd();
			RemoveAd = true;
		}
		public void RestorePurchase(bool success, string message)
		{
			if (success)
			{
				Debug.Log("Product already owned!");
				RemoveAllAds();
			}
			else
			{
				Debug.Log("Product not owned.");
			}
		}

		#endregion
		
		#region App State Handling
		private float lastInterstitialShowTime = -10f; // Track when interstitial was shown
		private float interstitialCooldownTime = 5f; // Wait 2 seconds before showing app open ad

		private void AppInTheBackground()
		{
			lastInterstitialShowTime = Time.time;
		}
		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				AlNasrLogs.ShowMessage("Showing App Open After Pause");

				if (Time.time - lastInterstitialShowTime >= interstitialCooldownTime)
				{
					AppInTheBackground();
					ShowAppOpenAd();
				}
				else
				{ 
					AlNasrLogs.ShowMessage("Skipping app open ad - interstitial was shown recently");
				}
			}
		}

		#endregion
		
	}
	
}
