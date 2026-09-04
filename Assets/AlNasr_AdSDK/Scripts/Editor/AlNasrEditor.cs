

using UnityEngine;
using Sirenix.OdinInspector.Editor;

#if UNITY_EDITOR
using UnityEditor;
#endif

// #pragma warning disable 0114

namespace AlNasrReactors.Base
{
	public class AlNasrEditor : OdinEditor
	{
		private GUIStyle  CustomSkin;
		private GUIStyle  LogoStyle;
		private GUIStyle  ModuleTitle;
		private Texture2D HDK_Logo;
		private Font      HDK_Font;
		private Color32   HDK_Color;

		protected override void OnEnable() => Initialize();

		public void Initialize()
		{
			HDK_Color  = Color.white;
			HDK_Logo = EditorGUIUtility.Load("Assets/__Hub Reactors/EditorResources/Logo/HubReactors_SDK.png") as Texture2D;
			HDK_Font   = EditorGUIUtility.Load("Assets/__Hub Reactors/EditorResources/Font/Akira.otf"      ) as Font;
		}//Initialize() end

		private void SetStyles()
		{
			CustomSkin                    = GUI.skin.GetStyle("Box");
			CustomSkin.padding            = new RectOffset (10, 10, 3, 3);
			CustomSkin.margin             = new RectOffset (0, 0, 5, 5);

            LogoStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
				fontStyle = FontStyle.Bold
            };

            ModuleTitle = new GUIStyle(GUI.skin.label)
            {
                font = HDK_Font,
                fontSize = 18
            };
            ModuleTitle.normal.textColor  = HDK_Color;
			ModuleTitle.alignment         = TextAnchor.MiddleCenter;
		}//SetStyles() end

		public void SetInspector(string Title, bool showVersion)
		{
			SetStyles();

			//Setting SDK Logo
			EditorGUILayout.BeginVertical("Box");
			EditorGUILayout.Space();
			GUILayout.Box(HDK_Logo, LogoStyle);

			if(showVersion)
			{
				EditorGUILayout.Space();
				GUILayout.Label($"v{AlNasrBase.SDK_Version}", LogoStyle);
			}//if end

			EditorGUILayout.Space();
			EditorGUILayout.EndVertical();

			//Setting Title
			EditorGUILayout.BeginVertical("Box");
			EditorGUILayout.Space();
			
			if(showVersion)
				ModuleTitle.fontSize = 20;

			EditorGUILayout.LabelField(Title, ModuleTitle);
			EditorGUILayout.Space();
			EditorGUILayout.EndVertical();

			//Setting Rest of Inspector
			EditorGUILayout.BeginVertical("Box");
			EditorGUILayout.Space();
			ForceHideMonoScriptInEditor = true;
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			EditorGUILayout.EndVertical();

			////Setting Logo
			//EditorGUILayout.BeginVertical("Box");
			//GUILayout.Box(Shady_Logo, LogoStyle);
			//EditorGUILayout.EndVertical();
			//EditorGUILayout.Space();
		}//SetInspector() end

	}//class end

	[CustomEditor(typeof(Modules.Settings.AlNasrSDKSettings))]
	public class SDKSettingsEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("AlNasrSDK Settings".ToUpper(), true);
	}//class end

	[CustomEditor(typeof(Modules.AlNasrAdsManager))]
	public class AlNasrManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("AlNasrSDK Manager".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Analytics.AnalyticsHandler))]
	public class AnalyticsManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Analytics Handler".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Ads.MRecAd))]
	public class MRECsAdManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("MRec Ad".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Ads.BannerAd))]
	public class BannerAdManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Banner Ad".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Ads.InterstitialAd))]
	public class InterstitialAdManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Interstitial Ad".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Ads.RewardedAd))]
	public class RewardedAdManagerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Rewarded Ad".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.Dialogs.PrivacyPolicy))]
	public class PrivacyPolicyEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Privacy Policy".ToUpper(), false);
	}//class end

	[CustomEditor(typeof(Modules.InternetChecker))]
	public class SDKInternetCheckerEditor : AlNasrEditor
	{
		public override void OnInspectorGUI() => SetInspector("Internet Checker".ToUpper(), false);
	}//class end
	
}//namespace end