using System;
using IdleChef;
using UnityEngine;
using UnityEngine.UI;

public class CropsHarvesterHiringPanel : MonoBehaviour
{
    [SerializeField] private Button cashButton;

    [SerializeField] private Text cashText;

    [SerializeField] private float price;

    [SerializeField] private int id;

    private void OnEnable()
    {
        IdleChefEventController.onCashChange += UpdateButtons;
    }

    private void OnDisable()
    {
        IdleChefEventController.onCashChange -= UpdateButtons;
    }

    private void Start()
    {
        cashButton.onClick.AddListener(OnClickButton);
        if (cashText) cashText.text = ABTestConfig.Price(200f).ToString("F0"); // [Economy]
    }

    void UpdateButtons()
    {
        cashButton.enabled = EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(200f));
    }

    void OnClickButton()
    {
        if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(200f)))
        {
            gameObject.SetActive(false);
            EconomyManager.Instance.RemoveCash(ABTestConfig.Price(200f));
            IdleChefEventController.OnHarvesterHire?.Invoke(id);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireHarvesters, 1);
        }
    }
}
