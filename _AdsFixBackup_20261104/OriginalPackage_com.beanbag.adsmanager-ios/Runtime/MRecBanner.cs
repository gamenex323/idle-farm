using System;
using UnityEngine;

public class MRecBanner : MonoBehaviour
{
    public enum RectBannerPosition
    {
        TopLeft,
        TopCenter,
        TopRight,
        Centered,
        CenterLeft,
        CenterRight,
        BottomLeft,
        BottomCenter,
        BottomRight
    }
    
    public RectBannerPosition rectBannerPosition = RectBannerPosition.TopCenter;

    public static MRecBanner Instance;

#if Applovin

    private MaxSdkBase.AdViewPosition _position;
    private bool _isMaxInitialized;
    private bool _mRecLoaded;
    
    private void OnEnable()
    {
        Instance = this;
        
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;

        try
        {
            switch (rectBannerPosition)
            {
                case RectBannerPosition.TopCenter:
                    _position=(MaxSdkBase.AdViewPosition.TopCenter);
                    break;
                case RectBannerPosition.BottomCenter:
                    _position=(MaxSdkBase.AdViewPosition.BottomCenter);
                    break;
                case RectBannerPosition.TopLeft:
                    _position=(MaxSdkBase.AdViewPosition.TopLeft);
                    break;
                case RectBannerPosition.TopRight:
                    _position=(MaxSdkBase.AdViewPosition.TopRight);
                    break;
                case RectBannerPosition.BottomLeft:
                    _position=(MaxSdkBase.AdViewPosition.BottomLeft);
                    break;
                case RectBannerPosition.BottomRight:
                    _position=(MaxSdkBase.AdViewPosition.BottomRight);
                    break;
                case RectBannerPosition.Centered:
                    _position=(MaxSdkBase.AdViewPosition.Centered);
                    break;
                case RectBannerPosition.CenterLeft:
                    _position=(MaxSdkBase.AdViewPosition.CenterLeft);
                    break;
                case RectBannerPosition.CenterRight:
                    _position=(MaxSdkBase.AdViewPosition.CenterRight);
                    break;
            }

            MaxSdk.UpdateMRecPosition(AdsManager.Instance.mRecAdUnitId, _position);
            MaxSdk.ShowMRec(AdsManager.Instance.mRecAdUnitId);
        }
        catch (NullReferenceException exception)
        {
            Debug.Log($"Exception : {exception}");
        }
    }

    public void HideMRecBanner()
    {
        MaxSdk.HideMRec(AdsManager.Instance.mRecAdUnitId);
    }

    private void OnDisable()
    {
        Instance = null;
        
        HideMRecBanner();
    }

    public void ShowHideBanner()
    {
        if (AdsManager.Instance.CheckIsRemoveAdsBought()) return;
        
        MaxSdk.ShowMRec(AdsManager.Instance.mRecAdUnitId);
    }

#endif
}
