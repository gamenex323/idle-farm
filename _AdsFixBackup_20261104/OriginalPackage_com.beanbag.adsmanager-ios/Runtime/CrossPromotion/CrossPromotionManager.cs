using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public class CrossPromotionManager : MonoBehaviour
{
    //Banner AD Callback
    private Action<string> _onCompleteBannerAdCallBack;
    private Action<string> _onFailedBannerAdCallBack;
    private Action<string> _onSkippedBannerAdCallBack;
    
    //Interstitial AD Callback
    private Action<string> _onCompleteInterstitialAdCallBack;
    private Action<string> _onFailedInterstitialAdCallBack;
    private Action<string> _onSkippedInterstitialAdCallBack;
    
    //Reward AD Callback
    private Action<string> _onCompleteRewardedAdCallBack;
    private Action<string> _onFailedRewardedAdCallBack;
    private Action<string> _onSkippedRewardedAdCallBack;
    
    public GameObject interstitialADGameObject;
    public Image interstitialADImage;
    public Image topBannerADGameObject;
    public Image bottomBannerADGameObject;
    private Image _bannerADGameObject;

    private string _plistLink = string.Empty;
    private string _accountName;

    public static CrossPromotionManager Instance;

    private string _crossPromotionCommonLinkPath;

    public CrossPromotionData crossPromotionData;
    public List<Sprite> interstitialSprites = new List<Sprite>();
    public List<Sprite> bannerSprites = new List<Sprite>();
    public List<string> bannerStoreID = new List<string>();
    public List<string> interstitialStoreID = new List<string>();

    //Interstitial Variable
    private int _interstitialADCounter;
    private int _currentInterstitialADIndex;
    private bool _isCrossPromotionInterstitialReady;

    //Interstitial Banner
    private int _bannerADCounter;
    private int _currentBannerADIndex;
    private bool _isCrossPromotionBannerReady;
    private bool _isCrossPromotionBannerAlreadyShowing;
    private int _loadingTries = 0;


    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void Initialize()
    {
#if CrossPromotion
        //Setting the Banner State
        switch (AdsManager.Instance.bannerPlacement)
        {
            case AdsManager.BannerPlacement.Top:
                _bannerADGameObject = topBannerADGameObject;
                break;
            case AdsManager.BannerPlacement.Bottom:
                _bannerADGameObject = bottomBannerADGameObject;
                break;
        }

        switch (AdsManager.Instance.accountName)
        {
            case AdsManager.Account.GooglePlay:
                switch (AdsManager.Instance.crossPromotionGooglePlay)
                {
                    case AdsManager.CrossPromotionGooglePlay.FidgetToysDev:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/FT3D/Android/CrossPromotion.json";
                        _accountName = $"FTD/{Application.identifier}";
                        break;
                    case AdsManager.CrossPromotionGooglePlay.AntiStressMobileDev:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/AM3D/Android/CrossPromotion.json";
                        _accountName = $"AMD/{Application.identifier}";
                        break;
                    case AdsManager.CrossPromotionGooglePlay.KitchenTales:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/KTD/Android/CrossPromotion.json";
                        _accountName = $"KTD/{Application.identifier}";
                        break;
                }
                break;
            case AdsManager.Account.AppStore:
                switch (AdsManager.Instance.crossPromotionIOS)
                {
                    case AdsManager.CrossPromotionIOS.Account1:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/FT3D/iOS/CrossPromotion.json";
                        _accountName = $"IOS1/{Application.identifier}";
                        break;
                    case AdsManager.CrossPromotionIOS.Account2:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/AM3D/iOS/CrossPromotion.json";
                        _accountName = $"IOS2/{Application.identifier}";
                        break;
                    case AdsManager.CrossPromotionIOS.Account3:
                        _plistLink = "https://vieappsstudio.com/CrossPromotion/KT3D/iOS/CrossPromotion.json";
                        _accountName = $"IOS3/{Application.identifier}";
                        break;
                }
                break;
        }

        //Check and create respective Directory for CrossPromotion
        if (!Directory.Exists($"{Application.persistentDataPath}/CrossPromotionData/{_accountName}"))
        {
            Directory.CreateDirectory($"{Application.persistentDataPath}/CrossPromotionData/{_accountName}");
        }

        if (_plistLink == "")
        {
            Debug.Log("<color=red>CrossPromotion: No Account Selected for CrossPromotion!</color>");
            return;
        }

        //Checking cross promotion data file
        try
        {
            _crossPromotionCommonLinkPath =
                $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/CommonLink.save";
            
            if (!File.Exists(_crossPromotionCommonLinkPath))
            {
                Debug.Log("CrossPromotion: No file found! Loading  from server");
                StartCoroutine(LoadDataFileFromServer());
            }
            else
            {
                Debug.Log("CrossPromotion: File Found! Loading from file");
                LoadDataFileFromLocal();
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
#endif

    }

    #region LoadingDataFiles

    private IEnumerator LoadDataFileFromServer()
    {
        var url = _plistLink;
        Debug.Log("CrossPromotion: Loading Data from server...");
        var webRequest = new UnityWebRequest(url);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        yield return webRequest.SendWebRequest();
        var webRequestString = webRequest.downloadHandler.text;
        try
        {
            if (!string.IsNullOrEmpty(webRequest.error))
            {
                Debug.Log("CrossPromotion: Unable to Load Cross promotion! Check your URL!");
                
                _loadingTries++;
                if (_loadingTries >= 10) yield break; 
                
                StartCoroutine(TryLoadDataFromServer());
                yield break;
            }

            Debug.Log("The Web request string: " + webRequestString);
            
            //Loading and saving Data file from server
            crossPromotionData = JsonConverter(webRequestString);
            Debug.Log("CrossPromotion: Data loaded in object....");

            //Creating and saving to file
            var file = new FileStream(_crossPromotionCommonLinkPath, FileMode.Create);
            var formatter = new BinaryFormatter();
            formatter.Serialize(file, webRequestString);
            file.Close();

            Debug.Log("Cross promotion data loaded from server successfully...");

            //Loading the Interstitial Data
            if (crossPromotionData.interstitialGamesList.interstitialDataList.Count > 0)
            {
                //Interstitial Data found
                //Read and load Interstitial Images
                Debug.Log("CrossPromotion: Interstitial Data found! Loading started..");
                LoadCrossPromotionInterstitialADFromServer();
            }

            // if (AdsManager.Instance.gameBanner == AdsManager.GameBanner.AutoInitialize)
            //     //Loading the Banner Data
            //     if (crossPromotionData.bannerGamesList.bannerDataList.Count > 0)
            //     {
            //
            //         //Banner Data found
            //         //Read and load Banner Images
            //         Debug.Log("CrossPromotion: Banner Data found! Loading started..");
            //         LoadCrossPromotionBannerADFromServer();
            //     }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
    }

    private IEnumerator TryLoadDataFromServer()
    {
        yield return new WaitForSeconds(2);
        StartCoroutine(LoadDataFileFromServer());
    }
    
    private void LoadDataFileFromLocal()
    {
        try
        {
            _crossPromotionCommonLinkPath =
                $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/CommonLink.save";

            var formatter = new BinaryFormatter();
            var file = File.Open(_crossPromotionCommonLinkPath, FileMode.Open);
            try
            {
                var base64String = (string)formatter.Deserialize(file);
                crossPromotionData = JsonConverter(base64String);
                file.Close();

                //Load Data Locally
                LoadingCrossPromotionInterstitialADImageFromLocal();
                LoadingCrossPromotionBannerADImageFromLocal();
            }
            catch
            {
                file.Close();
                Debug.Log("CrossPromotion: <color=Red>Error while opening CommonLink.plist file locally!</color>");
                StartCoroutine(LoadDataFileFromServer());
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
    }

    #endregion
    
    #region Interstitial

    #region LoadingFromServer

    private void LoadCrossPromotionInterstitialADFromServer()
    {
        StartCoroutine(LoadingCrossPromotionInterstitialADImageFromServer());
    }

    private IEnumerator LoadingCrossPromotionInterstitialADImageFromServer()
    {
        if (_interstitialADCounter >= crossPromotionData.interstitialGamesList.interstitialDataList.Count)
        {
            Debug.Log("CrossPromotion: All Interstitial AD Images Loaded From Server!");
            _isCrossPromotionInterstitialReady = true;
            yield break;
        }

        var storeID = crossPromotionData.interstitialGamesList.interstitialDataList[_interstitialADCounter]
            .bundleID;


        if (IsAppInstalled(storeID) || storeID == Application.identifier)
        {
            _interstitialADCounter++;
            LoadCrossPromotionInterstitialADFromServer();
        }
        else
        {
            var crossPromotionInterstitialImagePath =
                $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/Interstitial{_interstitialADCounter}.png";

            Debug.Log("CrossPromotion: Reading Interstitial AD Image from Server...");
            var interstitialAdImageUrl = Screen.orientation == ScreenOrientation.Portrait
                ? crossPromotionData.interstitialGamesList.interstitialDataList[_interstitialADCounter]
                    .portraitImagePath
                : crossPromotionData.interstitialGamesList.interstitialDataList[_interstitialADCounter]
                    .landscapeImagePath;
            
            using var unityWebRequest = UnityWebRequestTexture.GetTexture(interstitialAdImageUrl);
            yield return unityWebRequest.SendWebRequest();

            if (unityWebRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("CrossPromotion: Unable to load Interstitial image from server!");
                StartCoroutine(LoadingCrossPromotionInterstitialADImageFromServer());
                yield break;
            }

            // Get downloaded asset bundle
            var texture = DownloadHandlerTexture.GetContent(unityWebRequest);


            var interstitialSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
            try
            {
                //Create Image file 
                var textureBytes = texture.EncodeToPNG();
                File.WriteAllBytes(crossPromotionInterstitialImagePath, textureBytes);
                interstitialStoreID.Add(crossPromotionData.interstitialGamesList
                    .interstitialDataList[_interstitialADCounter].bundleID);
                interstitialSprites.Add(interstitialSprite);
                Debug.Log($"Image {_interstitialADCounter} Loaded Successfully.");
                _interstitialADCounter++;
                LoadCrossPromotionInterstitialADFromServer();
            }
            catch (Exception exception)
            {
                Debug.Log($"Exception : {exception.Message}");
            }
        }
    }

    #endregion


    #region LoadingFromLocal

    private void LoadingCrossPromotionInterstitialADImageFromLocal()
    {
        try
        {
            if (_interstitialADCounter >= crossPromotionData.interstitialGamesList.interstitialDataList.Count)
            {
                Debug.Log("CrossPromotion: All Interstitial AD Images Loaded From Local!");
                _isCrossPromotionInterstitialReady = true;
                return;
            }

            var url = crossPromotionData.interstitialGamesList.interstitialDataList[_interstitialADCounter]
                .portraitImagePath;

            if (IsAppInstalled(url) || url == Application.identifier)
            {
                _interstitialADCounter++;
                LoadingCrossPromotionInterstitialADImageFromLocal();
            }
            else
            {
                var crossPromotionInterstitialImagePath =
                    $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/Interstitial{_interstitialADCounter}.png";

                Debug.Log("CrossPromotion: Reading Interstitial AD Image from local...");
                var texture = new Texture2D(1, 1);

                //Create Image file 
                var bytes = File.ReadAllBytes(crossPromotionInterstitialImagePath);
                texture.LoadImage(bytes);
                texture.Apply();

                var interstitialSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f));
               
                interstitialStoreID.Add(crossPromotionData.interstitialGamesList
                    .interstitialDataList[_interstitialADCounter].bundleID);
                interstitialSprites.Add(interstitialSprite);

                Debug.Log($"CrossPromotion: Interstitial Image {_interstitialADCounter} Loaded Successfully.");
                _interstitialADCounter++;
                LoadingCrossPromotionInterstitialADImageFromLocal();
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
    }

    #endregion

    public bool ShowCrossPromotionInterstitialAD(Action<string> onCompleteCallBack = null, Action<string> onSkippedCallBack = null,
        Action<string> onFailedCallBack = null)
    {
        try
        {
            if (!_isCrossPromotionInterstitialReady)
            {
                Debug.Log("CrossPromotion: CrossPromotion Interstitial is not ready yet!");
                return false;
            }

            _onCompleteInterstitialAdCallBack = onCompleteCallBack;
            _onSkippedInterstitialAdCallBack = onSkippedCallBack;
            _onFailedInterstitialAdCallBack = onFailedCallBack;

            //Disabling All Game Sounds
            var allObjectWithSound = FindObjectsOfType<AudioSource>();
            foreach (var item in allObjectWithSound)
            {
                item.GetComponent<AudioSource>().volume = 0;
            }

            _currentInterstitialADIndex = Random.Range(0, interstitialSprites.Count);
            interstitialADGameObject.SetActive(true);
            interstitialADImage.GetComponent<Image>().overrideSprite =
                interstitialSprites[_currentInterstitialADIndex];
            interstitialADImage.GetComponent<Image>().preserveAspect = true;
            
            //Hide the banner of the game.
            AdsManager.Instance.HideBanner();
            return true;
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
            return false;
        }
    }

    public void OnCrossPromotionInterstitialADClicked()
    {
        try
        {
            //Disabling All Game Sounds
            var allObjectWithSound = FindObjectsOfType<AudioSource>();
            foreach (var item in allObjectWithSound)
            {
                item.GetComponent<AudioSource>().volume = 1;
            }
            
            var interstitialLink = interstitialStoreID[_currentInterstitialADIndex];
#if UNITY_ANDROID
            Application.OpenURL($"market://details?id={interstitialLink}");
#elif UNITY_IOS
        Application.OpenURL($"itms-apps://itunes.apple.com/app/{interstitialLink}");
#endif
            _onCompleteInterstitialAdCallBack?.Invoke("Cross-promotion Interstitial");
            
            _onCompleteInterstitialAdCallBack = null;
            _onSkippedInterstitialAdCallBack = null;
            _onFailedInterstitialAdCallBack = null;
            
            interstitialADGameObject.SetActive(false);
            _isCrossPromotionBannerAlreadyShowing = false;

            if (AdsManager.Instance.CheckBannerIsAvailable(AdsManager.Instance.GetComponent<CrossPromotionAdsProvider>()))
                AdsManager.Instance.ShowBanner();
            
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
    }

    public void OnCrossPromotionInterstitialADClosed()
    {
        try
        {
            _onCompleteInterstitialAdCallBack?.Invoke("Cross-promotion Interstitial");
            
            _onCompleteInterstitialAdCallBack = null;
            _onSkippedInterstitialAdCallBack = null;
            _onFailedInterstitialAdCallBack = null;
            
            var allObjectWithSound = FindObjectsOfType<AudioSource>();
            foreach (var item in allObjectWithSound)
            {
                item.GetComponent<AudioSource>().volume = 1;
            }

            interstitialADGameObject.gameObject.SetActive(false);
            _isCrossPromotionBannerAlreadyShowing = false;
            Debug.Log("CrossPromotion: Closing interstitial AD CP");

            if (AdsManager.Instance.CheckBannerIsAvailable(AdsManager.Instance.GetComponent<CrossPromotionAdsProvider>()))
            {
                Debug.Log("Showing already loaded banner");
                AdsManager.Instance.ShowBanner();
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
        }
    }

    public bool IsCrossPromotionInterstitialIsLoaded()
    {
        return _isCrossPromotionInterstitialReady;
    }

    #endregion

    #region Banner

    #region LoadingFromServer

    private void LoadCrossPromotionBannerADFromServer()
    {
        StartCoroutine(LoadingCrossPromotionBannerADImageFromServer());
    }

    private IEnumerator LoadingCrossPromotionBannerADImageFromServer()
    {
        if (_bannerADCounter >= crossPromotionData.bannerGamesList.bannerDataList.Count)
        {
            Debug.Log("CrossPromotion: All Banner AD Images Loaded From Server!");
            _isCrossPromotionBannerReady = true;
            
            //Check if other network banner is already loaded!
            if (AdsManager.Instance.CheckBannerIsAvailable(
                    AdsManager.Instance.GetComponent<CrossPromotionAdsProvider>()))
            {
                Debug.Log("CrossPromotion: Banner from other network is already loaded...");
                yield break;
            }
            
            //Showing Cross-promotion Banner
            ShowCrossPromotionBannerAD();
            yield break;
        }

        var storeID = crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter]
            .bundleID;

        if (IsAppInstalled(storeID) || storeID == Application.identifier)
        {
            _bannerADCounter++;
            LoadCrossPromotionBannerADFromServer();
        }
        else
        {
            var crossPromotionBannerImagePath =
                $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/Banner{_bannerADCounter}.png";

            Debug.Log("CrossPromotion: Reading Banner AD Image from Server...");

            var bannerAdImageUrl = Screen.orientation == ScreenOrientation.Portrait
                ? crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter]
                    .portraitImagePath
                : crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter]
                    .landscapeImagePath;
            
            using var unityWebRequest = UnityWebRequestTexture.GetTexture(bannerAdImageUrl);
            yield return unityWebRequest.SendWebRequest();

            if (unityWebRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("CrossPromotion: Unable to load banner image from server!");
                StartCoroutine(LoadingCrossPromotionBannerADImageFromServer());
                yield break;
            }

            // Get downloaded asset bundle
            var texture = DownloadHandlerTexture.GetContent(unityWebRequest);


            var bannerSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
            try
            {
                //Create Image file 
                var textureBytes = texture.EncodeToPNG();
                File.WriteAllBytes(crossPromotionBannerImagePath, textureBytes);
                bannerStoreID.Add(crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter].bundleID);
                bannerSprites.Add(bannerSprite);
                Debug.Log($"CrossPromotion: Banner Image {_bannerADCounter} Loaded Successfully.");
                _bannerADCounter++;
                LoadCrossPromotionBannerADFromServer();
            }
            catch (Exception exception)
            {
                Debug.Log($"Exception : {exception.Message}");
            }
        }

    }

    #endregion

    #region LoadingFromLocal

    private void LoadingCrossPromotionBannerADImageFromLocal()
    {
        try
        {
            if (_bannerADCounter >= crossPromotionData.bannerGamesList.bannerDataList.Count)
            {
                Debug.Log("CrossPromotion: All Banner AD Images Loaded From Local!");
                _isCrossPromotionBannerReady = true;
                
                //Check if other network banner is already loaded!
                if (AdsManager.Instance.CheckBannerIsAvailable(
                        AdsManager.Instance.GetComponent<CrossPromotionAdsProvider>()))
                {
                    Debug.Log("CrossPromotion: Banner from other network is already loaded...");
                    return;
                }

                //Showing Cross-promotion Banner
                ShowCrossPromotionBannerAD();
                return;
            }

            var url = crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter]
                .portraitImagePath;

            if (IsAppInstalled(url) || url == Application.identifier)
            {
                _bannerADCounter++;
                LoadingCrossPromotionBannerADImageFromLocal();
            }
            else
            {
                var crossPromotionBannerImagePath =
                    $"{Application.persistentDataPath}/CrossPromotionData/{_accountName}/Banner{_bannerADCounter}.png";

                Debug.Log("CrossPromotion: Reading banner AD Image from local...");
                var texture = new Texture2D(1, 1);

                //Create Image file 
                var bytes = File.ReadAllBytes(crossPromotionBannerImagePath);
                texture.LoadImage(bytes);
                texture.Apply();

                var bannerSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f));
                bannerStoreID.Add(crossPromotionData.bannerGamesList.bannerDataList[_bannerADCounter].bundleID);
                bannerSprites.Add(bannerSprite);

                Debug.Log($"CrossPromotion: Banner Image {_bannerADCounter} Loaded Successfully.");
                _bannerADCounter++;
                LoadingCrossPromotionBannerADImageFromLocal();
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
            throw;
        }
    }

    #endregion

    public bool ShowCrossPromotionBannerAD()
    {
        try
        {
            if (_isCrossPromotionBannerReady && !_isCrossPromotionBannerAlreadyShowing)
            {
                RefreshCrossPromotionBannerAD();
                // InvokeRepeating(nameof(RefreshCrossPromotionBannerAD), 0.1f,
                //     crossPromotionData.bannerGamesList.bannerRefreshTime);
                return true;
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
            return false;
        }

        return false;
    }

    private void RefreshCrossPromotionBannerAD()
    {
        try
        {
            if (AdsManager.Instance.CheckBannerIsAvailable(
                    AdsManager.Instance.GetComponent<CrossPromotionAdsProvider>()))
            {
                HideCrossPromotionBanner();
                return;
            }

            if (_isCrossPromotionBannerReady)
            {
                _bannerADGameObject.gameObject.SetActive(false);
                _currentBannerADIndex = Random.Range(0, bannerSprites.Count);
                var bannerImage = bannerSprites[_currentBannerADIndex];
                _bannerADGameObject.GetComponent<Image>().sprite = bannerImage;
                _bannerADGameObject.gameObject.SetActive(true);
                _isCrossPromotionBannerAlreadyShowing = true;
            }
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
            throw;
        }
    }

    public void OnCrossPromotionBannerClicked()
    {
        try
        {
            var bannerID = bannerStoreID[_currentBannerADIndex];
            Debug.Log(bannerID);

#if UNITY_ANDROID
            Application.OpenURL($"market://details?id={bannerID}");
#elif UNITY_IOS
        Application.OpenURL($"itms-apps://itunes.apple.com/app/{bannerID}");
#endif
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception}");
        }
    }

    public bool IsCrossPromotionBannerIsLoaded()
    {
        return _isCrossPromotionBannerReady;
    }
    
    public void HideCrossPromotionBanner()
    {
        try
        {
            CancelInvoke(nameof(RefreshCrossPromotionBannerAD));
            _bannerADGameObject.gameObject.SetActive(false);
            _isCrossPromotionBannerAlreadyShowing = false;
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception}");
        }
    }

    #endregion

    #region JsonConverter

    private CrossPromotionData JsonConverter(string jsonString)
    {
        try
        {
            return JsonUtility.FromJson<CrossPromotionData>(jsonString);
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message}");
            return null;
        }
    }

    #endregion

    //Check if the game is already installed
    private static bool IsAppInstalled(string bundleID)
    {
        try
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject ca = up.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject packageManager = ca.Call<AndroidJavaObject>("getPackageManager");

            AndroidJavaObject launchIntent = null;

            //if the app is installed, no errors. Else, doesn't get past next line
            try
            {
                launchIntent = packageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", bundleID);
            }
            catch (Exception ex)
            {
                Debug.Log("CrossPromotion: Exception" + ex.Message);
            }

            if (launchIntent == null)
                return false;
            return true;
#else
            return false;
#endif
        }
        catch (Exception exception)
        {
            Debug.Log($"CrossPromotion: Exception : {exception.Message} , ID:{bundleID}");
            return false;
        }
    }
}

#region HelperClasses


[Serializable]
public class CrossPromotionData
{
    public InterstitialGamesList interstitialGamesList;
    public BannerGamesList bannerGamesList;

    public CrossPromotionData()
    {
        interstitialGamesList = new InterstitialGamesList();
        bannerGamesList = new BannerGamesList();
    }
}

[Serializable]
public class InterstitialGamesList
{
    public List<InterstitialData> interstitialDataList = new List<InterstitialData>();
    [Serializable] public class InterstitialData
    {
        public string bundleID;
        public string portraitImagePath;
        public string landscapeImagePath;

        public InterstitialData()
        {
            bundleID = "";
            portraitImagePath = "";
            landscapeImagePath = "";
        }
    }
}

[Serializable]
public class BannerGamesList
{
    public int bannerRefreshTime;
    public List<BannerData> bannerDataList;

    public BannerGamesList()
    {
        bannerRefreshTime = 10;
        bannerDataList = new List<BannerData>();
    }
    [Serializable] public class BannerData
    {
        public string bundleID;
        public string portraitImagePath;
        public string landscapeImagePath;

        public BannerData()
        {
            bundleID = "";
            portraitImagePath = "";
            landscapeImagePath = "";
        }
    }
}
#endregion