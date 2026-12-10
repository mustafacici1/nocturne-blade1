#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AkaneGame.EditorTools
{
    public static class IosCliBuilder
    {
        [MenuItem("NocturneBlade/3. iOS Xcode Projesi Oluştur (iOSBuild)")]
        public static void BuildIosMenu()
        {
            BuildIosInternal(false);
        }

        // Invoked by Unity CLI: -executeMethod AkaneGame.EditorTools.IosCliBuilder.BuildIos
        public static void BuildIos()
        {
            BuildIosInternal(true);
        }

        private static void BuildIosInternal(bool exitOnFailure)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outDir = Path.Combine(projectRoot, "Builds", "iOS");
            Directory.CreateDirectory(outDir);

            PlayerSettings.productName = "NOCTURNE BLADE";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.nocturneblade.paris");
            PlayerSettings.bundleVersion = "1.0.1";
            PlayerSettings.iOS.buildNumber = "5";
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.appleDeveloperTeamID = "P779YU6YJA";

            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
                scenes = new[] { "Assets/Scenes/SampleScene.unity" };

            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outDir,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            Debug.Log($"[NocturneBlade iOS] Building Xcode project to: {outDir}");
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[NocturneBlade iOS] BUILD SUCCEEDED! Output: {outDir} ({summary.totalTime.TotalSeconds:F1}s)");
            }
            else
            {
                Debug.LogError($"[NocturneBlade iOS] BUILD FAILED: {summary.result} (Errors: {summary.totalErrors})");
                if (exitOnFailure && Application.isBatchMode)
                    EditorApplication.Exit(1);
            }
        }
    }
}
#endif
