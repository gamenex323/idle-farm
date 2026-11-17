using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class GameCashStack : StackHandler
{
    [SerializeField] private bool initialCash;

    [SerializeField] private float rewardAmount;
    
    [SerializeField] public GameObject cashCounter;

    [SerializeField] private bool playerInArea;

    [SerializeField] private GameObject cashier;

    public float RewardAmount
    {
        get => rewardAmount;
        set => rewardAmount = value;
    }

    private void Start()
    {
        if (initialCash)
        {
            rewardAmount = ABTestConfig.Price(rewardAmount); // [Economy] the free start cash follows the cost scale
            if ( IdleChefGameData.GetInt("OnBoardingCashCollected")>0)
            {
                gameObject.SetActive(false);
                cashCounter.SetActive(true);
            }
            else
            {
                for (int i = 0; i < MaxStackCount; i++)
                {
                    AddStack();
                }
            }
        }
        else if (IdleChefGameData.GetInt("SimpleCashCollected") > 0)
        {
            if(cashier) cashier.SetActive(true);
        }
    }

    private void Update()
    {
        if (playerInArea)
        {
            if (rewardAmount > 0 && !LastChildIsTweening())
            {
                RemoveAllCash();

                MainPlayer.Instance.OnEnterInCashArea(transform.position, rewardAmount, !initialCash); // start cash is not "earned"

                //if (!initialCash) UnlockingSequence.Instance.EnableChoicePanel();

                float eventCash = rewardAmount;
                rewardAmount = 0;

                if (initialCash)
                {
                    gameObject.SetActive(false);
                    cashCounter.SetActive(true);
                    GameProgressTrackingEvents.Instance.LogProgressionEvent("Collect_OnBoarding_Cash", eventCash, eventCash);
                    IdleChefGameData.SetInt("OnBoardingCashCollected", 1);
                }
                else
                {
                    IdleChefOnboarding.Instance.UpdateStep(11);
                    GameProgressTrackingEvents.Instance.LogProgressionEvent("Cash_Collected",
                        EconomyManager.Instance.GameEconomy, EconomyManager.Instance.GameEconomy);
                    IdleChefGameData.SetInt("SimpleCashCollected", 1);
                }
            }
        }
    }
    
    public void AddStackAndReward(Vector3 spawnPos, float reward)
    {
        rewardAmount += reward;
        AddStack(spawnPos);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
        }
    }
}

}