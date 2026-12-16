using UnityEngine;

namespace StackPop
{
    public enum RewardedAdPlacement
    {
        FreeRevive,
        DoubleLevelCoins,
        ShopFreeCoins
    }

    /// <summary>
    /// Central configuration asset for Google AdMob & Google Play Billing (Unity IAP).
    /// Pre-filled with Google's official Android Test Ad Unit IDs so QA builds are 100% policy-safe.
    /// Flip <see cref="useTestAds"/> to false and paste your AdMob Production IDs before Play Store launch.
    /// </summary>
    [CreateAssetMenu(fileName = "MonetizationConfig", menuName = "StackPop/Monetization Config")]
    public class MonetizationConfig : ScriptableObject
    {
        [Header("AdMob Mode (Keep TRUE during dev/QA — Google Play Policy!)")]
        public bool useTestAds = true;

        [Header("Google Official Android Test Ad Unit IDs")]
        public string androidTestAppId = "ca-app-pub-3940256099942544~3347511713";
        public string androidTestRewardedId = "ca-app-pub-3940256099942544/5224354917";
        public string androidTestInterstitialId = "ca-app-pub-3940256099942544/1033173712";

        [Header("Your Production AdMob Android IDs (Paste from AdMob Console)")]
        public string androidProdAppId = "";
        public string androidProdRewardedId = "";
        public string androidProdInterstitialId = "";

        [Header("Player-Friendly Interstitial Pacing")]
        [Tooltip("Never show forced interstitial ads before the player reaches this level.")]
        public int minLevelForInterstitials = 3;
        [Tooltip("Show at most 1 interstitial every N completed/failed runs.")]
        public int interstitialEveryNRuns = 3;
        [Tooltip("Minimum seconds between forced interstitial ads.")]
        public float interstitialCooldownSeconds = 90f;

        [Header("Rewarded Ad Rewards")]
        public int shopFreeCoinsReward = 150;
        public float shopFreeCoinsCooldownSeconds = 45f;
        [Tooltip("Max free Rewarded Ad revives allowed per run (in addition to Coin revives).")]
        public int maxAdRevivesPerRun = 1;

        [Header("Test Simulation Duration (When AdMob SDK is not installed yet)")]
        public float simulatedTestAdSeconds = 3.0f;

        public string ActiveRewardedUnitId =>
            (useTestAds || string.IsNullOrWhiteSpace(androidProdRewardedId))
                ? androidTestRewardedId
                : androidProdRewardedId.Trim();

        public string ActiveInterstitialUnitId =>
            (useTestAds || string.IsNullOrWhiteSpace(androidProdInterstitialId))
                ? androidTestInterstitialId
                : androidProdInterstitialId.Trim();

        public static MonetizationConfig CreateRuntimeDefaults()
        {
            return CreateInstance<MonetizationConfig>();
        }
    }
}
