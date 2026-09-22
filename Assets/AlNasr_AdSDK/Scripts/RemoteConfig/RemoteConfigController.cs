using System.Linq;
using Firebase.RemoteConfig;
// using Firebase.RemoteConfig;
using UnityEngine;

public class RemoteConfigController : MonoBehaviour
{
    public long numberOfLevelsCompleteToActivateAds = 2;
    public long numberOfLevelsCompleteToShowAds = 2;
    public long numberOfLevelsFailToShowAds = 2;
    public long numberOfHomeButtonToShowAd = 2;
    public long numberOfInterstitialToShowRemoveAds = 2;
    public long timeToSwitchMartButtonActive = 2;
    public long martIndex = 2;
    public long numberOfSecondsToShowAd = 60;
    public bool isTimeBaseAdStrategyActive = false;
    public bool isDirectAdStrategyActive = false;
    public bool internetConnectivity = false;
    
    private const string NumberOfLevelsCompleteToActivateAdsKey = "NumberOfLevelsCompleteToActivateAds";
    private const string NumberOfLevelsCompleteToShowAdKey = "NumberOfLevelsCompleteToShowAd";
    private const string NumberOfLevelsFailToShowAdsKey = "NumberOfLevelsFailToShowAds";
    private const string NumberOfHomeButtonToShowAdKey = "NumberOfHomeButtonToShowAd";
    private const string NumberOfSecondsToShowAdKey = "NumberOfSecondsToShowAd";
    private const string IsTimeBaseAdStrategyActiveKey = "IsTimeBaseAdStrategyActive";
    private const string IsDirectAdStrategyActiveKey = "IsDirectAdStrategyActive";
    private const string NumberOfInterstitialToShowRemoveAdsKey = "RemoveAdsAfterInterstitial";
    private const string TimeToSwitchMartButtonActiveKey = "TimeToSwitchMartButtonActive";
    private const string MartIndexKey = "MartIndex";
    private const string InternetConnectivity = "InternetConnectivity";
    public bool isRemoteConfigValuesFetched = false;
    public static RemoteConfigController Instance;

    private void Awake()
    {
        Instance = this;
        RemoteConfigManager.FirebaseRemoteConfigLoadedEvent += OnRemoteConfigObjectFetched;
    }

    private void OnRemoteConfigObjectFetched(FirebaseRemoteConfig remoteConfigDataObject)
    {
        if(!isRemoteConfigValuesFetched)
            return;
        if (remoteConfigDataObject == null)
        {
            //set the default values
            numberOfLevelsCompleteToActivateAds = 2;
            numberOfLevelsCompleteToShowAds = 2;
            numberOfSecondsToShowAd = 60;
            isTimeBaseAdStrategyActive = false;
            return;
        }
    
        //NumberOfLevelsCompleteToActivateAds
        if (remoteConfigDataObject.Keys.Contains(NumberOfLevelsCompleteToActivateAdsKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfLevelsCompleteToActivateAdsKey).StringValue;
    
            if (int.TryParse(configValueInString, out var numberOfLevelsToActivateAdsAsInt))
            {
                numberOfLevelsCompleteToActivateAds = numberOfLevelsToActivateAdsAsInt;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfLevelsCompleteToActivateAdsKey);
        }
        
        //NumberOfLevelsCompleteToShowAds
        if (remoteConfigDataObject.Keys.Contains(NumberOfLevelsCompleteToShowAdKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfLevelsCompleteToShowAdKey).StringValue;
            if (int.TryParse(configValueInString, out var numberOfLevelsToShowAdsAsInt))
            {
                numberOfLevelsCompleteToShowAds = numberOfLevelsToShowAdsAsInt;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfLevelsCompleteToShowAdKey);
        }
        
        //NumberOfLevelsFailToShowAds
        if (remoteConfigDataObject.Keys.Contains(NumberOfLevelsFailToShowAdsKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfLevelsFailToShowAdsKey).StringValue;
            if (int.TryParse(configValueInString, out var numberOfLevelsFailToShowAdsAsInt))
            {
                numberOfLevelsFailToShowAds = numberOfLevelsFailToShowAdsAsInt;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfLevelsCompleteToShowAdKey);
        }
        
        //NumberOfHomeButtonToShowAd
        if (remoteConfigDataObject.Keys.Contains(NumberOfHomeButtonToShowAdKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfHomeButtonToShowAdKey).StringValue;
            if (int.TryParse(configValueInString, out var numberOfHomeButtonToShowAdAsInt))
            {
                numberOfHomeButtonToShowAd = numberOfHomeButtonToShowAdAsInt;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfLevelsCompleteToShowAdKey);
        }
        
        //NumberOfSecondsToShowAd
        if (remoteConfigDataObject.Keys.Contains(NumberOfSecondsToShowAdKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfSecondsToShowAdKey).StringValue;
            if (int.TryParse(configValueInString, out var numberOfSecondsToShowAdAsInt))
            {
                numberOfSecondsToShowAd = numberOfSecondsToShowAdAsInt;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfSecondsToShowAdKey);
        }
        
        //IsTimeBaseAdStrategyActive
        if (remoteConfigDataObject.Keys.Contains(IsTimeBaseAdStrategyActiveKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(IsTimeBaseAdStrategyActiveKey).StringValue;
            if (bool.TryParse(configValueInString, out var isTimeBaseAdStrategyActiveAsBool))
            {
                isTimeBaseAdStrategyActive = isTimeBaseAdStrategyActiveAsBool;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + IsTimeBaseAdStrategyActiveKey);
        }
        
        //IsDirectAdStrategyActive
        if (remoteConfigDataObject.Keys.Contains(IsDirectAdStrategyActiveKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(IsDirectAdStrategyActiveKey).StringValue;
            if (bool.TryParse(configValueInString, out var isDirectAdStrategyActiveBool))
            {
                isDirectAdStrategyActive = isDirectAdStrategyActiveBool;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + IsDirectAdStrategyActiveKey);
        }        
        
        if (remoteConfigDataObject.Keys.Contains(NumberOfInterstitialToShowRemoveAdsKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(NumberOfInterstitialToShowRemoveAdsKey).StringValue;
            if (long.TryParse(configValueInString, out var value))
            {
                numberOfInterstitialToShowRemoveAds = value;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + NumberOfInterstitialToShowRemoveAdsKey);
        }
        if (remoteConfigDataObject.Keys.Contains(MartIndexKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(MartIndexKey).StringValue;
            if (long.TryParse(configValueInString, out var value))
            {
                martIndex = value;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + MartIndexKey);
        }
        if (remoteConfigDataObject.Keys.Contains(InternetConnectivity))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(InternetConnectivity).StringValue;
            if (bool.TryParse(configValueInString, out var value))
            {
                internetConnectivity = value;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + InternetConnectivity);
        }
        if (remoteConfigDataObject.Keys.Contains(TimeToSwitchMartButtonActiveKey))
        {
            var configValueInString =
                remoteConfigDataObject.GetValue(TimeToSwitchMartButtonActiveKey).StringValue;
            if (long.TryParse(configValueInString, out var value))
            {
                timeToSwitchMartButtonActive = value;
            }
        }
        else
        {
            Debug.Log("Remote config data object does not contain a key: " + TimeToSwitchMartButtonActiveKey);
        }
    }
}
