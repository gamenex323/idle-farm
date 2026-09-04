

using System;
using System.IO;
using UnityEngine;
using GameAnalyticsSDK;
using Sirenix.OdinInspector;
using System.Threading.Tasks;
using System.Collections.Generic;
using AlNasrReactors.Base;
using AlNasrReactors.Data;
using AlNasrReactors.InApp.Data;
using static MaxSdkBase;


#if UNITY_EDITOR
using UnityEditor;
#endif

#pragma warning disable 0414

namespace AlNasrReactors.Modules.Settings
{
    public sealed class AlNasrSDKSettings : ScriptableObject
    {

#region Fields
        //===================================================
        // FIELDS
        //===================================================
        [Title("Project Settings")]
        [InlineButton(nameof(SetByDate))]
        [SerializeField] string _version     = "1.0";
        [SerializeField] int    _buildNumber = 1;
        [EnumPaging]
        [SerializeField] Orientation _orientation = Orientation.Portrait;

        [ShowIf("@EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android")]
        [Switch]
        [SerializeField] bool _applyKeystore = false;

        [Space(10)]
        [Title("Logs")]
        [Switch]
        [LabelText("SDK Logs")]
        [SuffixLabel("Keep ON in production build!")]
        [SerializeField] bool _sdkLogs = true;
        [Switch]
        [SuffixLabel("Keep OFF in production build!")]
        [SerializeField] bool _debugConsole = true;
        [Switch]
        [SuffixLabel("Keep OFF in production build!")]
        [SerializeField] bool _maxMediationDebugger = false;

        [Space(10)]
        [Title("Ad Settings")]
        [Switch]
        [SerializeField] bool _internetRequired = true;
        [Switch] 
        [SerializeField] bool _useBannerBackgroundColor = true;
        [ShowIf("@_useBannerBackgroundColor == true")]
        [EnumPaging]
        [SerializeField] BannerColor    _bannerColor    = BannerColor.Black;
        [EnumPaging]
        [SerializeField] BannerPosition _bannerPosition = BannerPosition.BottomCenter;
        [EnumPaging]
        [SerializeField] AdViewPosition _mrecPosition   = AdViewPosition.TopLeft;

        [Space(10)]
        [Title("IAP Settings")]
        [Switch]
        [SuffixLabel("Keep it OFF if you dnt have an IAP in game")]
        [SerializeField] bool _enableIAP = false;
        [Space(5)]
        [ShowIf("@_enableIAP && EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android")]
        [ListDrawerSettings]
        [SerializeField] internal List<InAppProduct> _androidInAppIdentifiers = new();
        [Space(5)]
        [ShowIf("@_enableIAP && EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS")]
        [ListDrawerSettings]
        [SerializeField] List<InAppProduct> _iOSInAppIdentifiers = new();


        [Space]
        [DisplayAsString]
        [OnInspectorInit(nameof(SetPlatform))]
        [SerializeField] Platform _platform = Platform.Android;
        [HideLabel]
        [FoldoutGroup("Game ID's")]
        [ShowIf(nameof(_platform), Platform.Android)]
        [SerializeField] GameIDs _android_IDs = new();
        [ShowIf(nameof(_platform), Platform.iOS)]
        [SerializeField] GameIDs _iOS_IDs     = new();

        [Space(10)]
        [Title("IAP  ID's")]


        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private bool _canUpdate = true;

#endregion

#region Properties

        private void SetPlatform()
        {
            #if UNITY_ANDROID
                _platform = Platform.Android;
            #elif UNITY_IOS
                _platform = Platform.iOS;
            #endif
        }//SetPlatform() end

        internal GameIDs GameIds
        {
            get
            {
                if(_platform == Platform.Android)
                    return _android_IDs;
                else
                    return _iOS_IDs;
            }//get end
        }//GameIDs end
        
        //===================================================
        // PROPERTIES
        //===================================================
        internal Platform       Platform                 => _platform;
        internal string         Version                  => _version;
        internal int            BuildNumber              => _buildNumber;
        internal string         BundleID                 => GameIds.BundleID;
        internal bool           InternalLogs             => _sdkLogs;
        internal bool           DebugConsole             => _debugConsole;
        internal bool           MaxMediationDebugger     => _maxMediationDebugger;
        internal bool           InternetRequired         => _internetRequired;
        internal bool           UseBannerBackgroundColor => _useBannerBackgroundColor;
        internal bool               AppOpenAdEnabled         => !string.IsNullOrEmpty(GameIds.AdmobAppOpenAdID) ;
        internal bool           BannerAdEnabled          => !string.IsNullOrEmpty(GameIds.BannerAdID);
        internal bool           MRecAdEnabled            => !string.IsNullOrEmpty(GameIds.MRECAdID);
        internal bool           InterstitialAdEnabled    =>  !string.IsNullOrEmpty(GameIds.InterstitialAdID);
        internal bool           RewardedAdEnabled        => !string.IsNullOrEmpty(GameIds.RewardedVideoAdID);
        internal bool           IAPEnabled               => _enableIAP;
        public   bool           GameAnalyticsEnabled     => !string.IsNullOrEmpty(GameIds.GA_GameKey);
        internal BannerColor    BannerColor              => _bannerColor;
        internal BannerPosition BannerPosition           => _bannerPosition;
        internal AdViewPosition MRecPosition             => _mrecPosition;

#endregion

#region Singleton Implementation

