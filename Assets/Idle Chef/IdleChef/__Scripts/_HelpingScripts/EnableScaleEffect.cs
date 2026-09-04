
using IdleChef;
using DG.Tweening;
using UnityEngine;


namespace IdleChef
{

public class EnableScaleEffect : MonoBehaviour
{
    [SerializeField] private Ease ease;

    [SerializeField] private float scaleValue, duration, delay;
    
    void OnEnable()
    {
        scaleValue = transform.localScale.x;
        transform.localScale = Vector3.zero;
        transform.DOScale(scaleValue, duration).SetDelay(delay).SetEase(ease);
    }
    
}

}