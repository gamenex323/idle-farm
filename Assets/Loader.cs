using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Loader : MonoBehaviour
{
    public GameObject Ads,Att,Gdpr,Bg;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Load());
    }

    // Update is called once per frame
    IEnumerator Load()
    {
        yield return new WaitForSeconds(0.2f);
        Gdpr.SetActive(true);
                yield return new WaitForSeconds(0.2f);

        Att.SetActive(true);
    
                                yield return new WaitForSeconds(0.2f);

       Bg.GetComponent<PrivacyPolicy>().enabled = true;
                           yield return new WaitForSeconds(1.5f);

        Ads.SetActive(true);
    }
}
