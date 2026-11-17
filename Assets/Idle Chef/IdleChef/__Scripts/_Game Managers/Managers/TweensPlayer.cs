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
                SmoothFlight(t, scaleValue, delay);
                t.DOJump(targetPosition, jumpPower, 1, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.OutSine).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        // [StackAnim] soft landing squash instead of a linear pop
                        t.localScale = Vector3.one * scaleValue;
                        t.DOPunchScale(new Vector3(.18f, -.14f, .18f) * scaleValue, .25f, 5, .7f);
                    });
                break;
            case IdleChefStoreSettings.TweenType.Move:
                SmoothFlight(t, scaleValue, delay);
                t.DOMove(targetPosition, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.OutCubic).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        // [StackAnim] soft landing squash instead of a linear pop
                        t.localScale = Vector3.one * scaleValue;
                        t.DOPunchScale(new Vector3(.18f, -.14f, .18f) * scaleValue, .25f, 5, .7f);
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
                SmoothFlight(t, scaleValue, delay);
                t.DOLocalJump(targetPosition, jumpPower, 1, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.OutSine).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        // [StackAnim] soft landing squash instead of a linear pop
                        t.localScale = Vector3.one * scaleValue;
                        t.DOPunchScale(new Vector3(.18f, -.14f, .18f) * scaleValue, .25f, 5, .7f);
                    });
                break;
            case IdleChefStoreSettings.TweenType.Move:
                SmoothFlight(t, scaleValue, delay);
                t.DOLocalMove(targetPosition, IdleChefStoreSettings.Instance.tweenSpeed).SetEase(Ease.OutCubic).SetDelay(delay).OnComplete(
                    () =>
                    {
                        successCallBack?.Invoke();
                        
                        // [StackAnim] soft landing squash instead of a linear pop
                        t.localScale = Vector3.one * scaleValue;
                        t.DOPunchScale(new Vector3(.18f, -.14f, .18f) * scaleValue, .25f, 5, .7f);
                    });
                break;
        }
    }

    // [StackAnim] the item grows from a bit smaller to its size while it flies (no popping)
    static void SmoothFlight(Transform t, float scaleValue, float delay)
    {
        t.DOKill();
        t.localScale = Vector3.one * scaleValue * .7f;
        t.DOScale(scaleValue, IdleChefStoreSettings.Instance.tweenSpeed * .8f).SetEase(Ease.OutQuad).SetDelay(delay);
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