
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
                if (currentTime < maxTimeDouble) currentTime += Time.deltaTime;
                if (currentTime >= maxTimeDouble && !interMsg.activeSelf)
                {
                    Invoke(nameof(LoadInterstitial),5f);
                    interMsg.SetActive(true);
                  //  maxTimeDouble = 3;
                  ResetAdTimer();
                }
           // }
        }

        public void ResetAdTimer()
        {
            currentTime = 0;
        }

        public void CancelLoadInterstitial()
        {
            CancelInvoke(nameof(LoadInterstitial));
            interMsg.SetActive(false);
        }
        void LoadInterstitial()
        {
            print("Trying to show interstitial ad");
           //GalyAdsHandler.Instance.Show_InterstitialAd();//adeel
            AdsManager.Instance.ShowInterstitial();
            interMsg.SetActive(false);
           // InGameAdsManager.Instance.LoadInterstitial(InterPlacement.AutoInGame, () =>
           // {
           //     interMsg.SetActive(false);
           // }, () => { interMsg.SetActive(false);});
        }
    }
}


