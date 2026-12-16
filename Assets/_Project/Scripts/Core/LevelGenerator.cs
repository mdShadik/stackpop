using System;
using System.Collections.Generic;

namespace StackPop
{
    public readonly struct PlannedTowerSpawn
    {
        public readonly TowerArchetype Archetype;
        public readonly List<DiscLayerData> Layers;
        public readonly int SectorIndex;
        public readonly float SpeedMultiplier;

        public PlannedTowerSpawn(
            TowerArchetype archetype,
            List<DiscLayerData> layers,
            int sectorIndex,
            float speedMultiplier)
        {
            Archetype = archetype;
            Layers = layers;
            SectorIndex = sectorIndex;
            SpeedMultiplier = speedMultiplier;
        }
    }

    public sealed class LevelBlueprint
    {
        public int LevelNumber;
        public LevelDifficultyTier Tier;
        public int Seed;
        public int ActiveColorCount;
        public int TotalTowers;
        public float BaseMoveSpeed;
        public float SpawnInterval;
        public int MaxSimultaneousTowers;
        public int MinHeight;
        public int MaxHeight;
        public float ChillChance;
        public float BombChance;
        public float ArmorChance;
        public float SpeedsterChance;
        public int BossCount;
        public int ClearCoinReward;
        public string IntroSubtitle;
        public List<PlannedTowerSpawn> SpawnQueue;
    }

    /// <summary>
    /// Deterministic infinite Auto Level Builder following the Sawtooth Milestone Rule:
    /// - Levels 1-5: Normal (gentle easy -> gradual climb)
    /// - Level 6: HARD (calibrated to everything up to Level 5)
    /// - Levels 7-10: Normal (post-spike breather -> climbing higher)
    /// - Level 11: SUPER HARD (milestone climax calibrated to everything up to Level 10)
    /// - Repeating infinitely: X6 = HARD (6, 16, 26...), X1 = SUPER HARD (11, 21, 31...)
    /// </summary>
    public static class LevelGenerator
    {
        public static LevelDifficultyTier GetTierForLevel(int levelNumber)
        {
            int lvl = Math.Max(1, levelNumber);
            if (lvl == 1) return LevelDifficultyTier.Normal;

            int mod = (lvl - 1) % 10;
            if (mod == 5) return LevelDifficultyTier.Hard;       // 6, 16, 26, 36...
            if (mod == 0) return LevelDifficultyTier.SuperHard;  // 11, 21, 31, 41...
            return LevelDifficultyTier.Normal;
        }

        public static bool IsPostSpikeBreather(int levelNumber)
        {
            if (levelNumber <= 6) return false;
            int mod = (levelNumber - 1) % 10;
            // Level 7, 12, 17, 22... right after a Hard (X6) or SuperHard (X1) spike!
            return mod == 6 || mod == 1;
        }

