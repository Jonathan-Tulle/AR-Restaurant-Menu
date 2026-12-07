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
            ConfigureAndroidExternalTools();
            ConfigureAndRebuildScene();

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDir = Path.Combine(projectRoot, "Builds", "Android");
            Directory.CreateDirectory(outputDir);
            string apkPath = Path.Combine(outputDir, "LaTableBistro_ARMenu.apk");

            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            ExecuteBuild(options, "Android (.apk)");
        }

        private static void ConfigureAndroidExternalTools()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string sdkPath = Path.Combine(localAppData, "Android", "Sdk");
            string resolvedJdk = null;
            string[] jdkCandidates =
            {
                @"C:\Users\Acer\UnityTools\jdk-17.0.18+8",
                @"C:\Program Files\Unity 6000.5.10f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK",
                @"C:\Program Files\Java\jdk-17"
            };
            foreach (string jdk in jdkCandidates)
            {
                if (Directory.Exists(jdk))
                {
                    resolvedJdk = jdk;
                    break;
                }
            }

            string resolvedNdk = null;
            string ndkDir = Path.Combine(sdkPath, "ndk");
            if (Directory.Exists(ndkDir))
            {
                string r27c = Path.Combine(ndkDir, "27.2.12479018");
                if (Directory.Exists(r27c)) resolvedNdk = r27c;
                else
                {
                    string[] ndks = Directory.GetDirectories(ndkDir);
                    if (ndks.Length > 0) resolvedNdk = ndks[0];
                }
            }

#if UNITY_ANDROID
            if (Directory.Exists(sdkPath))
            {
                try { UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = sdkPath; }
                catch (Exception ex) { Debug.LogWarning("[ARMenuBuildPipeline] SDK path notice: " + ex.Message); }
            }
            if (!string.IsNullOrEmpty(resolvedJdk))
            {
                try { UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath = resolvedJdk; }
                catch (Exception ex) { Debug.LogWarning("[ARMenuBuildPipeline] JDK path notice: " + ex.Message); }
            }
            if (!string.IsNullOrEmpty(resolvedNdk))
            {
                try { UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = resolvedNdk; }
                catch (Exception ex) { Debug.LogWarning("[ARMenuBuildPipeline] NDK path notice: " + ex.Message); }
            }
#endif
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
