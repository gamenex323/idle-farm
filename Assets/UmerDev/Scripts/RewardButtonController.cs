using AlNasrReactors.Modules;
using UnityEngine;

public class RewardButtonController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        InvokeRepeating(nameof(CheckRewardAdStatus), 0f, 0.5f);
    }

    void OnDisable()
    {
        CancelInvoke(nameof(CheckRewardAdStatus));
    }

    void CheckRewardAdStatus()
    {
        return;
        if(AlNasrAdsManager.Instance.IsRewardedAdReady())
            this.gameObject.SetActive(true);
        else
            this.gameObject.SetActive(false);//adeel
        // if (Advertisements.Instance.IsRewardVideoAvailable())
        //     this.gameObject.SetActive(true);
        // else
        //     this.gameObject.SetActive(false);//adeel
    }
}
