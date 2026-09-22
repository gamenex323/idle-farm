
using IdleChef;
using UnityEngine;
using UnityEngine.UI;

public class BoosterButton : MonoBehaviour
{
    public GameEnums.Boosters boosterType;
    
    public Button boosterButton;

    public Text timerText;

    public Image fillBar;
    
    private float _currentTime;

    private bool inUse;
    
    [SerializeField] private Image icon;
    [SerializeField] private Sprite iconSprite;

    [SerializeField] private GameObject adIcon;
    
    
    private void Start()
    {
        boosterButton.onClick.AddListener(OnClick);

        icon.sprite = iconSprite;
    }
    
    

    private void OnEnable()
    {
        _currentTime=0;
        timerText.text = boosterType.ToString();
        fillBar.fillAmount = 0;
        adIcon.SetActive(true);
    }
    

    private void Update()
    {
        Manage();
    }

    void Manage()
    {
        if(inUse)
        {
            _currentTime += Time.deltaTime;
            
            fillBar.fillAmount = Mathf.Abs(1 - _currentTime / 60f);
            
            int minutes = Mathf.FloorToInt(Mathf.Abs(_currentTime - 60f) / 60F);
            int seconds = Mathf.FloorToInt(Mathf.Abs(_currentTime - 60f) % 60F);
            timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
            
            if (_currentTime >= 60f)
            {
                OnBoosterComplete();
                gameObject.SetActive(false);
            }
        }
        else
        {
            _currentTime += Time.deltaTime;
            if (_currentTime >= 60f)
            {
                _currentTime = 0;
                gameObject.SetActive(false);
            }
        }
        
    }

    private void OnDisable()
    {
        _currentTime = 0;
        inUse = false;
    }

    public void OnClick()
    {
        if(inUse)
            return;
    //     //InGameAdsManager.Instance.LoadRewardedAd(RewardedPlacement.Booster, EnableBooster);
    //             bool isReady = Advertisements.Instance.IsRewardVideoAvailable();
    //     print("RewardedAd ready : "+isReady);

    //     // if (GData.RemoveAds)
    //     //     return;
    //     // Show it if it's ready
    //     if (isReady)
    //     {
    //         Advertisements.Instance.ShowRewardedVideo(EnableBooster);
    //     }
    //    // EnableBooster();//adeel
            AdsManager.Instance.ShowRewardAd(s=>
            {
                EnableBooster();
            });
    }

    public void EnableBooster()
    {
        InGameInterstitialLoader.Instance.ResetAdTimer();
        InGameInterstitialLoader.Instance.CancelLoadInterstitial();
        

        switch (boosterType)
        {
            case GameEnums.Boosters.Speed:
                IdleChefEventController.OnSpeedBooster?.Invoke();
                break;
            case GameEnums.Boosters.Capacity:
                IdleChefEventController.OnStackBooster?.Invoke();
                break;
        }
        
        adIcon.SetActive(false);
        
        IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UsePowerUp, 1);

        inUse = true;
    }

    public void OnBoosterComplete()
    {
        switch (boosterType)
        {
            case GameEnums.Boosters.Speed:
                IdleChefEventController.OnSpeedBoosterComplete?.Invoke();
                break;
            case GameEnums.Boosters.Capacity:
                IdleChefEventController.OnStackBoosterComplete?.Invoke();
                break;
        }
    }
}
