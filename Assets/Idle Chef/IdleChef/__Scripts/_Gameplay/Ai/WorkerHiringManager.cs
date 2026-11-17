using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    
public class WorkerHiringManager : MonoBehaviour
{
    [SerializeField] private List<ShelverWrapper> shelverWrapper = new List<ShelverWrapper>();

    [SerializeField] private Button hiringButton;
    [SerializeField] private Text priceText;

    [SerializeField] private Button adButton;

    [SerializeField] private Button gemButton;
    [SerializeField] private Text gemButtonText;


    [SerializeField] private List<GameObject> unlockList = new List<GameObject>();
    [SerializeField] private List<GameObject> activeList = new List<GameObject>();

    // ---- [TempHire] rewarded "try the next worker" for a few minutes ----
    private GameObject _tempShelver;
    private int _tempIndex = -1;
    private float _tempEnd, _dismissWait;

    public int HiredCount => GetHiring();
    public int MaxWorkers => shelverWrapper.Count;
    public bool IsMaxed => GetHiring() >= shelverWrapper.Count;
    public bool TempHireActive => _tempShelver != null;
    public float TempRemaining => TempHireActive ? Mathf.Max(0, _tempEnd - Time.unscaledTime) : 0;
    public float NextPrice => IsMaxed ? 0 : ABTestConfig.Price(shelverWrapper[GetHiring()].price);
    public int NextGems => IsMaxed ? 0 : shelverWrapper[GetHiring()].gems;
    public Action onStateChanged;

    public bool StartTempHire(float seconds)
    {
        if (IsMaxed) return false;
        if (TempHireActive) { _tempEnd += seconds; onStateChanged?.Invoke(); return true; } // stack time
        var s = shelverWrapper[GetHiring()].shelver;
        if (s.activeSelf) return false;
        _tempIndex = GetHiring();
        _tempShelver = s;
        _tempEnd = Time.unscaledTime + seconds;
        _dismissWait = 0;
        s.SetActive(true);
        TempHireRunner.Run(this);
        GameProgressTrackingEvents.Instance.HireWorker("AdTemp");
        onStateChanged?.Invoke();
        return true;
    }

    // runs from a small always-active helper, because this panel object is disabled while the panel is closed
    public void TickTempHire()
    {
        if (!_tempShelver) return;

        // hired for real in the meantime -> keep the worker
        if (GetHiring() > _tempIndex) { _tempShelver = null; onStateChanged?.Invoke(); return; }

        if (Time.unscaledTime < _tempEnd) return;

        // time is up: send the worker home between jobs (or after 15 s at the latest)
        var worker = _tempShelver.GetComponentInChildren<Worker>(true);
        _dismissWait += Time.unscaledDeltaTime;
        if (worker && !worker.IsIdle && _dismissWait < 15f) return;
        if (worker) worker.ForceRelease();
        _tempShelver.SetActive(false);
        _tempShelver = null;
        IdleChefEventController.PlayAlarm?.Invoke("Trial worker went home. Hire for good!");
        onStateChanged?.Invoke();
    }

    private void OnEnable()
    {
        IdleChefEventController.onCashChange += UpdateButtons;
        IdleChefEventController.onGemsChange += UpdateButtons;
    }

    private void OnDisable()
    {
        IdleChefEventController.onCashChange -= UpdateButtons;
        IdleChefEventController.onGemsChange -= UpdateButtons;
    }