        public static LevelBlueprint Generate(int levelNumber)
        {
            int lvl = Math.Max(1, levelNumber);
            LevelDifficultyTier tier = GetTierForLevel(lvl);
            bool breather = IsPostSpikeBreather(lvl);

            int seed = unchecked(lvl * 7919 + 1337);
            var rng = new Random(seed);

            // 1. Feature unlocks strictly scoped to progression tier so Hard/SuperHard only tests learned mechanics!
            int activeColors = lvl >= 5 ? 4 : 3;
            float chillChance = lvl >= 3 ? 0.13f : 0f;
            float bombChance = lvl >= 5 ? 0.13f : 0f;
            float armorChance = lvl >= 7 ? Math.Min(0.34f, 0.15f + (lvl - 7) * 0.018f) : 0f;
            float speedsterChance = lvl >= 9 ? Math.Min(0.30f, 0.16f + (lvl - 9) * 0.015f) : 0f;

            // Boost mechanic density on Hard & Super Hard levels (only for already-unlocked mechanics!)
            if (tier == LevelDifficultyTier.Hard)
            {
                if (armorChance > 0f) armorChance = Math.Min(0.42f, armorChance + 0.08f);
                if (speedsterChance > 0f) speedsterChance = Math.Min(0.36f, speedsterChance + 0.06f);
            }
            else if (tier == LevelDifficultyTier.SuperHard)
            {
                if (armorChance > 0f) armorChance = Math.Min(0.48f, armorChance + 0.12f);
                if (speedsterChance > 0f) speedsterChance = Math.Min(0.42f, speedsterChance + 0.10f);
            }

            // 2. Smoothly capped sawtooth speed curve (fair skill ceiling!)
            float baseSpeed = Math.Min(0.75f, 0.32f + (lvl - 1) * 0.022f);
            if (breather) baseSpeed *= 0.94f;
            else if (tier == LevelDifficultyTier.Hard) baseSpeed = Math.Min(0.86f, baseSpeed * 1.15f);
            else if (tier == LevelDifficultyTier.SuperHard) baseSpeed = Math.Min(0.90f, baseSpeed * 1.24f);

            // 3. Spawn cadence & simultaneous cap
            float baseInterval = Math.Max(1.36f, 3.35f - (lvl - 1) * 0.11f);
            if (breather) baseInterval += 0.18f;
            else if (tier == LevelDifficultyTier.Hard) baseInterval = Math.Max(1.12f, baseInterval * 0.87f);
            else if (tier == LevelDifficultyTier.SuperHard) baseInterval = Math.Max(1.05f, baseInterval * 0.79f);

            int maxSim = Math.Min(6, 2 + (lvl >= 3 ? 1 : 0) + (lvl >= 6 ? 1 : 0) + (lvl >= 11 ? 1 : 0) + (lvl >= 18 ? 1 : 0));
            if (tier == LevelDifficultyTier.Hard) maxSim = Math.Min(6, maxSim + 1);
            else if (tier == LevelDifficultyTier.SuperHard) maxSim = Math.Min(7, maxSim + 1);

            // 4. Tower counts & heights
            int baseTowers = Math.Min(20, 5 + (lvl - 1) * 1);
            int totalTowers = tier switch
            {
                LevelDifficultyTier.Hard => Math.Min(26, (int)Math.Ceiling(baseTowers * 1.28f)),
                LevelDifficultyTier.SuperHard => Math.Min(30, (int)Math.Ceiling(baseTowers * 1.45f)),
                _ => breather ? Math.Max(6, baseTowers - 1) : baseTowers
            };

            int minH = Math.Min(4, 2 + (lvl >= 5 ? 1 : 0) + (lvl >= 12 ? 1 : 0));
            int maxH = Math.Min(7, 3 + (lvl >= 3 ? 1 : 0) + (lvl >= 6 ? 1 : 0) + (lvl >= 10 ? 1 : 0) + (lvl >= 16 ? 1 : 0));
            if (tier == LevelDifficultyTier.Hard) maxH = Math.Min(8, maxH + 1);
            if (tier == LevelDifficultyTier.SuperHard) { minH = Math.Min(5, minH + 1); maxH = Math.Min(9, maxH + 1); }

            // 5. Boss scheduling: 1 Mini-Boss on Hard (6, 16...), 1 Giant Boss on Super Hard (11, 21...), 2 Bosses on 31+ Super Hard
            int bossCount = 0;
            if (tier == LevelDifficultyTier.Hard) bossCount = 1;
            else if (tier == LevelDifficultyTier.SuperHard) bossCount = lvl >= 31 ? 2 : 1;

            // 6. Tightened Economy Clear Rewards (2x on Hard, 3x on Super Hard!)
            int clearCoins = tier switch
            {
                LevelDifficultyTier.Hard => 18,
                LevelDifficultyTier.SuperHard => 30,
                _ => 8
            };

            string intro = BuildIntroSubtitle(lvl, tier);

            // 7. Deterministically build the exact ordered tower spawn queue!
            var queue = BuildSpawnQueue(
                rng, totalTowers, activeColors, minH, maxH,
                chillChance, bombChance, armorChance, speedsterChance, bossCount, tier);

            return new LevelBlueprint
            {
                LevelNumber = lvl,
                Tier = tier,
                Seed = seed,
                ActiveColorCount = activeColors,
                TotalTowers = queue.Count,
                BaseMoveSpeed = baseSpeed,
                SpawnInterval = baseInterval,
                MaxSimultaneousTowers = maxSim,
                MinHeight = minH,
                MaxHeight = maxH,
                ChillChance = chillChance,
                BombChance = bombChance,
                ArmorChance = armorChance,
                SpeedsterChance = speedsterChance,
                BossCount = bossCount,
                ClearCoinReward = clearCoins,
                IntroSubtitle = intro,
                SpawnQueue = queue
            };
        }

        private static string BuildIntroSubtitle(int lvl, LevelDifficultyTier tier)
        {
            if (tier == LevelDifficultyTier.SuperHard) return $"SUPER HARD LEVEL {lvl} — 3x COINS!";
            if (tier == LevelDifficultyTier.Hard) return $"HARD LEVEL {lvl} — 2x COINS!";
            if (lvl == 1) return "LEVEL 1 — MATCH TOP COLOR TO POP!";
            if (lvl == 3) return "LEVEL 3 — ICE CHILL DISCS UNLOCKED!";
            if (lvl == 5) return "LEVEL 5 — GREEN + BOMB DISCS!";
            if (lvl == 7) return "LEVEL 7 — ARMORED DISCS (2 HITS)!";
            if (lvl == 9) return "LEVEL 9 — FAST SPEEDSTERS!";
            return $"LEVEL {lvl}";
        }

