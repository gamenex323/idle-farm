using IdleChef;

using UnityEngine;
using UnityEngine.Rendering;

namespace IdleChef
{


public class AnimationsControlls : MonoBehaviour
{
    [SerializeField] private Animator anim;
    
    public void SetBool(string key, bool state)
    {
        anim.SetBool(key, state);
    }

    public void SetAnimator(Animator anim)
    { 
        this.anim = anim;
    }

    public void SetTrigger(string trigger)
    {
        this.anim.SetTrigger(trigger);
    }
}

}