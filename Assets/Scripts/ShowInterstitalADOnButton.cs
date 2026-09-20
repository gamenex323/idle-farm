using UnityEngine.UI;
using UnityEngine;
public class ShowInterstitalADOnButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(()=>AdsManager.Instance.ShowInterstitial());
    }
}
