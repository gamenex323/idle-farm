
using IdleChef;
using UnityEngine;

namespace IdleChef
{
    public class InGameInterstitialLoader : MonoBehaviour
    {
        [SerializeField] private float currentTime;
  [SerializeField]private double maxTimeDouble;
        [SerializeField] private GameObject interMsg;
        bool adShow=false;
        public static InGameInterstitialLoader Instance;

        private void Awake()
        {
            Instance = this;
        }
    
        void Start(){
             ShowBanner();
             adShow = true;
             // if(FirebaseManager.ins.showAds == false)
             // {
             //     print("Remote config disabled the ads");
             //     adShow = false;
             // }
             // else
             // {
             //     adShow = true;
             // }
             maxTimeDouble = RemoteConfigController.Instance.numberOfSecondsToShowAd;
        }
        public void HideBanner()
        {
            //GalyAdsHandler.Instance.Destro_Banner();//adeel
            AdsManager.Instance.HideBanner();
        }
        public void ShowBanner()
        {
           // GalyAdsHandler.Instance.Show_BannerAd();//adeel
           AdsManager.Instance.ShowBanner();
        }
        void Update()
        {
            if(!adShow)
            {
                return;
            }
            if(PlayerPrefs.GetInt("RemoveAds", 0) == 1)
            {
                return;
            } 
            // if (IdleChefOnboarding.Instance.onboardingIsCompleted)
           // {
                // [Tutorial] no interstitial until the first 3 customers have paid at the cash counter
                if (PlayerPrefs.GetInt("NF_CustomersPaid", 0) < 3) { currentTime = 0; return; }
                if (currentTime < maxTimeDouble) currentTime += Time.deltaTime;
                if (currentTime >= maxTimeDouble && !interMsg.activeSelf && !AdBreakBubble.IsShowing)
                {
                    // [NoAdInPanels] never start an ad break while the player has a panel/popup open;
                    // it starts as soon as the panel is closed (interval unchanged)
                    if (UIReskin.AnyPanelOpen())
                    {
                        currentTime = (float)maxTimeDouble - .5f;
                        return;
                    }

                    // [AdsFix] Only start the "AD IN 5" countdown when an interstitial is actually loaded.
                    // Before, the countdown ran and the timer reset even with no ad ready, so that ad slot was lost
                    // and the next try waited a full interval. Now we re-check every second until one is ready.
                    // The remote-config interval itself is unchanged (ads are never shown more often than before).
                    if (AdsManager.Instance == null || !AdsManager.Instance.IsInterstitialReady())
                    {
                        currentTime = (float)maxTimeDouble - 1f;
                        return;
                    }

                    // [AdBreak] Crop to Craft style "Ad break in 5" bubble with a cross that opens the Remove Ads
                    // offer (countdown pauses while the offer is open). Same 5 s, same interval as before.
                    AdBreakBubble.Show(5, LoadInterstitial);
                  //  maxTimeDouble = 3;
                  ResetAdTimer();
                }
           // }
        }

        private bool _offerPending;

        void AfterInterstitial()
        {
            if (!_offerPending) return;
            CancelInvoke(nameof(AfterInterstitial));
            // [Panels] one at a time: the offer waits until the open panel is closed
            if (UIReskin.AnyPanelOpen()) { Invoke(nameof(AfterInterstitial), 1f); return; }
            _offerPending = false;
            if (PlayerPrefs.GetInt("RemoveAds", 0) == 1) return;
            ShowInterstitalADOnButton.SuppressUntil = Time.unscaledTime + 60f; // closing it must not show another ad
            RemoveAdsOffer.OpenShopPage();
        }

        public void ResetAdTimer()
        {
            currentTime = 0;
        }

        public void CancelLoadInterstitial()
        {
            CancelInvoke(nameof(LoadInterstitial));
            interMsg.SetActive(false);
            AdBreakBubble.Cancel();
        }
        void LoadInterstitial()
        {
            if (PlayerPrefs.GetInt("RemoveAds", 0) == 1) return; // bought from the ad-break offer
            print("Trying to show interstitial ad");
           //GalyAdsHandler.Instance.Show_InterstitialAd();//adeel
            AdsManager.Instance.ShowInterstitial(_ => AfterInterstitial(), _ => AfterInterstitial());
            // [NoAdsOffer] count shown interstitials: the Remove Ads HUD button appears after the first one, and the
            // Remove Ads panel opens after every N (Remote Config "removeAdPanel", default 4)
            int shown = PlayerPrefs.GetInt("NF_InterShown", 0) + 1;
            PlayerPrefs.SetInt("NF_InterShown", shown);
            _offerPending = ABTestConfig.RemoveAdPanelEvery > 0 && shown % ABTestConfig.RemoveAdPanelEvery == 0;
            if (_offerPending) Invoke(nameof(AfterInterstitial), 1.5f); // in case the SDK gives no close callback
            interMsg.SetActive(false);
           // InGameAdsManager.Instance.LoadInterstitial(InterPlacement.AutoInGame, () =>
           // {
           //     interMsg.SetActive(false);
           // }, () => { interMsg.SetActive(false);});
        }
    }
}


