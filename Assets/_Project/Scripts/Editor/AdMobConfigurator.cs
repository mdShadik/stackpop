using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace StackPop.Editor
{
    /// <summary>
    /// Configures Google Mobile Ads SDK (v11.7.0+), MonetizationConfig.asset, and STACKPOP_ADMOB scripting define.
    /// </summary>
    public static class AdMobConfigurator
    {
        public const string ProdAndroidAppId = "ca-app-pub-7237545349255079~1461491445";
        public const string ProdAndroidRewardedId = "ca-app-pub-7237545349255079/3877745104";
        public const string ProdAndroidInterstitialId = "ca-app-pub-7237545349255079/1616569961";

        private const string MonetizationConfigPath = "Assets/_Project/Resources/MonetizationConfig.asset";

        [MenuItem("StackPop/Configure Live AdMob SDK & IDs")]
        public static void ConfigureAdMobAndDefines()
        {
            ConfigureGoogleMobileAdsSettings();
            ConfigureMonetizationConfig(useTestAds: true);
            EnsureScriptingDefine(NamedBuildTarget.Android, "STACKPOP_ADMOB");
            EnsureScriptingDefine(NamedBuildTarget.Standalone, "STACKPOP_ADMOB");
            AndroidProjectConfigurator.ConfigureAndroidSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[StackPop] AdMob SDK configured with App ID + Rewarded/Interstitial IDs and STACKPOP_ADMOB enabled.");
        }

        [MenuItem("StackPop/Switch AdMob to LIVE Production Ads")]
        public static void SwitchToLiveProductionAds()
        {
            ConfigureGoogleMobileAdsSettings();
            ConfigureMonetizationConfig(useTestAds: false);
            AssetDatabase.SaveAssets();
            Debug.Log("[StackPop] AdMob switched to LIVE Production Ads (useTestAds = false).");
        }

        private static void ConfigureGoogleMobileAdsSettings()
        {
            Type settingsType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings"))
                .FirstOrDefault(t => t != null);

            if (settingsType == null)
            {
                Debug.LogWarning("[StackPop] GoogleMobileAdsSettings type not found yet.");
                return;
            }

            MethodInfo loadMethod = settingsType.GetMethod("LoadInstance", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            UnityEngine.Object settingsObj = loadMethod?.Invoke(null, null) as UnityEngine.Object;
            if (settingsObj == null)
            {
                Debug.LogWarning("[StackPop] Could not load/create GoogleMobileAdsSettings.asset.");
                return;
            }

            SerializedObject so = new SerializedObject(settingsObj);
            SerializedProperty appIdProp = so.FindProperty("adMobAndroidAppId");
            if (appIdProp != null) appIdProp.stringValue = ProdAndroidAppId;

            SerializedProperty gradlePreProp = so.FindProperty("enableGradleBuildPreProcessor");
            if (gradlePreProp != null) gradlePreProp.boolValue = true;

            SerializedProperty kotlinOptProp = so.FindProperty("enableKotlinXCoroutinesPackagingOption");
            if (kotlinOptProp != null) kotlinOptProp.boolValue = true;

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settingsObj);
            Debug.Log($"[StackPop] GoogleMobileAdsSettings configured: adMobAndroidAppId = {ProdAndroidAppId}");
        }

        private static void ConfigureMonetizationConfig(bool useTestAds)
        {
            Directory.CreateDirectory("Assets/_Project/Resources");
            MonetizationConfig cfg = AssetDatabase.LoadAssetAtPath<MonetizationConfig>(MonetizationConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<MonetizationConfig>();
                AssetDatabase.CreateAsset(cfg, MonetizationConfigPath);
            }

            cfg.useTestAds = useTestAds;
            cfg.androidProdAppId = ProdAndroidAppId;
            cfg.androidProdRewardedId = ProdAndroidRewardedId;
            cfg.androidProdInterstitialId = ProdAndroidInterstitialId;
            EditorUtility.SetDirty(cfg);
            Debug.Log($"[StackPop] MonetizationConfig updated (useTestAds={useTestAds}, ProdRewarded={ProdAndroidRewardedId}, ProdInterstitial={ProdAndroidInterstitialId}).");
        }

        private static void EnsureScriptingDefine(NamedBuildTarget target, string symbol)
        {
            string existing = PlayerSettings.GetScriptingDefineSymbols(target);
            var list = existing.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
            if (!list.Contains(symbol))
            {
                list.Add(symbol);
                PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", list));
                Debug.Log($"[StackPop] Added Scripting Define '{symbol}' to {target.TargetName}.");
            }
        }
    }
}
