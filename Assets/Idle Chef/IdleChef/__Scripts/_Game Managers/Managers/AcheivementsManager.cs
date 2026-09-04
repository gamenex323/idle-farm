using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace IdleChef
{
    public enum RewardType
    {
        Cash, Gems
    }

    public enum AchievementType
    {
        EarnCash, DealCustomers, HireWorker, UnlockFarms,UpgradePlayer, UpgradeWorkerCapacity , UpgradeWorkerSpeed, UnlockKitchens, HireCashier, UpgradeKitchen, LogIn, PlayTime, UsePowerUp, HireHarvesters
    }

    public class AcheivementsManager : MonoBehaviour
    {
        [SerializeField] private AchievementButton achievementButton, dailyAchievementButton;
        
        public List<Acheivements> achievements = new List<Acheivements>();
        public List<Acheivements> dailyAchievements = new List<Acheivements>();

        public List<AchievementButton> achievementButtons = new List<AchievementButton>();
        public List<AchievementButton> dailyAchievementsButtons = new List<AchievementButton>();

        [SerializeField] private GameObject achievementsNotification, dailyAchievementNotification;

        [SerializeField] private GameObject achievementPanel, dailyAchievementPanel;

        private void OnEnable()
        {
            IdleChefEventController.AchievementProgressTracker = null;
            IdleChefEventController.AchievementNotification = null;
            IdleChefEventController.OnAchievementComplete = null;
            
            IdleChefEventController.AchievementNotification += EnableNotification;
            
            if(!AchievementPanelIsEnabled())
                IdleChefEventController.OnAchievementComplete += OnAchievementComplete;
        }

        private void OnDisable()
        {
            IdleChefEventController.AchievementNotification -= EnableNotification;
            
            if(!AchievementPanelIsEnabled())
                IdleChefEventController.OnAchievementComplete -= OnAchievementComplete;
            
            RemoveEvent();
        }


        private void Start()
        {
            achievements.ForEach(x => x.saveAchievementProgress = true);
            
            InitAchievements();
            
            EnableNotification();
        }

        void InitAchievements()
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                var button = Instantiate(achievementButton);
                button.transform.SetParent(achievementButton.transform.parent);
                button.SetMe(achievements[i]);
                button.gameObject.SetActive(true);
                button.transform.localScale = Vector3.one;
                achievementButtons.Add(button);
            }
            for (int i = 0; i < dailyAchievements.Count; i++)
            {
                var button = Instantiate(dailyAchievementButton);
                button.transform.SetParent(dailyAchievementButton.transform.parent);
                button.SetMe(dailyAchievements[i]);
                button.gameObject.SetActive(true);
                button.transform.localScale = Vector3.one;
                dailyAchievementsButtons.Add(button);
            }
            
            AddEvent();
        }
        
        
        
        void EnableNotification()
        {
            achievementsNotification.SetActive(CheckAchievements());
            dailyAchievementNotification.SetActive(CheckDailyAchievements());
        }
        
        bool CheckAchievements()
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].isCompleted && !achievements[i].IsCollected)
                    return true;
            }

            return false;
        }

        bool CheckDailyAchievements()
        {
            for (int i = 0; i < dailyAchievements.Count; i++)
            {
                if (dailyAchievements[i].isCompleted && !dailyAchievements[i].IsCollected)
                    return true;
            }
            
            return false;
        }


        void OnAchievementComplete(bool dailyAchievement)
        {
            if (dailyAchievement)
            {
                achievementPanel.SetActive(true);
            }
            else
            {
                dailyAchievementPanel.SetActive(true);
            }
            
            IdleChefGameData.SetBool("AchievementPanelOpened_",true);
        }

        bool AchievementPanelIsEnabled()
        {
            return IdleChefGameData.GetBool("AchievementPanelOpened_");
        }

        public void AddEvent()
        {
            achievementButtons.ForEach(x => IdleChefEventController.AchievementProgressTracker += x.UpdateProgress);
            dailyAchievementsButtons.ForEach(x => IdleChefEventController.AchievementProgressTracker += x.UpdateProgress);
        }
        
        public void RemoveEvent()
        {
            achievementButtons.ForEach(x => IdleChefEventController.AchievementProgressTracker -= x.UpdateProgress);
            dailyAchievementsButtons.ForEach(x => IdleChefEventController.AchievementProgressTracker -= x.UpdateProgress);
        }

        public void OnChangeScene()
        {
            IdleChefEventController.AchievementNotification -= EnableNotification;
            
            if(!AchievementPanelIsEnabled())
                IdleChefEventController.OnAchievementComplete -= OnAchievementComplete;
            
            RemoveEvent();
        }

    }
    
    
 
    [Serializable]
    public class Acheivements
    {
        public string achievementText;
        public RewardType rewardType;
        public AchievementType achievementType;
        public float totalProgress, currentProgress;
        public int rewardCount;
        public bool isCompleted, saveAchievementProgress;
        public bool IsCollected => IdleChefGameData.GetBool(achievementType+"Achievement_Collected");
    }
    
}
