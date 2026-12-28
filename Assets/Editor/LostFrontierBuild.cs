using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// One-click Android build for Lost Frontier.
///
/// Menu: Lost Frontier > Build Android APK
/// CLI:  Unity -batchmode -quit -projectPath . -executeMethod LostFrontierBuild.BuildApk
///
/// The settings applied here mirror ProjectSettings/ProjectSettings.asset so a
/// fresh checkout builds the same way even if the asset is re-serialized by a
/// different Unity version.
/// </summary>
public static class LostFrontierBuild
{
    private const string PackageId = "com.MikaMobile.LostFrontier";
    private const string OutputDir = "Builds/Android";
    private const string ApkName = "LostFrontier.apk";

    [MenuItem("Lost Frontier/Build Android APK")]
    public static void BuildApk()
    {
        ApplyAndroidSettings();

        Directory.CreateDirectory(OutputDir);
        string outputPath = Path.Combine(OutputDir, ApkName);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EnabledScenes(),
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Lost Frontier Android build failed: " + report.summary.result);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
            return;
        }

        Debug.Log("Lost Frontier APK written to " + outputPath +
                  " (" + report.summary.totalSize + " bytes)");
    }

    [MenuItem("Lost Frontier/Build Android App Bundle")]
    public static void BuildAppBundle()
    {
        ApplyAndroidSettings();
        EditorUserBuildSettings.buildAppBundle = true;

        Directory.CreateDirectory(OutputDir);
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EnabledScenes(),
            locationPathName = Path.Combine(OutputDir, "LostFrontier.aab"),
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        EditorUserBuildSettings.buildAppBundle = false;

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Lost Frontier AAB build failed: " + report.summary.result);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        }
    }

    /// <summary>Applies the Android player settings the migration settled on.</summary>
    public static void ApplyAndroidSettings()
    {
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.bundleVersionCode = 6;
        PlayerSettings.Android.useCustomKeystore = false;
        PlayerSettings.Android.forceInternetPermission = false;
        PlayerSettings.Android.forceSDCardPermission = false;
        PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
        PlayerSettings.Android.androidTVCompatibility = false;
        PlayerSettings.Android.appCategory = "Game";
        PlayerSettings.Android.splitApplicationBinary = false;
        PlayerSettings.Android.buildApkPerCpuArchitecture = false;
        PlayerSettings.Android.minifyRelease = false;
        PlayerSettings.Android.minifyDebug = false;

        // The game is a 2D sprite game written for the fixed-function pipeline.
        // OpenGL ES 3 is the safest modern default; Vulkan is not required.
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
        {
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3,
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2
        });

        PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        AssetDatabase.SaveAssets();
    }

    private static string[] EnabledScenes()
    {
        var scenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }
        return scenes.ToArray();
    }
}
