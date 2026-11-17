using UnityEngine;

public class InternetConnectivity : MonoBehaviour
{
    private void Update()
    {
#if FirebaseRemoteConfig
        if (!AdsManager.Instance.internetConnectivityState) return;
        
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            //TODO:Init Ads from adsManager
            
            gameObject.SetActive(false);
        }
#endif
    }
}
