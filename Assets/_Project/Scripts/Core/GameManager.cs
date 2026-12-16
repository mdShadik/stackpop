using System;
using UnityEngine;

namespace StackPop
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configs")]
        public ColorPaletteConfig paletteConfig;
        public GameBalanceConfig balanceConfig;
        public DifficultyConfig difficultyConfig;

        public GameState CurrentState { get; private set; } = GameState.Title;
        public GameMode ActiveMode { get; private set; } = GameMode.Levels;
        public LevelBlueprint ActiveBlueprint { get; private set; }
        public int LevelTowersCleared { get; private set; }
        public int LevelTotalTowers => ActiveBlueprint != null ? ActiveBlueprint.TotalTowers : 0;

        public int CurrentWave { get; private set; } = 1;
        public int ActiveColorCount
        {
            get
            {
                if (ActiveMode == GameMode.Levels && ActiveBlueprint != null)
                    return ActiveBlueprint.ActiveColorCount;
                return difficultyConfig != null ? difficultyConfig.GetActiveColorCount(CurrentWave) : 3;
            }
        }
        public ScoreComboSystem ScoreSystem { get; private set; }
        public MissionManager Missions { get; private set; }

        // Shield System (3 normally, 4 with Aegis Pre-Run Booster!)
        public BoosterFlags ActiveBoosters { get; private set; } = BoosterFlags.None;
        public bool HasBooster(BoosterFlags flag) => (ActiveBoosters & flag) != 0;
        public int MaxShields => (balanceConfig != null ? balanceConfig.maxShields : 3) + (HasBooster(BoosterFlags.AegisShield) ? 1 : 0);
        public int CurrentShields { get; private set; } = 3;

        // Second Chance Revive System (750 -> 1000 -> 1200, max 3 per run)
        public int RevivesUsedThisRun { get; private set; }
        public int RevivesRemaining => Mathf.Max(0, EconomyCatalog.MaxRevivesPerRun - RevivesUsedThisRun);
        public int NextReviveCost => EconomyCatalog.GetReviveCost(RevivesUsedThisRun);

        // On-Demand Fever Burst System
        public int FeverRequired => balanceConfig != null ? Mathf.Max(1, balanceConfig.feverPopsRequired) : 14;
        public int FeverCharge { get; private set; }
        public bool IsFeverReady => FeverCharge >= FeverRequired;
        public float FeverNormalized => Mathf.Clamp01((float)FeverCharge / FeverRequired);
        public int FeverBurstsTriggered { get; private set; }

        // Chill / Freeze / CryoStart / Prism Rainbow Timers
        public float ChillTimeRemaining { get; private set; }
        public bool IsChillActive => ChillTimeRemaining > 0f;
        public float CryoStartTimeRemaining { get; private set; }
        public float PrismTimeRemaining { get; private set; }
        public bool IsPrismActive => PrismTimeRemaining > 0f;
        public float GlobalTowerSpeedScale
        {
            get
            {
                if (IsChillActive) return balanceConfig != null ? balanceConfig.chillSlowFactor : 0.34f;
                if (CryoStartTimeRemaining > 0f) return 0.60f;
                return 1f;
            }
        }

        public int BossesDefeated { get; private set; }
        public int RunCoinsEarned { get; private set; }
        public int RunShotsFired { get; private set; }
        public int RunAccurateShots { get; private set; }
        public int AdRevivesUsedThisRun { get; private set; }
        public bool CanUseAdReviveThisRun =>
            AdRevivesUsedThisRun < (AdManager.Instance != null ? AdManager.Instance.Config.maxAdRevivesPerRun : 1);

        private int _towersCollapsedInWave;
        private bool _greenUnlockedNotified;

        public event Action<GameState> OnStateChanged;
        public event Action<int, int> OnWaveChanged;
        public event Action<LevelBlueprint> OnLevelStarted;
        public event Action<int, int> OnLevelProgressChanged;
        public event Action<LevelResultSummary> OnLevelCompleted;
        public event Action OnGreenColorUnlocked;
        public event Action<int, int> OnShieldsChanged;
        public event Action<int, int, bool> OnFeverChanged; // (charge, required, isReady)
        public event Action OnFeverBurstTriggered;
        public event Action<bool, float> OnChillChanged;
        public event Action<bool, float> OnPrismChanged;
        public event Action<int, int> OnReviveOffered; // (costCoins, revivesRemaining)
        public event Action OnReviveAccepted;
        public event Action<PowerUpType> OnPowerUpActivated;
        public event Action<PowerUpType> OnPowerUpDropped;
        public event Action OnPowerUpInventoryChanged;
        public event Action<System.Collections.Generic.List<AchievementBadgeDefinition>> OnBadgesUnlocked;
        public event Action<int> OnCoinsChanged;
        public event Action<MissionDefinition, int> OnMissionCompleted;
        public event Action<RunSummary> OnRunEnded;
        public event Action OnSettingsChanged;
        public event Action OnCosmeticsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            EnsureConfigs();
            ScoreSystem = new ScoreComboSystem(
                balanceConfig.baseLayerPopScore,
                balanceConfig.towerCollapseBonusPerLayer,
                balanceConfig.comboWindowSeconds,
                balanceConfig.maxComboMultiplier);

            Missions = new MissionManager(SaveManager.MissionIndex, SaveManager.MissionProgress);
            Missions.OnMissionProgressChanged += (_, prog) =>
            {
                SaveManager.MissionIndex = Missions.CurrentIndex;
                SaveManager.MissionProgress = prog;
            };
            Missions.OnMissionCompleted += (mission, reward) =>
            {
                SaveManager.MissionIndex = Missions.CurrentIndex;
                SaveManager.MissionProgress = Missions.CurrentProgress;
                AwardCoins(reward);
                OnMissionCompleted?.Invoke(mission, reward);
            };
        }

        private void EnsureConfigs()
        {
            if (paletteConfig == null) paletteConfig = ScriptableObject.CreateInstance<ColorPaletteConfig>();
            if (balanceConfig == null) balanceConfig = ScriptableObject.CreateInstance<GameBalanceConfig>();
            if (difficultyConfig == null) difficultyConfig = ScriptableObject.CreateInstance<DifficultyConfig>();
        }

        private void Update()
        {
            if (CurrentState != GameState.Playing) return;

            float dt = Time.deltaTime;
            ScoreSystem.Tick(dt);

            if (ChillTimeRemaining > 0f)
            {
                ChillTimeRemaining = Mathf.Max(0f, ChillTimeRemaining - dt);
                OnChillChanged?.Invoke(ChillTimeRemaining > 0f, ChillTimeRemaining);
            }

            if (CryoStartTimeRemaining > 0f)
            {
                CryoStartTimeRemaining = Mathf.Max(0f, CryoStartTimeRemaining - dt);
            }

            if (PrismTimeRemaining > 0f)
            {
                PrismTimeRemaining = Mathf.Max(0f, PrismTimeRemaining - dt);
                OnPrismChanged?.Invoke(PrismTimeRemaining > 0f, PrismTimeRemaining);
            }
        }

        public void StartNewRun()
        {
            if (ActiveMode == GameMode.Levels)
                StartLevelRun(ActiveBlueprint != null ? ActiveBlueprint.LevelNumber : SaveManager.CurrentLevel, BoosterFlags.None);
            else
                StartEndlessRun(BoosterFlags.None);
        }

        public void StartLevelRun(int levelNumber, BoosterFlags boosters = BoosterFlags.None)
        {
            ActiveMode = GameMode.Levels;
            ActiveBlueprint = LevelGenerator.Generate(Mathf.Max(1, levelNumber));
            LevelTowersCleared = 0;

            ApplyAndChargeBoosters(boosters);
            ResetRunStateCommon();
            ApplyPreRunBoosterEffects();
            SetState(GameState.Playing);
            OnLevelStarted?.Invoke(ActiveBlueprint);
            OnLevelProgressChanged?.Invoke(0, ActiveBlueprint.TotalTowers);
            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            OnFeverChanged?.Invoke(FeverCharge, FeverRequired, IsFeverReady);
            OnChillChanged?.Invoke(IsChillActive, ChillTimeRemaining);
            OnPrismChanged?.Invoke(false, 0f);
            OnPowerUpInventoryChanged?.Invoke();
            OnCoinsChanged?.Invoke(SaveManager.Coins);
        }

        public void StartEndlessRun(BoosterFlags boosters = BoosterFlags.None)
        {
            ActiveMode = GameMode.Endless;
            ActiveBlueprint = null;
            LevelTowersCleared = 0;

            ApplyAndChargeBoosters(boosters);
            ResetRunStateCommon();
            ApplyPreRunBoosterEffects();
            SetState(GameState.Playing);
            OnWaveChanged?.Invoke(CurrentWave, ActiveColorCount);
            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            OnFeverChanged?.Invoke(FeverCharge, FeverRequired, IsFeverReady);
            OnChillChanged?.Invoke(IsChillActive, ChillTimeRemaining);
            OnPrismChanged?.Invoke(false, 0f);
            OnPowerUpInventoryChanged?.Invoke();
            OnCoinsChanged?.Invoke(SaveManager.Coins);
        }

        private void ApplyAndChargeBoosters(BoosterFlags requested)
        {
            ActiveBoosters = BoosterFlags.None;
            if (requested == BoosterFlags.None) return;

            int totalCost = EconomyCatalog.CalculateTotalBoostersCost(requested);
            if (totalCost > 0 && SaveManager.TrySpendCoins(totalCost))
            {
                ActiveBoosters = requested;
                int count = EconomyCatalog.CountArmedBoosters(requested);
                SaveManager.IncrementStat(StatMetric.BoostersUsed, count);
                EvaluateBadgesAndNotify();
            }
        }

        private void ApplyPreRunBoosterEffects()
        {
            if (HasBooster(BoosterFlags.InstantFever))
                FeverCharge = FeverRequired;

            if (HasBooster(BoosterFlags.CryoStart))
            {
                CryoStartTimeRemaining = 10f;
                SaveManager.AddPowerUp(PowerUpType.Freeze, 1);
            }
        }

        private void ResetRunStateCommon()
        {
            Time.timeScale = 1f;
            SaveManager.EnsureStarterPowerUps();
            CurrentWave = 1;
            _towersCollapsedInWave = 0;
            _greenUnlockedNotified = false;
            RevivesUsedThisRun = 0;
            AdRevivesUsedThisRun = 0;
            CurrentShields = MaxShields;
            FeverCharge = 0;
            FeverBurstsTriggered = 0;
            BossesDefeated = 0;
            RunCoinsEarned = 0;
            RunShotsFired = 0;
            RunAccurateShots = 0;
            ChillTimeRemaining = 0f;
            CryoStartTimeRemaining = 0f;
            PrismTimeRemaining = 0f;
            ScoreSystem.Reset();
        }

        public void PauseGame()
        {
            if (CurrentState != GameState.Playing) return;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void ResumeGame()
        {
            if (CurrentState != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        public void ReturnToTitle()
        {
            Time.timeScale = 1f;
            ChillTimeRemaining = 0f;
            CryoStartTimeRemaining = 0f;
            PrismTimeRemaining = 0f;
            ActiveBoosters = BoosterFlags.None;
            ScoreSystem.Reset();
            SetState(GameState.Title);
        }

        public void AwardCoins(int amount)
        {
            if (amount <= 0) return;
            int finalAmount = (CurrentState == GameState.Playing && HasBooster(BoosterFlags.DoubleCoins))
                ? amount * 2
                : amount;
            SaveManager.AddCoins(finalAmount);
            if (CurrentState == GameState.Playing)
                RunCoinsEarned += finalAmount;
            OnCoinsChanged?.Invoke(SaveManager.Coins);
        }

        public void AwardBonusCoinsDirect(int amount)
        {
            if (amount <= 0) return;
            SaveManager.AddCoins(amount);
            NotifyExternalEconomyChanged();
        }

        public void NotifyExternalEconomyChanged()
        {
            OnCoinsChanged?.Invoke(SaveManager.Coins);
            OnPowerUpInventoryChanged?.Invoke();
            EvaluateBadgesAndNotify();
        }

        public bool TryBuyPowerUp(PowerUpType type, int quantity, int totalCost)
        {
            if (quantity <= 0 || totalCost < 0) return false;
            if (!SaveManager.TrySpendCoins(totalCost)) return false;
            SaveManager.AddPowerUp(type, quantity);
            OnCoinsChanged?.Invoke(SaveManager.Coins);
            OnPowerUpInventoryChanged?.Invoke();
            return true;
        }

        public bool TryUsePowerUp(PowerUpType type, bool allowInstantBuy = true)
        {
            if (CurrentState != GameState.Playing) return false;

            bool consumed = SaveManager.TryConsumePowerUp(type);
            if (!consumed)
            {
                if (!allowInstantBuy) return false;
                int buyCost = EconomyCatalog.GetPowerUpBuyCost(type);
                if (!SaveManager.TrySpendCoins(buyCost)) return false;
                OnCoinsChanged?.Invoke(SaveManager.Coins);
            }

            SaveManager.IncrementStat(StatMetric.PowerUpsUsed, 1);

            if (type == PowerUpType.Freeze)
            {
                ChillTimeRemaining = Mathf.Max(ChillTimeRemaining, 5.0f);
                OnChillChanged?.Invoke(true, ChillTimeRemaining);
            }
            else if (type == PowerUpType.Prism)
            {
                PrismTimeRemaining = Mathf.Max(PrismTimeRemaining, 6.0f);
                OnPrismChanged?.Invoke(true, PrismTimeRemaining);
            }

            OnPowerUpInventoryChanged?.Invoke();
            OnPowerUpActivated?.Invoke(type);
            EvaluateBadgesAndNotify();
            return true;
        }

        public void EvaluateBadgesAndNotify()
        {
            var unlocked = AchievementBadgeCatalog.EvaluateAndUnlockNewBadges(out int bonusCoins);
            if (unlocked.Count > 0)
            {
                if (bonusCoins > 0) OnCoinsChanged?.Invoke(SaveManager.Coins);
                OnBadgesUnlocked?.Invoke(unlocked);
            }
        }

        public bool TryBuyOrEquipTheme(ArenaThemeId id)
        {
            if (SaveManager.IsThemeUnlocked(id))
            {
                SaveManager.SelectedTheme = id;
                OnCosmeticsChanged?.Invoke();
                return true;
            }

            ArenaThemeSpec spec = ThemeCatalog.GetTheme(id);
            if (!SaveManager.TrySpendCoins(spec.Price)) return false;

            SaveManager.UnlockTheme(id);
            SaveManager.SelectedTheme = id;
            OnCoinsChanged?.Invoke(SaveManager.Coins);
            OnCosmeticsChanged?.Invoke();
            EvaluateBadgesAndNotify();
            return true;
        }

        public bool TryBuyOrEquipTurretSkin(TurretSkinId id)
        {
            if (SaveManager.IsSkinUnlocked(id))
            {
                SaveManager.SelectedTurretSkin = id;
                OnCosmeticsChanged?.Invoke();
                return true;
            }

            TurretSkinSpec spec = ThemeCatalog.GetSkin(id);
            if (!SaveManager.TrySpendCoins(spec.Price)) return false;

            SaveManager.UnlockSkin(id);
            SaveManager.SelectedTurretSkin = id;
            OnCoinsChanged?.Invoke(SaveManager.Coins);
            OnCosmeticsChanged?.Invoke();
            EvaluateBadgesAndNotify();
            return true;
        }

        public int RegisterLayerPop(bool chargesFever = true, bool fromPlayerShot = true)
        {
            if (CurrentState != GameState.Playing) return 0;

            if (fromPlayerShot)
            {
                RunShotsFired++;
                RunAccurateShots++;
            }

            int earned = ScoreSystem.RegisterLayerPop();
            Missions?.ReportAdditiveProgress(MissionGoalType.PopLayers, 1);
            Missions?.ReportPeakValue(MissionGoalType.ReachCombo, ScoreSystem.Combo);

            if (chargesFever && FeverCharge < FeverRequired)
            {
                FeverCharge = Mathf.Min(FeverRequired, FeverCharge + 1);
                OnFeverChanged?.Invoke(FeverCharge, FeverRequired, IsFeverReady);
            }

            return earned;
        }

        /// <summary>
        /// Player-triggered On-Demand FEVER BURST when Fever bar is 100% charged!
        /// </summary>
        public bool TryActivateFeverBurst()
        {
            if (CurrentState != GameState.Playing || !IsFeverReady) return false;

            FeverCharge = 0;
            FeverBurstsTriggered++;
            AwardCoins(balanceConfig != null ? balanceConfig.coinsPerFeverBurst : 4);
            Missions?.ReportAdditiveProgress(MissionGoalType.TriggerFever, 1);

            OnFeverChanged?.Invoke(FeverCharge, FeverRequired, false);
            OnFeverBurstTriggered?.Invoke();
            return true;
        }

        public int RegisterArmorCrack()
        {
            if (CurrentState != GameState.Playing) return 0;
            RunShotsFired++;
            RunAccurateShots++;
            SaveManager.IncrementStat(StatMetric.ArmorCracked, 1);
            int earned = ScoreSystem.RegisterLayerPop();
            Missions?.ReportPeakValue(MissionGoalType.ReachCombo, ScoreSystem.Combo);
            return earned;
        }

        public void RegisterBombDetonated()
        {
            if (CurrentState != GameState.Playing) return;
            SaveManager.IncrementStat(StatMetric.BombsDetonated, 1);
            Missions?.ReportAdditiveProgress(MissionGoalType.TriggerBombChain, 1);
        }

        public int RegisterTowerCollapse(int initialHeight, TowerArchetype archetype = TowerArchetype.Standard)
        {
            if (CurrentState != GameState.Playing) return 0;

            int bonus = ScoreSystem.RegisterTowerCollapse(initialHeight);
            AwardCoins(balanceConfig != null ? balanceConfig.coinsPerTowerCollapse : 1);
            Missions?.ReportAdditiveProgress(MissionGoalType.CollapseTowers, 1);

            if (archetype == TowerArchetype.Speedster)
            {
                SaveManager.IncrementStat(StatMetric.SpeedstersCollapsed, 1);
            }
            else if (archetype == TowerArchetype.Boss)
            {
                BossesDefeated++;
                bonus += balanceConfig != null ? balanceConfig.bossBonusScore : 1200;
                AwardCoins(balanceConfig != null ? balanceConfig.coinsPerBossDefeat : 12);
                Missions?.ReportAdditiveProgress(MissionGoalType.DefeatBoss, 1);
                TryRestoreShield();
            }

            if (ActiveMode == GameMode.Levels && ActiveBlueprint != null)
            {
                IncrementLevelProgress();
                return bonus;
            }

            _towersCollapsedInWave++;
            int required = difficultyConfig.GetTowersRequiredForWave(CurrentWave);
            if (_towersCollapsedInWave >= required)
            {
                _towersCollapsedInWave = 0;
                int prevColors = ActiveColorCount;
                CurrentWave++;
                int nextColors = ActiveColorCount;
                Missions?.ReportPeakValue(MissionGoalType.ReachWave, CurrentWave);
                OnWaveChanged?.Invoke(CurrentWave, nextColors);

                // Automatic Candy-Crush Power-Up Drop every 3 Endless waves!
                if (CurrentWave % 3 == 0)
                {
                    PowerUpType drop = RollRandomPowerUp();
                    SaveManager.AddPowerUp(drop, 1);
                    OnPowerUpInventoryChanged?.Invoke();
                    OnPowerUpDropped?.Invoke(drop);
                }

                if (!_greenUnlockedNotified && nextColors > prevColors && nextColors >= 4)
                {
                    _greenUnlockedNotified = true;
                    OnGreenColorUnlocked?.Invoke();
                }
            }

            return bonus;
        }

        private static PowerUpType RollRandomPowerUp()
        {
            return (PowerUpType)UnityEngine.Random.Range(0, 4);
        }

        public void RegisterEmpDestroyedTower()
        {
            if (CurrentState == GameState.Playing && ActiveMode == GameMode.Levels && ActiveBlueprint != null)
            {
                IncrementLevelProgress();
            }
        }

        private void IncrementLevelProgress()
        {
            LevelTowersCleared = Mathf.Min(ActiveBlueprint.TotalTowers, LevelTowersCleared + 1);
            OnLevelProgressChanged?.Invoke(LevelTowersCleared, ActiveBlueprint.TotalTowers);

            if (LevelTowersCleared >= ActiveBlueprint.TotalTowers)
            {
                TriggerLevelComplete();
            }
        }

        public void TriggerLevelComplete()
        {
            if (CurrentState == GameState.LevelComplete || ActiveBlueprint == null) return;

            Time.timeScale = 1f;
            ChillTimeRemaining = 0f;
            CryoStartTimeRemaining = 0f;
            PrismTimeRemaining = 0f;

            int accuracy = RunShotsFired > 0
                ? Mathf.Clamp(Mathf.RoundToInt((float)RunAccurateShots / RunShotsFired * 100f), 0, 100)
                : 100;
            bool wasFlawless = RunShotsFired > 0 && RunAccurateShots == RunShotsFired;

            int stars = Mathf.Clamp(CurrentShields, 1, 3);
            int bonusCoins = ActiveBlueprint.ClearCoinReward + stars * 2 + (wasFlawless ? 5 : 0);
            AwardCoins(bonusCoins);

            // Automatic Candy-Crush Power-Up Drop Rewards on Level Clear!
            int dropCount = ActiveBlueprint.Tier switch
            {
                LevelDifficultyTier.SuperHard => 3,
                LevelDifficultyTier.Hard => 2,
                _ => 1
            };
            PowerUpType[] drops = new PowerUpType[dropCount];
            for (int i = 0; i < dropCount; i++)
            {
                drops[i] = RollRandomPowerUp();
                SaveManager.AddPowerUp(drops[i], 1);
            }
            OnPowerUpInventoryChanged?.Invoke();

            SaveManager.RecordLevelCleared(ActiveBlueprint.LevelNumber, stars, ActiveBlueprint.Tier, wasFlawless);
            SaveManager.TryUpdateBestCombo(ScoreSystem.MaxCombo);
            SaveManager.RecordRunLifetimeStats(
                ScoreSystem.LayersPopped,
                ScoreSystem.TowersCollapsed,
                BossesDefeated,
                FeverBurstsTriggered,
                RunShotsFired,
                RunAccurateShots,
                ActiveBlueprint.LevelNumber);
            EvaluateBadgesAndNotify();

            SetState(GameState.LevelComplete);

            LevelResultSummary result = new LevelResultSummary
            {
                LevelNumber = ActiveBlueprint.LevelNumber,
                Tier = ActiveBlueprint.Tier,
                StarsEarned = stars,
                Score = ScoreSystem.Score,
                CoinsEarned = RunCoinsEarned,
                BonusClearCoins = bonusCoins,
                AccuracyPercent = accuracy,
                MaxCombo = ScoreSystem.MaxCombo,
                TowersCleared = LevelTowersCleared,
                WasFlawless = wasFlawless,
                DroppedPowerUps = drops
            };

            OnLevelCompleted?.Invoke(result);
        }

        public void RegisterWrongColorPenalty()
        {
            if (CurrentState != GameState.Playing) return;
            RunShotsFired++;
            ScoreSystem.RegisterWrongColorPenalty();

            if (!IsFeverReady)
            {
                int drain = balanceConfig != null ? balanceConfig.feverWrongColorDrain : 3;
                FeverCharge = Mathf.Max(0, FeverCharge - drain);
                OnFeverChanged?.Invoke(FeverCharge, FeverRequired, IsFeverReady);
            }
        }

        public void TriggerChillSlowMo()
        {
            if (CurrentState != GameState.Playing) return;
            SaveManager.IncrementStat(StatMetric.ChillPopped, 1);
            float dur = balanceConfig != null ? balanceConfig.chillDurationSeconds : 3.6f;
            ChillTimeRemaining = Mathf.Max(ChillTimeRemaining, dur);
            OnChillChanged?.Invoke(true, ChillTimeRemaining);
        }

        public bool TryRestoreShield()
        {
            if (CurrentShields >= MaxShields) return false;
            CurrentShields++;
            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            return true;
        }

        public bool HandleTowerBreach()
        {
            if (CurrentState != GameState.Playing) return false;

            CurrentShields = Mathf.Max(0, CurrentShields - 1);
            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            ScoreSystem.RegisterWrongColorPenalty();

            if (CurrentShields <= 0)
            {
                // Offer Second Chance Revive (Free Rewarded Ad 1x/run OR Coin Revives 750 -> 1000 -> 1200!)
                if (RevivesUsedThisRun < EconomyCatalog.MaxRevivesPerRun || CanUseAdReviveThisRun)
                {
                    Time.timeScale = 0f;
                    SetState(GameState.ReviveOffer);
                    OnReviveOffered?.Invoke(NextReviveCost, RevivesRemaining);
                    return false;
                }

                TriggerGameOver();
                return false;
            }

            return true;
        }

        public bool TryAcceptRevive()
        {
            if (CurrentState != GameState.ReviveOffer) return false;
            int cost = NextReviveCost;
            if (cost <= 0 || !SaveManager.TrySpendCoins(cost)) return false;

            RevivesUsedThisRun++;
            SaveManager.IncrementStat(StatMetric.RevivesUsed, 1);
            CurrentShields = 1;
            Time.timeScale = 1f;
            SetState(GameState.Playing);

            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            OnCoinsChanged?.Invoke(SaveManager.Coins);
            OnReviveAccepted?.Invoke();
            EvaluateBadgesAndNotify();
            return true;
        }

        public bool TryAcceptFreeAdRevive()
        {
            if (CurrentState != GameState.ReviveOffer || !CanUseAdReviveThisRun) return false;

            AdRevivesUsedThisRun++;
            SaveManager.IncrementStat(StatMetric.RevivesUsed, 1);
            CurrentShields = 1;
            Time.timeScale = 1f;
            SetState(GameState.Playing);

            OnShieldsChanged?.Invoke(CurrentShields, MaxShields);
            OnReviveAccepted?.Invoke();
            EvaluateBadgesAndNotify();
            return true;
        }

        public void DeclineRevive()
        {
            if (CurrentState != GameState.ReviveOffer) return;
            TriggerGameOver();
        }

        public void TriggerGameOver()
        {
            if (CurrentState == GameState.GameOver) return;

            Time.timeScale = 1f;
            ChillTimeRemaining = 0f;
            CryoStartTimeRemaining = 0f;
            PrismTimeRemaining = 0f;
            bool isNewBest = ActiveMode == GameMode.Endless && SaveManager.TryUpdateBestScore(ScoreSystem.Score);
            SaveManager.TryUpdateBestCombo(ScoreSystem.MaxCombo);
            SaveManager.RecordRunLifetimeStats(
                ScoreSystem.LayersPopped,
                ScoreSystem.TowersCollapsed,
                BossesDefeated,
                FeverBurstsTriggered,
                RunShotsFired,
                RunAccurateShots,
                ActiveMode == GameMode.Endless ? CurrentWave : (ActiveBlueprint != null ? ActiveBlueprint.LevelNumber : 1));
            EvaluateBadgesAndNotify();

            SetState(GameState.GameOver);

            int accuracy = RunShotsFired > 0
                ? Mathf.Clamp(Mathf.RoundToInt((float)RunAccurateShots / RunShotsFired * 100f), 0, 100)
                : 100;

            RunSummary summary = new RunSummary
            {
                Mode = ActiveMode,
                LevelNumber = ActiveBlueprint != null ? ActiveBlueprint.LevelNumber : SaveManager.CurrentLevel,
                LevelTier = ActiveBlueprint != null ? ActiveBlueprint.Tier : LevelDifficultyTier.Normal,
                Score = ScoreSystem.Score,
                BestScore = SaveManager.BestScore,
                IsNewBest = isNewBest,
                MaxCombo = ScoreSystem.MaxCombo,
                LayersPopped = ScoreSystem.LayersPopped,
                TowersCollapsed = ScoreSystem.TowersCollapsed,
                BossesDefeated = BossesDefeated,
                FeverBurstsTriggered = FeverBurstsTriggered,
                WaveReached = CurrentWave,
                CoinsEarned = RunCoinsEarned,
                AccuracyPercent = accuracy
            };

            OnRunEnded?.Invoke(summary);
        }

        public void NotifySettingsChanged() => OnSettingsChanged?.Invoke();

        private void SetState(GameState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
