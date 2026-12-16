using System;

namespace StackPop
{
    public enum DiscColor
    {
        Red = 0,
        Blue = 1,
        Yellow = 2,
        Green = 3
    }

    public enum DiscModifier
    {
        None = 0,
        /// <summary>Requires 2 matching hits: first cracks armor, second pops disc.</summary>
        Armored = 1,
        /// <summary>Popping this icy layer slows all enemy towers temporarily.</summary>
        Chill = 2,
        /// <summary>Popping this fiery layer blasts nearby towers, popping their top disc too!</summary>
        Bomb = 3
    }

    public enum TowerArchetype
    {
        Standard = 0,
        Speedster = 1,
        Boss = 2
    }

    public enum CosmeticRarity
    {
        Starter = 0,
        Rare = 1,
        Epic = 2,
        Legendary = 3,
        Mythic = 4
    }

    public enum ArenaThemeId
    {
        MidnightNeon = 0,
        SynthwaveMagenta = 1,
        EmeraldMatrix = 2,
        ClassicDaylight = 3,
        ArcticCryo = 4,
        VolcanicEmber = 5,
        UltravioletPulse = 6,
        CrimsonVoid = 7,
        RoyalAurum = 8,
        PrismaticApex = 9
    }

    public enum TurretSkinId
    {
        NightOps = 0,
        CobaltViper = 1,
        EmeraldRecon = 2,
        CyberCrimson = 3,
        FrostStriker = 4,
        PlasmaViolet = 5,
        MagmaCore = 6,
        GoldPrime = 7,
        ObsidianPhantom = 8,
        CelestialNova = 9
    }

    [Serializable]
    public struct DiscLayerData
    {
        public DiscColor Color;
        public DiscModifier Modifier;
        public int ArmorHitsRemaining;

        public bool IsArmored => Modifier == DiscModifier.Armored && ArmorHitsRemaining > 0;
        public bool IsCrackedArmor => Modifier == DiscModifier.Armored && ArmorHitsRemaining == 0;
        public bool IsChill => Modifier == DiscModifier.Chill;
        public bool IsBomb => Modifier == DiscModifier.Bomb;

        public static DiscLayerData Plain(DiscColor color) => new DiscLayerData
        {
            Color = color,
            Modifier = DiscModifier.None,
            ArmorHitsRemaining = 0
        };

        public static DiscLayerData Armored(DiscColor color) => new DiscLayerData
        {
            Color = color,
            Modifier = DiscModifier.Armored,
            ArmorHitsRemaining = 1
        };

        public static DiscLayerData Chill(DiscColor color) => new DiscLayerData
        {
            Color = color,
            Modifier = DiscModifier.Chill,
            ArmorHitsRemaining = 0
        };

        public static DiscLayerData Bomb(DiscColor color) => new DiscLayerData
        {
            Color = color,
            Modifier = DiscModifier.Bomb,
            ArmorHitsRemaining = 0
        };
    }

    public enum GameMode
    {
        Levels = 0,
        Endless = 1
    }

    public enum LevelDifficultyTier
    {
        Normal = 0,
        Hard = 1,
        SuperHard = 2
    }

    public enum GameState
    {
        Title = 0,
        Playing = 1,
        Paused = 2,
        GameOver = 3,
        LevelComplete = 4,
        ReviveOffer = 5
    }

    public enum PowerUpType
    {
        Freeze = 0,
        ColorPop = 1,
        Blast = 2,
        Prism = 3
    }

    [Flags]
    public enum BoosterFlags
    {
        None = 0,
        CryoStart = 1 << 0,
        AegisShield = 1 << 1,
        InstantFever = 1 << 2,
        DoubleCoins = 1 << 3
    }

    public enum BadgeRarity
    {
        Bronze = 0,
        Silver = 1,
        Gold = 2,
        Platinum = 3,
        Diamond = 4,
        Mythic = 5
    }

    public enum BadgeCategory
    {
        Popping = 0,
        Demolition = 1,
        Campaign = 2,
        HardSlayer = 3,
        Stars = 4,
        Precision = 5,
        Endless = 6,
        Specials = 7,
        Tactics = 8,
        Collector = 9
    }

    public enum StatMetric
    {
        LayersPopped,
        TowersCollapsed,
        BestCombo,
        LevelsCleared,
        TotalStars,
        HardLevelsCleared,
        SuperHardLevelsCleared,
        BossesDefeated,
        FeverBursts,
        BombsDetonated,
        ChillPopped,
        ArmorCracked,
        SpeedstersCollapsed,
        HighestWave,
        BestScore,
        FlawlessClears,
        RevivesUsed,
        PowerUpsUsed,
        BoostersUsed,
        CosmeticsUnlocked,
        MissionStarsClaimed
    }

    public static class EconomyCatalog
    {
        public const int MaxRevivesPerRun = 3;
        public static readonly int[] ReviveCosts = { 750, 1000, 1200 };

