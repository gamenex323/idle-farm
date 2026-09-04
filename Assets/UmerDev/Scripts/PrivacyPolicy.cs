using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class PrivacyPolicy : MonoBehaviour
{
    //public bool IsButton;
    public GameObject titleObj;
    public GameObject loading;
    public string privacyLink;
    public GameObject alertPanel;
    //public GameObject firstLoadingHandler;
    
    private void Awake()
    {
      //  Debug.Log(PlayerPrefs.GetInt("privacyAccepted"));
        //if(!IsButton)
        //{
            if (PlayerPrefs.GetInt("privacyAccepted") > 0)
            {
               titleObj.SetActive(false);
               loading.SetActive(true);
                //firstLoadingHanfdler.SetActive(true);
               // SceneManager.LoadScene(1);
                //StartCoroutine(PlayGameNow());
            }

        //}
    }

    private void Start()
    {
        Time.timeScale = 1;
        //if (!IsButton)
        //{
        /*    AgeValueCheck = (int)_AgeSlider.value;
            AgeText.text = AgeValueCheck.ToString();
            print("AgeValueCheck " + " : " + AgeValueCheck);
            _AgeSlider.onValueChanged.AddListener((v) =>
            {

                AgeText.text = v.ToString();

                AgeValueCheck = (int)v;

            });
        //}*/
    }

    // Start is called before the first frame update
    public void PrivacyAccepted()
    {
   /*    if (_AgeSlider.value < 18)
        {
            alertPanel.SetActive(true);
            return;
        } */
       // alertPanel.SetActive(false);
       // SetGDPR_AgePrefsValue();
        PlayerPrefs.SetInt("privacyAccepted", 1);
        titleObj.SetActive(false);
        loading.SetActive(false);
        loading.SetActive(true);
//        firstLoadingHandler.SetActive(true);

        // StartCoroutine(PlayGameNow());
    }

    public void PrivacyRejected()
    {
        Application.Quit();
    }
   
    public void GoTOPrivacyLink()
    {
        print("Visit Privacy Blog Spot");
        Application.OpenURL(privacyLink);
    }

    //IEnumerator PlayGameNow()
    //{
    //    yield return new WaitForSeconds(1.0f);
    //    SceneManager.LoadScene(1);
    //}




    public Slider _AgeSlider;
    public TextMeshProUGUI AgeText;
    int AgeValueCheck;
    void SetGDPR_AgePrefsValue()
    {
        print("AgeValueCheck " + " : " + AgeValueCheck);
        if (AgeValueCheck > 16)
        {
            PlayerPrefs.SetInt("GDPR", 1);

        }
        else if (AgeValueCheck <= 16)
        {
            PlayerPrefs.SetInt("GDPR", 0);
        }
    }



}
