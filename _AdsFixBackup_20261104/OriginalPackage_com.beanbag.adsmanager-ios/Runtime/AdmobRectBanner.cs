using UnityEngine;

public class AdmobRectBanner : MonoBehaviour
{
#if Admob
    public static AdmobRectBanner Instance;
    
    private void OnEnable()
    {
        Instance = this;
        if (!AdsManager.Instance.CheckIsRemoveAdsBought())
            AdsManager.Instance.ShowRectBanner();
    }

    private void OnDisable()
    {
        if (!AdsManager.Instance.CheckIsRemoveAdsBought())
            AdsManager.Instance.HideRectBanner();
        Instance = null;
    }

    public void ShowRectBanner()
    {
        if (!AdsManager.Instance.CheckIsRemoveAdsBought())
            AdsManager.Instance.ShowRectBanner();
    }

    public void HideRectBanner()
    {
        if (!AdsManager.Instance.CheckIsRemoveAdsBought())
            AdsManager.Instance.HideRectBanner();
    }
#endif
}
