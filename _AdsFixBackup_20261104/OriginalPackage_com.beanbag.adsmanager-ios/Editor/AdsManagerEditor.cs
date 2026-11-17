using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Graphs;
using UnityEngine;

namespace AdsManagerEditorNameSpace
{
    [CustomEditor(typeof(AdsManager)), CanEditMultipleObjects]
    public class AdsManagerEditor : Editor
    {
        private SerializedProperty _accountState;
        private SerializedProperty _yodoAdGooglePlayPrivacyPolicyAccount;
        private SerializedProperty _yodoAdAppStorePrivacyPolicyAccount;
        private SerializedProperty _customPrivacyPolicy;
        private SerializedProperty _enableYodoTestAds;
        
        //Ad network priority
        private SerializedProperty _enableAdCheck;
        
        //Banner
        private SerializedProperty _bannerPlacement;
        private SerializedProperty _bannerInitState;
        private SerializedProperty _bannerType;
        private SerializedProperty _bannerNetworkType;
        
        //Interstitial
        private SerializedProperty _interstitialNetworkType;
        
        //Rewarded
        private SerializedProperty _rewardedNetworkType;
        
        //AppOpen
        private SerializedProperty _appOpenNetworkType;
        
        private SerializedProperty _splashSceneSwitch;
        private SerializedProperty _splashSceneSwitcher;
        private SerializedProperty _noRewardAdPanel;
        
        //RemoteConfig
        private SerializedProperty _bannerRemoteConfigId;
        private SerializedProperty _interstitialRemoteConfigId;
        private SerializedProperty _rewardRemoteConfigId;
        private SerializedProperty _appOpenRemoteConfigId;
        private SerializedProperty _internetConnectivity;
        private SerializedProperty _internetConnectivityState;
        private SerializedProperty _internetConnectivityPanel;
        private SerializedProperty _activeAdmobAdapterConfigId;
        private SerializedProperty _gameVersion;

        //Cross-promotion
        private SerializedProperty _crossPromotionGooglePlay;
        private SerializedProperty _crossPromotionIOS;

        //Admob
        private SerializedProperty _admobAdPlacements;
        private SerializedProperty _admobAppOpenID;
        private SerializedProperty _admobRewardedID;
        private SerializedProperty _admobBannerID;
        private SerializedProperty _admobRectBannerID;
        private SerializedProperty _admobInterstitialID;
        private SerializedProperty _admobStaticInterstitialID;
        private SerializedProperty _activeAdmobAdapter;
        private SerializedProperty _enableAdmobTestAds;
        private SerializedProperty _admobRectBannerPlacement;
        private SerializedProperty _admobRectBannerCustomPosition;
        
        //Unity
        private SerializedProperty _unityAdGameID;
        private SerializedProperty _enableTestAds;
        
        //AdApptr
        private SerializedProperty _enableAdApptrTestAds;
        private Color _statusColor = Color.red;
        
        //IronSource
        private SerializedProperty _ironSourceAppKey;
        private SerializedProperty _targetAudience;
        
        //Max Applovin
        private SerializedProperty _maxSdkKey;
        private SerializedProperty _bannerAdUnitId;
        private SerializedProperty _interstitialAdUnitId;
        private SerializedProperty _rewardedAdUnitId;
        private SerializedProperty _appOpenAdUnitId;
        private SerializedProperty _mRecAdUnitId;
        private SerializedProperty _enableApplovinTestAds;
        
        private AdsManager _instance;
        
        private static GUIStyle _guiStyle = new GUIStyle();

        private static AdsManager GetInstance()
        {
            return FindObjectOfType<AdsManager>();
        }
        
