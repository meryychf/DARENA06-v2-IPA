using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildIOS
{
    public static void Run()
    {
        Setup.Run();

        string bundleId = Environment.GetEnvironmentVariable("IOS_BUNDLE_ID");
        if (string.IsNullOrEmpty(bundleId)) bundleId = "com.darena06.game";

        string teamId = Environment.GetEnvironmentVariable("APPLE_TEAM_ID");
        string outPath = Environment.GetEnvironmentVariable("IOS_BUILD_PATH");
        if (string.IsNullOrEmpty(outPath)) outPath = Path.Combine("build", "iOS");

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, bundleId);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // ARM64
        PlayerSettings.iOS.targetOSVersionString = "13.0";
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
        PlayerSettings.iOS.requiresFullScreen = true;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        if (!string.IsNullOrEmpty(teamId))
        {
            PlayerSettings.iOS.appleDeveloperTeamID = teamId;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        }
        else
        {
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        }

        // Remove Base.mat if empty/wrong pipeline wasn't set? Setup already handles shader selection.
        Directory.CreateDirectory(outPath);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = outPath,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("iOS build failed: " + report.summary.result);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        Debug.Log("iOS Xcode project exported to: " + Path.GetFullPath(outPath));
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
