using System;
using UnityEngine.UI;

namespace IdleChef
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class PowerUpController : MonoBehaviour
    {
        [SerializeField] public float currentTime, maxTime;
        [SerializeField] private int currentPowerUpNumber;
        
        [SerializeField] private List<BoosterButton> powerUps = new List<BoosterButton>();

        [SerializeField] private BoosterButton currentPowerUp;

        private void Start()
        {
            LoadPowerUp();
        }

        private void Update()
        {
            ManagePowerUps();
        }

        void ManagePowerUps()
        {
            if(currentPowerUp.gameObject.activeSelf)
                return;
            
            currentTime += Time.deltaTime;
            if (currentTime >= maxTime)
            {
                LoadPowerUp();
                currentPowerUp.gameObject.SetActive(true);
                currentTime = 0;
            }
        }

        void LoadPowerUp()
        {
            currentPowerUp = powerUps[currentPowerUpNumber % powerUps.Count];
            currentPowerUpNumber++;
        }
        
    }
    
}