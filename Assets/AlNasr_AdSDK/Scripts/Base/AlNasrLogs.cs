
using AlNasrReactors.Modules.Settings;
using UnityEngine;

namespace AlNasrReactors
{
    internal static class AlNasrLogs
    {
        //===================================================
        // METHODS
        //===================================================
        public static void ShowMessage(string message)
        {
            if(AlNasrSDKSettings.Instance.InternalLogs)
                Debug.Log("<b><color=#22a7f0>SDK Log : </color></b>" + message);
        }//ShowMessage() end

        public static void ShowWarning(string message)
        {
            if(AlNasrSDKSettings.Instance.InternalLogs)
                Debug.LogWarning("<b><color=#22a7f0>SDK Log : </color></b>" + message);
        }//ShowWarning() end

        public static void ShowError(string message)
        {
            if(AlNasrSDKSettings.Instance.InternalLogs)
                Debug.LogError("<b><color=#22a7f0>SDK Log : </color></b>" + message);
        }//ShowError() end

    }//class end
    
}//namespace end
