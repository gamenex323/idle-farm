

using System.IO;
using UnityEngine;
using System.Threading;
using System.Threading.Tasks;

namespace AlNasrReactors
{
    public delegate void CallBack();
    public delegate void IAPCallBackRestore();
}//namespace end


namespace AlNasrReactors.Base
{
    public static class AlNasrBase
    {
        // SDK Data
        public const   string SDK_Version        = "1.0";
        public const   string CompanyName        = "Al Nasr SDK";
        internal const string PrivacyPolicyURL   = "https://alnasrinnovations.com/privacy-policy/";
        internal const string TermsOfServicesURL = "alnasrinnovations.com/privacy-policy/";

        // AppLovin Data
        internal const string AppLovinSDKKey     = "WHtni0m1QfqzQI4C6VgtwmazGm8ziETvDnzy62_mIPv8lFQz7xHVB7KAigCINMIpddlyQBCoipNckvfpLqOEHT";

        // KeyStore Data
        internal const string KeyStorePath = "Assets/__Hub Reactors/EditorResources/hubreactors.keystore";
        internal const string KeyStoreAlias = "hubreactors";
        internal const string KeyStorePass = "hubreactors";
        
#if UNITY_EDITOR
        internal static async void MakeAndroidLibraries()
		{
			string[] AndroidLibraries = new string[] {"FirebaseApp.androidlib",
                                                      "FirebaseCrashlytics.androidlib",
													  "GoogleMobileAdsPlugin.androidlib"};

			if(File.Exists("Assets/Plugins/Android/AndroidLibraries.zip"))
			{
				foreach (string path in AndroidLibraries)
				{
					if(Directory.Exists(Path.Combine("Assets/Plugins/Android", path)))
					{
						Directory.Delete(Path.Combine("Assets/Plugins/Android", path), true);
						File.Delete(Path.Combine("Assets/Plugins/Android", path + ".meta"));
					}//if end
				}//loop end

                if(File.Exists("Assets/Plugins/Android/googlemobileads-unity.aar"))
                {
                    File.Delete("Assets/Plugins/Android/googlemobileads-unity.aar");
                    File.Delete("Assets/Plugins/Android/googlemobileads-unity.aar.meta");
                }//if end

                UnityEditor.AssetDatabase.Refresh();
                await Task.Delay(100);
				System.IO.Compression.ZipFile.ExtractToDirectory("Assets/Plugins/Android/AndroidLibraries.zip", "Assets/Plugins/Android");
				UnityEditor.AssetDatabase.Refresh();
			}//if end
		}//MakeAndroidLibraries() end
#endif

    }//class end

    public static class Tasks
    {
        public static async Task<bool> Delay(float delay, CancellationToken cancellationToken = default)
        {
            await Task.Delay((int)(delay * 1000f), cancellationToken);
            return Application.isPlaying;
        }//Delay() end

    }//class end

    
}//namespace end