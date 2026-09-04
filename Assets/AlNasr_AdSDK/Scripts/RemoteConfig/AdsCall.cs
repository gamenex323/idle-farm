using System;
using AlNasrReactors;
using AlNasrReactors.Base;
using AlNasrReactors.Data;
using AlNasrReactors.Modules;
using Unity.VisualScripting;
using UnityEngine;

    public class AdsCall : MonoBehaviour
    {
        private int _numberOfLevelCompleteToShowAd;
        private int _numberOfLevelFailToShowAd;
        private int _numberOfHomeClickShowAd;
        private int _numberOfInterstitialAd;
        private float _adTimer;
        private bool _timeStart;
        private bool _canShowTimerAD;
        private bool _canShowRemoveAdsPanel;
        public static AdsCall Instance;
        public void ShowInterstitial() => AlNasrAdsManager.Instance.ShowInterstitialAd(InterPlacement.HomeButton, InterstitialSuccess, InterstitialFailure);
        private void InterstitialSuccess() => AlNasrLogs.ShowMessage("CallBack received after Interstitial Ad successfully viewed!");
        private void InterstitialFailure() => AlNasrLogs.ShowMessage("CallBack received after Interstitial Ad failed to view!");
        private void Start()
        {
            Instance = this;
            ResetAdTime();
        }

        #region LevelComplete

        [ContextMenu("TryToShowInterstitialOnLC")]
        public void TryToShowDirectInterstitialOnLevelComplete()
        {
            if (!RemoteConfigController.Instance.isDirectAdStrategyActive)
                return;;
            StopAdTimer();
            if (AdsStartCounter())
            {
                if (_canShowTimerAD)
                {
                    ShowInterstitialAD();
                    ResetAdTime();
                    return;
                }
                _numberOfLevelCompleteToShowAd++;
                print("Show ADS " + RemoteConfigController.Instance.numberOfLevelsCompleteToShowAds);
                
                if (_numberOfLevelCompleteToShowAd ==
                    RemoteConfigController.Instance.numberOfLevelsCompleteToShowAds)
                {
                    print( "Showing Interstitial Ad");
                    ShowInterstitialAD();
                    _numberOfLevelCompleteToShowAd = 0;
                }
            }
            print("Show ADS " + AdsStartCounter() + " _numberOfLevelCompleteToShowAd " + _numberOfLevelCompleteToShowAd);
        }

        public void TryToShowInterstitialOnLevelComplete()
        {
            if (RemoteConfigController.Instance.isDirectAdStrategyActive)
                return;
            StopAdTimer();
            if (AdsStartCounter())
            {
                if (_canShowTimerAD)
                {
                    ShowInterstitialAD();
                    ResetAdTime();
                    return;
                }
                _numberOfLevelCompleteToShowAd++;
                if (_numberOfLevelCompleteToShowAd ==
                    RemoteConfigController.Instance.numberOfLevelsCompleteToShowAds)
                {
                    ShowInterstitialAD();
                    _numberOfLevelCompleteToShowAd = 0;
                }

                print("Show ADS " + AdsStartCounter() + " _numberOfLevelCompleteToShowAd " +
                      _numberOfLevelCompleteToShowAd);
            }
        }

        #endregion

        #region Home
        public void TryToShowInterstitialOnHome()
        {
            if (RemoteConfigController.Instance.isDirectAdStrategyActive)
                return;;
            StopAdTimer();
            if (AdsStartCounter())
            {
                _numberOfHomeClickShowAd++;
                if (_numberOfHomeClickShowAd ==
                    RemoteConfigController.Instance.numberOfHomeButtonToShowAd)
                {
                    ShowInterstitialAD();
                    _numberOfHomeClickShowAd = 0;
                }

                print("Show ADS " + AdsStartCounter() + " _numberOfHomeClickShowAd " +
                      _numberOfHomeClickShowAd);
            }
        }
        #endregion

        #region LevelFail
        public void TryToShowInterstitialOnLevelFail()
        {
            // if (RemoteConfigController.Instance.isDirectAdStrategyActive)
            //     return;;
            if (AdsStartCounter())
            {
                _numberOfLevelFailToShowAd++;
                if (_numberOfLevelFailToShowAd ==
                    RemoteConfigController.Instance.numberOfLevelsFailToShowAds)
                {
                    ShowInterstitialAD();
                    _numberOfLevelFailToShowAd = 0;
                }

                print("Show ADS " + AdsStartCounter() + " _numberOfHomeClickShowAd " +
                      _numberOfLevelFailToShowAd);
            }
        }
        #endregion

        #region TimeAd

        public void StartAdTimer()
        {
            if(RemoteConfigController.Instance.isTimeBaseAdStrategyActive)
                _timeStart = true;
        }

        private void StopAdTimer()
        {
            _timeStart = false;
        }

        private void ResetAdTime()
        {
            _adTimer = RemoteConfigController.Instance.numberOfSecondsToShowAd;
            _canShowTimerAD = false;
        }

        public void Update()
        {
            if (_timeStart)
            {
                _adTimer -= Time.deltaTime;
                if (_adTimer <= 0)
                {
                    _canShowTimerAD = true;
                    _timeStart = false;
                }
            }
        }

        #endregion

        #region RemoveAdsPanel

        private void RemoveAdsPanelShown()
        {
            if(CanShowRemoveAdsPanel())
                return;
            _numberOfInterstitialAd++;
            if (_numberOfInterstitialAd == RemoteConfigController.Instance.numberOfInterstitialToShowRemoveAds)
            {
                _canShowRemoveAdsPanel = true;
            }
        }

        public bool CanShowRemoveAdsPanel()
        {
            return _canShowRemoveAdsPanel;
        }

        public void RemoveAdsPanelShowed()
        {
            _canShowRemoveAdsPanel = false;
            _numberOfInterstitialAd = 0;
        }
        #endregion
        private bool AdsStartCounter()
        {
            if (0 >= RemoteConfigController.Instance.numberOfLevelsCompleteToActivateAds)
                return true;
            else
            {
                return false;
            }
        }
        public void ShowInterstitialAD()
        {
            if (!AlNasrPrefsHandler.SDKRemoveAd)
            {
                ShowInterstitial();
                RemoveAdsPanelShown();
            }
        }


    }

