using IdleChef;
using System;
using UnityEngine;
using DG.Tweening;

namespace IdleChef
{


public static class TweensPlayer
{
    public static void PlayTween(this Transform t,IdleChefStoreSettings.TweenType tweenType, Vector3 spawnPosition, Vector3 targetPosition, Action successCallBack= null, float jumpPower = 1.5f, float delay = 0, float scaleValue = 1)
    {
        t.position = spawnPosition;
        
        switch (tweenType)
        {
            
            case IdleChefStoreSettings.TweenType.Scale:
                var scale = t.localScale;
                t.localScale = Vector3.zero;
                t.DOScale(scale, IdleChefStoreSettings.Instance.tweenSpeed).SetDelay(delay).SetEase(Ease.OutBack);
                successCallBack?.Invoke();
                break;
            case IdleChefStoreSettings.TweenType.Jump:
                t.DOJump(targetPosition, jumpPower, 1, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.Linear).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        t.DOScale(scaleValue * 1.2f, .15f).SetEase(Ease.Linear).OnComplete(
                            () =>
                            {
                                t.DOScale(scaleValue, .15f).SetEase(Ease.Linear);
                            });
                    });
                break;
            case IdleChefStoreSettings.TweenType.Move:
                t.DOMove(targetPosition, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.Linear).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        t.DOScale(scaleValue * 1.2f, .15f).SetEase(Ease.Linear).OnComplete(
                            () =>
                            {
                                t.DOScale(scaleValue, .15f).SetEase(Ease.Linear);
                            });
                    });
                break;
        }
    }
    
    public static void PlayLocalTween(this Transform t,IdleChefStoreSettings.TweenType tweenType, Vector3 spawnPosition, Vector3 targetPosition, Action successCallBack= null, float jumpPower = 1.5f, float delay = 0, float scaleValue = 1)
    {
        t.position = spawnPosition;
        switch (tweenType)
        {
            case IdleChefStoreSettings.TweenType.Scale:
                var scale = t.localScale;
                t.localScale = Vector3.zero;
                t.DOScale(scale, IdleChefStoreSettings.Instance.tweenSpeed).SetDelay(delay).SetEase(Ease.OutBack);
                successCallBack?.Invoke();
                break;
            case IdleChefStoreSettings.TweenType.Jump:
                t.DOLocalJump(targetPosition, jumpPower, 1, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.Linear).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        t.DOScale(scaleValue * 1.2f, .15f).SetEase(Ease.Linear).OnComplete(
                            () =>
                            {
                                t.DOScale(scaleValue, .15f).SetEase(Ease.Linear);
                            });
                    });
                break;
            case IdleChefStoreSettings.TweenType.Move:
                t.DOLocalMove(targetPosition, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.Linear).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        t.DOScale(scaleValue * 1.2f, .15f).SetEase(Ease.Linear).OnComplete(
                            () =>
                            {
                                t.DOScale(scaleValue, .15f).SetEase(Ease.Linear);
                            });
                    });
                break;
        }
    }

    public static void Move(this Transform t, Vector3 targetPosition, float duration, float delay = 0,Ease ease = Ease.Linear, Action onComplete = null)
    {
        t.DOMove(targetPosition, duration).SetEase(ease).SetDelay(0).OnComplete(() =>
        {
            onComplete?.Invoke();
        });
    }
    
    public static void LocalMove(this Transform t, Vector3 targetPosition, float duration, float delay = 0,Ease ease = Ease.Linear, Action onComplete = null)
    {
        t.DOLocalMove(targetPosition, duration).SetEase(ease).SetDelay(0).OnComplete(() =>
        {
            onComplete?.Invoke();
        });
    }
}

}