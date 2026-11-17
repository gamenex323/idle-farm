#if Admob
using UnityEngine;
using UnityEngine.UI;

public class AdmobNativeAD : MonoBehaviour
{
    [SerializeField] private RawImage adIcon;
    [SerializeField] private RawImage adChoices;
    [SerializeField] private Text adHeadline;
    [SerializeField] private Text adCallToAction;
    [SerializeField] private Text adAdvertiser;
    private AdMobAdsProvider _adsProvider;

#if AdmobNative

    private void OnEnable()
    {
        _adsProvider = AdsManager.Instance.GetComponent<AdMobAdsProvider>();
        
        if (_adsProvider.IsNativeAdLoaded()) return;
        
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_adsProvider.IsNativeAdLoaded()) return;

        var adNative = _adsProvider.GetNativeAdObject();

        var iconTexture = adNative.GetIconTexture ();
        var iconAdChoices = adNative.GetAdChoicesLogoTexture ();
        var headline = adNative.GetHeadlineText ();
        var cta = adNative.GetCallToActionText ();
        var advertiser = adNative.GetAdvertiserText ();
        adIcon.texture = iconTexture;
        adChoices.texture = iconAdChoices;
        adHeadline.text = headline;
        adAdvertiser.text = advertiser;
        adCallToAction.text = cta;

        //register gameObjects
        adNative.RegisterIconImageGameObject (adIcon.gameObject);
        adNative.RegisterAdChoicesLogoGameObject (adChoices.gameObject);
        adNative.RegisterHeadlineTextGameObject (adHeadline.gameObject);
        adNative.RegisterCallToActionGameObject (adCallToAction.gameObject);
        adNative.RegisterAdvertiserTextGameObject (adAdvertiser.gameObject);
        
        //Loading Ad
        _adsProvider.LoadNativeAD();
    }
    
#endif
    
}
#endif