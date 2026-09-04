/*
    HDKStartUp.cs

    HubReactors SDK Unity Plugin 

    Copyright © 2024 HubReactors Lab. All rights reserved.
*/

#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using AlNasrReactors.Base;
using System.Threading.Tasks;
using AlNasrReactors.Modules.Settings;

[InitializeOnLoad]
public class AlNasrStartup
{
    static AlNasrStartup()
    {
        // Import Message
        if(!EditorPrefs.HasKey("HDK~Imported"))
        {	
            EditorPrefs.SetInt("HDK~Imported", 1);
            EditorUtility.DisplayDialog("Hub Reactors", $"Hub Reactors SDK v{AlNasrBase.SDK_Version} | Imported Successfully!", "Okay");
        }//if end
        
        // Project startup 
        if (!SessionState.GetBool("HDK~Startup", false))
        {
            SessionState.SetBool("HDK~Startup", true);
            UpdateProject();
        }//if end
    }//SDKStartup() end

    private static async void UpdateProject()
    {
        await Task.Delay(500);
        Debug.Log($"<b><color=#22a7f0>Al-Nasr SDK v{AlNasrBase.SDK_Version} | PROJECT UPDATED</color></b>");
        AlNasrSDKSettings.Instance.UpdateProject();
    }//UpdateProject() end

}//class end

#endif