        public const int BoosterCryoCost = 250;
        public const int BoosterAegisCost = 400;
        public const int BoosterFeverCost = 300;
        public const int BoosterDoubleCoinsCost = 350;

        public static int GetReviveCost(int revivesAlreadyUsed)
        {
            if (revivesAlreadyUsed < 0 || revivesAlreadyUsed >= ReviveCosts.Length)
                return -1;
            return ReviveCosts[revivesAlreadyUsed];
        }

        public static int GetBoosterCost(BoosterFlags flag)
        {
            return flag switch
            {
                BoosterFlags.CryoStart => BoosterCryoCost,
                BoosterFlags.AegisShield => BoosterAegisCost,
                BoosterFlags.InstantFever => BoosterFeverCost,
                BoosterFlags.DoubleCoins => BoosterDoubleCoinsCost,
                _ => 0
            };
        }

        public static int CalculateTotalBoostersCost(BoosterFlags flags)
        {
            int sum = 0;
            if ((flags & BoosterFlags.CryoStart) != 0) sum += BoosterCryoCost;
            if ((flags & BoosterFlags.AegisShield) != 0) sum += BoosterAegisCost;
            if ((flags & BoosterFlags.InstantFever) != 0) sum += BoosterFeverCost;
            if ((flags & BoosterFlags.DoubleCoins) != 0) sum += BoosterDoubleCoinsCost;
            return sum;
        }

        public static int CountArmedBoosters(BoosterFlags flags)
        {
            int c = 0;
            if ((flags & BoosterFlags.CryoStart) != 0) c++;
            if ((flags & BoosterFlags.AegisShield) != 0) c++;
            if ((flags & BoosterFlags.InstantFever) != 0) c++;
            if ((flags & BoosterFlags.DoubleCoins) != 0) c++;
            return c;
        }

        public static int GetPowerUpBuyCost(PowerUpType type)
        {
            return type switch
            {
                PowerUpType.Freeze => 200,
                PowerUpType.ColorPop => 220,
                PowerUpType.Blast => 280,
                PowerUpType.Prism => 320,
                _ => 250
            };
        }

        public static string GetPowerUpName(PowerUpType type)
        {
            return type switch
            {
                PowerUpType.Freeze => "CRYO FREEZE",
                PowerUpType.ColorPop => "COLOR NUKE",
                PowerUpType.Blast => "SHOCK BLAST",
                PowerUpType.Prism => "PRISM LASER",
                _ => "POWER-UP"
            };
        }

        public static string GetPowerUpShortName(PowerUpType type)
        {
            return type switch
            {
                PowerUpType.Freeze => "FREEZE",
                PowerUpType.ColorPop => "NUKE",
                PowerUpType.Blast => "BLAST",
                PowerUpType.Prism => "PRISM",
                _ => "PWR"
            };
        }

        public static string GetPowerUpDesc(PowerUpType type)
        {
            return type switch
            {
                PowerUpType.Freeze => "Freezes & slows all towers by 70% for 5s",
                PowerUpType.ColorPop => "Pops every top disc matching your active color",
                PowerUpType.Blast => "EMP pushes all towers back & strips 1 top layer",
                PowerUpType.Prism => "6s Rainbow shots — pops ANY color, zero penalty",
                _ => string.Empty
            };
        }
    }

    public enum FireControlMode
    {
        HybridFastFire = 0,
        SelectThenTap = 1
    }

    [Serializable]
    public struct RunSummary
    {
        public GameMode Mode;
        public int LevelNumber;
        public LevelDifficultyTier LevelTier;
        public int Score;
        public int BestScore;
        public bool IsNewBest;
        public int MaxCombo;
        public int LayersPopped;
        public int TowersCollapsed;
        public int BossesDefeated;
        public int FeverBurstsTriggered;
        public int WaveReached;
        public int CoinsEarned;
        public int AccuracyPercent;
    }

    [Serializable]
    public struct LevelResultSummary
    {
        public int LevelNumber;
        public LevelDifficultyTier Tier;
        public int StarsEarned;
        public int Score;
        public int CoinsEarned;
        public int BonusClearCoins;
        public int AccuracyPercent;
        public int MaxCombo;
        public int TowersCleared;
        public bool WasFlawless;
        public PowerUpType[] DroppedPowerUps;
    }

    public static class DiscColorUtility
    {
        public const int TotalColorCount = 4;

        public static string GetSymbol(DiscColor color)
        {
            return color switch
            {
                DiscColor.Red => "●",
                DiscColor.Blue => "▲",
                DiscColor.Yellow => "★",
                DiscColor.Green => "■",
                _ => "?"
            };
        }

        public static string GetDisplayName(DiscColor color)
        {
            return color switch
            {
                DiscColor.Red => "RED",
                DiscColor.Blue => "BLUE",
                DiscColor.Yellow => "YELLOW",
                DiscColor.Green => "GREEN",
                _ => "UNKNOWN"
            };
        }
    }
}
