using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SkyDodge.Editor
{
    // Optional local build entry point. CI uses the default GameCI build method.
    public static class BuildScript
    {
        [MenuItem("Tools/Sky Dodge/Build iOS")]
        public static void Build()
        {
            string output = Environment.GetEnvironmentVariable("SKYDODGE_BUILD_PATH");
            if (string.IsNullOrEmpty(output)) output = "build/iOS";

            PlayerSettings.productName = "Sky Dodge";
            PlayerSettings.companyName = "Amine Gold";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.aminegold1970.skydodge");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Game.unity" },
                locationPathName = output,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("iOS build failed: " + report.summary.result);

            Debug.Log("Sky Dodge Xcode project written to " + output);
        }
    }
}
