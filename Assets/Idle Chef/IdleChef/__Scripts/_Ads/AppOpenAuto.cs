// using UnityEngine;
// using GoogleMobileAds.Api;
// using System;

// public class AppOpenAuto : MonoBehaviour
// {
// #if UNITY_ANDROID
//     private string adUnitId = "ca-app-pub-3940256099942544/3419835294";
// #elif UNITY_IOS
//     private string adUnitId ="ca-app-pub-3679576828463889/3966279676";
// #else
//     private string adUnitId = "unexpected_platform";
// #endif

//     private AppOpenAd appOpenAd;
//     private bool isShowing = false;

//     void Start()
//     {
//         // Initialize AdMob
//        // MobileAds.Initialize(initStatus =>
//        // {
//           //  LoadAndShowAppOpen();
//        // });
//     }

//     // Called when app resumes
//     private void OnApplicationPause(bool isPaused)
//     {
//         if (!isPaused) // app resumed
//         {
//             if(GalyAdsHandler.Instance.isCalledOnLoading){
//             LoadAndShowAppOpen();
//             }
//         }
//     }

//     // ---------------------------------------------------------
//     // 📌 CALL THIS ONE FUNCTION TO LOAD + SHOW APP OPEN AD
//     // ---------------------------------------------------------
//  public void LoadAndShowAppOpen()
//     {
//         if(!Advertisements.Instance.CanShowAds())
//         return;
//         if (isShowing)
//             return;

//         Debug.Log("Loading App Open Ad...");

//         // ✔ NEW API – No Builder
//         AdRequest request = new AdRequest();
//         AppOpenAd.Load(adUnitId, request, (ad, error) =>
//         {
//             if (error != null)
//             {
//                 Debug.Log("Failed to load AppOpenAd: " + error.GetMessage());
//                 return;
//             }

//             appOpenAd = ad;
//             RegisterEvents();
//             appOpenAd.Show();
//         });
//     }

//     private void RegisterEvents()
//     {
//         if (appOpenAd == null) return;

//         appOpenAd.OnAdFullScreenContentOpened += () =>
//         {
//             isShowing = true;
//         };

//         appOpenAd.OnAdFullScreenContentClosed += () =>
//         {
//             isShowing = false;
//             appOpenAd = null; // load next time
//         };

//         appOpenAd.OnAdFullScreenContentFailed += (AdError error) =>
//         {
//             isShowing = false;
//             appOpenAd = null;
//         };
//     }
// }//adeel

