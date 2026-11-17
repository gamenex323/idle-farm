using UnityEngine.UI;
using UnityEngine;
public class ShowInterstitalADOnButton : MonoBehaviour
{
    // [NoAdsOffer] set when the Remove Ads panel is opened right after an interstitial, so closing it does
    // not show a second ad straight away
    public static float SuppressUntil;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (Time.unscaledTime < SuppressUntil) return;
            AdsManager.Instance.ShowInterstitial();
        });
    }
}
