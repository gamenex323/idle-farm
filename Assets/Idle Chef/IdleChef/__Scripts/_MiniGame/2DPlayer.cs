using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    public class MiniGamePlayer : MonoBehaviour
    {
        void PlayScaleEffect()
        {
            MiniGameItems.Instance.Score++;
            
            if(DOTween.IsTweening(transform))
                return;

            transform.DOScale(Vector3.one * 1.15f, .15f).SetEase(Ease.Linear).OnComplete(() =>
            {
                transform.DOScale(Vector3.one, .15f).SetEase(Ease.Linear);
            });
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("2DFood"))
            {
                PlayScaleEffect();
            }
        }
    }
    
}