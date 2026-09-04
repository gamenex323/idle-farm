
using UnityEngine;
using UnityEngine.UI;
using AlNasrReactors;
using AlNasrReactors.Data;
using AlNasrReactors.Modules;
using AlNasrReactors.Base;

public class SceneTest : MonoBehaviour
{
    //===================================================
    // FIELDS
    //===================================================
    [SerializeField] Text _coinText = null;
    [SerializeField] Text _removeAdsPrice = null;
    [SerializeField] Text _buyCoinsPrice = null;
    [SerializeField] GameObject removeAdsBtn;

    //===================================================
    // METHODS
    //===================================================
    private void Start()
    {
        if (AlNasrPrefsHandler.SDKRemoveAd)
            removeAdsBtn.SetActive(false);

        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins"));
        _coinText.text = "Coins : " + PlayerPrefs.GetInt("coins").ToString();   

        _removeAdsPrice.text = AlNasrAdsManager.Instance.GetInAppPrice(0, "$2.99");
        _buyCoinsPrice.text = AlNasrAdsManager.Instance.GetInAppPrice(1, "$9.99");
    }//Start() end

    public void ShowBanner() => AlNasrAdsManager.Instance.ShowBanner();
    public void HideBanner() => AlNasrAdsManager.Instance.HideBanner();

    public void ShowMRec() => AlNasrAdsManager.Instance.ShowMRec();
    public void HideMRec() => AlNasrAdsManager.Instance.HideMRec();

    public void ShowInterstitial() => AlNasrAdsManager.Instance.ShowInterstitialAd(InterPlacement.HomeButton, InterstitialSuccess, InterstitialFailure);
    private void InterstitialSuccess() => AlNasrLogs.ShowMessage("CallBack received after Interstitial Ad successfully viewed!");
    private void InterstitialFailure() => AlNasrLogs.ShowMessage("CallBack received after Interstitial Ad failed to view!");

    public void ShowRewarded() => AlNasrAdsManager.Instance.ShowRewardedVideoAd(RewardedPlacement.ExtraCoin, RewardedSuccess, RewardedFailure);
    private void RewardedSuccess() => AlNasrLogs.ShowMessage("CallBack received after Rewarded Ad successfully viewed!");
    public void RewardedFailure() => AlNasrLogs.ShowMessage("CallBack received after Rewarded Ad failed to view!");

    public void ShowPrivacyPolicy() => AlNasrAdsManager.Instance.ShowPrivacyPolicy();
    public void ShowMaxDebugger() => AlNasrAdsManager.Instance.ShowMaxDebugger();
    public void ShowRateUs() => AlNasrAdsManager.Instance.ShowRateUs();

    public void BuyRemoveAds() => AlNasrAdsManager.Instance.BuyInApp(0, RemoveAdCallback);

    public void BuyCoinsPack() => AlNasrAdsManager.Instance.BuyInApp(1, CoinPackCallback);

    private void RemoveAdCallback()
    {
        AlNasrAdsManager.Instance.RemoveAllAds();
        removeAdsBtn.SetActive(false);
    }//RemoveAdCallback end

    public void RestoreIAP() => AlNasrAdsManager.Instance.RestoreInApp(0, RemoveAdCallback);


    private void CoinPackCallback()
    {
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 50);
        _coinText.text = "Coins : " + PlayerPrefs.GetInt("coins").ToString();
    }//CoinPackCallback end

}//class end    