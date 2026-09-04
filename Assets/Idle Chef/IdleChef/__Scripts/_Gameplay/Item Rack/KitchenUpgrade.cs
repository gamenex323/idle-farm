namespace IdleChef
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using IdleChef;
    using UnityEngine;

    public class KitchenUpgrade : MonoBehaviour
    {
        [SerializeField] private Kitchen kitchen;

        [SerializeField] private GameEnums.KitchenType kitchenType;

        [SerializeField] private List<GameObject> stoves = new List<GameObject>();

        [SerializeField] private StoreRack rack;

        private void OnEnable()
        {
            IdleChefEventController.OnUpgradeKitchen += OnUpgrade;
        }


        private void OnDisable()
        {
            IdleChefEventController.OnUpgradeKitchen -= OnUpgrade;
        }

        private void Start()
        {
            EnableStove();
        }

        void OnUpgrade(GameEnums.KitchenType kitchenType)
        {
            if (kitchenType == this.kitchenType)
            {
                SetUpgradeCount();
                EnableStove();
            }
        }

        void EnableStove()
        {
            int count = GetUpgrade() + 1;
            for (int i = 0; i < count; i++)
            {
                stoves[i].SetActive(false);
            }
            
            kitchen.ProductionTime -= .25f * (count - 1);
            var stackCount = rack.MaxStackCount * count;
            rack.SetMaxStack(rack.MaxStackCount * count);
            kitchen.ProductionTime = Mathf.Clamp(kitchen.ProductionTime, .5f, 2);
        }

        void SetUpgradeCount()
        {
            IdleChefGameData.SetInt(kitchenType.ToString() + "Rack_Upgrade", GetUpgrade() + 1);
        }

        int GetUpgrade()
        {
            return IdleChefGameData.GetInt(kitchen.ToString() + "Rack_Upgrade");
        }
    }

}