    private void Start()
    {
        hiringButton.onClick.AddListener(Hire);
        gemButton.onClick.AddListener(HireWithGems);
        adButton.onClick.AddListener(HireWithAd);
        
        UpdateButtons();
    }

    
    void Hire()
    {
        var shelver = shelverWrapper[GetHiring()];
        if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(shelver.price)))
        {
            SaveHiring();
            shelver.shelver.SetActive(true);
            EconomyManager.Instance.RemoveCash(ABTestConfig.Price(shelver.price));
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
            GameProgressTrackingEvents.Instance.HireWorker("Cash");
        }
        else
        {
            IdleChefEventController.PlayAlarm?.Invoke("No Enough Cash!");
        }
    }

    void HireWithGems()
    {
        var shelver = shelverWrapper[GetHiring()];
        if (EconomyManager.Instance.PlayerHasGems(shelver.gems))
        {
            SaveHiring();
            shelver.shelver.SetActive(true);
            EconomyManager.Instance.RemoveGems(shelver.gems);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
            GameProgressTrackingEvents.Instance.HireWorker("Gems");
        }
    }

    public void HireWithAd()
    {
        // [AdsFix] Rewarded ad for hiring was commented out, so the ad button did nothing.
        if (GetHiring() >= shelverWrapper.Count) return;

        AdsManager.Instance.ShowRewardAd(_ =>
        {
            var index = GetHiring();
            if (index >= shelverWrapper.Count) return;

            var shelver = shelverWrapper[index];
            SaveHiring();
            shelver.shelver.SetActive(true);
            UpdateButtons();
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
            GameProgressTrackingEvents.Instance.HireWorker("Ad");

            // same as BoosterButton: no interstitial right after a rewarded ad
            InGameInterstitialLoader.Instance?.ResetAdTimer();
            InGameInterstitialLoader.Instance?.CancelLoadInterstitial();
        });

        // Original (old SDK) code kept for reference:
        // GameAdsManager.Instance.LoadRewardedAd(() =>
        // {
        //     var shelver = shelverWrapper[GetHiring()];
        //     SaveHiring();
        //     shelver.shelver.SetActive(true);
        //     UpdateButtons();
        //     IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireWorker,1);
        //     GameProgressionEvent.Instance.HireWorker("Ad");
        // });
    }

    void UpdateButtons()
    {
        onStateChanged?.Invoke();
        int hiringNumber = GetHiring();
        
        if (hiringNumber >= shelverWrapper.Count)
        {
            priceText.text = "Max";
            hiringButton.interactable = false;
            gemButtonText.text = "Max";
            gemButton.interactable = false;
            adButton.interactable = false;
        }
        else
        {
            priceText.text = ABTestConfig.Price(shelverWrapper[hiringNumber].price) == 0 ? "Free" : ABTestConfig.Price(shelverWrapper[hiringNumber].price).ToString("F0");
            gemButtonText.text = shelverWrapper[hiringNumber].gems.ToString();
            
            if (EconomyManager.Instance.PlayerHasCash(ABTestConfig.Price(shelverWrapper[hiringNumber].price)))
            {
                hiringButton.interactable = true;
            }
            else
            {
                //hiringButton.interactable = false;
            }
            
            if (EconomyManager.Instance.PlayerHasGems(shelverWrapper[hiringNumber].gems))
            {
                gemButton.interactable = true;
            }
            else
            {
                gemButton.interactable = false;
            }
        }
        
        if (hiringNumber > 0)
        {
            for (int i = 0; i < hiringNumber; i++)
            {
                shelverWrapper[i].shelver.SetActive(true);
            }

            foreach (var go in unlockList)
            {
                go.SetActive(false);
            }
            foreach (var go in activeList)
            {
                go.SetActive(true);
            }
        }
    }
    
    
    void SaveHiring()
    {
        IdleChefGameData.SetInt("HiredShelvers", GetHiring() + 1);
    }

    int GetHiring()
    {
        return IdleChefGameData.GetInt("HiredShelvers");
    }

    
    
}

// [TempHire] keeps the trial-worker timer running while the hiring panel is closed
public class TempHireRunner : MonoBehaviour
{
    private WorkerHiringManager _m;

    public static void Run(WorkerHiringManager m)
    {
        var r = new GameObject("TempHireRunner").AddComponent<TempHireRunner>();
        r._m = m;
    }

    private void Update()
    {
        if (!_m || !_m.TempHireActive) { Destroy(gameObject); return; }
        _m.TickTempHire();
    }
}

[Serializable]
public class ShelverWrapper
{
    public float price;
    public int gems;
    public GameObject shelver;
}


}