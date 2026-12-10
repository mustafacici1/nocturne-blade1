#if UNITY_EDITOR && UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace AkaneGame.EditorTools
{
    // Automatically configures Xcode project & Info.plist on every iOS build:
    // 1) Ensures NSUserTrackingUsageDescription is present for Apple ATT Guideline 5.1.2
    // 2) Sets ITSAppUsesNonExemptEncryption = false so TestFlight / App Store Connect never blocks on Export Compliance
    // 3) Links AppTrackingTransparency.framework (weak/optional), Security.framework, and StoreKit.framework
    public static class IosBuildPostProcessor
    {
        private const string TrackingDescriptionEn = "This identifier will be used to deliver more relevant ads to you.";
        private const string TrackingDescriptionTr = "Bu kimlik size daha uygun reklamlar göstermek için kullanılacaktır.";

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

                if (!root.values.ContainsKey("NSUserTrackingUsageDescription") ||
                    string.IsNullOrWhiteSpace(root["NSUserTrackingUsageDescription"].AsString()))
                {
                    root.SetString("NSUserTrackingUsageDescription", TrackingDescriptionEn);
                }

                // Standard HTTPS/TLS only — automatically satisfies App Store Connect Export Compliance
                root.SetBoolean("ITSAppUsesNonExemptEncryption", false);

                File.WriteAllText(plistPath, plist.WriteToString());
            }

            // 2. Add localized InfoPlist.strings (EN & TR) so Turkish iPhones show Turkish ATT reason
            WriteLocalizedInfoPlistStrings(pathToBuiltProject, "en.lproj", TrackingDescriptionEn);
            WriteLocalizedInfoPlistStrings(pathToBuiltProject, "tr.lproj", TrackingDescriptionTr);

            // 3. Link required iOS frameworks in PBXProject
            string pbxPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            if (File.Exists(pbxPath))
            {
                var proj = new PBXProject();
                proj.ReadFromFile(pbxPath);

                string mainTarget = proj.GetUnityMainTargetGuid();
                string frameworkTarget = proj.GetUnityFrameworkTargetGuid();

                proj.AddFrameworkToProject(frameworkTarget, "AppTrackingTransparency.framework", true);
                proj.AddFrameworkToProject(frameworkTarget, "Security.framework", false);
                proj.AddFrameworkToProject(frameworkTarget, "StoreKit.framework", false);

                if (!string.IsNullOrEmpty(mainTarget))
                {
                    proj.AddFrameworkToProject(mainTarget, "StoreKit.framework", false);
                }

                proj.WriteToFile(pbxPath);
            }
        }

        private static void WriteLocalizedInfoPlistStrings(string buildPath, string lprojFolder, string attText)
        {
            string dir = Path.Combine(buildPath, lprojFolder);
            Directory.CreateDirectory(dir);
            string stringsFile = Path.Combine(dir, "InfoPlist.strings");
            string line = $"\"NSUserTrackingUsageDescription\" = \"{attText}\";\n";

            if (File.Exists(stringsFile))
            {
                string existing = File.ReadAllText(stringsFile);
                if (!existing.Contains("NSUserTrackingUsageDescription"))
                    File.AppendAllText(stringsFile, "\n" + line);
            }
            else
            {
                File.WriteAllText(stringsFile, line);
            }
        }
    }
}
#endif
