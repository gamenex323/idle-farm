using System;
using IdleChef;
using UnityEngine;

// [Achievements] Fixed tracking:
//  - LogIn: counted once per calendar day (before: +1 on every app start / scene load, so "Log in for 7 Days" took 7 launches)
//  - PlayTime: reported every 30 s (before: the "% 30 <= 0" check on a float practically never hit, so play-time
//    achievements never moved)
//  Both are sent a moment after start so the achievement buttons have subscribed first.
public class LogInAndPlayTimeTracker : SingletonBase<LogInAndPlayTimeTracker>
{
    private const float ReportEvery = 30f;
    private float _currentPlayTime;
    private float _started;

    private void Start()
    {
        Invoke(nameof(TrackLogIn), 1f);
    }

    void TrackLogIn()
    {
        var today = DateTime.Now.ToString("yyyyMMdd");
        if (IdleChefGameData.GetString("LastLogInDay") == today) return;
        IdleChefGameData.SetString("LastLogInDay", today);
        IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.LogIn, 1);
    }

    private void Update()
    {
        _started += Time.unscaledDeltaTime;
        if (_started < 1f) return;

        _currentPlayTime += Time.unscaledDeltaTime;
        if (_currentPlayTime >= ReportEvery)
        {
            _currentPlayTime -= ReportEvery;
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.PlayTime, ReportEvery);
        }
    }
}
