using System;
using IdleChef;
using UnityEngine;

public class LogInAndPlayTimeTracker : SingletonBase<LogInAndPlayTimeTracker>
{
    private float _currentPlayTime;
    
    private void Start()
    {
        IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.LogIn,1);
    }

    private void Update()
    {
        _currentPlayTime += Time.deltaTime;
        if (_currentPlayTime % 30 <= 0)
        {
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.PlayTime, 30f);
        }
    }
}
