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
            
            if (myAchievement.IsCollected && myAchievement.saveAchievementProgress)
                Button.interactable = false;
        }

        void GetProgressOnStart()
        {
            if (myAchievement.saveAchievementProgress)
            {
                myAchievement.currentProgress = IdleChefGameData.GetFloat(myAchievement.achievementText+"Achievement");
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
            if (myAchievement.isCompleted)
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
            if(myAchievement.saveAchievementProgress) IdleChefGameData.SetFloat(myAchievement.achievementText+"Achievement", myAchievement.currentProgress);
        }
        
        void IsCollected()
        { 
            IdleChefGameData.SetBool(myAchievement.achievementType+"Achievement_Collected", true);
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
