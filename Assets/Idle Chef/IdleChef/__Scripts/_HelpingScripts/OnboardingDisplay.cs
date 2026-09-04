namespace IdleChef
{
    using UnityEngine;

    public class OnboardingDisplay : MonoBehaviour
    {
        [SerializeField] private int onBoardingStepNumber;
        
        private void Start()
        {
            IdleChefOnboarding.Instance.UpdateStep(onBoardingStepNumber);
        }

    }
}