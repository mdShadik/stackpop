using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace StackPop.Tests
{
    public class MonetizationTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteAll();
        }

        [Test]
        public void IapCatalog_HasUniqueSkusAndValidPrices()
        {
            Assert.GreaterOrEqual(IapCatalog.Products.Length, 6);
            HashSet<string> seen = new HashSet<string>();
            for (int i = 0; i < IapCatalog.Products.Length; i++)
            {
                IapProductSpec p = IapCatalog.Products[i];
                Assert.IsFalse(string.IsNullOrEmpty(p.ProductId));
                Assert.IsTrue(p.ProductId.StartsWith("com.shaanoo.stackpop."));
                Assert.IsTrue(seen.Add(p.ProductId), $"Duplicate SKU: {p.ProductId}");
                Assert.IsFalse(string.IsNullOrEmpty(p.FallbackPriceInr));
                Assert.IsFalse(string.IsNullOrEmpty(p.FallbackPriceUsd));
            }
        }

        [Test]
        public void IapManager_CoinPackGrantAddsExactCoinsAndIsRepeatable()
        {
            Assert.IsTrue(IapCatalog.TryGetProduct(IapCatalog.SkuCoins4000, out IapProductSpec pack));
            int before = SaveManager.Coins;

            IapPurchaseResult r1 = IapManager.GrantProductRewards(pack);
            Assert.IsTrue(r1.Succeeded);
            Assert.AreEqual(4000, r1.CoinsGranted);
            Assert.AreEqual(before + 4000, SaveManager.Coins);

            IapPurchaseResult r2 = IapManager.GrantProductRewards(pack);
            Assert.IsTrue(r2.Succeeded);
            Assert.AreEqual(before + 8000, SaveManager.Coins);
        }

        [Test]
        public void IapManager_RemoveAdsPersistsAndGrantsBonusOnlyOnce()
        {
            Assert.IsTrue(IapCatalog.TryGetProduct(IapCatalog.SkuRemoveAds, out IapProductSpec removeAds));
            Assert.IsFalse(SaveManager.AdsRemoved);

            IapPurchaseResult r1 = IapManager.GrantProductRewards(removeAds);
            Assert.IsTrue(r1.Succeeded);
            Assert.IsTrue(r1.AdsRemovedGranted);
            Assert.AreEqual(500, r1.CoinsGranted);
            Assert.IsTrue(SaveManager.AdsRemoved);
            Assert.AreEqual(500, SaveManager.Coins);

            // Second grant (restore) must NOT double-grant bonus coins
            IapPurchaseResult r2 = IapManager.GrantProductRewards(removeAds);
            Assert.IsTrue(r2.Succeeded);
            Assert.IsTrue(r2.WasRestore);
            Assert.AreEqual(0, r2.CoinsGranted);
            Assert.AreEqual(500, SaveManager.Coins);
        }

        [Test]
        public void IapManager_StarterPackIsOneTimeAndGrantsCoinsPlusAllPowerUps()
        {
            Assert.IsTrue(IapCatalog.TryGetProduct(IapCatalog.SkuStarterPack, out IapProductSpec starter));
            Assert.IsFalse(SaveManager.StarterPackPurchased);

            int beforeFreeze = SaveManager.GetPowerUpCount(PowerUpType.Freeze);
            int beforeColor = SaveManager.GetPowerUpCount(PowerUpType.ColorPop);
            int beforeBlast = SaveManager.GetPowerUpCount(PowerUpType.Blast);
            int beforePrism = SaveManager.GetPowerUpCount(PowerUpType.Prism);

            IapPurchaseResult r1 = IapManager.GrantProductRewards(starter);
            Assert.IsTrue(r1.Succeeded);
            Assert.AreEqual(1200, r1.CoinsGranted);
            Assert.AreEqual(8, r1.PowerUpsGranted.Length); // 2x of all 4 power-ups
            Assert.IsTrue(SaveManager.StarterPackPurchased);
            Assert.AreEqual(beforeFreeze + 2, SaveManager.GetPowerUpCount(PowerUpType.Freeze));
            Assert.AreEqual(beforeColor + 2, SaveManager.GetPowerUpCount(PowerUpType.ColorPop));
            Assert.AreEqual(beforeBlast + 2, SaveManager.GetPowerUpCount(PowerUpType.Blast));
            Assert.AreEqual(beforePrism + 2, SaveManager.GetPowerUpCount(PowerUpType.Prism));

            // One-time lock prevents double purchase
            IapPurchaseResult r2 = IapManager.GrantProductRewards(starter);
            Assert.IsFalse(r2.Succeeded);
        }

        [Test]
        public void AdManager_InterstitialPacingRespectsLevelGateCooldownAndRemoveAds()
        {
            MonetizationConfig cfg = MonetizationConfig.CreateRuntimeDefaults();
            cfg.minLevelForInterstitials = 3;
            cfg.interstitialEveryNRuns = 3;
            cfg.interstitialCooldownSeconds = 90f;

            // Blocked on early tutorial levels (Levels 1-2)
            Assert.IsFalse(AdManager.ShouldShowInterstitial(2, adsRemoved: false, runsSinceLast: 5, secondsSinceLast: 300f, cfg));
            // Blocked if fewer than N runs elapsed
            Assert.IsFalse(AdManager.ShouldShowInterstitial(5, adsRemoved: false, runsSinceLast: 2, secondsSinceLast: 300f, cfg));
            // Blocked if cooldown hasn't elapsed
            Assert.IsFalse(AdManager.ShouldShowInterstitial(5, adsRemoved: false, runsSinceLast: 3, secondsSinceLast: 45f, cfg));
            // Allowed when all conditions met
            Assert.IsTrue(AdManager.ShouldShowInterstitial(3, adsRemoved: false, runsSinceLast: 3, secondsSinceLast: 120f, cfg));
            // Permanently suppressed when Remove Ads is owned!
            Assert.IsFalse(AdManager.ShouldShowInterstitial(10, adsRemoved: true, runsSinceLast: 10, secondsSinceLast: 999f, cfg));

            Object.DestroyImmediate(cfg);
        }
    }
}
