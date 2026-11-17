using Sirenix.OdinInspector;
using UnityEngine.UI;

namespace IdleChef
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using IdleChef;
    using UnityEngine;

    public class KitchenUpgradeButton : MonoBehaviour
    {
        [SerializeField] public GameEnums.KitchenUpgradeType upgradeType;


        [ShowIf("@upgradeType == GameEnums.KitchenUpgradeType.Rack")][SerializeField] public GameEnums.RackType rackType;
        [ShowIf("@upgradeType == GameEnums.KitchenUpgradeType.Kitchen")][SerializeField] public GameEnums.KitchenType kitchenType;
        [ShowIf("@upgradeType == GameEnums.KitchenUpgradeType.Dish")][SerializeField] public GameEnums.DishType dishType;
        [ShowIf("@upgradeType == GameEnums.KitchenUpgradeType.Souce")][SerializeField] public GameEnums.SouceType souceType;

        [SerializeField] private List<Upgrade> upgrades = new List<Upgrade>();
        [SerializeField] private Upgrade currentUpgrade;
        
        [SerializeField] private Button button;

        [SerializeField] private Text priceText;
        [SerializeField] private Image upgradeIcon;

        [SerializeField] private Sprite maxIcon;
        
        [SerializeField] private GameObject locked;

        [SerializeField] private Text headingText;

        [SerializeField] private bool consumeAble;

        private void Start()
        {
            if (!consumeAble)
            {
                maxIcon = upgrades[^1].icon;
            }
            
            button.onClick.AddListener(OnClick);
        }

        public void OnUnlock()
        {
            locked.SetActive(false);
            
            if (!consumeAble)
            {
                LoadData();
            }
            else
            {
                upgradeIcon.sprite = maxIcon;
                priceText.text = ABTestConfig.Price(currentUpgrade.price).ToString("F0");
            }
        }
        
        void LoadData()
        {
            int count = GetUpgrade();
            
            if (count >= upgrades.Count)
            {
                priceText.text = "MAX";
                upgradeIcon.sprite = upgrades[^1].icon;
                button.interactable = false;
            }
            else
            {
                currentUpgrade = upgrades[GetUpgrade()];
                priceText.text = ABTestConfig.Price(currentUpgrade.price).ToString("F0");
                upgradeIcon.sprite = currentUpgrade.icon;
            }
        }

        public void OnClick()
        {
            if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(currentUpgrade.price)))
            {
                if (!consumeAble)
                {
                    OnUpgrade();
                    SaveUpgrade();
                    LoadData();
                }
                else
                {
                    IdleChefEventController.AddItemInKitchen?.Invoke(dishType);
                }
                
                EconomyManager.Instance.RemoveCash(ABTestConfig.Price(currentUpgrade.price));
            }
        }

        void SaveUpgrade()
        {
            switch (upgradeType)
            {
                case GameEnums.KitchenUpgradeType.Rack:
                    IdleChefGameData.SetInt(upgradeType.ToString() + rackType.ToString() + "Shop_Upgrade", GetUpgrade() + 1);
                    break;
                case GameEnums.KitchenUpgradeType.Kitchen:
                    IdleChefGameData.SetInt(upgradeType.ToString() + kitchenType.ToString() + "Shop_Upgrade" , GetUpgrade() + 1);
                    break;
                case GameEnums.KitchenUpgradeType.Dish:
                    IdleChefGameData.SetInt(upgradeType.ToString() + dishType.ToString() + "Shop_Upgrade", GetUpgrade() + 1);
                    break;  
                case GameEnums.KitchenUpgradeType.Souce:
                    IdleChefGameData.SetInt(upgradeType.ToString() + souceType.ToString() + "Shop_Upgrade", GetUpgrade() + 1);
                    break;
            }
        }
        
        String UpgradeName()
        {
            switch (upgradeType)
            {
                case GameEnums.KitchenUpgradeType.Rack:
                    return rackType.ToString();
                    break;
                case GameEnums.KitchenUpgradeType.Kitchen:
                    return kitchenType.ToString();
                    break;
                case GameEnums.KitchenUpgradeType.Dish:
                    return dishType.ToString();
                    break;  
                case GameEnums.KitchenUpgradeType.Souce:
                    return souceType.ToString();
                    break;
            }

            return "";
        }

        void OnUpgrade()
        {
            switch (upgradeType)
            {
                case GameEnums.KitchenUpgradeType.Rack:
                    IdleChefEventController.OnUpgradeRack?.Invoke(rackType);
                    break;
                case GameEnums.KitchenUpgradeType.Kitchen:
                    IdleChefEventController.OnUpgradeKitchen?.Invoke(kitchenType);
                    break;
                case GameEnums.KitchenUpgradeType.Dish:
                    IdleChefEventController.OnUpgradeDish?.Invoke(dishType);
                    break;
                case GameEnums.KitchenUpgradeType.Souce:
                    IdleChefEventController.OnSouceUpgrade?.Invoke(souceType);
                    break;
            }
        }


        int GetUpgrade()
        {
            switch (upgradeType)
            {
                case GameEnums.KitchenUpgradeType.Rack:
                    return IdleChefGameData.GetInt(upgradeType.ToString() + rackType.ToString() + "Shop_Upgrade");
                    break;
                case GameEnums.KitchenUpgradeType.Kitchen:
                    return IdleChefGameData.GetInt(upgradeType.ToString() + kitchenType.ToString() + "Shop_Upgrade");
                    break;
                case GameEnums.KitchenUpgradeType.Dish:
                    return IdleChefGameData.GetInt(upgradeType.ToString() + dishType.ToString() + "Shop_Upgrade");
                    break;
                case GameEnums.KitchenUpgradeType.Souce:
                    return IdleChefGameData.GetInt(upgradeType.ToString() + souceType.ToString() + "Shop_Upgrade");
                    break;
            }
            
            return 0;
        }

        private void OnValidate()
        {
            //gameObject.name = upgradeType.ToString() + " " + UpgradeName();
            //headingText.text = UpgradeName();
        }

        bool KitchenUpgrade()
        {
            return upgradeType == GameEnums.KitchenUpgradeType.Kitchen;
        }
        
        bool RackUpgrade()
        {
            return upgradeType == GameEnums.KitchenUpgradeType.Rack;
        }
        
        bool DishUpgrade()
        {
            return upgradeType == GameEnums.KitchenUpgradeType.Dish;
        }
        
    }

    [Serializable]
    public class Upgrade
    {
        public float price;
        public Sprite icon;
    }
}