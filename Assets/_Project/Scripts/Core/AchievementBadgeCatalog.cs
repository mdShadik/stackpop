using System.Collections.Generic;
using UnityEngine;

namespace StackPop
{
    public readonly struct AchievementBadgeDefinition
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Requirement;
        public readonly BadgeCategory Category;
        public readonly BadgeRarity Rarity;
        public readonly StatMetric Metric;
        public readonly int TargetValue;
        public readonly int CoinReward;

        public AchievementBadgeDefinition(
            string id, string name, string requirement,
            BadgeCategory category, BadgeRarity rarity,
            StatMetric metric, int targetValue, int coinReward)
        {
            Id = id;
            Name = name;
            Requirement = requirement;
            Category = category;
            Rarity = rarity;
            Metric = metric;
            TargetValue = targetValue;
            CoinReward = coinReward;
        }
    }

    /// <summary>
    /// 100 Collectible Achievement Badges organized into 10 Categories x 10 Badges
    /// across 6 rarity tiers (Bronze -> Silver -> Gold -> Platinum -> Diamond -> Mythic).
    /// </summary>
    public static class AchievementBadgeCatalog
    {
        public static readonly AchievementBadgeDefinition[] Badges = BuildAll100Badges();

        private static AchievementBadgeDefinition[] BuildAll100Badges()
        {
            var list = new List<AchievementBadgeDefinition>(100);

            // 1. Popping Mastery (10)
            AddSeries(list, BadgeCategory.Popping, StatMetric.LayersPopped, "pop", "Pop {0} Layers",
                new[] { "First Click", "Disc Tapper", "Ring Buster", "Color Crusher", "Stack Shredder", "Neon Striker", "Layer Storm", "Hyper Popper", "Plasma Cascade", "Pop God" },
                new[] { 10, 50, 250, 1000, 2500, 5000, 10000, 25000, 50000, 100000 });

            // 2. Tower Demolition (10)
            AddSeries(list, BadgeCategory.Demolition, StatMetric.TowersCollapsed, "twr", "Collapse {0} Towers",
                new[] { "Timber!", "Stack Toppler", "Wrecking Ball", "Skyline Breaker", "Turret Defender", "Colossus Fall", "Siege Crusher", "Demolition King", "Obliterator", "Arena Sovereign" },
                new[] { 1, 10, 50, 150, 400, 1000, 2500, 5000, 10000, 25000 });

            // 3. Campaign Saga (10)
            AddSeries(list, BadgeCategory.Campaign, StatMetric.LevelsCleared, "lvl", "Clear Level {0}",
                new[] { "Bootcamp", "Rookie Runner", "Sector Scout", "Neon Cadet", "Frontier Ace", "Vector Knight", "Cyber Warden", "Star Marshal", "Century Victor", "Infinite Legend" },
                new[] { 1, 5, 10, 15, 25, 40, 60, 80, 100, 150 });

            // 4. Hard & Super Hard Slayer (10)
            list.Add(B("hs_1", "Heat Check", "Clear 1 HARD Level", BadgeCategory.HardSlayer, BadgeRarity.Bronze, StatMetric.HardLevelsCleared, 1, 30));
            list.Add(B("hs_2", "Fire Walker", "Clear 3 HARD Levels", BadgeCategory.HardSlayer, BadgeRarity.Silver, StatMetric.HardLevelsCleared, 3, 50));
            list.Add(B("hs_3", "Inferno Ace", "Clear 5 HARD Levels", BadgeCategory.HardSlayer, BadgeRarity.Gold, StatMetric.HardLevelsCleared, 5, 80));
            list.Add(B("hs_4", "Blaze Master", "Clear 10 HARD Levels", BadgeCategory.HardSlayer, BadgeRarity.Platinum, StatMetric.HardLevelsCleared, 10, 130));
            list.Add(B("hs_5", "Solar Tyrant", "Clear 20 HARD Levels", BadgeCategory.HardSlayer, BadgeRarity.Diamond, StatMetric.HardLevelsCleared, 20, 220));
            list.Add(B("sh_1", "Apex Breaker", "Clear 1 SUPER HARD", BadgeCategory.HardSlayer, BadgeRarity.Silver, StatMetric.SuperHardLevelsCleared, 1, 60));
            list.Add(B("sh_2", "Nightmare Tamer", "Clear 2 SUPER HARD", BadgeCategory.HardSlayer, BadgeRarity.Gold, StatMetric.SuperHardLevelsCleared, 2, 100));
            list.Add(B("sh_3", "Crimson Champion", "Clear 5 SUPER HARD", BadgeCategory.HardSlayer, BadgeRarity.Platinum, StatMetric.SuperHardLevelsCleared, 5, 180));
            list.Add(B("sh_4", "Overlord Bane", "Clear 10 SUPER HARD", BadgeCategory.HardSlayer, BadgeRarity.Diamond, StatMetric.SuperHardLevelsCleared, 10, 300));
            list.Add(B("sh_5", "Mythic Untouchable", "Clear 15 SUPER HARD", BadgeCategory.HardSlayer, BadgeRarity.Mythic, StatMetric.SuperHardLevelsCleared, 15, 500));

            // 5. Star Perfectionist (10)
            AddSeries(list, BadgeCategory.Stars, StatMetric.TotalStars, "str", "Earn {0} Level Stars",
                new[] { "First Shine", "Star Seeker", "Constellation", "Bright Horizon", "Celestial Guard", "Nova Crown", "Nebula Master", "Galactic Star", "Supernova", "Astral Perfection" },
                new[] { 3, 15, 30, 60, 100, 150, 225, 300, 450, 600 });

            // 6. Combo & Precision (10)
            list.Add(B("cb_1", "Hot Streak", "Reach x5 Combo", BadgeCategory.Precision, BadgeRarity.Bronze, StatMetric.BestCombo, 5, 20));
            list.Add(B("cb_2", "Chain Lightning", "Reach x10 Combo", BadgeCategory.Precision, BadgeRarity.Silver, StatMetric.BestCombo, 10, 40));
            list.Add(B("cb_3", "Unstoppable", "Reach x15 Combo", BadgeCategory.Precision, BadgeRarity.Gold, StatMetric.BestCombo, 15, 70));
            list.Add(B("cb_4", "Hyper Flow", "Reach x25 Combo", BadgeCategory.Precision, BadgeRarity.Platinum, StatMetric.BestCombo, 25, 120));
            list.Add(B("cb_5", "Laser Focus", "Reach x40 Combo", BadgeCategory.Precision, BadgeRarity.Diamond, StatMetric.BestCombo, 40, 200));
            list.Add(B("cb_6", "Godlike Rhythm", "Reach x60 Combo", BadgeCategory.Precision, BadgeRarity.Mythic, StatMetric.BestCombo, 60, 350));
            list.Add(B("fl_1", "Clean Sweep", "1 Flawless 100% Clear", BadgeCategory.Precision, BadgeRarity.Bronze, StatMetric.FlawlessClears, 1, 35));
            list.Add(B("fl_2", "Deadeye", "5 Flawless 100% Clears", BadgeCategory.Precision, BadgeRarity.Gold, StatMetric.FlawlessClears, 5, 90));
            list.Add(B("fl_3", "Zero Error", "15 Flawless 100% Clears", BadgeCategory.Precision, BadgeRarity.Diamond, StatMetric.FlawlessClears, 15, 200));
            list.Add(B("fl_4", "Perfectionist", "30 Flawless 100% Clears", BadgeCategory.Precision, BadgeRarity.Mythic, StatMetric.FlawlessClears, 30, 400));

            // 7. Endless Legend (10)
            list.Add(B("ew_1", "Wave Rider", "Reach Endless Wave 3", BadgeCategory.Endless, BadgeRarity.Bronze, StatMetric.HighestWave, 3, 25));
            list.Add(B("ew_2", "Storm Chaser", "Reach Endless Wave 5", BadgeCategory.Endless, BadgeRarity.Bronze, StatMetric.HighestWave, 5, 40));
            list.Add(B("ew_3", "Iron Turret", "Reach Endless Wave 8", BadgeCategory.Endless, BadgeRarity.Silver, StatMetric.HighestWave, 8, 65));
            list.Add(B("ew_4", "Neon Veteran", "Reach Endless Wave 12", BadgeCategory.Endless, BadgeRarity.Gold, StatMetric.HighestWave, 12, 110));
            list.Add(B("ew_5", "Endless Titan", "Reach Endless Wave 18", BadgeCategory.Endless, BadgeRarity.Platinum, StatMetric.HighestWave, 18, 180));
            list.Add(B("ew_6", "Immortal Sentinel", "Reach Endless Wave 25", BadgeCategory.Endless, BadgeRarity.Mythic, StatMetric.HighestWave, 25, 350));
            list.Add(B("es_1", "Score Starter", "Hit 10,000 Best Score", BadgeCategory.Endless, BadgeRarity.Bronze, StatMetric.BestScore, 10000, 30));
            list.Add(B("es_2", "Arcade Ace", "Hit 50,000 Best Score", BadgeCategory.Endless, BadgeRarity.Silver, StatMetric.BestScore, 50000, 75));
            list.Add(B("es_3", "Neon Mogul", "Hit 150,000 Best Score", BadgeCategory.Endless, BadgeRarity.Gold, StatMetric.BestScore, 150000, 160));
            list.Add(B("es_4", "Half Millionaire", "Hit 500,000 Best Score", BadgeCategory.Endless, BadgeRarity.Diamond, StatMetric.BestScore, 500000, 350));

            // 8. Specials & Boss Hunter (10)
            list.Add(B("sp_1", "Crown Breaker", "Defeat 1 Giant Boss", BadgeCategory.Specials, BadgeRarity.Bronze, StatMetric.BossesDefeated, 1, 25));
            list.Add(B("sp_2", "Titan Hunter", "Defeat 10 Giant Bosses", BadgeCategory.Specials, BadgeRarity.Silver, StatMetric.BossesDefeated, 10, 70));
            list.Add(B("sp_3", "Boss Conqueror", "Defeat 35 Giant Bosses", BadgeCategory.Specials, BadgeRarity.Gold, StatMetric.BossesDefeated, 35, 150));
            list.Add(B("sp_4", "Emperor Slayer", "Defeat 100 Giant Bosses", BadgeCategory.Specials, BadgeRarity.Mythic, StatMetric.BossesDefeated, 100, 400));
            list.Add(B("sp_5", "Pyro Spark", "Detonate 10 Bomb Discs", BadgeCategory.Specials, BadgeRarity.Bronze, StatMetric.BombsDetonated, 10, 30));
            list.Add(B("sp_6", "Chain Reaction", "Detonate 75 Bomb Discs", BadgeCategory.Specials, BadgeRarity.Gold, StatMetric.BombsDetonated, 75, 110));
            list.Add(B("sp_7", "Frost Touch", "Pop 15 Chill Discs", BadgeCategory.Specials, BadgeRarity.Bronze, StatMetric.ChillPopped, 15, 30));
            list.Add(B("sp_8", "Subzero Master", "Pop 120 Chill Discs", BadgeCategory.Specials, BadgeRarity.Gold, StatMetric.ChillPopped, 120, 110));
            list.Add(B("sp_9", "Steel Breaker", "Crack 50 Armored Discs", BadgeCategory.Specials, BadgeRarity.Silver, StatMetric.ArmorCracked, 50, 65));
            list.Add(B("sp_10", "Flash Interceptor", "Collapse 50 Speedsters", BadgeCategory.Specials, BadgeRarity.Platinum, StatMetric.SpeedstersCollapsed, 50, 120));

            // 9. Tactics & Survival (10)
            list.Add(B("tc_1", "Back In Action", "Use 1 Second Chance Revive", BadgeCategory.Tactics, BadgeRarity.Bronze, StatMetric.RevivesUsed, 1, 35));
            list.Add(B("tc_2", "Nine Lives", "Use 5 Second Chance Revives", BadgeCategory.Tactics, BadgeRarity.Gold, StatMetric.RevivesUsed, 5, 110));
            list.Add(B("tc_3", "Unkillable", "Use 15 Second Chance Revives", BadgeCategory.Tactics, BadgeRarity.Diamond, StatMetric.RevivesUsed, 15, 250));
            list.Add(B("tc_4", "Gadget Rookie", "Use 5 In-Game Power-Ups", BadgeCategory.Tactics, BadgeRarity.Bronze, StatMetric.PowerUpsUsed, 5, 30));
            list.Add(B("tc_5", "Clutch Operator", "Use 25 In-Game Power-Ups", BadgeCategory.Tactics, BadgeRarity.Silver, StatMetric.PowerUpsUsed, 25, 70));
            list.Add(B("tc_6", "Tactical Genius", "Use 100 In-Game Power-Ups", BadgeCategory.Tactics, BadgeRarity.Platinum, StatMetric.PowerUpsUsed, 100, 180));
            list.Add(B("tc_7", "Overclocked", "Use 300 In-Game Power-Ups", BadgeCategory.Tactics, BadgeRarity.Mythic, StatMetric.PowerUpsUsed, 300, 400));
            list.Add(B("tc_8", "Prep Ready", "Arm 3 Pre-Run Boosters", BadgeCategory.Tactics, BadgeRarity.Bronze, StatMetric.BoostersUsed, 3, 35));
            list.Add(B("tc_9", "Full Loadout", "Arm 20 Pre-Run Boosters", BadgeCategory.Tactics, BadgeRarity.Gold, StatMetric.BoostersUsed, 20, 120));
            list.Add(B("tc_10", "Fever Addict", "Trigger 75 Fever Bursts", BadgeCategory.Tactics, BadgeRarity.Diamond, StatMetric.FeverBursts, 75, 220));

            // 10. Collector & Mission Master (10)
            list.Add(B("cl_1", "Fresh Paint", "Own 3 Themes or Skins", BadgeCategory.Collector, BadgeRarity.Bronze, StatMetric.CosmeticsUnlocked, 3, 30));
            list.Add(B("cl_2", "Wardrobe Stylist", "Own 6 Themes or Skins", BadgeCategory.Collector, BadgeRarity.Silver, StatMetric.CosmeticsUnlocked, 6, 70));
            list.Add(B("cl_3", "Neon Curator", "Own 10 Themes or Skins", BadgeCategory.Collector, BadgeRarity.Gold, StatMetric.CosmeticsUnlocked, 10, 140));
            list.Add(B("cl_4", "Luxury Armory", "Own 15 Themes or Skins", BadgeCategory.Collector, BadgeRarity.Platinum, StatMetric.CosmeticsUnlocked, 15, 240));
            list.Add(B("cl_5", "Complete Vault", "Own All 20 Themes & Skins", BadgeCategory.Collector, BadgeRarity.Mythic, StatMetric.CosmeticsUnlocked, 20, 500));
            list.Add(B("cl_6", "Mission Starter", "Claim 5 Mission Stars", BadgeCategory.Collector, BadgeRarity.Bronze, StatMetric.MissionStarsClaimed, 5, 35));
            list.Add(B("cl_7", "Quest Hunter", "Claim 15 Mission Stars", BadgeCategory.Collector, BadgeRarity.Silver, StatMetric.MissionStarsClaimed, 15, 80));
            list.Add(B("cl_8", "Star Commander", "Claim 30 Mission Stars", BadgeCategory.Collector, BadgeRarity.Gold, StatMetric.MissionStarsClaimed, 30, 160));
            list.Add(B("cl_9", "Grand Champion", "Claim 45 Mission Stars", BadgeCategory.Collector, BadgeRarity.Diamond, StatMetric.MissionStarsClaimed, 45, 280));
            list.Add(B("cl_10", "60-Star Completionist", "Claim All 60 Mission Stars", BadgeCategory.Collector, BadgeRarity.Mythic, StatMetric.MissionStarsClaimed, 60, 600));

            return list.ToArray();
        }

        private static AchievementBadgeDefinition B(
            string id, string name, string req, BadgeCategory cat, BadgeRarity rar, StatMetric m, int target, int coins)
        {
            return new AchievementBadgeDefinition(id, name, req, cat, rar, m, target, coins);
        }

        private static void AddSeries(
            List<AchievementBadgeDefinition> list,
            BadgeCategory cat, StatMetric metric, string prefix, string reqFmt,
            string[] names, int[] targets)
        {
            BadgeRarity[] rarities =
            {
                BadgeRarity.Bronze, BadgeRarity.Bronze,
                BadgeRarity.Silver, BadgeRarity.Silver,
                BadgeRarity.Gold, BadgeRarity.Gold,
                BadgeRarity.Platinum, BadgeRarity.Platinum,
                BadgeRarity.Diamond, BadgeRarity.Mythic
            };
            int[] coins = { 15, 25, 40, 60, 90, 125, 175, 240, 320, 450 };

            for (int i = 0; i < 10; i++)
            {
                list.Add(new AchievementBadgeDefinition(
                    $"{prefix}_{i + 1}",
                    names[i],
                    string.Format(reqFmt, targets[i].ToString("N0")),
                    cat, rarities[i], metric, targets[i], coins[i]));
            }
        }

        public static int CountUnlockedBadges()
        {
            int c = 0;
            for (int i = 0; i < Badges.Length; i++)
                if (SaveManager.IsBadgeUnlocked(Badges[i].Id)) c++;
            return c;
        }

        public static List<AchievementBadgeDefinition> EvaluateAndUnlockNewBadges(out int totalCoinsAwarded)
        {
            var newlyUnlocked = new List<AchievementBadgeDefinition>();
            totalCoinsAwarded = 0;

            for (int i = 0; i < Badges.Length; i++)
            {
                var badge = Badges[i];
                if (SaveManager.IsBadgeUnlocked(badge.Id)) continue;

                int current = SaveManager.GetStatValue(badge.Metric);
                if (current >= badge.TargetValue)
                {
                    SaveManager.MarkBadgeUnlocked(badge.Id);
                    SaveManager.AddCoins(badge.CoinReward);
                    totalCoinsAwarded += badge.CoinReward;
                    newlyUnlocked.Add(badge);
                }
            }

            return newlyUnlocked;
        }

        public static string GetCategoryName(BadgeCategory cat)
        {
            return cat switch
            {
                BadgeCategory.Popping => "POPPING",
                BadgeCategory.Demolition => "TOWERS",
                BadgeCategory.Campaign => "LEVELS",
                BadgeCategory.HardSlayer => "HARD",
                BadgeCategory.Stars => "STARS",
                BadgeCategory.Precision => "COMBO",
                BadgeCategory.Endless => "ENDLESS",
                BadgeCategory.Specials => "SPECIALS",
                BadgeCategory.Tactics => "TACTICS",
                BadgeCategory.Collector => "VAULT",
                _ => "ALL"
            };
        }

        public static Color GetRarityColor(BadgeRarity rarity)
        {
            return rarity switch
            {
                BadgeRarity.Bronze => new Color(0.84f, 0.54f, 0.30f, 1f),
                BadgeRarity.Silver => new Color(0.78f, 0.84f, 0.92f, 1f),
                BadgeRarity.Gold => new Color(0.99f, 0.78f, 0.16f, 1f),
                BadgeRarity.Platinum => new Color(0.32f, 0.88f, 0.98f, 1f),
                BadgeRarity.Diamond => new Color(0.68f, 0.54f, 1.00f, 1f),
                BadgeRarity.Mythic => new Color(1.00f, 0.28f, 0.54f, 1f),
                _ => Color.white
            };
        }
    }
}
