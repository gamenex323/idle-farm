using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


namespace IdleChef
{ 
    public class GameItemsUnlocker : MonoBehaviour
    {
    [Space(10)] 
    [SerializeField] private IdleChefStoreSettings.TweenType tweenType;

    [Space(10)] [SerializeField] private string priceKey;
    
    [Space(10)] 
    [SerializeField] private string areaId;

    [Space(10)] [SerializeField] private float price, deductionPrice, currentTime;

    [Space(10)] 
    [SerializeField] private bool playerInArea;
    [ShowInInspector] private bool Unlocked => GetUnlockedState()>0;
        public bool IsUnlocked => Unlocked; // [Mart2] used by the mart-2 gate
    
    [Space(10)] 
    [SerializeField] private UnityEvent onAreaUnlock;

    [Space(10)] [SerializeField] private TMP_Text priceText;
    [Space(10)] [SerializeField] private Image fillImage;

    [Space(10)] [SerializeField] private Image icon;
    [Space(10)] [SerializeField] private string iconName;

    private bool loaded;

    [SerializeField] private bool reward;

    [ShowIf("reward")] [SerializeField] private GameEnums.RewardType rewardType;

    [SerializeField] private bool achievementTracker;
    [ShowIf("achievementTracker")] [SerializeField] private AchievementType achievementType;
    
    #region UNITY

    private void OnEnable()
    {
        if (loaded && Unlocked)
        {
            gameObject.SetActive(false);
        }
    }

    void Start()
    {
        UnlockMe();
        SetPriceOnStart();
        SetSpriteOnStart();
        loaded = true;
    }
    
    void Update()
    {
        DeductPlayerCash();
    }

    #endregion

    #region Controls

    void DeductPlayerCash()
    {
        if (playerInArea && EconomyManager.Instance.PlayerHasCash(deductionPrice) && !Unlocked && deductionPrice > 0 && !Input.GetMouseButton(0))
        {
            currentTime += Time.deltaTime;
            if (currentTime >= IdleChefStoreSettings.Instance.cashDropSpeed)
            {
                price -= deductionPrice;
                price = Mathf.Clamp(price, 0, price);
                EconomyManager.Instance.RemoveCash(deductionPrice);
                if (EconomyManager.Instance.GameEconomy > 0 && deductionPrice > EconomyManager.Instance.GameEconomy)
                    deductionPrice = EconomyManager.Instance.GameEconomy;
                var cashItem = PoolingManager.Instance.Spawn(ItemsNames.Cash, MainPlayer.Instance.Position + new Vector3(0,1,0), Quaternion.identity).transform;
                cashItem.gameObject.SetActive(true);
                //cashItem.DOLocalRotate(Vector3.one * -360, StoreInformation.Instance.tweenSpeed, RotateMode.FastBeyond360).SetEase(Ease.Linear);
                SoundsHandler.Instance.PlaySfx("cashcollect");
                cashItem.PlayTween(tweenType, cashItem.position,transform.position, () =>
                {
                    PunchScale();
                    SavePrice();
                    UpdatePriceText();
                    ControlFill();
                    
                    PoolingManager.Instance.DeSpawn(ItemsNames.Cash,cashItem.gameObject);
                    if (price <= 0 && !Unlocked)
                    {
                        SetUnlockedStated();
                        // [FillFix] let the ring finish filling before the area opens
                        if (fillImage) { fillImage.DOKill(); fillImage.fillAmount = 1f; }
                        DOVirtual.DelayedCall(.25f, UnlockMe);
                        GiveReward();

                        if (achievementTracker)
                        {
                            IdleChefEventController.AchievementProgressTracker?.Invoke(achievementType,1);
                        }
                        
                        SoundsHandler.Instance.PlaySfx("unlock");
                        GameProgressTrackingEvents.Instance.LogProgressionEvent(priceKey, DataFileHandler.GetItemPrice(priceKey), EconomyManager.Instance.GameEconomy);
                    }
                });

                currentTime = 0;
            }
        }
    }

    void GiveReward()
    {
        if (reward)
        {
            switch (rewardType)
            {
                case GameEnums.RewardType.Cash:
                    EconomyManager.Instance.AddCash(ABTestConfig.Price(100f));
                    break;
                case GameEnums.RewardType.Gems:
                    EconomyManager.Instance.AddGems(2);
                    break;
            }
        }
    }

    void UpdatePriceText()
    {
        priceText.text = price.ToString("F0");
    }

    void UnlockMe()
    {
        if (Unlocked)
        {
            onAreaUnlock?.Invoke();
            gameObject.SetActive(false);
            ProgressbarController.Instance.AddProgress();
        }
    }

    void SetPriceOnStart()
    {
        if(!Unlocked)
        {
            price = BasePrice(); // [ABTest] AB_UnlockPriceMultiplier (default 1 = current)
            if (GetPrice() > 0)
            {
                // [Economy] a remaining price saved under another cost scale is converted, keeping the part
                // already paid (old saves have no scale = 1, i.e. the previous economy)
                float savedScale = IdleChefGameData.GetFloat(areaId + "PriceScale");
                if (savedScale <= 0) savedScale = 1f;
                price = Mathf.Approximately(savedScale, ABTestConfig.CostScale)
                    ? GetPrice()
                    : Mathf.Min(price, Mathf.Round(GetPrice() * ABTestConfig.CostScale / savedScale));
            }
            UpdatePriceText();
            SavePrice();
            if (fillImage) fillImage.fillAmount = 1 - (price / BasePrice()); // [FillFix] show progress already paid
        }
    }

    void SetSpriteOnStart()
    {
        icon.sprite = InconsHandler.Instance.GetSprite(iconName);
    }

    void PunchScale()
    {
        if (!DOTween.IsTweening(transform))
        {
            transform.DOScale(Vector3.one * 1.2f, .15f).SetEase(Ease.Linear).OnComplete(
                () =>
                {
                    transform.DOScale(Vector3.one, .15f).SetEase(Ease.Linear);
                });
        }
    }

    void ControlFill()
    {
        // [FillFix] smooth fill; the last payment always ends exactly full
        float target = price <= 0 ? 1f : Mathf.Clamp01(1 - (price / BasePrice()));
        fillImage.DOKill();
        fillImage.DOFillAmount(target, .15f);
    }

    // [ABTest] unlock price with the A/B multiplier applied
    float BasePrice()
    {
        return Mathf.Round(DataFileHandler.GetItemPrice(priceKey) * ABTestConfig.UnlockPriceMultiplier);
    }
    
    void SetDeduction()
    {
        deductionPrice = price / 5;
        if (!EconomyManager.Instance.PlayerHasCash(deductionPrice))
        {
            deductionPrice = EconomyManager.Instance.GameEconomy;
        }
    }
    void SetUnlockedStated()
    {
        IdleChefGameData.SetInt(areaId,1);
    }

    int GetUnlockedState()
    {
        return IdleChefGameData.GetInt(areaId);
    }

    void SavePrice()
    {
        IdleChefGameData.SetFloat(areaId+"Price", price);
        IdleChefGameData.SetFloat(areaId+"PriceScale", ABTestConfig.CostScale); // [Economy]
    }

    float GetPrice()
    { 
        return IdleChefGameData.GetFloat(areaId+"Price");
    }

    private void OnValidate()
    {
        gameObject.name = priceKey;
    }

    #endregion

    #region Trigger

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetDeduction();
            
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

    #endregion
}

}