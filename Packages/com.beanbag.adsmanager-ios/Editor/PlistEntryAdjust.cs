#if UNITY_IOS && Adjust
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class PlistEntryAdjust
{
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget buildTarget, string pathToBuiltProject)
    {
        if (buildTarget != BuildTarget.iOS)
            return;

        // Path to Info.plist
        string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");

        // Read plist
        PlistDocument plist = new PlistDocument();
        plist.ReadFromFile(plistPath);

        // Root dictionary
        PlistElementDict rootDict = plist.root;

        // Add or modify entry here
        rootDict.SetString("NSAdvertisingAttributionReportEndpoint", "https://adjust-skadnetwork.com/");

        // Save changes
        plist.WriteToFile(plistPath);
    }
}
#endif