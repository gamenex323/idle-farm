using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    
public class WorkerHiringManager : MonoBehaviour
{
    [SerializeField] private List<ShelverWrapper> shelverWrapper = new List<ShelverWrapper>();

    [SerializeField] private Button hiringButton;
    [SerializeField] private Text priceText;

    [SerializeField] private Button adButton;

    [SerializeField] private Button gemButton;
    [SerializeField] private Text gemButtonText;


    [SerializeField] private List<GameObject> unlockList = new List<GameObject>();
    [SerializeField] private List<GameObject> activeList = new List<GameObject>();

    private void OnEnable()
    {
        IdleChefEventController.onCashChange += UpdateButtons;
        IdleChefEventController.onGemsChange += UpdateButtons;
    }

    private void OnDisable()
    {
        IdleChefEventController.onCashChange -= UpdateButtons;
        IdleChefEventController.onGemsChange -= UpdateButtons;
    }


    private void Start()
    {
        hiringButton.onClick.AddListener(Hire);
        gemButton.onClick.AddListener(HireWithGems);
        adButton.onClick.AddListener(HireWithAd);
        
        UpdateButtons();
    }

    
    void Hire()
    {
        var shelver = shelverWrapper[GetHiring()];
        if (EconomyManager.Instance.PlayerHasCash(shelver.price))
        {
            SaveHiring();
            shelver.shelver.SetActive(true);
            EconomyManager.Instance.RemoveCash(shelver.price);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
            GameProgressTrackingEvents.Instance.HireWorker("Cash");
        }
        else
        {
            IdleChefEventController.PlayAlarm?.Invoke("No Enough Cash!");
        }
    }

    void HireWithGems()
    {
        var shelver = shelverWrapper[GetHiring()];
        if (EconomyManager.Instance.PlayerHasGems(shelver.gems))
        {
            SaveHiring();
            shelver.shelver.SetActive(true);
            EconomyManager.Instance.RemoveGems(shelver.gems);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
            GameProgressTrackingEvents.Instance.HireWorker("Gems");
        }
    }

    public void HireWithAd()
    {
        // GameAdsManager.Instance.LoadRewardedAd(() =>
        // {
        //     var shelver = shelverWrapper[GetHiring()];
        //     SaveHiring();
        //     shelver.shelver.SetActive(true);
        //     UpdateButtons();
        //     IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
        //     GameProgressionEvent.Instance.HireWorker("Ad");
        // });
    }

    void UpdateButtons()
    {
        int hiringNumber = GetHiring();
        
        if (hiringNumber >= shelverWrapper.Count)
        {
            priceText.text = "Max";
            hiringButton.interactable = false;
            gemButtonText.text = "Max";
            gemButton.interactable = false;
            adButton.interactable = false;
        }
        else
        {
            priceText.text = shelverWrapper[hiringNumber].price == 0 ? "Free" : shelverWrapper[hiringNumber].price.ToString("F0");
            gemButtonText.text = shelverWrapper[hiringNumber].gems.ToString();
            
            if (EconomyManager.Instance.PlayerHasCash(shelverWrapper[hiringNumber].price))
            {
                hiringButton.interactable = true;
            }
            else
            {
                //hiringButton.interactable = false;
            }
            
            if (EconomyManager.Instance.PlayerHasGems(shelverWrapper[hiringNumber].gems))
            {
                gemButton.interactable = true;
            }
            else
            {
                gemButton.interactable = false;
            }
        }
        
        if (hiringNumber > 0)
        {
            for (int i = 0; i < hiringNumber; i++)
            {
                shelverWrapper[i].shelver.SetActive(true);
            }

            foreach (var go in unlockList)
            {
                go.SetActive(false);
            }
            foreach (var go in activeList)
            {
                go.SetActive(true);
            }
        }
    }
    
    
    void SaveHiring()
    {
        IdleChefGameData.SetInt("HiredShelvers", GetHiring() + 1);
    }

    int GetHiring()
    {
        return IdleChefGameData.GetInt("HiredShelvers");
    }

    
    
}

[Serializable]
public class ShelverWrapper
{
    public float price;
    public int gems;
    public GameObject shelver;
}


}