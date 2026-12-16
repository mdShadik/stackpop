using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Root scene coordinator wiring all StackPop gameplay, juice, audio, haptics, and Portrait UI systems.
    /// </summary>
    public class GameplayCoordinator : MonoBehaviour
    {
        [Header("Assets")]
        public SpriteLibrary spriteLibrary;

        [Header("Scene Components")]
        public GameManager gameManager;
        public TargetingSystem targetingSystem;
        public TurretController turretController;
        public WaveSpawner waveSpawner;
        public VFXManager vfxManager;
        public AudioManager audioManager;
        public CameraJuice cameraJuice;
        public ArenaTouchInput arenaTouchInput;
        public GameUIController uiController;
        public Canvas mainCanvas;

        private ArenaAtmosphere _atmosphere;
        private EdgeWarningIndicator _edgeWarnings;
        private ColorTower _pendingBreachingTower;
        private readonly System.Collections.Generic.HashSet<int> _announcedWaves = new System.Collections.Generic.HashSet<int>();

        private void Start()
        {
            BootstrapAllSystems();
        }

        private void BootstrapAllSystems()
        {
            if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager == null) gameManager = gameObject.AddComponent<GameManager>();

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = gameManager.paletteConfig != null
                    ? gameManager.paletteConfig.arenaBackgroundColor
                    : new Color(0.955f, 0.968f, 0.985f, 1f);

                if (cameraJuice == null)
                    cameraJuice = cam.GetComponent<CameraJuice>() ?? cam.gameObject.AddComponent<CameraJuice>();
            }

            EnsureArenaGridBackground();
            EnsureEventSystem();

            if (targetingSystem == null)
            {
                GameObject go = new GameObject("TargetingSystem");
                targetingSystem = go.AddComponent<TargetingSystem>();
            }
            targetingSystem.Setup(spriteLibrary != null ? spriteLibrary.targetReticle : null);

            if (turretController == null)
            {
                GameObject go = new GameObject("PlayerTurret");
                turretController = go.AddComponent<TurretController>();
            }
            turretController.Initialize(spriteLibrary, targetingSystem, gameManager.balanceConfig);

            if (waveSpawner == null)
            {
                GameObject go = new GameObject("WaveSpawner");
                waveSpawner = go.AddComponent<WaveSpawner>();
            }
            waveSpawner.Initialize(spriteLibrary, targetingSystem);

            if (vfxManager == null)
            {
                GameObject go = new GameObject("VFXManager");
                vfxManager = go.AddComponent<VFXManager>();
            }
            vfxManager.Initialize(spriteLibrary);

            if (audioManager == null)
            {
                GameObject go = new GameObject("AudioManager");
                audioManager = go.AddComponent<AudioManager>();
            }

            if (_edgeWarnings == null)
            {
                GameObject go = new GameObject("EdgeWarningIndicator");
                _edgeWarnings = go.AddComponent<EdgeWarningIndicator>();
            }
            _edgeWarnings.Initialize(targetingSystem, cam, spriteLibrary != null ? spriteLibrary.edgeChevron : null);

            if (arenaTouchInput == null)
            {
                arenaTouchInput = gameObject.AddComponent<ArenaTouchInput>();
            }
            arenaTouchInput.mainCamera = cam;
            arenaTouchInput.targetingSystem = targetingSystem;
            arenaTouchInput.turretController = turretController;

            EnsureCanvasAndUi();
            WireEvents();
            ApplyActiveCosmetics();

            // Display vibrant showcase stacks behind the Title screen
            waveSpawner.SpawnTitleShowcaseTowers();
            uiController.ApplyGameState(GameState.Title);
        }

        private void ApplyActiveCosmetics()
        {
            _atmosphere?.ApplyTheme(SaveManager.SelectedTheme, Camera.main);
            turretController?.ApplySkin(SaveManager.SelectedTurretSkin);
        }

        private void EnsureArenaGridBackground()
        {
            if (spriteLibrary == null) return;
            _atmosphere = FindAnyObjectByType<ArenaAtmosphere>();
            if (_atmosphere == null)
            {
                GameObject atmGo = new GameObject("ArenaAtmosphere");
                _atmosphere = atmGo.AddComponent<ArenaAtmosphere>();
            }
            Vector2 center = gameManager != null && gameManager.balanceConfig != null
                ? gameManager.balanceConfig.turretPosition
                : new Vector2(0f, 0.55f);
            _atmosphere.Initialize(spriteLibrary, center);
        }

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;

            GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            esGo.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        private void EnsureCanvasAndUi()
        {
            if (mainCanvas == null)
            {
                GameObject canvasGo = new GameObject("MainCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                mainCanvas = canvasGo.GetComponent<Canvas>();
                mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                mainCanvas.sortingOrder = 100;

                CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080f, 1920f);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
            }

            if (uiController == null)
            {
                uiController = mainCanvas.gameObject.AddComponent<GameUIController>();
            }
            uiController.BuildUI(mainCanvas, spriteLibrary, gameManager.paletteConfig);
        }

        private void WireEvents()
        {
            turretController.OnActiveColorChanged += c => uiController.SetActiveColor(c);
            turretController.OnShotFired += (_, _) => audioManager.PlayShoot();

            waveSpawner.OnAnyTowerHit += HandleTowerHit;
            waveSpawner.OnTowerBreachedTurret += HandleTowerBreached;
            waveSpawner.OnBossSpawned += _ =>
            {
                audioManager?.PlayBossWarning();
                uiController.ShowBanner("GIANT BOSS INCOMING!", new Color(0.96f, 0.64f, 0.10f, 0.98f), 2.8f);
            };

            gameManager.OnStateChanged += HandleGameStateChanged;
            gameManager.OnWaveChanged += HandleWaveChanged;
            gameManager.OnLevelStarted += HandleLevelStarted;
            gameManager.OnLevelProgressChanged += (cleared, total) => uiController.UpdateLevelProgress(cleared, total);
            gameManager.OnLevelCompleted += HandleLevelCompleted;
            gameManager.OnGreenColorUnlocked += () =>
            {
                audioManager?.PlayGreenUnlocked();
                uiController.ShowBanner("WAVE 3 — GREEN + BOMBS!", new Color(0.08f, 0.78f, 0.52f, 0.98f), 2.8f);
            };
            gameManager.OnShieldsChanged += (cur, max) => uiController.UpdateShields(cur, max);
            gameManager.OnFeverChanged += (charge, req, ready) => uiController.UpdateFever(charge, req, ready);
            gameManager.OnFeverBurstTriggered += HandleFeverBurst;
            gameManager.OnChillChanged += (active, rem) => uiController.UpdateChill(active, rem);
            gameManager.OnPrismChanged += (active, rem) => uiController.UpdatePrism(active, rem);
            gameManager.OnReviveOffered += (cost, rem) => uiController.ShowReviveOffer(cost, rem);
            gameManager.OnReviveAccepted += HandleReviveAccepted;
            gameManager.OnPowerUpActivated += HandlePowerUpActivated;
            gameManager.OnPowerUpDropped += pu =>
            {
                audioManager?.PlayMissionComplete();
                uiController.ShowBanner($"POWER-UP DROP! +1 {EconomyCatalog.GetPowerUpName(pu)}", new Color(0.22f, 0.74f, 0.97f, 0.96f), 2.4f);
            };
            gameManager.OnPowerUpInventoryChanged += () => uiController.RefreshPowerUpDock();
            gameManager.OnBadgesUnlocked += badges =>
            {
                if (badges == null || badges.Count == 0) return;
                if (gameManager.CurrentState == GameState.Playing)
                {
                    // Short visual toast mid-combat so shooting is never interrupted
                    var first = badges[0];
                    uiController.ShowBanner($"BADGE: {first.Name.ToUpperInvariant()}!", new Color(0.98f, 0.72f, 0.12f, 0.98f), 2.2f);
                }
                else
                {
                    // Visual celebratory popup queue on Victory, Game Over, or Hub Claim!
                    uiController.EnqueueBadgesPopup(badges);
                }
            };
            gameManager.OnCoinsChanged += coins =>
            {
                uiController.UpdateCoinsDisplay(coins);
                uiController.RefreshPowerUpDock();
            };
            gameManager.OnMissionCompleted += (mission, reward) =>
            {
                audioManager?.PlayMissionComplete();
                uiController.ShowBanner($"MISSION DONE! +{reward} COINS", new Color(0.98f, 0.72f, 0.12f, 0.98f), 2.6f);
            };
            gameManager.OnRunEnded += summary => uiController.ShowGameOver(summary);
            gameManager.OnSettingsChanged += () => audioManager?.RefreshMusicState();
            gameManager.OnCosmeticsChanged += ApplyActiveCosmetics;

            gameManager.ScoreSystem.OnScoreChanged += (score, _) => uiController.UpdateScore(score);
            gameManager.ScoreSystem.OnComboChanged += combo => uiController.UpdateCombo(combo, turretController.ActiveColor);

            uiController.OnColorButtonTapped += color => turretController.OnColorButtonPressed(color);
            uiController.OnFeverButtonTapped += () => gameManager.TryActivateFeverBurst();
            uiController.OnPowerUpTapped += type => gameManager.TryUsePowerUp(type, allowInstantBuy: true);
            uiController.OnLaunchLevelWithBoosters += (lvl, boosters) => gameManager.StartLevelRun(lvl, boosters);
            uiController.OnLaunchEndlessWithBoosters += boosters => gameManager.StartEndlessRun(boosters);
            uiController.OnReviveAcceptedRequested += () => gameManager.TryAcceptRevive();
            uiController.OnFreeAdReviveRequested += () =>
            {
                if (AdManager.Instance != null)
                {
                    AdManager.Instance.ShowRewardedAd(
                        RewardedAdPlacement.FreeRevive,
                        onRewardEarned: () => gameManager.TryAcceptFreeAdRevive());
                }
                else
                {
                    gameManager.TryAcceptFreeAdRevive();
                }
            };
            uiController.OnReviveDeclinedRequested += () => gameManager.DeclineRevive();
            uiController.OnPauseRequested += () => gameManager.PauseGame();
            uiController.OnResumeRequested += () => gameManager.ResumeGame();
            uiController.OnRestartRequested += () =>
            {
                int lvl = gameManager.ActiveBlueprint != null ? gameManager.ActiveBlueprint.LevelNumber : SaveManager.CurrentLevel;
                GameMode mode = gameManager.ActiveMode;
                if (gameManager.CurrentState == GameState.GameOver && AdManager.Instance != null)
                {
                    AdManager.Instance.NotifyRunEndedForPacing(
                        mode == GameMode.Levels ? lvl : gameManager.CurrentWave,
                        () => uiController.RequestReplayWithBoosterModal(mode, lvl));
                }
                else
                {
                    uiController.RequestReplayWithBoosterModal(mode, lvl);
                }
            };
            uiController.OnTitleRequested += () => gameManager.ReturnToTitle();
            uiController.OnUiClickSound += () => audioManager?.PlayButtonClick();
        }

        private void HandleLevelStarted(LevelBlueprint blueprint)
        {
            uiController.ConfigureForLevel(blueprint);
            Color bannerColor = blueprint.Tier switch
            {
                LevelDifficultyTier.SuperHard => new Color(0.86f, 0.16f, 0.42f, 0.98f),
                LevelDifficultyTier.Hard => new Color(0.96f, 0.50f, 0.10f, 0.98f),
                _ => new Color(0.22f, 0.54f, 0.98f, 0.96f)
            };
            uiController.ShowBanner(blueprint.IntroSubtitle, bannerColor, 2.6f);
        }

        private void HandleLevelCompleted(LevelResultSummary result)
        {
            waveSpawner?.ClearAllTowers();
            audioManager?.PlayMissionComplete();
            HapticsManager.MediumCollapse();
            uiController.ShowLevelComplete(result);
        }

        private GameState _lastState = GameState.Title;

        private void HandleWaveChanged(int wave, int activeColors)
        {
            uiController.UpdateWave(wave, activeColors);
            if (_announcedWaves.Contains(wave)) return;
            _announcedWaves.Add(wave);

            if (wave == 2)
                uiController.ShowBanner("WAVE 2 — ICE CHILL DISCS!", new Color(0.10f, 0.74f, 0.95f, 0.96f), 2.6f);
            else if (wave == 4)
                uiController.ShowBanner("WAVE 4 — ARMORED DISCS (2 HITS)!", new Color(0.39f, 0.42f, 0.95f, 0.96f), 2.6f);
            else if (wave == 5)
                uiController.ShowBanner("WAVE 5 — FAST SPEEDSTERS!", new Color(1.0f, 0.30f, 0.38f, 0.96f), 2.6f);
        }

        private void HandleGameStateChanged(GameState state)
        {
            GameState prev = _lastState;
            _lastState = state;
            uiController.ApplyGameState(state);
            audioManager?.SetMusicIntensity(state == GameState.Playing);

            if (state == GameState.Playing && prev != GameState.Paused && prev != GameState.ReviveOffer && waveSpawner != null)
            {
                _pendingBreachingTower = null;
                _announcedWaves.Clear();
                turretController.SetActiveColor(DiscColor.Red);
                if (gameManager.ActiveMode == GameMode.Levels && gameManager.ActiveBlueprint != null)
                {
                    waveSpawner.StartLevelSpawning(gameManager.ActiveBlueprint);
                }
                else
                {
                    uiController.ConfigureForEndless();
                    waveSpawner.StartRunSpawning();
                }
            }
            else if (state == GameState.Title && waveSpawner != null)
            {
                waveSpawner.SpawnTitleShowcaseTowers();
            }
        }

        private void Update()
        {
            if (uiController == null || gameManager == null) return;

            if (gameManager.CurrentState == GameState.Playing && gameManager.ScoreSystem != null)
            {
                uiController.UpdateComboTimer(gameManager.ScoreSystem.ComboTimeNormalized);
            }

            if (gameManager.CurrentState == GameState.Playing &&
                gameManager.CurrentWave == 1 &&
                gameManager.ScoreSystem != null &&
                gameManager.ScoreSystem.LayersPopped < 2 &&
                targetingSystem != null &&
                targetingSystem.CurrentTarget != null &&
                targetingSystem.CurrentTarget.TryPeekTopColor(out DiscColor needed))
            {
                uiController.SetOnboardingHintColor(needed);
            }
            else
            {
                uiController.SetOnboardingHintColor(null);
            }
        }

        private void HandleTowerBreached(ColorTower breachingTower)
        {
            GameBalanceConfig bal = gameManager.balanceConfig;
            _pendingBreachingTower = breachingTower;
            bool absorbedByShield = gameManager.HandleTowerBreach();

            if (absorbedByShield)
            {
                _pendingBreachingTower = null;
                float pushDist = bal != null ? bal.empKnockbackDistance : 2.65f;
                waveSpawner.DestroyTowerAndPushOthersBack(breachingTower, pushDist);
                vfxManager.PlayEmpShockwave(turretController.transform.position);
                audioManager?.PlayEmpBlast();
                HapticsManager.HeavyPenalty();
                cameraJuice?.AddShake(bal != null ? bal.empShakeIntensity : 0.26f);
                cameraJuice?.TriggerHitStop(0.045f);
                uiController.ShowBanner("SHIELD BLAST!", new Color(0.20f, 0.72f, 0.96f, 0.95f), 1.6f);
                gameManager.RegisterEmpDestroyedTower();
            }
            else if (gameManager.CurrentState == GameState.ReviveOffer)
            {
                cameraJuice?.AddShake(0.22f);
                audioManager?.PlayWrongColorPenalty();
                HapticsManager.HeavyPenalty();
            }
            else
            {
                _pendingBreachingTower = null;
                cameraJuice?.AddShake(0.30f);
                audioManager?.PlayWrongColorPenalty();
                HapticsManager.HeavyPenalty();
            }
        }

        private void HandleReviveAccepted()
        {
            GameBalanceConfig bal = gameManager.balanceConfig;
            float pushDist = bal != null ? bal.empKnockbackDistance * 1.25f : 3.2f;
            if (_pendingBreachingTower != null)
            {
                waveSpawner.DestroyTowerAndPushOthersBack(_pendingBreachingTower, pushDist);
                _pendingBreachingTower = null;
                gameManager.RegisterEmpDestroyedTower();
            }
            else
            {
                waveSpawner.ExecuteShockwaveBlast(pushDist);
            }

            vfxManager.PlayEmpShockwave(turretController.transform.position);
            audioManager?.PlayFeverBurst();
            HapticsManager.MediumCollapse();
            cameraJuice?.AddShake(0.26f);
            uiController.ShowBanner("SECOND CHANCE! +1 SHIELD!", new Color(0.06f, 0.73f, 0.51f, 0.98f), 2.2f);
        }

        private void HandlePowerUpActivated(PowerUpType type)
        {
            Vector3 origin = turretController != null ? turretController.transform.position : Vector3.zero;
            switch (type)
            {
                case PowerUpType.Freeze:
                    vfxManager.PlayChillTriggered(origin);
                    audioManager?.PlayChillTrigger();
                    HapticsManager.LightPop();
                    uiController.ShowBanner("CRYO FREEZE! ALL TOWERS SLOWED!", new Color(0.08f, 0.74f, 0.96f, 0.98f), 2.0f);
                    break;

                case PowerUpType.ColorPop:
                {
                    DiscColor activeCol = turretController != null ? turretController.ActiveColor : DiscColor.Red;
                    var popped = waveSpawner.ExecuteColorNuke(activeCol);
                    vfxManager.PlayFeverShockwave(origin);
                    audioManager?.PlayFeverBurst();
                    HapticsManager.MediumCollapse();
                    cameraJuice?.AddShake(0.18f);
                    Color tint = gameManager.paletteConfig != null ? gameManager.paletteConfig.GetPrimaryColor(activeCol) : Color.white;
                    uiController.ShowBanner($"COLOR NUKE! ({DiscColorUtility.GetDisplayName(activeCol)})", tint, 1.9f);
                    ProcessBulkPoppedList(popped, origin);
                    break;
                }

                case PowerUpType.Blast:
                {
                    var popped = waveSpawner.ExecuteShockwaveBlast(2.9f);
                    vfxManager.PlayEmpShockwave(origin);
                    audioManager?.PlayEmpBlast();
                    HapticsManager.MediumCollapse();
                    cameraJuice?.AddShake(0.24f);
                    uiController.ShowBanner("SHOCKWAVE BLAST!", new Color(0.98f, 0.45f, 0.09f, 0.98f), 1.9f);
                    ProcessBulkPoppedList(popped, origin);
                    break;
                }

                case PowerUpType.Prism:
                    vfxManager.PlayFeverShockwave(origin);
                    audioManager?.PlayGreenUnlocked();
                    HapticsManager.LightPop();
                    uiController.ShowBanner("PRISM RAINBOW LASER! 6s ANY COLOR!", new Color(0.66f, 0.42f, 0.98f, 0.98f), 2.2f);
                    break;
            }
        }

        private void ProcessBulkPoppedList(
            System.Collections.Generic.List<(ColorTower tower, DiscLayerData layer, Vector3 pos, bool collapsed)> popped,
            Vector3 origin)
        {
            for (int i = 0; i < popped.Count; i++)
            {
                var item = popped[i];
                Color tint = gameManager.paletteConfig.GetPrimaryColor(item.layer.Color);
                Vector2 away = (Vector2)(item.pos - origin).normalized;
                int earned = gameManager.RegisterLayerPop(chargesFever: true, fromPlayerShot: false);
                if (item.layer.IsChill)
                {
                    gameManager.TriggerChillSlowMo();
                    vfxManager.PlayChillTriggered(item.pos);
                }

                if (item.collapsed)
                {
                    int bonus = gameManager.RegisterTowerCollapse(item.tower.InitialHeight, item.tower.Archetype);
                    vfxManager.PlayTowerCollapse(item.pos, item.layer.Color, tint, away, earned + bonus);
                }
                else
                {
                    vfxManager.PlayLayerPop(item.pos, item.layer.Color, tint, away, earned);
                }
            }
        }

        private void HandleFeverBurst()
        {
            GameBalanceConfig bal = gameManager.balanceConfig;
            int popPerTower = bal != null ? bal.feverPopLayersPerTower : 2;
            var popped = waveSpawner.ExecuteFeverBurst(popPerTower);

            vfxManager.PlayFeverShockwave(turretController.transform.position);
            audioManager?.PlayFeverBurst();
            HapticsManager.MediumCollapse();
            cameraJuice?.AddShake(bal != null ? bal.feverShakeIntensity : 0.22f);
            cameraJuice?.TriggerHitStop(0.035f);
            uiController.ShowBanner("FEVER BURST!", new Color(1.0f, 0.68f, 0.10f, 0.98f), 1.8f);

            for (int i = 0; i < popped.Count; i++)
            {
                var item = popped[i];
                Color tint = gameManager.paletteConfig.GetPrimaryColor(item.layer.Color);
                Vector2 away = (Vector2)(item.pos - turretController.transform.position).normalized;

                int earned = gameManager.RegisterLayerPop(chargesFever: false, fromPlayerShot: false);
                if (item.layer.IsChill)
                {
                    gameManager.TriggerChillSlowMo();
                    vfxManager.PlayChillTriggered(item.pos);
                }

                if (item.collapsed)
                {
                    int bonus = gameManager.RegisterTowerCollapse(item.tower.InitialHeight, item.tower.Archetype);
                    vfxManager.PlayTowerCollapse(item.pos, item.layer.Color, tint, away, earned + bonus);
                }
                else
                {
                    vfxManager.PlayLayerPop(item.pos, item.layer.Color, tint, away, earned);
                }
            }
        }

        private void HandleTowerHit(ColorTower tower, ShotImpactResult result, Vector3 hitWorldPos)
        {
            GameBalanceConfig bal = gameManager.balanceConfig;
            Color tint = gameManager.paletteConfig.GetPrimaryColor(result.AffectedColor);
            Vector2 awayDir = (Vector2)(hitWorldPos - turretController.transform.position).normalized;

            if (result.TriggeredChill)
            {
                gameManager.TriggerChillSlowMo();
                vfxManager.PlayChillTriggered(hitWorldPos);
                audioManager?.PlayChillTrigger();
            }

            if (result.TriggeredBomb)
            {
                TriggerBombChain(hitWorldPos, tower);
            }

            switch (result.Outcome)
            {
                case ShotImpactOutcome.CrackedArmor:
                {
                    gameManager.RegisterArmorCrack();
                    vfxManager.PlayArmorCrack(hitWorldPos);
                    audioManager?.PlayArmorCrack();
                    HapticsManager.LightPop();
                    cameraJuice?.AddShake(bal != null ? bal.popShakeIntensity * 0.9f : 0.05f);
                    break;
                }

                case ShotImpactOutcome.PoppedLayer:
                {
                    int earned = gameManager.RegisterLayerPop();
                    vfxManager.PlayLayerPop(hitWorldPos, result.AffectedColor, tint, awayDir, earned);
                    audioManager.PlayLayerPop(gameManager.ScoreSystem.Combo);
                    HapticsManager.LightPop();
                    cameraJuice?.AddShake(bal != null ? bal.popShakeIntensity : 0.055f);
                    break;
                }

                case ShotImpactOutcome.CollapsedTower:
                {
                    bool wasBoss = tower.Archetype == TowerArchetype.Boss;
                    int prevShields = gameManager.CurrentShields;
                    int popEarned = gameManager.RegisterLayerPop();
                    int bonusEarned = gameManager.RegisterTowerCollapse(tower.InitialHeight, tower.Archetype);
                    vfxManager.PlayTowerCollapse(hitWorldPos, result.AffectedColor, tint, awayDir, popEarned + bonusEarned);
                    audioManager.PlayTowerCollapse();
                    HapticsManager.MediumCollapse();
                    cameraJuice?.AddShake(bal != null ? bal.collapseShakeIntensity : 0.14f);
                    cameraJuice?.TriggerHitStop(bal != null ? bal.collapseHitStopDuration : 0.028f);

                    if (wasBoss)
                    {
                        string msg = gameManager.CurrentShields > prevShields
                            ? "BOSS DOWN! +1 SHIELD!"
                            : "BOSS COLLAPSED! +1,200!";
                        uiController.ShowBanner(msg, new Color(1.0f, 0.72f, 0.12f, 0.98f), 2.4f);
                    }
                    break;
                }

                case ShotImpactOutcome.WrongColorGrew:
                {
                    gameManager.RegisterWrongColorPenalty();
                    vfxManager.PlayWrongColorPenalty(hitWorldPos);
                    audioManager.PlayWrongColorPenalty();
                    HapticsManager.HeavyPenalty();
                    cameraJuice?.AddShake(bal != null ? bal.penaltyShakeIntensity : 0.11f);
                    break;
                }
            }
        }

        private void TriggerBombChain(Vector3 origin, ColorTower sourceTower)
        {
            GameBalanceConfig bal = gameManager.balanceConfig;
            float radius = bal != null ? bal.bombBlastRadius : 3.25f;

            gameManager.RegisterBombDetonated();
            vfxManager.PlayBombChainExplosion(origin);
            audioManager?.PlayBombExplosion();
            HapticsManager.MediumCollapse();
            cameraJuice?.AddShake(0.20f);

            var blasted = waveSpawner.ExecuteBombChainBlast(origin, radius, sourceTower);
            for (int i = 0; i < blasted.Count; i++)
            {
                var item = blasted[i];
                Color tint = gameManager.paletteConfig.GetPrimaryColor(item.layer.Color);
                Vector2 away = (Vector2)(item.pos - origin).normalized;
                int earned = gameManager.RegisterLayerPop(chargesFever: true, fromPlayerShot: false);

                if (item.collapsed)
                {
                    int bonus = gameManager.RegisterTowerCollapse(item.tower.InitialHeight, item.tower.Archetype);
                    vfxManager.PlayTowerCollapse(item.pos, item.layer.Color, tint, away, earned + bonus);
                }
                else
                {
                    vfxManager.PlayLayerPop(item.pos, item.layer.Color, tint, away, earned);
                }
            }
        }
    }
}
