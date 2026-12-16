using UnityEngine;

namespace StackPop
{
    public enum IapProductKind
    {
        RemoveAds,
        StarterPack,
        CoinPack
    }

    public readonly struct IapProductSpec
    {
        public readonly string ProductId;
        public readonly string Title;
        public readonly string Subtitle;
        public readonly string BadgeTag;
        public readonly string FallbackPriceInr;
        public readonly string FallbackPriceUsd;
        public readonly int CoinsGranted;
        public readonly int PowerUpsEachGranted;
        public readonly bool RemovesForcedAds;
        public readonly bool IsNonConsumable;
        public readonly IapProductKind Kind;
        public readonly Color AccentColor;

        public IapProductSpec(
            string productId,
            string title,
            string subtitle,
            string badgeTag,
            string fallbackPriceInr,
            string fallbackPriceUsd,
            int coinsGranted,
            int powerUpsEachGranted,
            bool removesForcedAds,
            bool isNonConsumable,
            IapProductKind kind,
            Color accentColor)
        {
            ProductId = productId;
            Title = title;
            Subtitle = subtitle;
            BadgeTag = badgeTag;
            FallbackPriceInr = fallbackPriceInr;
            FallbackPriceUsd = fallbackPriceUsd;
            CoinsGranted = coinsGranted;
            PowerUpsEachGranted = powerUpsEachGranted;
            RemovesForcedAds = removesForcedAds;
            IsNonConsumable = isNonConsumable;
            Kind = kind;
            AccentColor = accentColor;
        }
    }

    /// <summary>
    /// Official Google Play Billing SKU catalog for StackPop (com.shaanoo.stackpop).
    /// Google Play Billing natively supports UPI, GPay, PhonePe, Paytm, Cards & NetBanking in India
    /// plus local currencies worldwide.
    /// </summary>
    public static class IapCatalog
    {
        public const string SkuRemoveAds = "com.shaanoo.stackpop.remove_ads";
        public const string SkuStarterPack = "com.shaanoo.stackpop.starter_pack";
        public const string SkuCoins500 = "com.shaanoo.stackpop.coins_500";
        public const string SkuCoins1500 = "com.shaanoo.stackpop.coins_1500";
        public const string SkuCoins4000 = "com.shaanoo.stackpop.coins_4000";
        public const string SkuCoins10000 = "com.shaanoo.stackpop.coins_10000";

        public static readonly IapProductSpec[] Products =
        {
            new IapProductSpec(
                SkuRemoveAds,
                "Remove Ads",
                "Zero forced ads forever  •  +500 Coins",
                "FOREVER",
                "₹149", "$1.99",
                coinsGranted: 500,
                powerUpsEachGranted: 0,
                removesForcedAds: true,
                isNonConsumable: true,
                IapProductKind.RemoveAds,
                new Color(1.00f, 0.28f, 0.44f, 1f)),

            new IapProductSpec(
                SkuStarterPack,
                "Starter Pack",
                "1,200 Coins  •  2x All 4 Power-Ups",
                "ONE-TIME",
                "₹99", "$0.99",
                coinsGranted: 1200,
                powerUpsEachGranted: 2,
                removesForcedAds: false,
                isNonConsumable: true,
                IapProductKind.StarterPack,
                new Color(0.06f, 0.76f, 0.54f, 1f)),

            new IapProductSpec(
                SkuCoins500,
                "500 Coins",
                "Handful of Pop Coins",
                "",
                "₹49", "$0.49",
                coinsGranted: 500,
                powerUpsEachGranted: 0,
                removesForcedAds: false,
                isNonConsumable: false,
                IapProductKind.CoinPack,
                new Color(0.22f, 0.74f, 0.97f, 1f)),

            new IapProductSpec(
                SkuCoins1500,
                "1,500 Coins",
                "Coin Pouch  •  +20% Bonus",
                "+20%",
                "₹129", "$1.49",
                coinsGranted: 1500,
                powerUpsEachGranted: 0,
                removesForcedAds: false,
                isNonConsumable: false,
                IapProductKind.CoinPack,
                new Color(0.42f, 0.45f, 0.98f, 1f)),

            new IapProductSpec(
                SkuCoins4000,
                "4,000 Coins",
                "Coin Chest  •  Most Popular",
                "POPULAR",
                "₹299", "$2.99",
                coinsGranted: 4000,
                powerUpsEachGranted: 0,
                removesForcedAds: false,
                isNonConsumable: false,
                IapProductKind.CoinPack,
                new Color(0.98f, 0.75f, 0.14f, 1f)),

            new IapProductSpec(
                SkuCoins10000,
                "10,000 Coins",
                "Mega Vault  •  Best Value",
                "BEST VALUE",
                "₹599", "$6.99",
                coinsGranted: 10000,
                powerUpsEachGranted: 0,
                removesForcedAds: false,
                isNonConsumable: false,
                IapProductKind.CoinPack,
                new Color(0.68f, 0.36f, 0.98f, 1f))
        };

        public static bool TryGetProduct(string productId, out IapProductSpec spec)
        {
            for (int i = 0; i < Products.Length; i++)
            {
                if (Products[i].ProductId == productId)
                {
                    spec = Products[i];
                    return true;
                }
            }
            spec = default;
            return false;
        }

        public static bool IsAlreadyOwned(in IapProductSpec spec)
        {
            if (spec.Kind == IapProductKind.RemoveAds) return SaveManager.AdsRemoved;
            if (spec.Kind == IapProductKind.StarterPack) return SaveManager.StarterPackPurchased;
            return false;
        }
    }
}
