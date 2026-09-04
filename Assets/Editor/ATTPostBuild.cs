using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class ATTPostBuild
{
    [PostProcessBuild(0)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target == BuildTarget.iOS)
        {
            string plistPath = pathToBuiltProject + "/Info.plist";
            PlistDocument plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));

            PlistElementDict rootDict = plist.root;

            // This is the message the user sees in the prompt. Customize it!
            string trackingDescription = "Your data will be used to provide you a better and personalized ad experience.";
            
            rootDict.SetString("NSUserTrackingUsageDescription", trackingDescription);

            File.WriteAllText(plistPath, plist.WriteToString());
        }
    }
}