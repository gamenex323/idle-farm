using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveAdStatus : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
    // if (Advertisements.Instance.CanShowAds())
    //     {
    //         this.gameObject.SetActive(false);
    //     }//adeel

 
         if (!PlayerPrefs.HasKey("RemoveAds"))
        {
          //  return true;
            this.gameObject.SetActive(false);
        }
        else
        {
            if (PlayerPrefs.GetInt("RemoveAds") == 0)
            {
               // return true;
                this.gameObject.SetActive(false);
            }
        }
        //return false;
        this.gameObject.SetActive(true);   
    }

    // Update is called once per frame
  
}
