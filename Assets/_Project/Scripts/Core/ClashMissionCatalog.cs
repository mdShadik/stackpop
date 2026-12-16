using System;

namespace StackPop
{
    public readonly struct ClashMissionDefinition
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string VerbFormat;
        public readonly StatMetric Metric;
        public readonly int Target1;
        public readonly int Target2;
        public readonly int Target3;
        public readonly int Coins1;
        public readonly int Coins2;
        public readonly int Coins3;
        public readonly PowerUpType RewardPowerUp;
        public readonly int PowerUpCount1;
        public readonly int PowerUpCount2;
        public readonly int PowerUpCount3;

        public ClashMissionDefinition(
            string id,
            string title,
            string verbFormat,
            StatMetric metric,
            int t1, int t2, int t3,
            int c1, int c2, int c3,
            PowerUpType rewardPowerUp,
            int p1 = 1, int p2 = 1, int p3 = 2)
        {
            Id = id;
            Title = title;
            VerbFormat = verbFormat;
            Metric = metric;
            Target1 = t1;
            Target2 = t2;
            Target3 = t3;
            Coins1 = c1;
            Coins2 = c2;
            Coins3 = c3;
            RewardPowerUp = rewardPowerUp;
            PowerUpCount1 = p1;
            PowerUpCount2 = p2;
            PowerUpCount3 = p3;
        }

        public int GetTargetForTier(int starIndex)
        {
            return starIndex switch
            {
                0 => Target1,
                1 => Target2,
                _ => Target3
            };
        }

        public int GetCoinsForTier(int starIndex)
        {
            return starIndex switch
            {
                0 => Coins1,
                1 => Coins2,
                _ => Coins3
            };
        }

        public int GetPowerUpCountForTier(int starIndex)
        {
            return starIndex switch
            {
                0 => PowerUpCount1,
                1 => PowerUpCount2,
                _ => PowerUpCount3
            };
        }

