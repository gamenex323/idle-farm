using System;
using UnityEngine;

public class AdmobMediationAdsProvider : MonoBehaviour,IAdsProvider
{
    public void Initialize()
    {
        throw new NotImplementedException();
    }

    public bool ShowBannerAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        throw new NotImplementedException();
    }

    public bool ShowInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        throw new NotImplementedException();
    }

    public bool ShowStaticInterstitialAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        throw new NotImplementedException();
    }

    public bool ShowRewardedAd(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null, Action<string> onFailedCallBack = null)
    {
        throw new NotImplementedException();
    }

    public void LoadBannerAD()
    {
        throw new NotImplementedException();
    }

    public void LoadInterstitialAD()
    {
        throw new NotImplementedException();
    }

    public void LoadStaticInterstitialAD()
    {
        throw new NotImplementedException();
    }

    public void LoadRewardedAD()
    {
        throw new NotImplementedException();
    }

    public void LoadAppOpenAD()
    {
        throw new NotImplementedException();
    }

    public bool CheckRewardIsAvailable()
    {
        throw new NotImplementedException();
    }

    public bool CheckInterstitialIsAvailable()
    {
        throw new NotImplementedException();
    }

    public bool CheckStaticInterstitialIsAvailable()
    {
        throw new NotImplementedException();
    }

    public bool CheckBannerIsAvailable()
    {
        throw new NotImplementedException();
    }

    public void HideBanner()
    {
        throw new NotImplementedException();
    }

    public void ShowHideBanner()
    {
        throw new NotImplementedException();
    }

    public void DestroyBanner()
    {
        throw new NotImplementedException();
    }
}
