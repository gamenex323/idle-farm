using Firebase.RemoteConfig;
using UnityEngine;

public class InternetConnectivity : MonoBehaviour
{
    public float timeToActive = 10f;
    public GameObject panel;
    private void Update()
    {
        timeToActive -= Time.deltaTime;
        if(!RemoteConfigController.Instance)
            return;
        if(!RemoteConfigController.Instance.internetConnectivity)
            return;
        if(timeToActive > 0)
            return;
        panel.SetActive(Application.internetReachability == NetworkReachability.NotReachable);
    }
}
