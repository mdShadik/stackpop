using UnityEngine;

namespace StackPop
{
    public static class SaveManager
    {
        private const string BestScoreKey = "StackPop_BestScore";
        private const string BestComboKey = "StackPop_BestCombo";
        private const string SfxEnabledKey = "StackPop_SfxEnabled";
        private const string MusicEnabledKey = "StackPop_MusicEnabled";
        private const string HapticsEnabledKey = "StackPop_HapticsEnabled";
        private const string ColorblindSymbolsKey = "StackPop_ColorblindSymbols";
        private const string FireControlModeKey = "StackPop_FireControlMode";

        // Retention: Coins, Unlocks, Missions & Lifetime Stats
        private const string CoinsKey = "StackPop_Coins";
        private const string SelectedThemeKey = "StackPop_SelectedTheme";
        private const string SelectedSkinKey = "StackPop_SelectedSkin";
        private const string UnlockedThemesMaskKey = "StackPop_UnlockedThemesMask";
        private const string UnlockedSkinsMaskKey = "StackPop_UnlockedSkinsMask";
        private const string MissionIndexKey = "StackPop_MissionIndex";
        private const string MissionProgressKey = "StackPop_MissionProgress";
        private const string CurrentLevelKey = "StackPop_CurrentLevel";
        private const string HighestLevelClearedKey = "StackPop_HighestLevelCleared";
        private const string TotalStarsKey = "StackPop_TotalStars";

        private const string TotalLayersKey = "StackPop_Stat_Layers";
        private const string TotalTowersKey = "StackPop_Stat_Towers";
        private const string TotalBossesKey = "StackPop_Stat_Bosses";
        private const string TotalFeversKey = "StackPop_Stat_Fevers";
        private const string TotalBombsKey = "StackPop_Stat_Bombs";
        private const string TotalChillKey = "StackPop_Stat_Chill";
        private const string TotalArmorKey = "StackPop_Stat_Armor";
        private const string TotalSpeedstersKey = "StackPop_Stat_Speedsters";
        private const string TotalHardClearsKey = "StackPop_Stat_HardClears";
        private const string TotalSuperHardClearsKey = "StackPop_Stat_SuperHardClears";
        private const string TotalFlawlessKey = "StackPop_Stat_Flawless";
        private const string TotalRevivesKey = "StackPop_Stat_Revives";
        private const string TotalPowerUpsKey = "StackPop_Stat_PowerUpsUsed";
        private const string TotalBoostersKey = "StackPop_Stat_BoostersUsed";
        private const string TotalMissionStarsKey = "StackPop_Stat_MissionStars";
        private const string TotalShotsKey = "StackPop_Stat_Shots";
        private const string AccurateShotsKey = "StackPop_Stat_AccurateShots";
        private const string HighestWaveKey = "StackPop_Stat_HighestWave";
        private const string PowerUpsInitKey = "StackPop_PowerUpsInit_v8";
        private const string PowerUpPrefix = "StackPop_PowerUp_";
        private const string LevelStarPrefix = "StackPop_LvlStar_";
        private const string MissionClaimPrefix = "StackPop_CMission_";
        private const string BadgeUnlockPrefix = "StackPop_Badge_";

        // Monetization: Google Play Billing IAP & AdMob Pacing
        private const string AdsRemovedKey = "StackPop_IAP_AdsRemoved";
        private const string StarterPackKey = "StackPop_IAP_StarterPack";
        private const string TotalAdsWatchedKey = "StackPop_Ads_TotalWatched";
        private const string RunsSinceInterstitialKey = "StackPop_Ads_RunsSinceInterstitial";

        public static int BestScore
        {
            get => PlayerPrefs.GetInt(BestScoreKey, 0);
            private set { PlayerPrefs.SetInt(BestScoreKey, value); PlayerPrefs.Save(); }
        }

        public static int BestCombo
        {
            get => PlayerPrefs.GetInt(BestComboKey, 0);
            private set { PlayerPrefs.SetInt(BestComboKey, value); PlayerPrefs.Save(); }
        }

