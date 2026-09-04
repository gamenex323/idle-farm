

using System;
using UnityEngine;
using Sirenix.OdinInspector;

namespace AlNasrReactors.Data
{
    internal enum Platform
    {
        Android,
        iOS
    }//enum end

    [Serializable]
    internal sealed class GameIDs
    {
        //===================================================
        // FIELDS
        //===================================================
        [Title("Project")]
        [LabelWidth(100)]
        [SerializeField] string _gameName;

        [LabelWidth(100)]
        [SerializeField] string _bundleID;

        [Title("Ad Mob")]
        [LabelText("App ID")]
        [LabelWidth(100)]
        [SerializeField] string _admobAppID;

        [LabelText("App Open")]
        [LabelWidth(100)]
        [SerializeField] string _admobAppOpenAdID;

        [LabelText("Banner")]
        [LabelWidth(100)]
        [SerializeField] string _admobBannerAdID;

        [LabelText("Interstitial")]
        [LabelWidth(100)]
        [SerializeField] string _admobInterstitialAdID;

        [LabelText("Rewarded")]
        [LabelWidth(100)]
        [SerializeField] string _admobRewardedAdID;

        [Title("App Lovin")]
        
        [LabelText("App Open")]
        [LabelWidth(100)]
        [SerializeField] string _appOpenAdIDMax;
        
        [LabelText("Banner")]
        [LabelWidth(100)]
        [SerializeField] string _bannerAdID;

        [LabelText("MREC")]
        [LabelWidth(100)]
        [SerializeField] string _mRecAdID;

        [LabelText("Interstitial")]
        [LabelWidth(100)]
        [SerializeField] string _interstitialAdID;

        [LabelText("Rewarded")]
        [LabelWidth(100)]
        [SerializeField] string _rewardedVideoAdID;

        [Title("Game Analytics")]
        [LabelText("Game Key")]
        [LabelWidth(100)]
        [SerializeField] string _GA_GameKey;
        [LabelText("Secret Key")]
        [LabelWidth(100)]
        [SerializeField] string _GA_SecretKey;

        //===================================================
        // PROPERTIES
        //===================================================
        public string GameName              => _gameName;
        public string BundleID              => _bundleID;
        public string AdmobAppID            => _admobAppID;
        public string AdmobAppOpenAdID      => _admobAppOpenAdID;
        public string AdmobBannerAdID       => _admobBannerAdID;
        public string AdmobInterstitialAdID => _admobInterstitialAdID;
        public string AdmobRewardedAdID     => _admobRewardedAdID;
        public string AppOpenAdIDMax        => _appOpenAdIDMax;
        public string BannerAdID            => _bannerAdID;
        public string MRECAdID              => _mRecAdID;
        public string InterstitialAdID      => _interstitialAdID;
        public string RewardedVideoAdID     => _rewardedVideoAdID;
        public string GA_GameKey            => _GA_GameKey;
        public string GA_SecretKey          => _GA_SecretKey;

    } //class end
    
}//namespace end
