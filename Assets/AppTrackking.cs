using UnityEngine;

#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

public class AppTrackking : MonoBehaviour
{
    void Start()
    {
#if UNITY_IOS
        RequestTracking();
#endif
    }

#if UNITY_IOS
    void RequestTracking()
    {
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        // if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        // {
        //     ATTrackingStatusBinding.RequestAuthorizationTracking((newStatus) =>
        //     {
        //         Debug.Log("ATT Status: " + newStatus);
        //     });
        // }
        // else
        // {
        //     Debug.Log("ATT Already Determined: " + status);
        // }
    }
#endif
}