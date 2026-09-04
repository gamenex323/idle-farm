using UnityEngine.UI;
using UnityEngine;
using AlNasrReactors.Modules;
public class ShowInterstitalADOnButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(()=>AlNasrAdsManager.Instance.ShowInterstitialAd());
    }
}