        private const  string      AssetName      = "HDKSettings";
        private const  string      AssetPath      = "Assets/AlNasr_AdSDK/Resources";
        private const  string      AssetExtension = ".asset";
        private static AlNasrSDKSettings _instance      = null;

        public static AlNasrSDKSettings Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = Resources.Load(AssetName) as AlNasrSDKSettings;

                    if(_instance == null)
                    {
                        _instance = CreateInstance<AlNasrSDKSettings>();
#if UNITY_EDITOR
                        AssetDatabase.CreateAsset(_instance, Path.Combine(AssetPath, $"{AssetName}{AssetExtension}"));
#endif
                    }//if end
                }//if end

                return _instance;
            }//get end
        }
        

#if UNITY_EDITOR

        [MenuItem("Al-Nasr SDK/AlNasrSDK Settings %#h")]
        public static void SelectSettings() => Selection.activeObject = Instance;

#endif

        #endregion

        #region Methods

        //===================================================
        // METHODS
        //===================================================

        internal List<InAppProduct> GetInApps
        {
#if UNITY_ANDROID
            get => _androidInAppIdentifiers;
#elif UNITY_IOS || UNITY_IPHONE
            get => _iOSInAppIdentifiers;
#endif
        }//GetInApps() end

        private void SetByDate()
        {
            _version = DateTime.Now.ToString("y.M.d");
            AlNasrLogs.ShowMessage("Please Update Project to apply changes in Player Settings!");
        }//SetVersionByDate()

#if UNITY_EDITOR
        [PropertySpace(20)]
        [EnableIf(nameof(_canUpdate), true)]
        [Button("UPDATE PROJECT", ButtonSizes.Large), GUIColor(0.2f, 0.6f, 0.9f, 1f)]
        public async void UpdateProject()
        {
            if(_canUpdate is false)
                return;

            _canUpdate = false;
            PlayerSettings.companyName   = AlNasrBase.CompanyName;
            PlayerSettings.productName   = GameIds.GameName;
            PlayerSettings.bundleVersion = _version;

            if(_orientation == Orientation.Portrait)
            {
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            }//if end
            else if(_orientation == Orientation.Landscape)
            {
                PlayerSettings.defaultInterfaceOrientation           = UIOrientation.AutoRotation;
                PlayerSettings.useAnimatedAutorotation               = true;
                PlayerSettings.allowedAutorotateToPortrait           = false;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
                PlayerSettings.allowedAutorotateToLandscapeLeft      = _orientation == Orientation.Landscape;
                PlayerSettings.allowedAutorotateToLandscapeRight     = _orientation == Orientation.Landscape;
            }//else end
        
            if(EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            {
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, GameIds.BundleID);
                PlayerSettings.Android.bundleVersionCode = _buildNumber;
                PlayerSettings.Android.minSdkVersion     = (AndroidSdkVersions) 29;
                PlayerSettings.Android.targetSdkVersion  = (AndroidSdkVersions) 33;
                PlayerSettings.Android.useCustomKeystore = _applyKeystore;
                PlayerSettings.Android.keystoreName = _applyKeystore ? AlNasrBase.KeyStorePath : string.Empty;
                PlayerSettings.Android.keystorePass = _applyKeystore ? AlNasrBase.KeyStorePass : string.Empty;
                PlayerSettings.Android.keyaliasName = _applyKeystore ? AlNasrBase.KeyStoreAlias : string.Empty;
                PlayerSettings.Android.keyaliasPass = _applyKeystore ? AlNasrBase.KeyStorePass : string.Empty;
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            }//if end
            else if(EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS)
            {
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, GameIds.BundleID);
                PlayerSettings.iOS.buildNumber = _buildNumber.ToString();
            }//else if end

            AlNasrBase.MakeAndroidLibraries();
            AlNasrConfig.ConfigureSDKs();
            await Task.Delay(200);
            EditorUtility.RequestScriptReload();
            _canUpdate = true;
        }//UpdateProject() end

#endif

#endregion

    }//class end
    
}//namespace end
