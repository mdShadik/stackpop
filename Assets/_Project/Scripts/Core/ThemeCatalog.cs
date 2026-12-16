using UnityEngine;

namespace StackPop
{
    public readonly struct ArenaThemeSpec
    {
        public readonly ArenaThemeId Id;
        public readonly string DisplayName;
        public readonly string Subtitle;
        public readonly CosmeticRarity Rarity;
        public readonly int Price;
        public readonly Color CameraBg;
        public readonly Color GridTint;
        public readonly Color RadarTint;
        public readonly Color MoteTint;
        public readonly Color VignetteTint;
        public readonly Color PreviewAccent;

        public ArenaThemeSpec(
            ArenaThemeId id, string name, string subtitle, CosmeticRarity rarity, int price,
            Color cameraBg, Color gridTint, Color radarTint, Color moteTint, Color vignetteTint, Color previewAccent)
        {
            Id = id;
            DisplayName = name;
            Subtitle = subtitle;
            Rarity = rarity;
            Price = price;
            CameraBg = cameraBg;
            GridTint = gridTint;
            RadarTint = radarTint;
            MoteTint = moteTint;
            VignetteTint = vignetteTint;
            PreviewAccent = previewAccent;
        }
    }

    public readonly struct TurretSkinSpec
    {
        public readonly TurretSkinId Id;
        public readonly string DisplayName;
        public readonly string Subtitle;
        public readonly CosmeticRarity Rarity;
        public readonly int Price;
        public readonly Color BaseTint;
        public readonly Color BarrelTint;
        public readonly Color PreviewAccent;

        public TurretSkinSpec(
            TurretSkinId id, string name, string subtitle, CosmeticRarity rarity, int price,
            Color baseTint, Color barrelTint, Color previewAccent)
        {
            Id = id;
            DisplayName = name;
            Subtitle = subtitle;
            Rarity = rarity;
            Price = price;
            BaseTint = baseTint;
            BarrelTint = barrelTint;
            PreviewAccent = previewAccent;
        }
    }

