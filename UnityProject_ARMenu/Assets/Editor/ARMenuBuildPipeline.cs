using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARMenu.EditorTools
{
    /// <summary>
    /// Automates scene rebuild, PlayerSettings configuration, and standalone builds (.exe / .apk)
    /// for La Table Bistro AR Restaurant Menu. Works via Unity Editor menu or -batchmode CLI.
    /// </summary>
    public static class ARMenuBuildPipeline
    {
        private const string MainScenePath = "Assets/Scenes/MainARScene.unity";
        private const string CompanyName = "LaTableBistro";
        private const string ProductName = "La Table Bistro AR Menu";
        private const string BundleVersion = "1.0.0";
        private const string AndroidPackageId = "com.latablebistro.armenu";

        [MenuItem("ARMenu/Build/1. Configure PlayerSettings & Rebuild Scene")]
        public static void ConfigureAndRebuildScene()
        {
            ConfigurePlayerSettings();
            ARMenuSceneSetup.BuildFoundationScene();
            Debug.Log("[ARMenuBuildPipeline] PlayerSettings configured and MainARScene rebuilt.");
        }

        [MenuItem("ARMenu/Build/2. Build Windows Standalone (.exe)")]
        public static void BuildWindowsStandalone()
        {
            ConfigureAndRebuildScene();

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDir = Path.Combine(projectRoot, "Builds", "Windows");
            Directory.CreateDirectory(outputDir);
            string exePath = Path.Combine(outputDir, "LaTableBistro_ARMenu.exe");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            ExecuteBuild(options, "Windows x64 (.exe)");
        }

        [MenuItem("ARMenu/Build/3. Build Android (.apk)")]
        public static void BuildAndroidApk()
        {
            ConfigureAndRebuildScene();

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDir = Path.Combine(projectRoot, "Builds", "Android");
            Directory.CreateDirectory(outputDir);
            string apkPath = Path.Combine(outputDir, "LaTableBistro_ARMenu.apk");

            EditorUserBuildSettings.buildAppBundle = false;
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            ExecuteBuild(options, "Android (.apk)");
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = BundleVersion;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, AndroidPackageId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
        }

        private static void ExecuteBuild(BuildPlayerOptions options, string label)
        {
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                double sizeMb = summary.totalSize / (1024.0 * 1024.0);
                Debug.Log($"[ARMenuBuildPipeline] {label} build SUCCEEDED -> {options.locationPathName} ({sizeMb:F2} MB)");
            }
            else
            {
                string err = $"[ARMenuBuildPipeline] {label} build FAILED ({summary.result}, errors: {summary.totalErrors}).";
                Debug.LogError(err);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }
    }
}
