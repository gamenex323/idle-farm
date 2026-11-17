using IdleChef;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{


public class CharactersUpgrades : MonoBehaviour
{
    [SerializeField] private List<CapacityUpgrades> capacityUpgrades = new List<CapacityUpgrades>();
    [SerializeField] private List<SpeedUpgrades>  speedUpgrades =  new List<SpeedUpgrades>();

    [SerializeField] private CapacityUpgrades currentCapacity;
    [SerializeField] private SpeedUpgrades currentSpeed;

    [SerializeField] private Button speedUpgradeButton, capacityUpgradeButton;
    [SerializeField] private Text speedPriceText, capacityPriceText;

    [SerializeField] private Button speedUpgradeAdButton, capacityUpgradeAdButton;

    [SerializeField] private Button speedUpgradeGemButton, capacityUpgradeGemButton;
    [SerializeField] private Text speedGemText, capacityGemText;
    

    public Action onUpgrade;

    public enum PlayerType
    {
        MainPlayer, AiPlayer
    }

    public PlayerType playerType;

    public enum UpgradeType
    {
        Speed, Capacity
    }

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
        speedUpgradeButton.onClick.AddListener(UpgradeSpeed);
        capacityUpgradeButton.onClick.AddListener(UpgradeCapacity);
        
        speedUpgradeAdButton.onClick.AddListener(UpgradeSpeedWithAd);
        capacityUpgradeAdButton.onClick.AddListener(UpgradeCapacityWithAd);
        
        speedUpgradeGemButton.onClick.AddListener(UpgradeSpeedWithGems);
        capacityUpgradeGemButton.onClick.AddListener(UpgradeCapacityWithGems);
        
        UpdateButtons();
    }
    
    void UpgradeSpeed()
    {
        var speed = speedUpgrades[GetUpgrade("Speed")];
        if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(speed.price)))
        {
            SaveUpgrade("Speed");
            onUpgrade?.Invoke();
            
            PlayerUpgradeAchievementTracking();
            AiSpeedUpgradeAchievementTracking();
            
            EconomyManager.Instance.RemoveCash(ABTestConfig.Price(speed.price));
        }
    }

    void UpgradeCapacity()
    {
        var capacity = capacityUpgrades[GetUpgrade("Capacity")];
        if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(capacity.price)))
        {
            SaveUpgrade("Capacity");
            onUpgrade?.Invoke();
            PlayerUpgradeAchievementTracking();
            AiCapacityUpgradeAchievementTracking();
            EconomyManager.Instance.RemoveCash(ABTestConfig.Price(capacity.price));
        }
    }

    void UpgradeSpeedWithAd()
    {
        // [AdsFix] Rewarded ad for the speed upgrade was commented out, so the ad button did nothing.
        if (GetUpgrade("Speed") >= speedUpgrades.Count) return;

        AdsManager.Instance.ShowRewardAd(_ =>
        {
            if (GetUpgrade("Speed") >= speedUpgrades.Count) return;
            SaveUpgrade("Speed");
            onUpgrade?.Invoke();
            UpdateButtons();

            // same as BoosterButton: no interstitial right after a rewarded ad
            InGameInterstitialLoader.Instance?.ResetAdTimer();
            InGameInterstitialLoader.Instance?.CancelLoadInterstitial();
        });

       // Original (old SDK) code kept for reference:
       // SdkAdsCallManager.Instance.LoadRewardedAd(() =>
       // {
       //     var speed = speedUpgrades[GetUpgrade("Speed")];
       //     SaveUpgrade("Speed");
       //     onUpgrade?.Invoke();
       //     UpdateButtons();
       // });
    }

    void UpgradeCapacityWithAd()
    {
        // [AdsFix] Rewarded ad for the capacity upgrade was commented out, so the ad button did nothing.
        if (GetUpgrade("Capacity") >= capacityUpgrades.Count) return;

        AdsManager.Instance.ShowRewardAd(_ =>
        {
            if (GetUpgrade("Capacity") >= capacityUpgrades.Count) return;
            SaveUpgrade("Capacity");
            onUpgrade?.Invoke();
            UpdateButtons();

            // same as BoosterButton: no interstitial right after a rewarded ad
            InGameInterstitialLoader.Instance?.ResetAdTimer();
            InGameInterstitialLoader.Instance?.CancelLoadInterstitial();
        });

       // Original (old SDK) code kept for reference:
       // GameAdsManager.Instance.LoadRewardedAd(() =>
       // {
       //     var capacity = capacityUpgrades[GetUpgrade("Capacity")];
       //     SaveUpgrade("Capacity");
       //     onUpgrade?.Invoke();
       //     UpdateButtons();
       // });
    }
    
    void UpgradeSpeedWithGems()
    {
        var speed = speedUpgrades[GetUpgrade("Speed")];
        if (EconomyManager.Instance.PlayerHasGems(speed.gems))
        {
            SaveUpgrade("Speed");
            onUpgrade?.Invoke();
            EconomyManager.Instance.RemoveGems(speed.gems);
        }
    }

    void UpgradeCapacityWithGems()
    {
        var capacity = capacityUpgrades[GetUpgrade("Capacity")];
        if (EconomyManager.Instance.PlayerHasGems(capacity.gems))
        {
            SaveUpgrade("Capacity");
            onUpgrade?.Invoke();
            EconomyManager.Instance.RemoveGems(capacity.gems);
        }
    }

    void SaveUpgrade(string upgrade)
    {
        IdleChefGameData.SetInt(upgrade+playerType, GetUpgrade(upgrade) + 1);
    }

    public int SpeedLevel => GetUpgrade("Speed");        // [Workers] upgrades bought so far
    public int CapacityLevel => GetUpgrade("Capacity");

    int GetUpgrade(string upgrade)
    {
        return IdleChefGameData.GetInt(upgrade + playerType);
    }

    public float GetSpeed()
    {
        if (GetUpgrade("Speed") > 0)
        {
            currentSpeed = speedUpgrades[GetUpgrade("Speed")-1];
            return currentSpeed.speed;
        }

        return 0.0f;
    }

    public int GetCapacity()
    {
        if (GetUpgrade("Capacity") > 0)
        {
            currentCapacity = capacityUpgrades[GetUpgrade("Capacity") -1];
            return currentCapacity.capacity;
        }

        return 0;
    }


    void UpdateButtons()
    {
        int capacityNumber = GetUpgrade("Capacity");
        int speedNumber = GetUpgrade("Speed");
        
        if (capacityNumber >= capacityUpgrades.Count)
        {
            capacityPriceText.text = "Max";
            capacityUpgradeButton.interactable = false;
            capacityGemText.text = "Max";
            capacityUpgradeGemButton.interactable = false;

            //capacityUpgradeAdButton.image.sprite = maxSpriteForVideoButton;
            capacityUpgradeAdButton.interactable = false;
        }
        else
        {
            capacityPriceText.text = ABTestConfig.Price(capacityUpgrades[capacityNumber].price).ToString("F0");
            capacityGemText.text = capacityUpgrades[capacityNumber].gems.ToString();
            if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(capacityUpgrades[capacityNumber].price)))
            {
                capacityUpgradeButton.interactable = true;
            }
            else
            {
                capacityUpgradeButton.interactable = false;
            }
            if (EconomyManager.Instance.PlayerHasGems(capacityUpgrades[capacityNumber].gems))
            {
                capacityUpgradeGemButton.interactable = true;
            }
            else
            {
                capacityUpgradeGemButton.interactable = false;
            }
        }

        if (speedNumber >= speedUpgrades.Count)
        {
            speedPriceText.text = "Max";
            speedUpgradeButton.interactable = false;
            
            speedGemText.text = "Max";
            speedUpgradeGemButton.interactable = false;
            
            //speedUpgradeAdButton.image.sprite = maxSpriteForVideoButton;
            speedUpgradeAdButton.interactable = false;
        }
        else
        {
            speedPriceText.text = ABTestConfig.Price(speedUpgrades[speedNumber].price).ToString("F0");
            speedGemText.text = speedUpgrades[speedNumber].gems.ToString();
            
            if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(speedUpgrades[speedNumber].price)))
            {
                speedUpgradeButton.interactable = true;
            }
            else
            {
                speedUpgradeButton.interactable = false;
            }
            
            if (EconomyManager.Instance.PlayerHasGems(speedUpgrades[speedNumber].gems))
            {
                speedUpgradeGemButton.interactable = true;
            }
            else
            {
                speedUpgradeGemButton.interactable = false;
            }
        }

        if (speedNumber > 0)
        {
            for (int i = 0; i < speedNumber; i++)
            {
               //sspeedUpgrades[i].dot.gameObject.SetActive(true);
            }
        }

        if (capacityNumber > 0)
        {
            for (int i = 0; i < capacityNumber; i++)
            {
                //capacityUpgrades[i].dot.gameObject.SetActive(true);
            }
        }
    }

    public void PlayerUpgradeAchievementTracking()
    {
        if(playerType == PlayerType.MainPlayer) IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UpgradePlayer, 1);
    }

    public void AiSpeedUpgradeAchievementTracking()
    {
        if(playerType == PlayerType.AiPlayer) IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UpgradeWorkerSpeed, 1);
    }
    
    public void AiCapacityUpgradeAchievementTracking()
    {
        if(playerType == PlayerType.AiPlayer) IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UpgradeWorkerCapacity, 1);
    }

}

[Serializable]
public class SpeedUpgrades
{
    public float price;
    public int gems;
    public float speed;
}

[Serializable]
public class CapacityUpgrades
{
    public float price;
    public int gems;
    public int capacity;
}

}