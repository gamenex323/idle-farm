using System.Collections;
using System.Collections.Generic;
using AlNasrReactors.Modules;
using UnityEngine;

public class PurchaseUIManager : MonoBehaviour
{
    public static PurchaseUIManager ins;
        public GameObject purchaseRestoreSucessfullPanel;
    public GameObject purchaseRestoreFailedPanel;
    public GameObject restorePurchasesBtn,removeAdsBtn;
    public GameObject purchaseSucessfullPanel;
    public GameObject purchaseFailedPanel;
    public GameObject loadingPurchase;

    public GameObject failedToretrievePanel;
    // Start is called before the first frame update
    void Start()
    {
        ins = this;
                StartCoroutine(CheckIOS());

        if(AlNasrAdsManager.Instance.RemoveAd)
        {
            removeAdsBtn.SetActive(false);
        }
    }
      private IEnumerator CheckIOS()
    {
        yield return new WaitForSeconds(0.5f);
        if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
        {
           PurchaseUIManager.ins.restorePurchasesBtn.SetActive(true);
        }
        else
        {
           PurchaseUIManager.ins.restorePurchasesBtn.SetActive(false);
        }
    }
    
}
