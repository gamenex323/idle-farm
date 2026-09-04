
#if UNITY_EDITOR

using System;
using UnityEditor;
using UnityEngine;
using GameAnalyticsSDK;
using System.Collections.Generic;
using AlNasrReactors.Modules.Settings;
using UnityEditor.SceneManagement;
using AppLovinMax.Scripts.IntegrationManager.Editor;
using AlNasrReactors.Data;

namespace AlNasrReactors.Base
{
	internal static class AlNasrConfig
	{
		internal static void ConfigureSDKs()
		{
			AdMobSetup();
			ApplovinSetup();
			GameAnalyticsSetup();

			AppLovinSettings.Instance.SaveAsync();
			AppLovinInternalSettings.Instance.Save();
			// EditorUtility.SetDirty(GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance());
			EditorUtility.SetDirty(AppLovinSettings.Instance);
			EditorUtility.SetDirty(AppLovinInternalSettings.Instance);
			EditorUtility.SetDirty(GameAnalytics.SettingsGA);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
		}//SDKConfig() end

		private static void AdMobSetup()
		{
#if UNITY_ANDROID
			// GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance().GoogleMobileAdsAndroidAppId = HDKSettings.Instance.GameIds.AdmobAppID;
#endif

#if UNITY_IOS || UNITY_IPHONE
			//GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance().GoogleMobileAdsIOSAppId = HDKSettings.Instance.GameIds.AdmobAppID;
#endif

			// GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance().EnableKotlinXCoroutinesPackagingOption = true;
			// GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance().OptimizeInitialization = true;
			// GoogleMobileAds.Editor.GoogleMobileAdsSettings.LoadInstance().OptimizeAdLoading      = true;
		}//AdmobSetup() end

		private static void ApplovinSetup()
		{
			AppLovinSettings.Instance.SdkKey                               = AlNasrBase.AppLovinSDKKey;
			AppLovinSettings.Instance.QualityServiceEnabled                = true;
			// AppLovinSettings.Instance.ConsentFlowPlatform                  = Platform.All;
			// AppLovinSettings.Instance.ConsentFlowEnabled                   = true;
			// AppLovinSettings.Instance.ConsentFlowPrivacyPolicyUrl          = HDKBase.PrivacyPolicyURL;
			// AppLovinSettings.Instance.ConsentFlowTermsOfServiceUrl         = HDKBase.TermsOfServicesURL;
			// AppLovinSettings.Instance.UserTrackingUsageLocalizationEnabled = true;
			// AppLovinSettings.Instance.SetAttributionReportEndpoint         = true;
			AppLovinInternalSettings.Instance.ConsentFlowEnabled = true;
			AppLovinInternalSettings.Instance.ConsentFlowPrivacyPolicyUrl  = AlNasrBase.PrivacyPolicyURL;
			//AppLovinInternalSettings.Instance.ConsentFlowTermsOfServiceUrl = AlNasrBase.TermsOfServicesURL;
			AppLovinInternalSettings.Instance.OverrideDefaultUserTrackingUsageDescriptions = true;
			AppLovinInternalSettings.Instance.UserTrackingUsageLocalizationEnabled = true;
			// AppLovinSettings.Instance.ConsentFlowEnabled                   = false;
			
#if UNITY_ANDROID
			AppLovinSettings.Instance.AdMobAndroidAppId = AlNasrSDKSettings.Instance.GameIds.AdmobAppID;
#endif

#if UNITY_IOS || UNITY_IPHONE
			//AppLovinSettings.Instance.AdMobIosAppId = HDKSettings.Instance.GameIds.AdmobAppID;
#endif
		}//AppLovinSetup() end

		private static void GameAnalyticsSetup()
		{
			for (; 0 < GameAnalytics.SettingsGA.Platforms.Count;)
			{
				GameAnalytics.SettingsGA.RemovePlatformAtIndex(0);
			}

			if (AlNasrSDKSettings.Instance.Platform == Data.Platform.Android)
				GameAnalytics.SettingsGA.AddPlatform(RuntimePlatform.Android);
			else if (AlNasrSDKSettings.Instance.Platform == Data.Platform.iOS)
				GameAnalytics.SettingsGA.AddPlatform(RuntimePlatform.IPhonePlayer);

			GameAnalytics.SettingsGA.UpdateGameKey(0, AlNasrSDKSettings.Instance.GameIds.GA_GameKey);
			GameAnalytics.SettingsGA.UpdateSecretKey(0, AlNasrSDKSettings.Instance.GameIds.GA_SecretKey);
			GameAnalytics.SettingsGA.SubmitFpsAverage             = true;
			GameAnalytics.SettingsGA.SubmitFpsCritical            = true;
			GameAnalytics.SettingsGA.NativeErrorReporting         = true;
			GameAnalytics.SettingsGA.SubmitErrors                 = true;
			GameAnalytics.SettingsGA.InfoLogBuild                 = true;
			GameAnalytics.SettingsGA.InfoLogEditor                = true;
			GameAnalytics.SettingsGA.UsePlayerSettingsBuildNumber = true;
			GameAnalytics.SettingsGA.FpsCriticalThreshold         = 30;

			UpdateDefines("gameanalytics_enabled", true, new BuildTargetGroup[] { BuildTargetGroup.iOS, BuildTargetGroup.Android });
		}//GameAnalyticsSetup() end

		private static void UpdateDefines(string entry, bool enabled, BuildTargetGroup[] groups)
		{
			foreach (var group in groups)
			{
				var defines = new List<string>(PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
				var edited = false;
				if (enabled && !defines.Contains(entry))
				{
					defines.Add(entry);
					edited = true;
				}
				else if (!enabled && defines.Contains(entry))
				{
					defines.Remove(entry);
					edited = true;
				}
				if (edited)
				{
					PlayerSettings.SetScriptingDefineSymbolsForGroup(group, string.Join(";", defines.ToArray()));
				}
			}
		}//UpdateDefines end

	}//class end
	
}//namespace end

#endif