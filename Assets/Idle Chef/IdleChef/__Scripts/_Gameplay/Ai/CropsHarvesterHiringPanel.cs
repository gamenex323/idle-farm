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
    }

    void UpdateButtons()
    {
        cashButton.enabled = EconomyManager.Instance.PlayerHasCash(200f);
    }

    void OnClickButton()
    {
        if (EconomyManager.Instance.PlayerHasCash(200f))
        {
            gameObject.SetActive(false);
            EconomyManager.Instance.RemoveCash(200f);
            IdleChefEventController.OnHarvesterHire?.Invoke(id);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireHarvesters, 1);
        }
    }
}