        private void OnEnable()
        {
            _accountState = serializedObject.FindProperty("accountName");
            
            //Banner
            _bannerInitState = serializedObject.FindProperty("bannerInitState");
            _bannerPlacement = serializedObject.FindProperty("bannerPlacement");
            _bannerType = serializedObject.FindProperty("bannerType");
            _bannerNetworkType = serializedObject.FindProperty("bannerNetworkType");
            
            //Interstitial
            _interstitialNetworkType = serializedObject.FindProperty("interstitialNetworkType");
            
            //Rewarded
            _rewardedNetworkType = serializedObject.FindProperty("rewardedNetworkType");
            
            //AppOpen
            _appOpenNetworkType = serializedObject.FindProperty("appOpenNetworkType");
            
            //Ad network priority
            _enableAdCheck = serializedObject.FindProperty("enableAdCheck");

            _splashSceneSwitch = serializedObject.FindProperty("splashSceneSwitch");
            _splashSceneSwitcher = serializedObject.FindProperty("splashSceneSwitchTime");
            _noRewardAdPanel = serializedObject.FindProperty("noRewardAdPanel");
            
            //Remote Config
#if FirebaseRemoteConfig
            _bannerRemoteConfigId = serializedObject.FindProperty("bannerRemoteConfigId");
            _gameVersion = serializedObject.FindProperty("gameVersion");
            _interstitialRemoteConfigId = serializedObject.FindProperty("interstitialRemoteConfigId");
            _rewardRemoteConfigId = serializedObject.FindProperty("rewardRemoteConfigId");
            _appOpenRemoteConfigId = serializedObject.FindProperty("appOpenRemoteConfigId");
            _internetConnectivity = serializedObject.FindProperty("internetConnectivity");
            _internetConnectivityState = serializedObject.FindProperty("internetConnectivityState");
            _internetConnectivityPanel = serializedObject.FindProperty("internetConnectivityPanelPrefab");
            _activeAdmobAdapterConfigId = serializedObject.FindProperty("activeAdmobAdapterConfigId");
#endif

#if AdApptr
            _enableAdApptrTestAds = serializedObject.FindProperty("enableAdApptrTestAds");
#endif

#if YodoAds
            _yodoAdGooglePlayPrivacyPolicyAccount = serializedObject.FindProperty("yodoAdGooglePlayPrivacyPolicyAccount");
            _yodoAdAppStorePrivacyPolicyAccount = serializedObject.FindProperty("yodoAdAppStorePrivacyPolicyAccount");
            _customPrivacyPolicy = serializedObject.FindProperty("customYodoAdPrivacyPolicy");
            _enableYodoTestAds = serializedObject.FindProperty("enableYodoTestAds");
#endif

#if Admob
            _admobBannerID = serializedObject.FindProperty("admobBannerID");
            _admobRectBannerID = serializedObject.FindProperty("admobRectBannerID");
            _admobInterstitialID = serializedObject.FindProperty("admobInterstitialID");
            _admobStaticInterstitialID = serializedObject.FindProperty("admobStaticInterstitialID");
            _admobRewardedID = serializedObject.FindProperty("admobRewardedID");
            _admobAppOpenID = serializedObject.FindProperty("admobAppOpenID");
            _admobAdPlacements = serializedObject.FindProperty("admobAdPlacement");
            _admobRectBannerPlacement = serializedObject.FindProperty("admobRectBannerPlacement");
            _activeAdmobAdapter = serializedObject.FindProperty("activeAdmobAdapter");
            _admobRectBannerCustomPosition = serializedObject.FindProperty("admobRectBannerCustomPosition");
            _enableAdmobTestAds = serializedObject.FindProperty("enableAdmobTestAds");
#endif

#if UnityAds
            _unityAdGameID = serializedObject.FindProperty("unityAdGameID");
            _enableTestAds = serializedObject.FindProperty("enableTestAds");
#endif

#if CrossPromotion
            _crossPromotionGooglePlay = serializedObject.FindProperty("crossPromotionGooglePlay");
            _crossPromotionIOS = serializedObject.FindProperty("crossPromotionIOS");
#endif

#if IronSource
            _ironSourceAppKey = serializedObject.FindProperty("ironSourceAppKey");
            _targetAudience = serializedObject.FindProperty("targetAudience");
#endif
            
#if Applovin
            _maxSdkKey = serializedObject.FindProperty("maxSdkKey");
            _bannerAdUnitId = serializedObject.FindProperty("bannerAdUnitId");
            _interstitialAdUnitId = serializedObject.FindProperty("interstitialAdUnitId");
            _rewardedAdUnitId = serializedObject.FindProperty("rewardedAdUnitId");
            _appOpenAdUnitId = serializedObject.FindProperty("appOpenAdUnitId");
            _mRecAdUnitId = serializedObject.FindProperty("mRecAdUnitId");
            _enableApplovinTestAds = serializedObject.FindProperty("enableApplovinTestAds");
#endif

            _instance = GetInstance();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GUI.backgroundColor = _statusColor;
            GUI.contentColor = _statusColor;
            AddSpace(5);
            AddDivider("Account Properties");
            
            EditorGUILayout.PropertyField(_accountState);
            var accountName = (AdsManager.Account)_accountState.enumValueIndex;
            _statusColor = accountName != AdsManager.Account.None ? Color.cyan : Color.red;
            GUI.backgroundColor = Color.white;
            GUI.contentColor = Color.white;

            AddTitle("Banner Properties");
            EditorGUILayout.PropertyField(_bannerInitState);
            var bannerInitState = (AdsManager.BannerInitState)_bannerInitState.enumValueIndex;
            var adsManagerObject = (AdsManager)target;
            switch (bannerInitState)
            {
                case AdsManager.BannerInitState.AutoInitialize:
                    EditorGUILayout.PropertyField(_bannerPlacement);
                    EditorGUILayout.PropertyField(_bannerType);
                    EditorGUILayout.PropertyField(_bannerNetworkType);
                    break;
                case AdsManager.BannerInitState.ManualInitialize:
                    EditorGUILayout.PropertyField(_bannerPlacement);
                    EditorGUILayout.PropertyField(_bannerType);
                    EditorGUILayout.PropertyField(_bannerNetworkType);
                    break;
                case AdsManager.BannerInitState.Disable:
                    adsManagerObject.bannerNetworkType = AdsManager.NetworkType.None;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            AddSpace(10);
            AddTitle("Interstitial Properties");
            EditorGUILayout.PropertyField(_interstitialNetworkType);

            AddSpace(10);
            AddTitle("Rewarded Properties");
            EditorGUILayout.PropertyField(_rewardedNetworkType);
            
            AddSpace(10);
            AddTitle("AppOpen Properties");
            EditorGUILayout.PropertyField(_appOpenNetworkType);

#if (Admob&&Applovin) || (Admob&&YodoAds)
            AddSpace(10);
            AddTitle("Ad Network Priority Check");
            
            EditorGUILayout.PropertyField(_enableAdCheck);
#endif

            AddSpace(10);
            AddDivider("Splash Properties");
            GUI.backgroundColor = Color.white;
            GUI.contentColor = Color.white;
            EditorGUILayout.PropertyField(_splashSceneSwitch);
            var splashSceneSwitcher = (AdsManager.SplashSceneSwitcher)_splashSceneSwitch.enumValueIndex;
            
            switch (splashSceneSwitcher)
            {
                case AdsManager.SplashSceneSwitcher.Enable:
                    EditorGUILayout.PropertyField(_splashSceneSwitcher);
                    break;
                case AdsManager.SplashSceneSwitcher.Disable:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            EditorGUILayout.PropertyField(_noRewardAdPanel);

#if FirebaseRemoteConfig
            AddSpace(10);
            AddDivider("Remote Config");
            AddTitle("Remote Config keys", 5, 15, Color.cyan);
            EditorGUILayout.PropertyField(_bannerRemoteConfigId);
            EditorGUILayout.PropertyField(_interstitialRemoteConfigId);
            EditorGUILayout.PropertyField(_rewardRemoteConfigId);
            EditorGUILayout.PropertyField(_appOpenRemoteConfigId);
            EditorGUILayout.PropertyField(_internetConnectivity);
            EditorGUILayout.PropertyField(_gameVersion);
            EditorGUILayout.PropertyField(_internetConnectivityState);
            AddTitle("Panels", 5, 15, Color.cyan);
            EditorGUILayout.PropertyField(_internetConnectivityPanel);
#if Admob
            //For Admob
            AddTitle("Admob Adapter Remote Config ID", 5, 15, Color.cyan);
            EditorGUILayout.PropertyField(_activeAdmobAdapterConfigId);
#endif

#endif

#if AdApptr
            AddSpace(10);
            AddDivider("AdApptr Properties");
            EditorGUILayout.PropertyField(_enableAdApptrTestAds);
#endif
            
#if YodoAds
            AddSpace(10);
            AddDivider("Yodo ADs Properties");
            switch (accountName)
            {
                case AdsManager.Account.GooglePlay:
                    EditorGUILayout.PropertyField(_yodoAdGooglePlayPrivacyPolicyAccount);
                    
                    var yodoPrivacyPolicyAndroidAccount =
                        (AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount)_yodoAdGooglePlayPrivacyPolicyAccount.enumValueIndex;
                    if (yodoPrivacyPolicyAndroidAccount == AdsManager.YodoAdsGooglePlayPrivacyPolicyAccount.AddManually)
                    {
                        EditorGUILayout.PropertyField(_customPrivacyPolicy);
                    }
                    
                    break;
                case AdsManager.Account.AppStore:
                    EditorGUILayout.PropertyField(_yodoAdAppStorePrivacyPolicyAccount);
                    
                    var yodoPrivacyPolicyIOSAccount =
                        (AdsManager.YodoAdsAppStorePrivacyPolicyAccount)_yodoAdAppStorePrivacyPolicyAccount.enumValueIndex;
                    if (yodoPrivacyPolicyIOSAccount == AdsManager.YodoAdsAppStorePrivacyPolicyAccount.AddManually)
                    {
                        EditorGUILayout.PropertyField(_customPrivacyPolicy);
                    }
                    break;
                case AdsManager.Account.Amazon:
                    break;
                case AdsManager.Account.None:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            AddCustomDivider("Be Careful! Don't Ship game with this tick enable", Color.red, 12, false);
            EditorGUILayout.PropertyField(_enableYodoTestAds);
#endif
            
#if Admob
            AddSpace(10);
            AddDivider("Admob Properties");
            EditorGUILayout.PropertyField(_admobAdPlacements);
            var admobAdPlacement = (AdsManager.AdmobAdPlacements)_admobAdPlacements.enumValueIndex;
            var adsManager = (AdsManager)target;
            switch (admobAdPlacement)
            {
                case AdsManager.AdmobAdPlacements.AppOpenPlacement:
                    EditorGUILayout.PropertyField(_admobAppOpenID);
                    adsManager.admobBannerID = "";
                    adsManager.admobInterstitialID = new List<string>();
                    adsManager.admobRewardedID = new List<string>();
                    
                    AddCustomDivider("Be Careful! Don't Ship game with this tick enable", Color.red, 12, false);
                    EditorGUILayout.PropertyField(_enableAdmobTestAds);
                    break;
                case AdsManager.AdmobAdPlacements.AllPlacements:
                    EditorGUILayout.PropertyField(_admobBannerID);
                    EditorGUILayout.PropertyField(_admobRectBannerPlacement);
                    var admobRectBannerPlacement = (AdsManager.AdmobRectBannerPlacement)_admobRectBannerPlacement.enumValueIndex;
                    if (admobRectBannerPlacement == AdsManager.AdmobRectBannerPlacement.Custom)
                    {
                        EditorGUILayout.PropertyField(_admobRectBannerCustomPosition);
                    }
                    EditorGUILayout.PropertyField(_admobRectBannerID);
                    EditorGUILayout.PropertyField(_admobInterstitialID);
                    EditorGUILayout.PropertyField(_admobStaticInterstitialID);
                    EditorGUILayout.PropertyField(_admobRewardedID);
                    EditorGUILayout.PropertyField(_admobAppOpenID);
                    GUI.backgroundColor = Color.red;
                    GUI.contentColor = Color.red;
                    AddCustomDivider("Be Careful! Check with the lead for this check - Tick if the game is old", Color.red, 12, false);
                    GUI.backgroundColor = Color.white;
                    GUI.contentColor = Color.white;
                    EditorGUILayout.PropertyField(_activeAdmobAdapter);
                    
                    AddCustomDivider("Be Careful! Don't Ship game with this tick enable", Color.red, 12, false);
                    EditorGUILayout.PropertyField(_enableAdmobTestAds);
                    break;
                case AdsManager.AdmobAdPlacements.None:
                    adsManager.admobBannerID = "";
                    adsManager.admobInterstitialID = new List<string>();
                    adsManager.admobRewardedID = new List<string>();
                    adsManager.admobAppOpenID = new List<string>();
                    break;
                case AdsManager.AdmobAdPlacements.RewardedPlacement:
                    EditorGUILayout.PropertyField(_admobRewardedID);
                    adsManager.admobBannerID = "";
                    adsManager.admobInterstitialID = new List<string>();
                    adsManager.admobAppOpenID = new List<string>();
                    
                    AddCustomDivider("Be Careful! Don't Ship game with this tick enable", Color.gray, 12, false);
                    EditorGUILayout.PropertyField(_enableAdmobTestAds);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
#endif

#if UnityAds
            AddSpace(10);
            AddDivider("Unity Properties");
            EditorGUILayout.PropertyField(_unityAdGameID);
            EditorGUILayout.PropertyField(_enableTestAds);
#endif
            
#if CrossPromotion
            AddSpace(10);
            AddDivider("Cross-Promotion Properties");
            switch (accountName)
            {
                case AdsManager.Account.GooglePlay:
                    EditorGUILayout.PropertyField(_crossPromotionGooglePlay);
                    break;
                case AdsManager.Account.AppStore:
                    EditorGUILayout.PropertyField(_crossPromotionIOS);
                    break;
            }
#endif

#if IronSource
            AddSpace(10);
            AddDivider("IronSource Properties");
            EditorGUILayout.PropertyField(_ironSourceAppKey);
            EditorGUILayout.PropertyField(_targetAudience);
#endif
#if Applovin
            AddSpace(10);
            AddDivider("Max Applovin Properties");
            EditorGUILayout.PropertyField(_maxSdkKey);
            AddCustomDivider("Placement Ids", Color.gray, 12, false);
            EditorGUILayout.PropertyField(_bannerAdUnitId);
            EditorGUILayout.PropertyField(_interstitialAdUnitId);
            EditorGUILayout.PropertyField(_rewardedAdUnitId);
            EditorGUILayout.PropertyField(_appOpenAdUnitId);
            EditorGUILayout.PropertyField(_mRecAdUnitId);
            AddCustomDivider("Be Careful! Don't Ship game with this tick enable", Color.red, 12, false);
            EditorGUILayout.PropertyField(_enableApplovinTestAds);
#endif      
            serializedObject.ApplyModifiedProperties();
        }

        //Editor Visual Helper Methods
        private static void AddDivider(string dividerName)
        {
            _guiStyle = new GUIStyle
            {
                alignment = TextAnchor.UpperLeft,
                normal =
                {
                    textColor = Color.yellow
                },
                fontSize = 15
            };
            //Divider
            var rect = EditorGUILayout.BeginHorizontal();
            Handles.color = Color.gray;
            
            Handles.DrawLine(new Vector2(rect.x - 15, rect.y), new Vector2(rect.width + 15, rect.y));
            EditorGUILayout.EndHorizontal();
            AddSpace(10);
            GUILayout.Label(dividerName, _guiStyle);
            AddSpace(10);
        }
        
        private static void AddTitle(string dividerName , int topSpace = 10 , int fontSize = 12)
        {
            _guiStyle = new GUIStyle
            {
                alignment = TextAnchor.UpperLeft,
                normal =
                {
                    textColor = Color.gray
                },
                fontSize = fontSize
            };
            AddSpace(topSpace);
            GUILayout.Label(dividerName, _guiStyle);
        }
        
        private static void AddTitle(string dividerName , int topSpace , int fontSize, Color textColor)
        {
            _guiStyle = new GUIStyle
            {
                alignment = TextAnchor.UpperLeft,
                normal =
                {
                    textColor = textColor
                },
                fontSize = fontSize
            };
            AddSpace(topSpace);
            GUILayout.Label(dividerName, _guiStyle);
        }
        
        private static void AddCustomDivider(string dividerName, Color textColor, int mFontSize, bool isDrawDivider)
        {
            _guiStyle = new GUIStyle
            {
                alignment = TextAnchor.UpperLeft,
                normal =
                {
                    textColor = textColor
                },
                fontSize = mFontSize
            };
            
            if (isDrawDivider)
            {
                //Divider
                var rect = EditorGUILayout.BeginHorizontal();
                Handles.color = Color.gray;

                Handles.DrawLine(new Vector2(rect.x - 15, rect.y), new Vector2(rect.width + 15, rect.y));
                EditorGUILayout.EndHorizontal();
            }

            AddSpace(10);
            GUILayout.Label(dividerName, _guiStyle);
            AddSpace(10);
        }
        
        private static void AddSpace(int spaceMargin)
        {
            GUILayout.Space(spaceMargin);
        }
    }
}

