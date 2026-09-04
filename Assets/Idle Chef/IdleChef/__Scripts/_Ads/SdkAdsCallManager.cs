using UnityEngine;

namespace IdleChef
{
    public class InGameAdsManager : SingletonBase<InGameAdsManager>
    {
        [SerializeField] private GameObject noAdAvailable;

        [SerializeField] private bool disableAds;

      //  public void LoadInterstitial(InterPlacement placement, CallBack successCallBack = null, CallBack failCallBack = null)
      //  {
           /* if (disableAds)
            {
                successCallBack?.Invoke();
            }
            else
            {
                if (HDKManager.Instance.IsInterstitialReady())
                {
                     GalyAdsHandler.Instance.Show_InterstitialAd();
                    //HDKManager.Instance.ShowInterstitialAd(placement, successCallBack, failCallBack);
                }
                else
                {
                    failCallBack?.Invoke();
                }
            }*/
       // }

        // public void LoadRewardedAd(RewardedPlacement placement, CallBack successCallBack, CallBack failCallBack = null)
        // {
        //     if (disableAds)
        //     {
        //         successCallBack?.Invoke();
        //     }
        //     else
        //     {
        //         if (HDKManager.Instance.IsRewardedAdReady())
        //         {
        //             HDKManager.Instance.ShowRewardedVideoAd(placement, successCallBack, failCallBack);
        //         }
        //         else
        //         {
        //             failCallBack?.Invoke();
        //         }
        //     }
        // }
    }
}