        public string GetObjectiveText(int starIndex)
        {
            int target = GetTargetForTier(Math.Min(starIndex, 2));
            return string.Format(VerbFormat, target.ToString("N0"));
        }
    }

    /// <summary>
    /// Clash-of-Clans-style Mission Catalog: 20 distinct missions x 3 progressive Star Tiers = 60 total claimable goals!
    /// All 20 missions track simultaneously in the background from persistent lifetime stats.
    /// </summary>
    public static class ClashMissionCatalog
    {
        public const int TotalMissionCount = 20;
        public const int StarsPerMission = 3;
        public const int TotalMissionStars = TotalMissionCount * StarsPerMission; // 60!

        public static readonly ClashMissionDefinition[] Missions =
        {
            new ClashMissionDefinition("pop_layers", "Stack Popper", "Pop {0} total disc layers",
                StatMetric.LayersPopped, 100, 1000, 5000, 40, 120, 350, PowerUpType.ColorPop),

            new ClashMissionDefinition("collapse_towers", "Tower Wrecker", "Collapse {0} total towers",
                StatMetric.TowersCollapsed, 25, 200, 1000, 50, 150, 400, PowerUpType.Blast),

            new ClashMissionDefinition("max_combo", "Combo Master", "Reach x{0} combo in a run",
                StatMetric.BestCombo, 8, 18, 35, 60, 180, 450, PowerUpType.Prism),

            new ClashMissionDefinition("campaign_levels", "Campaign Climber", "Clear {0} Campaign Levels",
                StatMetric.LevelsCleared, 5, 20, 50, 80, 220, 600, PowerUpType.Freeze),

            new ClashMissionDefinition("campaign_stars", "Star Collector", "Earn {0} Campaign Level Stars",
                StatMetric.TotalStars, 15, 60, 150, 80, 250, 650, PowerUpType.Prism),

            new ClashMissionDefinition("hard_levels", "Hardcore Challenger", "Clear {0} HARD levels",
                StatMetric.HardLevelsCleared, 1, 4, 10, 120, 300, 750, PowerUpType.Blast),

            new ClashMissionDefinition("super_hard_levels", "Apex Conqueror", "Clear {0} SUPER HARD levels",
                StatMetric.SuperHardLevelsCleared, 1, 3, 8, 180, 450, 1000, PowerUpType.Prism, 1, 2, 3),

            new ClashMissionDefinition("boss_slayer", "Giant Slayer", "Defeat {0} Giant Boss towers",
                StatMetric.BossesDefeated, 3, 15, 50, 90, 240, 600, PowerUpType.Blast),

            new ClashMissionDefinition("fever_bursts", "Fever Unleashed", "Trigger {0} Fever Bursts",
                StatMetric.FeverBursts, 5, 30, 100, 60, 180, 450, PowerUpType.ColorPop),

            new ClashMissionDefinition("bomb_chains", "Demolition Expert", "Detonate {0} Bomb discs",
                StatMetric.BombsDetonated, 10, 60, 200, 70, 200, 500, PowerUpType.Blast),

            new ClashMissionDefinition("chill_discs", "Ice Breaker", "Pop {0} Chill slow-mo discs",
                StatMetric.ChillPopped, 15, 75, 250, 60, 180, 450, PowerUpType.Freeze),

            new ClashMissionDefinition("armor_crack", "Armor Piercer", "Crack {0} Armored 2-hit discs",
                StatMetric.ArmorCracked, 20, 120, 400, 70, 200, 500, PowerUpType.Prism),

            new ClashMissionDefinition("speed_hunter", "Speed Hunter", "Collapse {0} fast Speedsters",
                StatMetric.SpeedstersCollapsed, 10, 60, 200, 70, 200, 500, PowerUpType.Freeze),

            new ClashMissionDefinition("endless_wave", "Endless Survivor", "Reach Wave {0} in Endless",
                StatMetric.HighestWave, 5, 12, 25, 80, 250, 650, PowerUpType.Freeze),

            new ClashMissionDefinition("endless_score", "High Roller", "Reach {0} Best Score",
                StatMetric.BestScore, 15000, 75000, 250000, 80, 250, 650, PowerUpType.ColorPop),

            new ClashMissionDefinition("flawless_clear", "Flawless Sniper", "Clear {0} levels with 100% acc",
                StatMetric.FlawlessClears, 1, 5, 15, 100, 280, 700, PowerUpType.Prism),

            new ClashMissionDefinition("second_wind", "Second Wind", "Use {0} Second Chance Revives",
                StatMetric.RevivesUsed, 1, 5, 15, 100, 300, 750, PowerUpType.Blast),

            new ClashMissionDefinition("powerup_tactician", "Power Tactician", "Use {0} In-Game Power-Ups",
                StatMetric.PowerUpsUsed, 5, 25, 80, 70, 220, 550, PowerUpType.ColorPop),

            new ClashMissionDefinition("booster_strategist", "Booster Strategist", "Arm {0} Pre-Run Boosters",
                StatMetric.BoostersUsed, 3, 15, 45, 80, 240, 600, PowerUpType.Freeze),

            new ClashMissionDefinition("style_collector", "Style Collector", "Own {0} Themes or Skins",
                StatMetric.CosmeticsUnlocked, 3, 8, 16, 100, 300, 800, PowerUpType.Prism)
        };

        public static int GetEarnedStars(ClashMissionDefinition mission, int currentValue)
        {
            if (currentValue >= mission.Target3) return 3;
            if (currentValue >= mission.Target2) return 2;
            if (currentValue >= mission.Target1) return 1;
            return 0;
        }

        public static bool CanClaimNextStar(ClashMissionDefinition mission)
        {
            int claimed = SaveManager.GetMissionClaimedStars(mission.Id);
            if (claimed >= 3) return false;
            int val = SaveManager.GetStatValue(mission.Metric);
            return val >= mission.GetTargetForTier(claimed);
        }

        public static int CountAllUnclaimedStars()
        {
            int count = 0;
            for (int i = 0; i < Missions.Length; i++)
            {
                var m = Missions[i];
                int claimed = SaveManager.GetMissionClaimedStars(m.Id);
                int earned = GetEarnedStars(m, SaveManager.GetStatValue(m.Metric));
                if (earned > claimed) count += (earned - claimed);
            }
            return count;
        }

        public static int CountTotalClaimedStars()
        {
            int total = 0;
            for (int i = 0; i < Missions.Length; i++)
                total += SaveManager.GetMissionClaimedStars(Missions[i].Id);
            return total;
        }

        public static bool TryClaimNextStar(
            ClashMissionDefinition mission,
            out int coinsAwarded,
            out PowerUpType powerUpType,
            out int powerUpCount)
        {
            coinsAwarded = 0;
            powerUpType = mission.RewardPowerUp;
            powerUpCount = 0;

            int claimed = SaveManager.GetMissionClaimedStars(mission.Id);
            if (claimed >= 3) return false;

            int val = SaveManager.GetStatValue(mission.Metric);
            if (val < mission.GetTargetForTier(claimed)) return false;

            coinsAwarded = mission.GetCoinsForTier(claimed);
            powerUpCount = mission.GetPowerUpCountForTier(claimed);

            SaveManager.SetMissionClaimedStars(mission.Id, claimed + 1);
            SaveManager.AddCoins(coinsAwarded);
            SaveManager.AddPowerUp(powerUpType, powerUpCount);
            return true;
        }
    }
}
