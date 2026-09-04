using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationCallBack : MonoBehaviour
{
    [SerializeField] private UnityEvent onAnimationPlayed;
    
    public void OnAnimationPlayed()
    {
        onAnimationPlayed?.Invoke();
    }
}
