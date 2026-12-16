using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace StackPop.Tests.EditMode
{
    public class StackPopCoreTests
    {
        [Test]
        public void TowerStack_CorrectColorPopsTopAndExposesNext()
        {
            var stack = new TowerStackModel(maxHeight: 10, penaltySpeedFactor: 1.25f, maxSpeedMultiplier: 2.5f);
            stack.Initialize(new[] { DiscColor.Yellow, DiscColor.Blue, DiscColor.Red });

            Assert.AreEqual(3, stack.Height);
            Assert.IsTrue(stack.TryPeekTop(out DiscColor top));
            Assert.AreEqual(DiscColor.Red, top);

            // Rapid chain: Red -> Blue -> Yellow
            var hit1 = stack.ApplyShot(DiscColor.Red);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, hit1.Outcome);
            Assert.AreEqual(2, stack.Height);
            Assert.IsTrue(stack.TryPeekTop(out top));
            Assert.AreEqual(DiscColor.Blue, top);

            var hit2 = stack.ApplyShot(DiscColor.Blue);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, hit2.Outcome);
            Assert.AreEqual(1, stack.Height);

            var hit3 = stack.ApplyShot(DiscColor.Yellow);
            Assert.AreEqual(ShotImpactOutcome.CollapsedTower, hit3.Outcome);
            Assert.AreEqual(0, stack.Height);
            Assert.IsTrue(stack.IsEmpty);
        }

        [Test]
        public void TowerStack_WrongColorGrowsTowerAndSpeedsUp()
        {
            var stack = new TowerStackModel(maxHeight: 6, penaltySpeedFactor: 1.25f, maxSpeedMultiplier: 2.0f);
            stack.Initialize(new[] { DiscColor.Yellow, DiscColor.Red });

            var miss = stack.ApplyShot(DiscColor.Blue);
            Assert.AreEqual(ShotImpactOutcome.WrongColorGrew, miss.Outcome);
            Assert.AreEqual(3, stack.Height);
            Assert.IsTrue(stack.TryPeekTop(out DiscColor newTop));
            Assert.AreEqual(DiscColor.Blue, newTop);
            Assert.AreEqual(1.25f, stack.SpeedMultiplier, 0.001f);

            // Repeated penalties respect maxHeight and maxSpeedMultiplier caps
            for (int i = 0; i < 10; i++)
            {
                DiscColor wrong = newTop == DiscColor.Red ? DiscColor.Green : DiscColor.Red;
                stack.ApplyShot(wrong);
                stack.TryPeekTop(out newTop);
            }

            Assert.AreEqual(6, stack.Height);
            Assert.AreEqual(2.0f, stack.SpeedMultiplier, 0.001f);
        }

        [Test]
        public void ScoreComboSystem_EscalatesComboAndResetsOnPenaltyOrTimeout()
        {
            var sys = new ScoreComboSystem(baseLayerPopScore: 100, collapseBonusPerLayer: 150, comboWindowSeconds: 2.0f, maxCombo: 10);

            int s1 = sys.RegisterLayerPop();
            int s2 = sys.RegisterLayerPop();
            int s3 = sys.RegisterLayerPop();

            Assert.AreEqual(100, s1);
            Assert.AreEqual(200, s2);
            Assert.AreEqual(300, s3);
            Assert.AreEqual(3, sys.Combo);
            Assert.AreEqual(600, sys.Score);

            int bonus = sys.RegisterTowerCollapse(initialHeight: 3);
            Assert.AreEqual(150 * 3 * 3, bonus);
            Assert.AreEqual(1, sys.TowersCollapsed);

            // Wrong color resets combo immediately
            sys.RegisterWrongColorPenalty();
            Assert.AreEqual(0, sys.Combo);
            Assert.AreEqual(3, sys.MaxCombo);

            // Timeout expires combo
            sys.RegisterLayerPop();
            Assert.AreEqual(1, sys.Combo);
            sys.Tick(2.5f);
            Assert.AreEqual(0, sys.Combo);
        }

        [Test]
        public void DifficultyConfig_UnlocksFourthColorAtWaveThree()
        {
            var diff = ScriptableObject.CreateInstance<DifficultyConfig>();
            Assert.AreEqual(3, diff.GetActiveColorCount(1));
            Assert.AreEqual(3, diff.GetActiveColorCount(2));
            Assert.AreEqual(4, diff.GetActiveColorCount(3));
            Assert.AreEqual(4, diff.GetActiveColorCount(8));

            Assert.Greater(diff.GetTowerMoveSpeed(5), diff.GetTowerMoveSpeed(1));
            Assert.Less(diff.GetSpawnInterval(5), diff.GetSpawnInterval(1));
            Object.DestroyImmediate(diff);
        }

        [Test]
        public void WaveSpawner_GenerateStackColorsRespectsHeightAndColorCount()
        {
            List<DiscColor> wave1Colors = WaveSpawner.GenerateStackColors(height: 5, activeColorCount: 3);
            Assert.AreEqual(5, wave1Colors.Count);
            foreach (DiscColor c in wave1Colors)
            {
                Assert.Less((int)c, 3);
            }
        }

        [Test]
        public void TowerStack_ArmoredDiscRequiresTwoHitsAndChillTriggersSlowMo()
        {
            var stack = new TowerStackModel();
            stack.Initialize(new[]
            {
                DiscLayerData.Chill(DiscColor.Blue),
                DiscLayerData.Armored(DiscColor.Red)
            });

            // First matching hit cracks armor without removing layer
            var crack = stack.ApplyShot(DiscColor.Red);
            Assert.AreEqual(ShotImpactOutcome.CrackedArmor, crack.Outcome);
            Assert.AreEqual(2, stack.Height);

            // Second matching hit pops cracked layer
            var pop = stack.ApplyShot(DiscColor.Red);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, pop.Outcome);
            Assert.AreEqual(1, stack.Height);

            // Popping Chill layer triggers slow-mo and collapses tower
            var chillPop = stack.ApplyShot(DiscColor.Blue);
            Assert.AreEqual(ShotImpactOutcome.CollapsedTower, chillPop.Outcome);
            Assert.IsTrue(chillPop.TriggeredChill);
        }

        [Test]
        public void TowerStack_FeverForcePopStripsTopTwoLayersIncludingArmor()
        {
            var stack = new TowerStackModel();
            stack.Initialize(new[]
            {
                DiscLayerData.Plain(DiscColor.Yellow),
                DiscLayerData.Armored(DiscColor.Blue),
                DiscLayerData.Armored(DiscColor.Red)
            });

            var popped = stack.ForcePopTopLayers(2, out bool collapsed);
            Assert.AreEqual(2, popped.Count);
            Assert.IsFalse(collapsed);
            Assert.AreEqual(1, stack.Height);

            var poppedLast = stack.ForcePopTopLayers(2, out collapsed);
            Assert.AreEqual(1, poppedLast.Count);
            Assert.IsTrue(collapsed);
            Assert.IsTrue(stack.IsEmpty);
        }

        [Test]
        public void DifficultyConfig_GentleStartGradualRampAndHardSpeedCap()
        {
            var diff = ScriptableObject.CreateInstance<DifficultyConfig>();

            // Gentle Wave 1 start
            Assert.LessOrEqual(diff.GetTowerMoveSpeed(1), 0.36f);
            Assert.AreEqual(2, diff.GetMaxSimultaneousTowers(1));
            Assert.GreaterOrEqual(diff.GetSpawnInterval(1), 3.0f);

            // Gradual ramp through mid waves
            Assert.Greater(diff.GetTowerMoveSpeed(5), diff.GetTowerMoveSpeed(1));
            Assert.Greater(diff.GetTowerMoveSpeed(9), diff.GetTowerMoveSpeed(5));

            // Speed & spawn cadence hard-cap plateau on high waves
            Assert.AreEqual(diff.maxBaseMoveSpeed, diff.GetTowerMoveSpeed(15), 0.0001f);
            Assert.AreEqual(diff.GetTowerMoveSpeed(15), diff.GetTowerMoveSpeed(40), 0.0001f);
            Assert.AreEqual(diff.minSpawnInterval, diff.GetSpawnInterval(20), 0.0001f);
            Assert.AreEqual(diff.maxSimultaneousTowersCap, diff.GetMaxSimultaneousTowers(20));

            // Boss & special unlocks
            Assert.IsFalse(diff.IsBossWave(1));
            Assert.IsTrue(diff.IsBossWave(3));
            Assert.IsTrue(diff.IsBossWave(6));
            Assert.AreEqual(0f, diff.GetArmoredLayerChance(3));
            Assert.Greater(diff.GetArmoredLayerChance(4), 0f);
            Assert.AreEqual(0f, diff.GetBombLayerChance(2));
            Assert.Greater(diff.GetBombLayerChance(3), 0f);

            Object.DestroyImmediate(diff);
        }

        [Test]
        public void TowerStack_BombDiscTriggersChainExplosionFlagOnPop()
        {
            var stack = new TowerStackModel();
            stack.Initialize(new[]
            {
                DiscLayerData.Plain(DiscColor.Yellow),
                DiscLayerData.Bomb(DiscColor.Red)
            });

            var hit = stack.ApplyShot(DiscColor.Red);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, hit.Outcome);
            Assert.IsTrue(hit.TriggeredBomb);
            Assert.AreEqual(1, stack.Height);
        }

        [Test]
        public void MissionManager_CompletesMissionAwardsCoinsAndAdvancesCycle()
        {
            var mm = new MissionManager(initialIndex: 0, initialProgress: 0);
            int totalRewarded = 0;
            mm.OnMissionCompleted += (_, reward) => totalRewarded += reward;

            MissionDefinition first = mm.CurrentMission;
            Assert.AreEqual(MissionGoalType.PopLayers, first.GoalType);

            mm.ReportAdditiveProgress(MissionGoalType.PopLayers, first.TargetValue - 1);
            Assert.AreEqual(0, totalRewarded);
            Assert.AreEqual(0, mm.CurrentIndex);

            mm.ReportAdditiveProgress(MissionGoalType.PopLayers, 1);
            Assert.AreEqual(first.CoinReward, totalRewarded);
            Assert.AreEqual(1, mm.CurrentIndex);
            Assert.AreEqual(0, mm.CurrentProgress);
        }

        [Test]
        public void ThemeCatalog_HasTenThemesAndTenTurretSkinsWithStrictlyIncreasingPrices()
        {
            Assert.AreEqual(10, ThemeCatalog.Themes.Length);
            Assert.AreEqual(10, ThemeCatalog.TurretSkins.Length);
            Assert.AreEqual(0, ThemeCatalog.GetTheme(ArenaThemeId.MidnightNeon).Price);
            Assert.AreEqual(0, ThemeCatalog.GetSkin(TurretSkinId.NightOps).Price);

            for (int i = 1; i < ThemeCatalog.Themes.Length; i++)
                Assert.Greater(ThemeCatalog.Themes[i].Price, ThemeCatalog.Themes[i - 1].Price);

            for (int i = 1; i < ThemeCatalog.TurretSkins.Length; i++)
                Assert.Greater(ThemeCatalog.TurretSkins[i].Price, ThemeCatalog.TurretSkins[i - 1].Price);

            // Top Mythic items require real progression
            Assert.GreaterOrEqual(ThemeCatalog.Themes[9].Price, 5000);
            Assert.GreaterOrEqual(ThemeCatalog.TurretSkins[9].Price, 5000);
        }

        [Test]
        public void LevelGenerator_FollowsInfiniteSawtoothHardAndSuperHardCadence()
        {
            // Levels 1..5: Normal
            for (int lvl = 1; lvl <= 5; lvl++)
                Assert.AreEqual(LevelDifficultyTier.Normal, LevelGenerator.GetTierForLevel(lvl), $"Level {lvl} should be Normal");

            // Level 6: HARD
            Assert.AreEqual(LevelDifficultyTier.Hard, LevelGenerator.GetTierForLevel(6));

            // Levels 7..10: Normal (with Level 7 breather)
            Assert.IsTrue(LevelGenerator.IsPostSpikeBreather(7));
            for (int lvl = 7; lvl <= 10; lvl++)
                Assert.AreEqual(LevelDifficultyTier.Normal, LevelGenerator.GetTierForLevel(lvl), $"Level {lvl} should be Normal");

            // Level 11: SUPER HARD
            Assert.AreEqual(LevelDifficultyTier.SuperHard, LevelGenerator.GetTierForLevel(11));
            Assert.IsTrue(LevelGenerator.IsPostSpikeBreather(12));

            // Repeating infinite pattern: X6 = Hard, X1 = SuperHard
            Assert.AreEqual(LevelDifficultyTier.Hard, LevelGenerator.GetTierForLevel(16));
            Assert.AreEqual(LevelDifficultyTier.SuperHard, LevelGenerator.GetTierForLevel(21));
            Assert.AreEqual(LevelDifficultyTier.Hard, LevelGenerator.GetTierForLevel(26));
            Assert.AreEqual(LevelDifficultyTier.SuperHard, LevelGenerator.GetTierForLevel(31));
            Assert.AreEqual(LevelDifficultyTier.Hard, LevelGenerator.GetTierForLevel(106));
            Assert.AreEqual(LevelDifficultyTier.SuperHard, LevelGenerator.GetTierForLevel(111));
        }

        [Test]
        public void LevelGenerator_IsDeterministicAndScopesMechanicsToTier()
        {
            // Determinism check: generating Level 6 twice yields identical blueprint & spawn queue
            LevelBlueprint l6a = LevelGenerator.Generate(6);
            LevelBlueprint l6b = LevelGenerator.Generate(6);
            Assert.AreEqual(l6a.Seed, l6b.Seed);
            Assert.AreEqual(l6a.TotalTowers, l6b.TotalTowers);
            Assert.AreEqual(l6a.SpawnQueue.Count, l6b.SpawnQueue.Count);
            for (int i = 0; i < l6a.SpawnQueue.Count; i++)
            {
                Assert.AreEqual(l6a.SpawnQueue[i].Archetype, l6b.SpawnQueue[i].Archetype);
                Assert.AreEqual(l6a.SpawnQueue[i].Layers.Count, l6b.SpawnQueue[i].Layers.Count);
                Assert.AreEqual(l6a.SpawnQueue[i].SectorIndex, l6b.SpawnQueue[i].SectorIndex);
            }

            // Level 6 HARD is calibrated strictly up to Level 5 mechanics (4 colors, Chill, Bomb, Mini-Boss; NO Armor or Speedsters yet!)
            Assert.AreEqual(LevelDifficultyTier.Hard, l6a.Tier);
            Assert.AreEqual(4, l6a.ActiveColorCount);
            Assert.Greater(l6a.ChillChance, 0f);
            Assert.Greater(l6a.BombChance, 0f);
            Assert.AreEqual(0f, l6a.ArmorChance);
            Assert.AreEqual(0f, l6a.SpeedsterChance);
            Assert.AreEqual(1, l6a.BossCount);
            Assert.AreEqual(18, l6a.ClearCoinReward);

            // Level 11 SUPER HARD tests everything unlocked up to Level 10 (Armor + Speedsters + Giant Boss + 3x coins)
            LevelBlueprint l11 = LevelGenerator.Generate(11);
            Assert.AreEqual(LevelDifficultyTier.SuperHard, l11.Tier);
            Assert.Greater(l11.ArmorChance, 0f);
            Assert.Greater(l11.SpeedsterChance, 0f);
            Assert.GreaterOrEqual(l11.BossCount, 1);
            Assert.AreEqual(30, l11.ClearCoinReward);

            // High infinite levels stay fairly capped and never spiral into unplayable speeds
            LevelBlueprint l101 = LevelGenerator.Generate(101);
            Assert.AreEqual(LevelDifficultyTier.SuperHard, l101.Tier);
            Assert.LessOrEqual(l101.BaseMoveSpeed, 0.901f);
            Assert.GreaterOrEqual(l101.SpawnInterval, 1.04f);
            Assert.Greater(l101.SpawnQueue.Count, 0);
        }

        [Test]
        public void EconomyCatalog_RevivePricingEscalatesAndCapsAtThreeAndBoosterCostsMatch()
        {
            Assert.AreEqual(3, EconomyCatalog.MaxRevivesPerRun);
            Assert.AreEqual(750, EconomyCatalog.GetReviveCost(0));
            Assert.AreEqual(1000, EconomyCatalog.GetReviveCost(1));
            Assert.AreEqual(1200, EconomyCatalog.GetReviveCost(2));
            Assert.AreEqual(-1, EconomyCatalog.GetReviveCost(3));

            Assert.AreEqual(250, EconomyCatalog.GetBoosterCost(BoosterFlags.CryoStart));
            Assert.AreEqual(400, EconomyCatalog.GetBoosterCost(BoosterFlags.AegisShield));
            Assert.AreEqual(300, EconomyCatalog.GetBoosterCost(BoosterFlags.InstantFever));
            Assert.AreEqual(350, EconomyCatalog.GetBoosterCost(BoosterFlags.DoubleCoins));

            BoosterFlags all = BoosterFlags.CryoStart | BoosterFlags.AegisShield | BoosterFlags.InstantFever | BoosterFlags.DoubleCoins;
            Assert.AreEqual(1300, EconomyCatalog.CalculateTotalBoostersCost(all));
            Assert.AreEqual(4, EconomyCatalog.CountArmedBoosters(all));
        }

        [Test]
        public void TowerStack_PrismRainbowWildcardPopsAnyColorAndCracksArmorWithoutPenalty()
        {
            var stack = new TowerStackModel();
            stack.Initialize(new[]
            {
                DiscLayerData.Plain(DiscColor.Green),
                DiscLayerData.Armored(DiscColor.Blue)
            });

            // Shooting Red with Rainbow Wildcard cracks Blue armor instead of penalizing
            var crack = stack.ApplyShot(DiscColor.Red, isRainbowWildcard: true);
            Assert.AreEqual(ShotImpactOutcome.CrackedArmor, crack.Outcome);
            Assert.AreEqual(2, stack.Height);

            // Second mismatched Rainbow shot pops Blue
            var pop = stack.ApplyShot(DiscColor.Yellow, isRainbowWildcard: true);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, pop.Outcome);
            Assert.AreEqual(1, stack.Height);

            // Third Rainbow shot collapses Green
            var collapse = stack.ApplyShot(DiscColor.Red, isRainbowWildcard: true);
            Assert.AreEqual(ShotImpactOutcome.CollapsedTower, collapse.Outcome);
            Assert.IsTrue(stack.IsEmpty);
        }

        [Test]
        public void ClashMissionCatalog_HasTwentyMissionsTimesThreeStarsEqualsSixtyTiers()
        {
            Assert.AreEqual(20, ClashMissionCatalog.Missions.Length);
            Assert.AreEqual(60, ClashMissionCatalog.TotalMissionStars);

            var ids = new HashSet<string>();
            for (int i = 0; i < ClashMissionCatalog.Missions.Length; i++)
            {
                var m = ClashMissionCatalog.Missions[i];
                Assert.IsTrue(ids.Add(m.Id), $"Duplicate mission id {m.Id}");
                Assert.Less(m.Target1, m.Target2);
                Assert.Less(m.Target2, m.Target3);
                Assert.Less(m.Coins1, m.Coins2);
                Assert.Less(m.Coins2, m.Coins3);
                Assert.Greater(m.PowerUpCount1, 0);
            }
        }

        [Test]
        public void AchievementBadgeCatalog_HasOneHundredUniqueBadgesAcrossTenCategories()
        {
            Assert.AreEqual(100, AchievementBadgeCatalog.Badges.Length);

            var ids = new HashSet<string>();
            var perCategory = new int[10];
            for (int i = 0; i < AchievementBadgeCatalog.Badges.Length; i++)
            {
                var b = AchievementBadgeCatalog.Badges[i];
                Assert.IsTrue(ids.Add(b.Id), $"Duplicate badge id {b.Id}");
                Assert.Greater(b.TargetValue, 0);
                Assert.Greater(b.CoinReward, 0);
                perCategory[(int)b.Category]++;
            }

            for (int c = 0; c < 10; c++)
                Assert.AreEqual(10, perCategory[c], $"Category {(BadgeCategory)c} should have exactly 10 badges");
        }
    }
}
