using System;

namespace IdleChef
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    public class AchievementButton : MonoBehaviour
    {
        public Image fillBar;
        public Button Button;

        public Text title, priceText;
        public Text progressText;

        public Image priceIcon;
        
        public List<GameObject> stars = new List<GameObject>();
        
        public Acheivements myAchievement;
        
        private void Start()
        {
            Button.onClick.AddListener(OnClick);
        }


        public void SetMe(Acheivements a)
        {
            myAchievement = a;
            title.text = myAchievement.achievementText;
            progressText.text = myAchievement.currentProgress.ToString("") + " / " + myAchievement.totalProgress.ToString("");
            priceText.text = myAchievement.rewardCount.ToString();
            fillBar.fillAmount = 0;
            
            GetProgressOnStart();
            
            priceIcon.sprite = myAchievement.rewardType == RewardType.Cash
                ? InconsHandler.Instance.GetSprite("cash")
                : InconsHandler.Instance.GetSprite("gems");
            
            if (myAchievement.IsCollected && (myAchievement.saveAchievementProgress || myAchievement.isDaily))
                Button.interactable = false;
        }

        void GetProgressOnStart()
        {
            if (myAchievement.saveAchievementProgress || myAchievement.isDaily)
            {
                myAchievement.currentProgress = IdleChefGameData.GetFloat(ProgressKey);
                myAchievement.currentProgress = Mathf.Clamp(myAchievement.currentProgress, 0, myAchievement.totalProgress);
                SaveProgress();
                progressText.text = myAchievement.currentProgress.ToString("F0") + "/" + myAchievement.totalProgress.ToString("F0");
                fillBar.fillAmount = Mathf.Clamp(myAchievement.currentProgress / myAchievement.totalProgress, 0, 1);
                if (fillBar.fillAmount >= 1 && !myAchievement.isCompleted)
                {
                    myAchievement.isCompleted = true;
                    
                    IdleChefEventController.AchievementNotification?.Invoke();
                }
            }
            
            EnableObjectsBasedOnPercentage();
        }

        public void OnClick()
        {
            if (myAchievement.isCompleted && !myAchievement.IsCollected) // [Achievements] no double collect
            {
                switch (myAchievement.rewardType)
                {
                    case RewardType.Cash:
                        CashTweener.Instance.SpawnCash(transform, null, myAchievement.rewardCount);
                        break;
                    case RewardType.Gems:
                        CashTweener.Instance.SpawnGems(transform, null, myAchievement.rewardCount);
                        break;
                }
                
                IsCollected();
                
                IdleChefEventController.AchievementNotification?.Invoke();
                
                Button.interactable = false;
            }
        }
        
        public void UpdateProgress(AchievementType achievementType, float progress)
        {
            if (achievementType == myAchievement.achievementType)
            {
                myAchievement.currentProgress += progress;
                myAchievement.currentProgress = Mathf.Clamp(myAchievement.currentProgress, 0, myAchievement.totalProgress);
                SaveProgress();
                progressText.text = myAchievement.currentProgress.ToString("F0") + "/" + myAchievement.totalProgress.ToString("F0");
                fillBar.fillAmount = Mathf.Clamp(myAchievement.currentProgress / myAchievement.totalProgress, 0, 1);
                if (fillBar.fillAmount >= 1 && !myAchievement.isCompleted)
                {
                    myAchievement.isCompleted = true;
                    
                    IdleChefEventController.AchievementNotification?.Invoke();
                    IdleChefEventController.OnAchievementComplete?.Invoke(myAchievement.saveAchievementProgress);
                }
            }
            
            EnableObjectsBasedOnPercentage();
        }

        void SaveProgress()
        {
            if (myAchievement.saveAchievementProgress || myAchievement.isDaily) IdleChefGameData.SetFloat(ProgressKey, myAchievement.currentProgress);
        }
        
        // [Daily] daily tasks keep their progress for the day (they used to restart every session)
        string ProgressKey => myAchievement.isDaily
            ? "Daily_" + System.DateTime.Now.ToString("yyyyMMdd") + "_" + myAchievement.achievementText + "_Progress"
            : myAchievement.achievementText + "Achievement";

        void IsCollected()
        { 
            myAchievement.MarkCollected(); // [Achievements] per-achievement flag (was one flag per type)
        }
        
        void EnableObjectsBasedOnPercentage()
        {
            int totalObjects = stars.Count;
            
            int objectsToEnable = Mathf.CeilToInt(totalObjects * fillBar.fillAmount);
            
            for (int i = 0; i < totalObjects; i++)
            {
                stars[i].SetActive(i < objectsToEnable);
            }
        }
        
    }
}