        public static bool SfxEnabled
        {
            get => PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
            set { PlayerPrefs.SetInt(SfxEnabledKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool MusicEnabled
        {
            get => PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
            set { PlayerPrefs.SetInt(MusicEnabledKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool HapticsEnabled
        {
            get => PlayerPrefs.GetInt(HapticsEnabledKey, 1) == 1;
            set { PlayerPrefs.SetInt(HapticsEnabledKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool ColorblindSymbols
        {
            get => PlayerPrefs.GetInt(ColorblindSymbolsKey, 0) == 1;
            set { PlayerPrefs.SetInt(ColorblindSymbolsKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static FireControlMode ControlMode
        {
            get => (FireControlMode)PlayerPrefs.GetInt(FireControlModeKey, (int)FireControlMode.HybridFastFire);
            set { PlayerPrefs.SetInt(FireControlModeKey, (int)value); PlayerPrefs.Save(); }
        }

        public static int Coins
        {
            get => PlayerPrefs.GetInt(CoinsKey, 0);
            private set { PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static ArenaThemeId SelectedTheme
        {
            get => (ArenaThemeId)PlayerPrefs.GetInt(SelectedThemeKey, 0);
            set { PlayerPrefs.SetInt(SelectedThemeKey, (int)value); PlayerPrefs.Save(); }
        }

        public static TurretSkinId SelectedTurretSkin
        {
            get => (TurretSkinId)PlayerPrefs.GetInt(SelectedSkinKey, 0);
            set { PlayerPrefs.SetInt(SelectedSkinKey, (int)value); PlayerPrefs.Save(); }
        }

        public static int MissionIndex
        {
            get => PlayerPrefs.GetInt(MissionIndexKey, 0);
            set { PlayerPrefs.SetInt(MissionIndexKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int MissionProgress
        {
            get => PlayerPrefs.GetInt(MissionProgressKey, 0);
            set { PlayerPrefs.SetInt(MissionProgressKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int CurrentLevel
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(CurrentLevelKey, 1));
            set { PlayerPrefs.SetInt(CurrentLevelKey, Mathf.Max(1, value)); PlayerPrefs.Save(); }
        }

        public static int HighestLevelCleared
        {
            get => PlayerPrefs.GetInt(HighestLevelClearedKey, 0);
            private set { PlayerPrefs.SetInt(HighestLevelClearedKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int TotalStars => PlayerPrefs.GetInt(TotalStarsKey, 0);

        public static int GetLevelStars(int levelNumber)
        {
            if (levelNumber < 1) return 0;
            int stored = PlayerPrefs.GetInt(LevelStarPrefix + levelNumber, -1);
            if (stored >= 0) return Mathf.Clamp(stored, 0, 3);
            // Backward compatibility for levels cleared before per-level star tracking
            return levelNumber <= HighestLevelCleared ? 3 : 0;
        }

        public static void RecordLevelCleared(int clearedLevel, int starsEarned, LevelDifficultyTier tier = LevelDifficultyTier.Normal, bool wasFlawless = false)
        {
            int clampedStars = Mathf.Clamp(starsEarned, 1, 3);
            int prevStars = GetLevelStars(clearedLevel);
            bool isFirstClear = clearedLevel > HighestLevelCleared;

            if (isFirstClear)
                HighestLevelCleared = clearedLevel;

            if (clearedLevel >= CurrentLevel)
                CurrentLevel = clearedLevel + 1;

            if (clampedStars > prevStars || isFirstClear)
            {
                int delta = isFirstClear ? clampedStars : (clampedStars - prevStars);
                PlayerPrefs.SetInt(LevelStarPrefix + clearedLevel, Mathf.Max(prevStars, clampedStars));
                if (delta > 0)
                    PlayerPrefs.SetInt(TotalStarsKey, TotalStars + delta);
            }

            if (tier == LevelDifficultyTier.Hard)
                PlayerPrefs.SetInt(TotalHardClearsKey, TotalHardLevelsCleared + 1);
            else if (tier == LevelDifficultyTier.SuperHard)
                PlayerPrefs.SetInt(TotalSuperHardClearsKey, TotalSuperHardLevelsCleared + 1);

            if (wasFlawless)
                PlayerPrefs.SetInt(TotalFlawlessKey, TotalFlawlessClears + 1);

            PlayerPrefs.Save();
        }

        public static int TotalLayersPopped => PlayerPrefs.GetInt(TotalLayersKey, 0);
        public static int TotalTowersCollapsed => PlayerPrefs.GetInt(TotalTowersKey, 0);
        public static int TotalBossesDefeated => PlayerPrefs.GetInt(TotalBossesKey, 0);
        public static int TotalFeverBursts => PlayerPrefs.GetInt(TotalFeversKey, 0);
        public static int TotalBombsDetonated => PlayerPrefs.GetInt(TotalBombsKey, 0);
        public static int TotalChillPopped => PlayerPrefs.GetInt(TotalChillKey, 0);
        public static int TotalArmorCracked => PlayerPrefs.GetInt(TotalArmorKey, 0);
        public static int TotalSpeedstersCollapsed => PlayerPrefs.GetInt(TotalSpeedstersKey, 0);
        public static int TotalHardLevelsCleared => PlayerPrefs.GetInt(TotalHardClearsKey, 0);
        public static int TotalSuperHardLevelsCleared => PlayerPrefs.GetInt(TotalSuperHardClearsKey, 0);
        public static int TotalFlawlessClears => PlayerPrefs.GetInt(TotalFlawlessKey, 0);
        public static int TotalRevivesUsed => PlayerPrefs.GetInt(TotalRevivesKey, 0);
        public static int TotalPowerUpsUsed => PlayerPrefs.GetInt(TotalPowerUpsKey, 0);
        public static int TotalBoostersUsed => PlayerPrefs.GetInt(TotalBoostersKey, 0);
        public static int TotalMissionStarsClaimed => PlayerPrefs.GetInt(TotalMissionStarsKey, 0);
        public static int HighestWave => PlayerPrefs.GetInt(HighestWaveKey, 1);

        public static void IncrementStat(StatMetric metric, int delta = 1)
        {
            if (delta <= 0) return;
            string key = metric switch
            {
                StatMetric.LayersPopped => TotalLayersKey,
                StatMetric.TowersCollapsed => TotalTowersKey,
                StatMetric.BossesDefeated => TotalBossesKey,
                StatMetric.FeverBursts => TotalFeversKey,
                StatMetric.BombsDetonated => TotalBombsKey,
                StatMetric.ChillPopped => TotalChillKey,
                StatMetric.ArmorCracked => TotalArmorKey,
                StatMetric.SpeedstersCollapsed => TotalSpeedstersKey,
                StatMetric.HardLevelsCleared => TotalHardClearsKey,
                StatMetric.SuperHardLevelsCleared => TotalSuperHardClearsKey,
                StatMetric.FlawlessClears => TotalFlawlessKey,
                StatMetric.RevivesUsed => TotalRevivesKey,
                StatMetric.PowerUpsUsed => TotalPowerUpsKey,
                StatMetric.BoostersUsed => TotalBoostersKey,
                StatMetric.MissionStarsClaimed => TotalMissionStarsKey,
                _ => null
            };
            if (string.IsNullOrEmpty(key)) return;
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + delta);
            PlayerPrefs.Save();
        }

        public static int GetStatValue(StatMetric metric)
        {
            return metric switch
            {
                StatMetric.LayersPopped => TotalLayersPopped,
                StatMetric.TowersCollapsed => TotalTowersCollapsed,
                StatMetric.BestCombo => BestCombo,
                StatMetric.LevelsCleared => HighestLevelCleared,
                StatMetric.TotalStars => TotalStars,
                StatMetric.HardLevelsCleared => TotalHardLevelsCleared,
                StatMetric.SuperHardLevelsCleared => TotalSuperHardLevelsCleared,
                StatMetric.BossesDefeated => TotalBossesDefeated,
                StatMetric.FeverBursts => TotalFeverBursts,
                StatMetric.BombsDetonated => TotalBombsDetonated,
                StatMetric.ChillPopped => TotalChillPopped,
                StatMetric.ArmorCracked => TotalArmorCracked,
                StatMetric.SpeedstersCollapsed => TotalSpeedstersCollapsed,
                StatMetric.HighestWave => HighestWave,
                StatMetric.BestScore => BestScore,
                StatMetric.FlawlessClears => TotalFlawlessClears,
                StatMetric.RevivesUsed => TotalRevivesUsed,
                StatMetric.PowerUpsUsed => TotalPowerUpsUsed,
                StatMetric.BoostersUsed => TotalBoostersUsed,
                StatMetric.CosmeticsUnlocked => CountUnlockedCosmetics(),
                StatMetric.MissionStarsClaimed => TotalMissionStarsClaimed,
                _ => 0
            };
        }

        public static int CountUnlockedCosmetics()
        {
            int count = 0;
            for (int i = 0; i < ThemeCatalog.Themes.Length; i++)
                if (IsThemeUnlocked(ThemeCatalog.Themes[i].Id)) count++;
            for (int i = 0; i < ThemeCatalog.TurretSkins.Length; i++)
                if (IsSkinUnlocked(ThemeCatalog.TurretSkins[i].Id)) count++;
            return count;
        }

        public static void EnsureStarterPowerUps()
        {
            if (PlayerPrefs.GetInt(PowerUpsInitKey, 0) == 1) return;
            PlayerPrefs.SetInt(PowerUpPrefix + (int)PowerUpType.Freeze, 1);
            PlayerPrefs.SetInt(PowerUpPrefix + (int)PowerUpType.ColorPop, 1);
            PlayerPrefs.SetInt(PowerUpPrefix + (int)PowerUpType.Blast, 1);
            PlayerPrefs.SetInt(PowerUpPrefix + (int)PowerUpType.Prism, 1);
            PlayerPrefs.SetInt(PowerUpsInitKey, 1);
            PlayerPrefs.Save();
        }

        public static int GetPowerUpCount(PowerUpType type)
        {
            EnsureStarterPowerUps();
            return Mathf.Max(0, PlayerPrefs.GetInt(PowerUpPrefix + (int)type, 0));
        }

        public static void AddPowerUp(PowerUpType type, int amount = 1)
        {
            if (amount <= 0) return;
            EnsureStarterPowerUps();
            int cur = GetPowerUpCount(type);
            PlayerPrefs.SetInt(PowerUpPrefix + (int)type, cur + amount);
            PlayerPrefs.Save();
        }

        public static bool TryConsumePowerUp(PowerUpType type)
        {
            int cur = GetPowerUpCount(type);
            if (cur <= 0) return false;
            PlayerPrefs.SetInt(PowerUpPrefix + (int)type, cur - 1);
            PlayerPrefs.Save();
            return true;
        }

        public static int GetMissionClaimedStars(string missionId)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(MissionClaimPrefix + missionId, 0), 0, 3);
        }

        public static void SetMissionClaimedStars(string missionId, int stars)
        {
            int prev = GetMissionClaimedStars(missionId);
            int next = Mathf.Clamp(stars, 0, 3);
            PlayerPrefs.SetInt(MissionClaimPrefix + missionId, next);
            if (next > prev)
                PlayerPrefs.SetInt(TotalMissionStarsKey, TotalMissionStarsClaimed + (next - prev));
            PlayerPrefs.Save();
        }

        public static bool IsBadgeUnlocked(string badgeId)
        {
            return PlayerPrefs.GetInt(BadgeUnlockPrefix + badgeId, 0) == 1;
        }

        public static void MarkBadgeUnlocked(string badgeId)
        {
            PlayerPrefs.SetInt(BadgeUnlockPrefix + badgeId, 1);
            PlayerPrefs.Save();
        }

        public static int LifetimeAccuracyPercent
        {
            get
            {
                int shots = PlayerPrefs.GetInt(TotalShotsKey, 0);
                if (shots <= 0) return 100;
                int acc = PlayerPrefs.GetInt(AccurateShotsKey, 0);
                return Mathf.Clamp(Mathf.RoundToInt((float)acc / shots * 100f), 0, 100);
            }
        }

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
        }

        public static bool TrySpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (Coins < amount) return false;
            Coins -= amount;
            return true;
        }

        public static bool IsThemeUnlocked(ArenaThemeId id)
        {
            if (id == ArenaThemeId.MidnightNeon) return true;
            int mask = PlayerPrefs.GetInt(UnlockedThemesMaskKey, 1);
            return (mask & (1 << (int)id)) != 0;
        }

        public static void UnlockTheme(ArenaThemeId id)
        {
            int mask = PlayerPrefs.GetInt(UnlockedThemesMaskKey, 1) | (1 << (int)id);
            PlayerPrefs.SetInt(UnlockedThemesMaskKey, mask);
            PlayerPrefs.Save();
        }

        public static bool IsSkinUnlocked(TurretSkinId id)
        {
            if (id == TurretSkinId.NightOps) return true;
            int mask = PlayerPrefs.GetInt(UnlockedSkinsMaskKey, 1);
            return (mask & (1 << (int)id)) != 0;
        }

        public static void UnlockSkin(TurretSkinId id)
        {
            int mask = PlayerPrefs.GetInt(UnlockedSkinsMaskKey, 1) | (1 << (int)id);
            PlayerPrefs.SetInt(UnlockedSkinsMaskKey, mask);
            PlayerPrefs.Save();
        }

        public static void RecordRunLifetimeStats(int layers, int towers, int bosses, int fevers, int shots, int accurateShots, int wave)
        {
            PlayerPrefs.SetInt(TotalLayersKey, TotalLayersPopped + Mathf.Max(0, layers));
            PlayerPrefs.SetInt(TotalTowersKey, TotalTowersCollapsed + Mathf.Max(0, towers));
            PlayerPrefs.SetInt(TotalBossesKey, TotalBossesDefeated + Mathf.Max(0, bosses));
            PlayerPrefs.SetInt(TotalFeversKey, TotalFeverBursts + Mathf.Max(0, fevers));
            PlayerPrefs.SetInt(TotalShotsKey, PlayerPrefs.GetInt(TotalShotsKey, 0) + Mathf.Max(0, shots));
            PlayerPrefs.SetInt(AccurateShotsKey, PlayerPrefs.GetInt(AccurateShotsKey, 0) + Mathf.Max(0, accurateShots));
            if (wave > HighestWave) PlayerPrefs.SetInt(HighestWaveKey, wave);
            PlayerPrefs.Save();
        }

        public static bool TryUpdateBestScore(int score)
        {
            if (score > BestScore)
            {
                BestScore = score;
                return true;
            }
            return false;
        }

        public static bool TryUpdateBestCombo(int combo)
        {
            if (combo > BestCombo)
            {
                BestCombo = combo;
                return true;
            }
            return false;
        }

        // --- Monetization Persistence (Google Play Billing & AdMob) ---

        public static bool AdsRemoved
        {
            get => PlayerPrefs.GetInt(AdsRemovedKey, 0) == 1;
            set { PlayerPrefs.SetInt(AdsRemovedKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool StarterPackPurchased
        {
            get => PlayerPrefs.GetInt(StarterPackKey, 0) == 1;
            set { PlayerPrefs.SetInt(StarterPackKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int TotalRewardedAdsWatched
        {
            get => PlayerPrefs.GetInt(TotalAdsWatchedKey, 0);
            set { PlayerPrefs.SetInt(TotalAdsWatchedKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int RunsSinceLastInterstitial
        {
            get => PlayerPrefs.GetInt(RunsSinceInterstitialKey, 0);
            set { PlayerPrefs.SetInt(RunsSinceInterstitialKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }
    }
}
