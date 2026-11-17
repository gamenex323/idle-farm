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


        // [Achievements] Long-term goals added on top of the scene list (both marts). Rewards are mostly gems so
        // they do not speed up the cash economy. Skipped if the scene already has an achievement with the same text.
        private static readonly Acheivements[] HardAchievements =
        {
            New("Earn 50000 Cash",            AchievementType.EarnCash,      50000,  RewardType.Gems, 30),
            New("Earn 250000 Cash",           AchievementType.EarnCash,      250000, RewardType.Gems, 75),
            New("Earn 1000000 Cash",          AchievementType.EarnCash,      1000000,RewardType.Gems, 150),
            New("Serve 1000 Customers",       AchievementType.DealCustomers, 1000,   RewardType.Gems, 60),
            New("Serve 2500 Customers",       AchievementType.DealCustomers, 2500,   RewardType.Gems, 120),
            New("Serve 5000 Customers",       AchievementType.DealCustomers, 5000,   RewardType.Gems, 200),
            New("Serve 10000 Customers",      AchievementType.DealCustomers, 10000,  RewardType.Gems, 350),
            New("Use 50 Power Ups",           AchievementType.UsePowerUp,    50,     RewardType.Gems, 60),
            New("Use 150 Power Ups",          AchievementType.UsePowerUp,    150,    RewardType.Gems, 120),
            New("Log in for 14 Days",         AchievementType.LogIn,         14,     RewardType.Gems, 150),
            New("Play for 10 Hours Total",    AchievementType.PlayTime,      36000,  RewardType.Gems, 250),
        };

        private static Acheivements New(string text, AchievementType type, float total, RewardType reward, int count)
        {
            return new Acheivements { achievementText = text, achievementType = type, totalProgress = total, rewardType = reward, rewardCount = count };
        }

        void AddHardAchievements()
        {
            foreach (var a in HardAchievements)
            {
                if (achievements.Exists(x => x.achievementText == a.achievementText)) continue;
                achievements.Add(New(a.achievementText, a.achievementType, a.totalProgress, a.rewardType, a.rewardCount));
            }
        }

        // [Economy] NewGameplay daily tasks: 12 tasks in 3 tiers that take a real day of play. Mostly cash;
        // gems only on the longer ones (max ~10 gems a day + 3 for completing all).
        private static readonly Acheivements[] NewDailies =
        {
            New("Serve 15 Customers",   AchievementType.DealCustomers, 15,   RewardType.Cash, 100),
            New("Earn 1500 Cash",       AchievementType.EarnCash,      1500, RewardType.Cash, 150),
            New("Use 2 Power Ups",      AchievementType.UsePowerUp,    2,    RewardType.Cash, 150),
            New("Play For 10 Minutes",  AchievementType.PlayTime,      600,  RewardType.Cash, 100),
            New("Serve 40 Customers",   AchievementType.DealCustomers, 40,   RewardType.Cash, 250),
            New("Earn 5000 Cash",       AchievementType.EarnCash,      5000, RewardType.Cash, 300),
            New("Use 5 Power Ups",      AchievementType.UsePowerUp,    5,    RewardType.Gems, 1),
            New("Play For 25 Minutes",  AchievementType.PlayTime,      1500, RewardType.Gems, 1),
            New("Serve 100 Customers",  AchievementType.DealCustomers, 100,  RewardType.Gems, 2),
            New("Earn 15000 Cash",      AchievementType.EarnCash,      15000,RewardType.Gems, 2),
            New("Use 10 Power Ups",     AchievementType.UsePowerUp,    10,   RewardType.Gems, 2),
            New("Play For 45 Minutes",  AchievementType.PlayTime,      2700, RewardType.Gems, 2),
        };

        // [Economy] gem rewards of the long-term achievements, much lower so the first 30 minutes give ~15 gems
        private static readonly System.Collections.Generic.Dictionary<string, int> GemRewards = new System.Collections.Generic.Dictionary<string, int>
        {
            {"Earn 5000 Cash", 3}, {"Earn 10000 Cash", 4}, {"Serve 500 Customers", 5}, {"Hire 2 Harvesters", 2},
            {"Upgrade Player 2 Times", 2}, {"Upgrade Workers Capacity 2 Times", 2}, {"Use 20 Power Ups", 3},
            {"Log in for 7 Days", 10}, {"Log in for 30 Days", 30}, {"Earn 50000 Cash", 6}, {"Earn 250000 Cash", 12},
            {"Earn 1000000 Cash", 25}, {"Serve 1000 Customers", 8}, {"Serve 2500 Customers", 12},
            {"Serve 5000 Customers", 18}, {"Serve 10000 Customers", 25}, {"Use 50 Power Ups", 6},
            {"Use 150 Power Ups", 12}, {"Log in for 14 Days", 15}, {"Play for 10 Hours Total", 20},
        };

        void ApplyEconomy()
        {
            ApplyNewGameplay();
            if (!ABTestConfig.LowEconomy) return;
            // [Economy] newLowEconomy: cash rewards and "Earn N Cash" targets follow the smaller cash scale
            foreach (var list in new[] { achievements, dailyAchievements })
                foreach (var a in list)
                {
                    if (a.rewardType == RewardType.Cash) a.rewardCount = ABTestConfig.Price(a.rewardCount);
                    if (a.achievementType == AchievementType.EarnCash)
                    {
                        var old = Mathf.RoundToInt(a.totalProgress);
                        a.totalProgress = ABTestConfig.Income(a.totalProgress); // earned by selling
                        a.achievementText = a.achievementText.Replace(old.ToString(), Mathf.RoundToInt(a.totalProgress).ToString());
                    }
                }
        }

        void ApplyNewGameplay()
        {
            if (!ABTestConfig.NewGameplay) return;
            foreach (var a in achievements)
                if (a.rewardType == RewardType.Gems && GemRewards.TryGetValue(a.achievementText, out var g)) a.rewardCount = g;
            dailyAchievements.Clear();
            foreach (var d in NewDailies)
                dailyAchievements.Add(New(d.achievementText, d.achievementType, d.totalProgress, d.rewardType, d.rewardCount));
        }

        private void Start()
        {
            AddHardAchievements();
            ApplyEconomy();
            achievements.ForEach(x => x.saveAchievementProgress = true);

            // [Achievements] each achievement now has its own "collected" flag. Old builds used one flag per
            // achievement TYPE, so collecting "Earn 1000 Cash" also blocked "Earn 5000/10000 Cash". The old flag
            // still counts for the first achievement of each type, so nobody can collect the same reward twice.
            var seen = new HashSet<AchievementType>();
            foreach (var a in achievements) a.legacyCollectKey = seen.Add(a.achievementType);
            dailyAchievements.ForEach(x => x.isDaily = true);
            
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
            // [Gates] with the new flow the "… UNLOCKED" popup opens the panel when it is closed
            if (GameplayTweaks.Active) { IdleChefGameData.SetBool("AchievementPanelOpened_", true); return; }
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

        [NonSerialized] public bool legacyCollectKey, isDaily;

        // [Achievements] per-achievement key (per mart); daily ones reset every day
        string CollectKey => isDaily
            ? "Daily_" + DateTime.Now.ToString("yyyyMMdd") + "_" + achievementText + "_Collected"
            : achievementText + "_Achievement_Collected";

        public bool IsCollected =>
            IdleChefGameData.GetInt(CollectKey) > 0 ||
            (legacyCollectKey && IdleChefGameData.GetBool(achievementType + "Achievement_Collected"));

        public void MarkCollected() => IdleChefGameData.SetInt(CollectKey, 1);
    }
    
}
