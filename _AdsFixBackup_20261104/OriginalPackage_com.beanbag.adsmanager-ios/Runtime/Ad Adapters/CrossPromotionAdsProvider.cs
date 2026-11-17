using System;
using UnityEngine;

public class CrossPromotionAdsProvider : MonoBehaviour,IAdsProvider
{
    private bool _isInitialized;

    public void Initialize()
    {
        CrossPromotionManager.Instance.Initialize();
    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        return CrossPromotionManager.Instance.ShowCrossPromotionBannerAD();
    }

    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        return CrossPromotionManager.Instance.ShowCrossPromotionInterstitialAD(onCompleteCallBack, onSkippedCallBack,
            onFailedCallBack);
    }

    public bool ShowStaticInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        throw new NotImplementedException();
    }

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        Debug.Log("This is the log from cross promotion reward call.");
        return false;
    }

    public void LoadBannerAD()
    {
        CrossPromotionManager.Instance.ShowCrossPromotionBannerAD();
    }

    public void LoadInterstitialAD()
    {
        
    }

    public void LoadStaticInterstitialAD()
    {
        throw new NotImplementedException();
    }

    public void LoadRewardedAD()
    {
        
    }

    public void LoadAppOpenAD()
    {
        
    }

    public bool CheckRewardIsAvailable()
    {
        return false;
    }

    public bool CheckInterstitialIsAvailable()
    {
        return CrossPromotionManager.Instance.IsCrossPromotionInterstitialIsLoaded();
    }

    public bool CheckStaticInterstitialIsAvailable()
    {
        throw new NotImplementedException();
    }

    public bool CheckBannerIsAvailable()
    {
        return CrossPromotionManager.Instance.IsCrossPromotionBannerIsLoaded();
    }

    public void HideBanner()
    {
        CrossPromotionManager.Instance.HideCrossPromotionBanner();
    }

    public void ShowHideBanner()
    {
        CrossPromotionManager.Instance.ShowCrossPromotionBannerAD();
    }

    public void DestroyBanner()
    {
        CrossPromotionManager.Instance.HideCrossPromotionBanner();
    }
}
