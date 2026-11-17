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
        if (EconomyManager.Instance.PlayerHasCash(speed.price))
        {
            SaveUpgrade("Speed");
            onUpgrade?.Invoke();
            
            PlayerUpgradeAchievementTracking();
            AiSpeedUpgradeAchievementTracking();
            
            EconomyManager.Instance.RemoveCash(speed.price);
        }
    }

    void UpgradeCapacity()
    {
        var capacity = capacityUpgrades[GetUpgrade("Capacity")];
        if (EconomyManager.Instance.PlayerHasCash(capacity.price))
        {
            SaveUpgrade("Capacity");
            onUpgrade?.Invoke();
            PlayerUpgradeAchievementTracking();
            AiCapacityUpgradeAchievementTracking();
            EconomyManager.Instance.RemoveCash(capacity.price);
        }
    }

    void UpgradeSpeedWithAd()
    {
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
            capacityPriceText.text = capacityUpgrades[capacityNumber].price.ToString("F0");
            capacityGemText.text = capacityUpgrades[capacityNumber].gems.ToString();
            if (EconomyManager.Instance.PlayerHasCash(capacityUpgrades[capacityNumber].price))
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
            speedPriceText.text = speedUpgrades[speedNumber].price.ToString("F0");
            speedGemText.text = speedUpgrades[speedNumber].gems.ToString();
            
            if (EconomyManager.Instance.PlayerHasCash(speedUpgrades[speedNumber].price))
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