using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StackPop.Editor
{
    public static class AndroidBuildScript
    {
        public const string OutputDir = "Builds/Android";
        public const string DebugApkPath = OutputDir + "/StackPop-debug.apk";
        public const string ReleaseAabPath = OutputDir + "/StackPop-release.aab";

        [MenuItem("StackPop/Build Android Debug APK")]
        public static void BuildDebugApk()
        {
            // Use non-Development player so Android emulator Vulkan drivers don't hit VK_EXT_debug_utils crashes
            // and QA performance matches production framerate.
            PrepareBuild(buildAppBundle: false, development: false);
            ExecuteBuild(DebugApkPath, BuildOptions.None);
        }

        [MenuItem("StackPop/Build Android Release AAB (Google Play)")]
        public static void BuildReleaseAab()
        {
            PrepareBuild(buildAppBundle: true, development: false);
            ConfigureKeystoreFromEnvironmentIfPresent();
            ExecuteBuild(ReleaseAabPath, BuildOptions.None);
        }

        private static void PrepareBuild(bool buildAppBundle, bool development)
        {
            Directory.CreateDirectory(OutputDir);
            AndroidProjectConfigurator.ConfigureAndroidSettings();
            ProjectSetupCLI.AssignAppIcon();

            if (!File.Exists(ProjectSetupCLI.MainScenePath))
            {
                ProjectSetupCLI.GenerateAssetsAndScene();
            }

            EditorUserBuildSettings.buildAppBundle = buildAppBundle;
            EditorUserBuildSettings.development = development;
            EditorUserBuildSettings.androidCreateSymbols = buildAppBundle
                ? AndroidCreateSymbols.Public
                : AndroidCreateSymbols.Disabled;

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }
        }

        private static void ConfigureKeystoreFromEnvironmentIfPresent()
        {
            string keystorePath = Environment.GetEnvironmentVariable("STACKPOP_KEYSTORE_PATH");
            string keystorePass = Environment.GetEnvironmentVariable("STACKPOP_KEYSTORE_PASS");
            string keyAlias = Environment.GetEnvironmentVariable("STACKPOP_KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("STACKPOP_KEY_PASS");

            if (!string.IsNullOrEmpty(keystorePath) && File.Exists(keystorePath))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystorePath;
                PlayerSettings.Android.keystorePass = keystorePass ?? string.Empty;
                PlayerSettings.Android.keyaliasName = keyAlias ?? string.Empty;
                PlayerSettings.Android.keyaliasPass = keyPass ?? string.Empty;
                Debug.Log($"[StackPop] Using custom Android upload keystore: {keystorePath}");
            }
            else
            {
                PlayerSettings.Android.useCustomKeystore = false;
                Debug.LogWarning("[StackPop] No STACKPOP_KEYSTORE_PATH env var found; building unsigned/debug-signed AAB. Set keystore env vars before Google Play upload.");
            }
        }

        private static void ExecuteBuild(string outputPath, BuildOptions options)
        {
            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetupCLI.MainScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = options
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                double mb = summary.totalSize / (1024.0 * 1024.0);
                Debug.Log($"[StackPop] Android build SUCCEEDED: {outputPath} ({mb:F2} MB) in {summary.totalTime.TotalSeconds:F1}s.");
            }
            else
            {
                Debug.LogError($"[StackPop] Android build FAILED: {summary.result} ({summary.totalErrors} errors).");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }
    }
}
