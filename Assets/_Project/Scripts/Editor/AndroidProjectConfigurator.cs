using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace StackPop.Editor
{
    public static class AndroidProjectConfigurator
    {
        public const string CompanyName = "Shaanoo";
        public const string ProductName = "StackPop";
        public const string AndroidPackageId = "com.shaanoo.stackpop";
        public const string BundleVersion = "0.12.1";
        public const int BundleVersionCode = 14;

        [MenuItem("StackPop/Configure Android Project Settings")]
        public static void ConfigureAndroidSettings()
        {
            NamedBuildTarget androidTarget = NamedBuildTarget.Android;
            bool alreadyConfigured =
                PlayerSettings.companyName == CompanyName &&
                PlayerSettings.productName == ProductName &&
                PlayerSettings.bundleVersion == BundleVersion &&
                PlayerSettings.GetApplicationIdentifier(androidTarget) == AndroidPackageId &&
                PlayerSettings.Android.bundleVersionCode == BundleVersionCode &&
                PlayerSettings.defaultInterfaceOrientation == UIOrientation.Portrait &&
                PlayerSettings.GetScriptingBackend(androidTarget) == ScriptingImplementation.IL2CPP &&
                PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64 &&
                PlayerSettings.Android.minSdkVersion == AndroidSdkVersions.AndroidApiLevel26;

            if (alreadyConfigured)
            {
                Debug.Log($"[StackPop] Android Project Settings already up-to-date ({AndroidPackageId} v{BundleVersion}).");
                return;
            }

            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = BundleVersion;
            PlayerSettings.SetApplicationIdentifier(androidTarget, AndroidPackageId);

            // Portrait mobile arcade lock
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Android Google Play Store compliance (IL2CPP + ARM64 + Min API 26 + Target API Auto)
            PlayerSettings.SetScriptingBackend(androidTarget, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.bundleVersionCode = BundleVersionCode;

            // Crisp mobile rendering & safe area support
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetManagedStrippingLevel(androidTarget, ManagedStrippingLevel.Medium);

            AssetDatabase.SaveAssets();
            Debug.Log($"[StackPop] Android Project Settings configured: {AndroidPackageId} (Portrait, IL2CPP, ARM64, Min API 26).");
        }
    }
}
