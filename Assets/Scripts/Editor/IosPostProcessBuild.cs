#if UNITY_EDITOR && UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace NocturneBlade.Editor
{
    /// <summary>
    /// Automatically configures the generated Xcode project for Apple App Store compliance:
    /// - Sets ITSAppUsesNonExemptEncryption = false (avoids Export Compliance block on every upload)
    /// - Ensures NSUserTrackingUsageDescription and GADApplicationIdentifier exist in Info.plist
    /// - Links AppTrackingTransparency.framework (weak) and StoreKit.framework cleanly
    /// </summary>
    public static class IosPostProcessBuild
    {
        private const string IosAdMobAppId = "ca-app-pub-5403781710080824~2092541679";
        private const string AttDescription = "This identifier will be used to deliver more relevant ads to you.";

        [PostProcessBuild(999)]
        public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
        {
            if (target != BuildTarget.iOS) return;

            // 1. Patch Info.plist
            string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
            if (File.Exists(plistPath))
            {
                var plist = new PlistDocument();
                plist.ReadFromFile(plistPath);
                PlistElementDict root = plist.root;

                root.SetBoolean("ITSAppUsesNonExemptEncryption", false);

                if (!root.values.ContainsKey("NSUserTrackingUsageDescription"))
                    root.SetString("NSUserTrackingUsageDescription", AttDescription);

                if (!root.values.ContainsKey("GADApplicationIdentifier"))
                    root.SetString("GADApplicationIdentifier", IosAdMobAppId);

                plist.WriteToFile(plistPath);
            }

            // 2. Link required Apple frameworks cleanly
            string pbxPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            if (File.Exists(pbxPath))
            {
                var proj = new PBXProject();
                proj.ReadFromFile(pbxPath);

                string frameworkTarget = proj.GetUnityFrameworkTargetGuid();
                if (!string.IsNullOrEmpty(frameworkTarget))
                {
                    proj.AddFrameworkToProject(frameworkTarget, "AppTrackingTransparency.framework", true);
                    proj.AddFrameworkToProject(frameworkTarget, "StoreKit.framework", false);
                }

                string mainTarget = proj.GetUnityMainTargetGuid();
                if (!string.IsNullOrEmpty(mainTarget))
                {
                    proj.AddFrameworkToProject(mainTarget, "AppTrackingTransparency.framework", true);
                    proj.AddFrameworkToProject(mainTarget, "StoreKit.framework", false);
                }

                proj.WriteToFile(pbxPath);
            }

            Debug.Log("[NocturneBlade] iOS PostProcessBuild applied (Export Compliance + ATT + StoreKit).");
        }
    }
}
#endif
