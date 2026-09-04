
using UnityEngine;

namespace AlNasrReactors.Base
{
    public static class AlNasrPrefsHandler
    {
        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private const string _SDKGameInstalled = "SDK~GameInstalled";
        private const string _SDKGameTime = "SDK~GameTime";
        private const string _SDKRemoveAd = "SDK~RemoveAd";
        private const string _SDKLevel = "SDK~Level";
        private const string _SDKAdCount = "SDK~TotalAd_Count";

        //===================================================
        // METHODS
        //===================================================
        internal static bool SDKGameInstalled
        {
            get => PlayerPrefs.GetInt(_SDKGameInstalled, 0) == 0 ? false : true;
            set => PlayerPrefs.SetInt(_SDKGameInstalled, value == true ? 1 : 0);
        }//SDKGameInstalled end

        internal static string SDKGameTime
        {
            get => PlayerPrefs.GetString(_SDKGameTime, null);
            set => PlayerPrefs.SetString(_SDKGameTime, value);
        }//SDKGameTime end

        internal static bool SDKRemoveAd
        {
            get => PlayerPrefs.GetInt(_SDKRemoveAd, 0) == 0 ? false : true;
            set => PlayerPrefs.SetInt(_SDKRemoveAd, value == true ? 1 : 0);
        }//SDKGameInstalled end

        internal static int SDKLevel
        {
            get => PlayerPrefs.GetInt(_SDKLevel, 1);
            set => PlayerPrefs.SetInt(_SDKLevel, value);
        }//SDKLevel end

        internal static int SDKAdCount
        {
            get => PlayerPrefs.GetInt(_SDKAdCount, 0);
            set => PlayerPrefs.SetInt(_SDKAdCount, value);
        }//SDKLevel end

    }//class end
}//namespace end