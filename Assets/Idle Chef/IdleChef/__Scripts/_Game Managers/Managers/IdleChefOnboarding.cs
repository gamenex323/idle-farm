using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace IdleChef
{

public class IdleChefOnboarding : SingletonBase<IdleChefOnboarding>
{
    [SerializeField] private GameObject displayMsg;
    [SerializeField] private TMP_Text onBoardingText;

    [SerializeField] private Transform onBoardingArrow;

    [SerializeField] List<OnBoardingSteps> steps = new List<OnBoardingSteps>();

    [SerializeField] private UnityEvent onOnboardingComplete;

    public bool onboardingIsCompleted;

    public bool noNeedForOnboarding;
    

    private void Start()
    {
        UpdateStep(GetStepCount());

        onboardingIsCompleted = OnboardingIsComplete();
    }

    public void DisplayMsg(string msg)
    {
        if (OnboardingIsComplete())
        {
            DisableOnBoarding();
            onOnboardingComplete?.Invoke();
            return;
        }
        
        onBoardingText.text = msg;
        displayMsg.SetActive(true);
        onBoardingArrow.gameObject.SetActive(true);
    }

    public void DisableOnBoarding()
    {
        displayMsg.SetActive(false);
        onBoardingArrow.gameObject.SetActive(false);
    }

    public void SetArrowPosition(Vector3 pos)
    {
        onBoardingArrow.position = pos;
    }
    
    
    public void OnBoardingState()
    {
        IdleChefGameData.SetInt("OnboardingHasBeenCompleted", 1);
    }

    public bool OnboardingIsComplete()
    {
        return IdleChefGameData.GetInt("OnboardingHasBeenCompleted") > 0;
    }

    void StepCount(int step)
    {
        IdleChefGameData.SetInt("OnBoardingStepsCount", step);
    }

    int GetStepCount()
    {
        return IdleChefGameData.GetInt("OnBoardingStepsCount");
    }
    public void UpdateStep(int stepNumber)
    {
        if(stepNumber < GetStepCount())
            return;
        
        if (stepNumber >= steps.Count || noNeedForOnboarding)
        {
            DisableOnBoarding();
            OnBoardingState();
            StepCount(stepNumber);
            onboardingIsCompleted = true;
            onOnboardingComplete?.Invoke();
            return;
        }
        else
        {
            DisplayMsg(steps[stepNumber].stepDetail);
            SetArrowPosition(steps[stepNumber].arrowPosition.position + new Vector3(0,2,0) + steps[stepNumber].arrowOffset);
            steps[stepNumber].arrowPosition.gameObject.SetActive(true);
            if (steps[stepNumber].panCamera)
            {
                IdleChefEventController.doCameraPan?.Invoke(steps[stepNumber].arrowPosition);
            }
            StepCount(stepNumber);
            
        }
    }
    
    

}

[Serializable]
public class OnBoardingSteps
{
    public int stepId;
    public string stepDetail;
    public Transform arrowPosition;
    public Vector3 arrowOffset;
    public bool panCamera;
}
}