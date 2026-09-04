#if Adjust
using AdjustSdk;
#endif
using UnityEngine;

#if Purchasing
using UnityEngine.Purchasing;
#endif

public class AdjustInAppEvent : MonoBehaviour
{
    [SerializeField] private string eventToken;
    
#if Purchasing
    public void OnPurchaseComplete(Product product)
    {
#if Adjust

        var price = product.metadata.localizedPrice;
        var adjustEvent = new AdjustEvent(eventToken);
        adjustEvent.SetRevenue((double)price, product.metadata.isoCurrencyCode);
        adjustEvent.ProductId = product.definition.storeSpecificId;
        adjustEvent.PurchaseToken = product.transactionID;

#if UNITY_ANDROID
        Adjust.VerifyAndTrackPlayStorePurchase(adjustEvent, verificationResult =>
        {
            Debug.Log("Verification status: " + verificationResult.VerificationStatus);
            Debug.Log("Code: " + verificationResult.Code);
            Debug.Log("Message: " + verificationResult.Message);
        });
#elif UNITY_IOS
        Adjust.VerifyAndTrackAppStorePurchase(adjustEvent, verificationResult =>
        {
            Debug.Log("Verification status: " + verificationResult.VerificationStatus);
            Debug.Log("Code: " + verificationResult.Code);
            Debug.Log("Message: " + verificationResult.Message);
        });
#endif
        
#endif
    }
    
#endif
}
