using System.Collections.Generic;

namespace IdleChef
{
    using System;
    using IdleChef;
    using UnityEngine;

    public class ItemPlacementRackUpgrades : MonoBehaviour
    {
        [SerializeField] private StackHandler stackHandler;

        [SerializeField] List<RackUpgrades> rackUpgrades = new List<RackUpgrades>();

        [SerializeField] private GameEnums.RackType rackType;


        private void OnEnable()
        {
            IdleChefEventController.OnUpgradeRack += OnUpgrade;
        }

        private void OnDisable()
        {
            IdleChefEventController.OnUpgradeRack -= OnUpgrade;
        }

        private void Start()
        {
            EnableRacK();
        }

        void OnUpgrade(GameEnums.RackType rackType)
        {
            if (rackType == this.rackType)
            {
                SetUpgradeCount();
                EnableRacK();
            }
        }

        void EnableRacK()
        {
            int count = GetUpgrade() + 1;
            for (int i = 0; i < count; i++)
            {
                rackUpgrades[i].rack.SetActive(true);
                stackHandler.UpdateRackFormation(rackUpgrades[i].maxStackCount, rackUpgrades[i].columnNumber);
            }
        }

        void SetUpgradeCount()
        {
            IdleChefGameData.SetInt(rackType.ToString() + "Rack_Upgrade", GetUpgrade() + 1);
        }

        int GetUpgrade()
        {
            return IdleChefGameData.GetInt(rackType.ToString() + "Rack_Upgrade");
        }

    }

    [Serializable]
    public class RackUpgrades
    {
        public GameObject rack;
        public int columnNumber;
        public int maxStackCount;
    }
}