    public static class ThemeCatalog
    {
        public static readonly ArenaThemeSpec[] Themes =
        {
            new ArenaThemeSpec(
                ArenaThemeId.MidnightNeon, "Midnight Neon", "Deep obsidian cyber grid", CosmeticRarity.Starter, 0,
                new Color(0.031f, 0.047f, 0.098f, 1f), Color.white,
                new Color(0.32f, 0.50f, 0.85f, 0.28f), new Color(0.38f, 0.65f, 1.00f, 1f),
                Color.white, new Color(0.36f, 0.56f, 1.00f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.SynthwaveMagenta, "Synthwave", "Retro neon magenta & violet", CosmeticRarity.Rare, 250,
                new Color(0.085f, 0.025f, 0.145f, 1f), new Color(1.00f, 0.58f, 0.96f, 1f),
                new Color(0.95f, 0.30f, 0.82f, 0.32f), new Color(1.00f, 0.40f, 0.88f, 1f),
                new Color(1.00f, 0.55f, 0.92f, 0.90f), new Color(0.96f, 0.34f, 0.80f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.EmeraldMatrix, "Cyber Matrix", "Obsidian emerald phosphor", CosmeticRarity.Rare, 450,
                new Color(0.020f, 0.085f, 0.060f, 1f), new Color(0.55f, 1.00f, 0.76f, 1f),
                new Color(0.14f, 0.86f, 0.54f, 0.30f), new Color(0.18f, 0.96f, 0.62f, 1f),
                new Color(0.55f, 1.00f, 0.78f, 0.88f), new Color(0.08f, 0.82f, 0.54f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.ClassicDaylight, "Studio Solar", "Warm amber twilight slate", CosmeticRarity.Rare, 700,
                new Color(0.095f, 0.072f, 0.048f, 1f), new Color(1.00f, 0.86f, 0.62f, 1f),
                new Color(1.00f, 0.74f, 0.24f, 0.30f), new Color(1.00f, 0.80f, 0.32f, 1f),
                new Color(1.00f, 0.84f, 0.55f, 0.88f), new Color(0.98f, 0.75f, 0.16f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.ArcticCryo, "Arctic Cryo", "Frozen glacial sapphire vault", CosmeticRarity.Epic, 1000,
                new Color(0.022f, 0.078f, 0.135f, 1f), new Color(0.62f, 0.94f, 1.00f, 1f),
                new Color(0.24f, 0.88f, 1.00f, 0.34f), new Color(0.45f, 0.95f, 1.00f, 1f),
                new Color(0.55f, 0.92f, 1.00f, 0.90f), new Color(0.18f, 0.84f, 0.98f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.VolcanicEmber, "Volcanic Ember", "Molten obsidian magma core", CosmeticRarity.Epic, 1400,
                new Color(0.125f, 0.036f, 0.025f, 1f), new Color(1.00f, 0.62f, 0.42f, 1f),
                new Color(1.00f, 0.44f, 0.12f, 0.34f), new Color(1.00f, 0.54f, 0.16f, 1f),
                new Color(1.00f, 0.48f, 0.28f, 0.90f), new Color(1.00f, 0.44f, 0.12f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.UltravioletPulse, "Ultraviolet", "Electric amethyst plasma grid", CosmeticRarity.Epic, 1900,
                new Color(0.058f, 0.028f, 0.165f, 1f), new Color(0.76f, 0.60f, 1.00f, 1f),
                new Color(0.66f, 0.38f, 1.00f, 0.35f), new Color(0.74f, 0.50f, 1.00f, 1f),
                new Color(0.70f, 0.48f, 1.00f, 0.92f), new Color(0.66f, 0.44f, 0.98f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.CrimsonVoid, "Crimson Void", "Deep ruby tactical war-room", CosmeticRarity.Legendary, 2600,
                new Color(0.115f, 0.020f, 0.055f, 1f), new Color(1.00f, 0.50f, 0.60f, 1f),
                new Color(1.00f, 0.22f, 0.36f, 0.35f), new Color(1.00f, 0.32f, 0.44f, 1f),
                new Color(1.00f, 0.34f, 0.48f, 0.92f), new Color(1.00f, 0.24f, 0.38f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.RoyalAurum, "Royal Aurum", "Black-gold championship arena", CosmeticRarity.Legendary, 3500,
                new Color(0.068f, 0.056f, 0.026f, 1f), new Color(1.00f, 0.88f, 0.48f, 1f),
                new Color(1.00f, 0.80f, 0.20f, 0.38f), new Color(1.00f, 0.86f, 0.34f, 1f),
                new Color(1.00f, 0.82f, 0.36f, 0.92f), new Color(1.00f, 0.78f, 0.14f, 1f)),

            new ArenaThemeSpec(
                ArenaThemeId.PrismaticApex, "Prismatic Apex", "Iridescent astral neon cosmos", CosmeticRarity.Mythic, 5000,
                new Color(0.042f, 0.032f, 0.125f, 1f), new Color(0.68f, 0.92f, 1.00f, 1f),
                new Color(0.32f, 0.96f, 0.92f, 0.42f), new Color(1.00f, 0.52f, 0.88f, 1f),
                new Color(0.58f, 0.88f, 1.00f, 0.96f), new Color(0.24f, 0.94f, 0.86f, 1f))
        };

        public static readonly TurretSkinSpec[] TurretSkins =
        {
            new TurretSkinSpec(
                TurretSkinId.NightOps, "Night-Ops", "Brushed slate titanium", CosmeticRarity.Starter, 0,
                Color.white, Color.white, new Color(0.58f, 0.68f, 0.84f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.CobaltViper, "Cobalt Viper", "Anodized electric-blue alloy", CosmeticRarity.Rare, 300,
                new Color(0.56f, 0.78f, 1.00f, 1f), new Color(0.68f, 0.86f, 1.00f, 1f),
                new Color(0.26f, 0.58f, 1.00f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.EmeraldRecon, "Emerald Recon", "Cyber-green stealth frame", CosmeticRarity.Rare, 550,
                new Color(0.46f, 0.96f, 0.74f, 1f), new Color(0.62f, 1.00f, 0.82f, 1f),
                new Color(0.10f, 0.82f, 0.54f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.CyberCrimson, "Crimson Ops", "Carbon-red tactical hull", CosmeticRarity.Rare, 850,
                new Color(1.00f, 0.52f, 0.58f, 1f), new Color(1.00f, 0.64f, 0.68f, 1f),
                new Color(1.00f, 0.28f, 0.36f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.FrostStriker, "Frost Striker", "Cryo-titanium glacier hull", CosmeticRarity.Epic, 1200,
                new Color(0.58f, 0.92f, 1.00f, 1f), new Color(0.78f, 0.97f, 1.00f, 1f),
                new Color(0.22f, 0.82f, 1.00f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.PlasmaViolet, "Plasma Violet", "Ionized amethyst mech shell", CosmeticRarity.Epic, 1650,
                new Color(0.80f, 0.60f, 1.00f, 1f), new Color(0.88f, 0.74f, 1.00f, 1f),
                new Color(0.68f, 0.44f, 1.00f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.MagmaCore, "Magma Core", "Forged molten iron chassis", CosmeticRarity.Epic, 2200,
                new Color(1.00f, 0.62f, 0.34f, 1f), new Color(1.00f, 0.76f, 0.46f, 1f),
                new Color(1.00f, 0.48f, 0.14f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.GoldPrime, "Gold Prime", "Royal gilded championship alloy", CosmeticRarity.Legendary, 3000,
                new Color(1.00f, 0.86f, 0.38f, 1f), new Color(1.00f, 0.92f, 0.56f, 1f),
                new Color(0.98f, 0.76f, 0.16f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.ObsidianPhantom, "Obsidian X", "Stealth matte carbon prototype", CosmeticRarity.Legendary, 4000,
                new Color(0.52f, 0.56f, 0.68f, 1f), new Color(0.96f, 0.42f, 0.82f, 1f),
                new Color(0.95f, 0.34f, 0.76f, 1f)),

            new TurretSkinSpec(
                TurretSkinId.CelestialNova, "Celestial Nova", "Pearlescent diamond chrome", CosmeticRarity.Mythic, 5500,
                new Color(1.00f, 0.98f, 0.94f, 1f), new Color(0.76f, 0.98f, 1.00f, 1f),
                new Color(0.28f, 0.96f, 0.90f, 1f))
        };

        public static Color GetRarityColor(CosmeticRarity rarity)
        {
            return rarity switch
            {
                CosmeticRarity.Rare => new Color(0.22f, 0.74f, 0.97f, 1f),      // sky-400
                CosmeticRarity.Epic => new Color(0.68f, 0.52f, 1.00f, 1f),      // violet-400
                CosmeticRarity.Legendary => new Color(0.98f, 0.75f, 0.14f, 1f), // amber-400
                CosmeticRarity.Mythic => new Color(1.00f, 0.34f, 0.58f, 1f),    // rose-pink
                _ => new Color(0.58f, 0.64f, 0.75f, 1f)                         // slate-400
            };
        }

        public static string GetRarityLabel(CosmeticRarity rarity)
        {
            return rarity switch
            {
                CosmeticRarity.Rare => "RARE",
                CosmeticRarity.Epic => "EPIC",
                CosmeticRarity.Legendary => "LEGENDARY",
                CosmeticRarity.Mythic => "MYTHIC",
                _ => "STARTER"
            };
        }

        public static ArenaThemeSpec GetTheme(ArenaThemeId id)
        {
            int idx = (int)id;
            if (idx >= 0 && idx < Themes.Length) return Themes[idx];
            return Themes[0];
        }

        public static TurretSkinSpec GetSkin(TurretSkinId id)
        {
            int idx = (int)id;
            if (idx >= 0 && idx < TurretSkins.Length) return TurretSkins[idx];
            return TurretSkins[0];
        }
    }
}