        private static List<PlannedTowerSpawn> BuildSpawnQueue(
            Random rng,
            int totalTowers,
            int activeColors,
            int minH,
            int maxH,
            float chillChance,
            float bombChance,
            float armorChance,
            float speedsterChance,
            int bossCount,
            LevelDifficultyTier tier)
        {
            var list = new List<PlannedTowerSpawn>(totalTowers);
            int lastSector = -1;

            // Place Bosses cleanly near the dramatic climax of the level
            var bossIndices = new HashSet<int>();
            if (bossCount == 1 && totalTowers >= 3)
            {
                bossIndices.Add(totalTowers - 2);
            }
            else if (bossCount >= 2 && totalTowers >= 6)
            {
                bossIndices.Add(totalTowers / 2);
                bossIndices.Add(totalTowers - 2);
            }

            for (int i = 0; i < totalTowers; i++)
            {
                bool isBoss = bossIndices.Contains(i);
                TowerArchetype arch;
                int height;
                float speedScale;

                if (isBoss)
                {
                    arch = TowerArchetype.Boss;
                    height = tier == LevelDifficultyTier.SuperHard
                        ? rng.Next(8, 11)
                        : rng.Next(6, 9);
                    speedScale = 0.62f;
                }
                else if (i > 0 && speedsterChance > 0f && rng.NextDouble() < speedsterChance)
                {
                    arch = TowerArchetype.Speedster;
                    height = rng.Next(2, 4);
                    speedScale = 1.35f;
                }
                else
                {
                    arch = TowerArchetype.Standard;
                    height = rng.Next(minH, maxH + 1);
                    speedScale = 0.94f + (float)rng.NextDouble() * 0.12f;
                }

                // Choose fair angular sector avoiding back-to-back overlaps
                int sector;
                if (isBoss)
                {
                    sector = rng.Next(1, 4); // Grand top arc entrance
                }
                else
                {
                    sector = rng.Next(0, 8);
                    if (sector == lastSector)
                        sector = (sector + rng.Next(2, 7)) % 8;
                }
                lastSector = sector;

                float effectiveArmor = arch == TowerArchetype.Speedster ? 0f : armorChance;
                var layers = BuildDeterministicLayers(rng, height, activeColors, effectiveArmor, chillChance, bombChance, isBoss);

                list.Add(new PlannedTowerSpawn(arch, layers, sector, speedScale));
            }

            return list;
        }

        private static List<DiscLayerData> BuildDeterministicLayers(
            Random rng,
            int height,
            int activeColors,
            float armorChance,
            float chillChance,
            float bombChance,
            bool isBoss)
        {
            var layers = new List<DiscLayerData>(height);
            bool chillPlaced = false;
            bool bombPlaced = false;
            int armorPlaced = 0;
            int maxArmor = isBoss ? 2 : 1;

            for (int i = 0; i < height; i++)
            {
                DiscColor c = (DiscColor)rng.Next(0, activeColors);
                if (i > 0 && activeColors > 1 && c == layers[i - 1].Color && rng.NextDouble() > 0.20)
                {
                    c = (DiscColor)(((int)c + rng.Next(1, activeColors)) % activeColors);
                }

                if (!bombPlaced && bombChance > 0f && i > 0 && rng.NextDouble() < bombChance)
                {
                    layers.Add(DiscLayerData.Bomb(c));
                    bombPlaced = true;
                }
                else if (!chillPlaced && chillChance > 0f && i > 0 && rng.NextDouble() < chillChance)
                {
                    layers.Add(DiscLayerData.Chill(c));
                    chillPlaced = true;
                }
                else if (armorPlaced < maxArmor && armorChance > 0f && i >= height / 2 && rng.NextDouble() < armorChance)
                {
                    layers.Add(DiscLayerData.Armored(c));
                    armorPlaced++;
                }
                else
                {
                    layers.Add(DiscLayerData.Plain(c));
                }
            }

            if (isBoss && armorChance > 0f && armorPlaced == 0 && layers.Count > 1)
            {
                int topIdx = layers.Count - 1;
                layers[topIdx] = DiscLayerData.Armored(layers[topIdx].Color);
            }

            return layers;
        }
    }
}
