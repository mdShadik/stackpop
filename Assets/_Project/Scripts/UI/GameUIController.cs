using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// React + Tailwind CSS inspired Midnight Night Mode UI controller:
    /// Dark glassmorphic cards, crisp Lucide-style vector icons, tinted icon badges,
    /// circular sliding toggles, glowing HUD pills, and smooth spring animations.
    /// </summary>
    public class GameUIController : MonoBehaviour
    {
        private SpriteLibrary _sprites;
        private ColorPaletteConfig _palette;
        private Font _fontBlack;
        private Font _fontBold;
        private Font _fontMedium;

        // Tailwind Night Mode Color Tokens
        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);     // slate-50
        private static readonly Color TextMuted = new Color(0.58f, 0.64f, 0.75f, 1f);       // slate-400
        private static readonly Color AccentCoral = new Color(1.00f, 0.28f, 0.36f, 1f);     // rose-500
        private static readonly Color AccentIndigo = new Color(0.39f, 0.40f, 0.95f, 1f);    // indigo-500
        private static readonly Color AccentSky = new Color(0.22f, 0.74f, 0.97f, 1f);       // sky-400
        private static readonly Color AccentViolet = new Color(0.66f, 0.55f, 0.98f, 1f);    // violet-400
        private static readonly Color AccentAmber = new Color(0.98f, 0.75f, 0.14f, 1f);     // amber-400
        private static readonly Color AccentOrange = new Color(0.98f, 0.45f, 0.09f, 1f);    // orange-500 (Hard)
        private static readonly Color AccentCrimson = new Color(0.88f, 0.11f, 0.32f, 1f);   // rose-600 (Super Hard)
        private static readonly Color AccentEmerald = new Color(0.06f, 0.73f, 0.51f, 1f);   // emerald-500
        private static readonly Color ScrimDark = new Color(0.015f, 0.024f, 0.065f, 0.76f); // slate-950/76

        private RectTransform _safeRoot;
        private GameObject _hudRoot;
        private Text _scoreText;
        private GameObject _comboPillObj;
        private Image _comboPillBg;
        private Text _comboText;
        private RectTransform _comboTimerFillRt;
        private Text _waveText;
        private GameObject _levelProgressRoot;
        private RectTransform _levelProgressFillRt;
        private Image _levelProgressFillImg;
        private Text _levelProgressText;
        private float _levelProgressDisplayedFill;
        private float _levelProgressTargetFill;
        private GameObject _toastObj;
        private Image _toastBg;
        private Text _toastText;

        private RectTransform _lifeCapsuleRt;
        private readonly List<Image> _heartImages = new List<Image>(4);
        private Button _feverButton;
        private RectTransform _feverBarRt;
        private Image _feverFillImage;
        private RectTransform _feverFillRt;
        private Text _feverLabelText;
        private float _feverDisplayedFill;
        private float _feverTargetFill;
        private bool _isFeverReady;
        private float _feverReadyPulse;
        private GameObject _chillBadgeObj;
        private Text _chillBadgeText;
        private GameObject _prismBadgeObj;
        private Text _prismBadgeText;

        private readonly List<(PowerUpType type, Image bg, Image icon, Image badgeBg, Text badgeText)> _powerUpSlots =
            new List<(PowerUpType, Image, Image, Image, Text)>(4);

        private RectTransform _buttonBarContainer;
        private readonly List<ColorArcadeButton> _colorButtons = new List<ColorArcadeButton>(4);

        private GameObject _titleOverlay;
        private Text _titleBestText;
        private Text _titleCoinsText;
        private Image _titleTierPillBg;
        private Image _titleTierIcon;
        private Text _titleTierText;
        private Image _titlePlayLevelBg;
        private Text _titlePlayLevelLabel;
        private GameObject _titleMissionBadgeObj;
        private Text _titleMissionBadgeText;
        private GameObject _pauseOverlay;
        private GameObject _settingsOverlay;
        private GameObject _gameOverOverlay;
        private GameObject _levelCompleteOverlay;
        private GameObject _reviveOverlay;
        private GameObject _countdownOverlay;
        private Text _countdownText;
        private float _countdownTimer;
        private bool _isCountingDownResume;

        private ShopModalController _shopModal;
        private MissionsStatsModalController _statsModal;
        private PreRunBoosterModalController _boosterModal;
        private LevelMapModalController _levelMapModal;
        private RewardPopupQueueController _rewardPopups;
        private MonetizationOverlayController _monetizationOverlay;

        private Text _reviveRemainingText;
        private Text _reviveCoinsText;
        private Button _reviveAdBtn;
        private Image _reviveAdBtnBg;
        private Text _reviveAdBtnLabel;
        private Button _reviveBuyBtn;
        private Image _reviveBuyBtnBg;
        private Text _reviveBuyBtnLabel;

        private Text _goTitleText;
        private Text _goScoreText;
        private Text _goBestText;
        private Text _goCoinsEarnedText;
        private GameObject _goNewBestBadge;
        private Text _goWaveStatLabel;
        private Text _goWaveStatText;
        private Text _goComboStatText;
        private Text _goTowersStatText;
        private Text _goReplayBtnLabel;

        private Image _lcTierBadgeBg;
        private Text _lcTierBadgeText;
        private Text _lcTitleText;
        private readonly List<Image> _lcStarImages = new List<Image>(3);
        private Text _lcScoreText;
        private Text _lcCoinsText;
        private Text _lcDropsText;
        private Text _lcBonusStatText;
        private Text _lcComboStatText;
        private Text _lcTowersStatText;
        private Text _lcNextBtnLabel;
        private Button _lcDoubleCoinsBtn;
        private Image _lcDoubleCoinsBg;
        private Text _lcDoubleCoinsLabel;
        private int _lastLevelCoinsEarned;
        private bool _lcDoubleCoinsClaimed;
        private Text _settingsRestoreBtnText;

        private SettingsToggleSwitch _sfxSwitch;
        private SettingsToggleSwitch _musicSwitch;
        private SettingsToggleSwitch _hapticsSwitch;
        private SettingsToggleSwitch _colorblindSwitch;
        private Text _controlModeBadgeText;
        private Text _controlModeSubText;
        private Image _controlModeBadgeBg;

        private RectTransform _pauseCardRt;
        private RectTransform _settingsCardRt;
        private RectTransform _gameOverCardRt;
        private RectTransform _levelCompleteCardRt;
        private RectTransform _reviveCardRt;
        private float _activeCardPopT = 1f;
        private RectTransform _animatingCardRt;
        private int _currentShields = 3;
        private float _lowLifePulseTime;

        private float _scorePunch;
        private float _comboPunch;
        private float _toastTimer;
        private int _displayedScore;
        private int _targetScore;
        private GameState _stateBeforeSettings = GameState.Title;

        public event Action<DiscColor> OnColorButtonTapped;
        public event Action OnFeverButtonTapped;
        public event Action<PowerUpType> OnPowerUpTapped;
        public event Action<int, BoosterFlags> OnLaunchLevelWithBoosters;
        public event Action<BoosterFlags> OnLaunchEndlessWithBoosters;
        public event Action OnReviveAcceptedRequested;
        public event Action OnFreeAdReviveRequested;
        public event Action OnReviveDeclinedRequested;
        public event Action OnPauseRequested;
        public event Action OnResumeRequested;
        public event Action OnRestartRequested;
        public event Action OnTitleRequested;
        public event Action OnUiClickSound;

        public void BuildUI(Canvas canvas, SpriteLibrary sprites, ColorPaletteConfig palette)
        {
            _sprites = sprites;
            _palette = palette;

            Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _fontBlack = (sprites != null && sprites.fontBlack != null) ? sprites.fontBlack : fallback;
            _fontBold = (sprites != null && sprites.fontBold != null) ? sprites.fontBold : fallback;
            _fontMedium = (sprites != null && sprites.fontMedium != null) ? sprites.fontMedium : fallback;

            GameObject safeGo = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaFitter));
            safeGo.transform.SetParent(canvas.transform, false);
            _safeRoot = safeGo.GetComponent<RectTransform>();
            StretchFull(_safeRoot);

            BuildGameplayHud();
            BuildTitleOverlay();
            BuildPauseOverlay();
            BuildSettingsOverlay();
            BuildGameOverOverlay();
            BuildLevelCompleteOverlay();
            BuildReviveOverlay();
            BuildResumeCountdownOverlay();

            _shopModal = gameObject.AddComponent<ShopModalController>();
            _shopModal.Build(_safeRoot, _sprites, _fontBlack, _fontBold, _fontMedium,
                onClose: () =>
                {
                    UpdateCoinsDisplay(SaveManager.Coins);
                    RefreshTitleNotificationBadge();
                    RefreshPowerUpDock();
                },
                onClickSfx: () => OnUiClickSound?.Invoke(),
                onStoreReward: (coins, powerUps, _) =>
                {
                    if (coins > 0) _rewardPopups?.EnqueueCoins(coins);
                    if (powerUps != null && powerUps.Length > 0) _rewardPopups?.EnqueuePowerUps(powerUps);
                    UpdateCoinsDisplay(SaveManager.Coins);
                    RefreshPowerUpDock();
                });

            _statsModal = gameObject.AddComponent<MissionsStatsModalController>();
            _statsModal.Build(_safeRoot, _sprites, _fontBlack, _fontBold, _fontMedium,
                onClose: () =>
                {
                    UpdateCoinsDisplay(SaveManager.Coins);
                    RefreshTitleNotificationBadge();
                    RefreshPowerUpDock();
                },
                onClickSfx: () => OnUiClickSound?.Invoke(),
                onRewardClaimed: (coins, puType, puCount) =>
                {
                    _rewardPopups?.EnqueueCoins(coins);
                    _rewardPopups?.EnqueueSinglePowerUp(puType, puCount);
                    UpdateCoinsDisplay(SaveManager.Coins);
                    RefreshTitleNotificationBadge();
                    RefreshPowerUpDock();
                });

            _boosterModal = gameObject.AddComponent<PreRunBoosterModalController>();
            _boosterModal.Build(_safeRoot, _sprites, _fontBlack, _fontBold, _fontMedium,
                onConfirmPlay: (mode, lvl, boosters) =>
                {
                    if (mode == GameMode.Levels)
                        OnLaunchLevelWithBoosters?.Invoke(lvl, boosters);
                    else
                        OnLaunchEndlessWithBoosters?.Invoke(boosters);
                },
                onClickSfx: () => OnUiClickSound?.Invoke());

            _levelMapModal = gameObject.AddComponent<LevelMapModalController>();
            _levelMapModal.Build(_safeRoot, _sprites, _fontBlack, _fontBold, _fontMedium,
                onLevelSelected: lvl => _boosterModal?.OpenForLevel(lvl),
                onClickSfx: () => OnUiClickSound?.Invoke());

            _rewardPopups = gameObject.AddComponent<RewardPopupQueueController>();
            _rewardPopups.Build(_safeRoot, _sprites, _fontBlack, _fontBold,
                onClickSfx: () => OnUiClickSound?.Invoke());

            // Monetization Overlay (Test Google Play Checkout & AdMob Test Ad Player) + Managers
            _monetizationOverlay = gameObject.AddComponent<MonetizationOverlayController>();
            _monetizationOverlay.Build(_safeRoot, _sprites, _fontBlack, _fontBold, () => OnUiClickSound?.Invoke());

            IapManager iap = FindAnyObjectByType<IapManager>();
            if (iap == null) iap = gameObject.AddComponent<IapManager>();
            iap.Initialize(_monetizationOverlay);
            iap.OnPurchaseCompleted += HandleIapPurchaseCompleted;

            AdManager ads = FindAnyObjectByType<AdManager>();
            if (ads == null) ads = gameObject.AddComponent<AdManager>();
            MonetizationConfig monCfg = Resources.Load<MonetizationConfig>("MonetizationConfig");
            ads.Initialize(monCfg, _monetizationOverlay);

            SetActiveColor(DiscColor.Red);
            SetVisibleColorCount(3);
            UpdateCoinsDisplay(SaveManager.Coins);
            RefreshPowerUpDock();
            ApplyGameState(GameState.Title);
        }

        private void BuildGameplayHud()
        {
            _hudRoot = CreatePanel(_safeRoot, "GameplayHUD", Color.clear);

            // Top-center glowing bold Score
            GameObject scoreGo = new GameObject("ScoreText", typeof(RectTransform), typeof(Text));
            scoreGo.transform.SetParent(_hudRoot.transform, false);
            RectTransform scoreRt = scoreGo.GetComponent<RectTransform>();
            scoreRt.anchorMin = new Vector2(0.5f, 1f);
            scoreRt.anchorMax = new Vector2(0.5f, 1f);
            scoreRt.pivot = new Vector2(0.5f, 1f);
            scoreRt.anchoredPosition = new Vector2(0f, -20f);
            scoreRt.sizeDelta = new Vector2(560f, 132f);
            _scoreText = scoreGo.GetComponent<Text>();
            _scoreText.font = _fontBlack;
            _scoreText.text = "0";
            _scoreText.fontSize = 92;
            _scoreText.alignment = TextAnchor.MiddleCenter;
            _scoreText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _scoreText.verticalOverflow = VerticalWrapMode.Overflow;
            _scoreText.color = TextPrimary;
            _scoreText.raycastTarget = false;
            Shadow scoreGlow = scoreGo.AddComponent<Shadow>();
            scoreGlow.effectColor = new Color(0.24f, 0.56f, 1.0f, 0.35f);
            scoreGlow.effectDistance = new Vector2(0f, -5f);

            // Neon Combo Pill right under Score
            _comboPillObj = new GameObject("ComboPill", typeof(RectTransform), typeof(Image));
            _comboPillObj.transform.SetParent(_hudRoot.transform, false);
            RectTransform pillRt = _comboPillObj.GetComponent<RectTransform>();
            pillRt.anchorMin = new Vector2(0.5f, 1f);
            pillRt.anchorMax = new Vector2(0.5f, 1f);
            pillRt.pivot = new Vector2(0.5f, 1f);
            pillRt.anchoredPosition = new Vector2(0f, -144f);
            pillRt.sizeDelta = new Vector2(290f, 60f);
            _comboPillBg = _comboPillObj.GetComponent<Image>();
            SetSlicedSprite(_comboPillBg, _sprites != null ? _sprites.uiPill : null);
            _comboPillBg.color = AccentCoral;
            _comboPillBg.raycastTarget = false;
            Shadow pillGlow = _comboPillObj.AddComponent<Shadow>();
            pillGlow.effectColor = new Color(0f, 0f, 0f, 0.45f);
            pillGlow.effectDistance = new Vector2(0f, -6f);

            _comboText = CreateLabel(_comboPillObj.transform, "ComboLabel", "x2 COMBO!", 30, Color.white, _fontBlack);
            _comboText.rectTransform.offsetMin = new Vector2(0f, 6f);

            // Combo Countdown Timer Line tucked neatly along bottom edge of Combo Pill
            GameObject ctBg = new GameObject("ComboTimerBg", typeof(RectTransform), typeof(Image));
            ctBg.transform.SetParent(_comboPillObj.transform, false);
            RectTransform ctBgRt = ctBg.GetComponent<RectTransform>();
            ctBgRt.anchorMin = new Vector2(0.12f, 0f);
            ctBgRt.anchorMax = new Vector2(0.88f, 0f);
            ctBgRt.pivot = new Vector2(0.5f, 0f);
            ctBgRt.anchoredPosition = new Vector2(0f, 6f);
            ctBgRt.sizeDelta = new Vector2(0f, 6f);
            ctBg.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);

            GameObject ctFill = new GameObject("ComboTimerFill", typeof(RectTransform), typeof(Image));
            ctFill.transform.SetParent(ctBg.transform, false);
            _comboTimerFillRt = ctFill.GetComponent<RectTransform>();
            _comboTimerFillRt.anchorMin = Vector2.zero;
            _comboTimerFillRt.anchorMax = Vector2.one;
            _comboTimerFillRt.offsetMin = Vector2.zero;
            _comboTimerFillRt.offsetMax = Vector2.zero;
            ctFill.GetComponent<Image>().color = Color.white;

            _comboPillObj.SetActive(false);

            // Top-left Glass Wave / Level Pill
            GameObject waveBadge = new GameObject("WaveBadge", typeof(RectTransform), typeof(Image));
            waveBadge.transform.SetParent(_hudRoot.transform, false);
            RectTransform waveRt = waveBadge.GetComponent<RectTransform>();
            waveRt.anchorMin = new Vector2(0f, 1f);
            waveRt.anchorMax = new Vector2(0f, 1f);
            waveRt.pivot = new Vector2(0f, 1f);
            waveRt.anchoredPosition = new Vector2(32f, -38f);
            waveRt.sizeDelta = new Vector2(226f, 66f);
            Image waveImg = waveBadge.GetComponent<Image>();
            SetSlicedSprite(waveImg, _sprites != null ? _sprites.glassPillDark : null);
            waveImg.color = Color.white;
            _waveText = CreateLabel(waveBadge.transform, "WaveText", "LVL 1", 26, AccentSky, _fontBlack);

            // Top-left Dark Glass Life Capsule (dynamically expands 3 -> 4 Hearts for Aegis Booster!)
            GameObject lifeCapsule = new GameObject("LifeCapsule", typeof(RectTransform), typeof(Image));
            lifeCapsule.transform.SetParent(_hudRoot.transform, false);
            _lifeCapsuleRt = lifeCapsule.GetComponent<RectTransform>();
            _lifeCapsuleRt.anchorMin = new Vector2(0f, 1f);
            _lifeCapsuleRt.anchorMax = new Vector2(0f, 1f);
            _lifeCapsuleRt.pivot = new Vector2(0f, 1f);
            _lifeCapsuleRt.anchoredPosition = new Vector2(32f, -118f);
            _lifeCapsuleRt.sizeDelta = new Vector2(210f, 68f);
            Image capImg = lifeCapsule.GetComponent<Image>();
            SetSlicedSprite(capImg, _sprites != null ? _sprites.glassPillDark : null);
            capImg.color = Color.white;

            GameObject heartsGo = new GameObject("ShieldHeartsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            heartsGo.transform.SetParent(lifeCapsule.transform, false);
            StretchFull(heartsGo.GetComponent<RectTransform>());
            HorizontalLayoutGroup heartHlg = heartsGo.GetComponent<HorizontalLayoutGroup>();
            heartHlg.childAlignment = TextAnchor.MiddleCenter;
            heartHlg.spacing = 10f;
            heartHlg.childControlWidth = false;
            heartHlg.childControlHeight = false;
            heartHlg.childForceExpandWidth = false;
            heartHlg.childForceExpandHeight = false;

            _heartImages.Clear();
            for (int i = 0; i < 4; i++)
            {
                GameObject hGo = new GameObject($"Heart_{i}", typeof(RectTransform), typeof(Image));
                hGo.transform.SetParent(heartsGo.transform, false);
                hGo.GetComponent<RectTransform>().sizeDelta = new Vector2(46f, 46f);
                Image hImg = hGo.GetComponent<Image>();
                hImg.sprite = _sprites != null ? _sprites.heartFull : null;
                hImg.preserveAspect = true;
                hImg.raycastTarget = false;
                hGo.SetActive(i < 3);
                _heartImages.Add(hImg);
            }

            // Top-right Crisp Glass Icon Pause Button (Icon_Pause!)
            Button pauseBtn = CreateGlassIconButton(
                _hudRoot.transform, "PauseBtn",
                _sprites != null ? _sprites.iconPause : null,
                new Vector2(1f, 1f), new Vector2(-32f, -38f),
                86f, TextPrimary);
            pauseBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnPauseRequested?.Invoke(); });

            // Chill Slow-Mo indicator badge top-right below pause
            _chillBadgeObj = new GameObject("ChillBadge", typeof(RectTransform), typeof(Image));
            _chillBadgeObj.transform.SetParent(_hudRoot.transform, false);
            RectTransform chillRt = _chillBadgeObj.GetComponent<RectTransform>();
            chillRt.anchorMin = new Vector2(1f, 1f);
            chillRt.anchorMax = new Vector2(1f, 1f);
            chillRt.pivot = new Vector2(1f, 1f);
            chillRt.anchoredPosition = new Vector2(-32f, -138f);
            chillRt.sizeDelta = new Vector2(204f, 54f);
            Image chillImg = _chillBadgeObj.GetComponent<Image>();
            SetSlicedSprite(chillImg, _sprites != null ? _sprites.uiPill : null);
            chillImg.color = new Color(0.08f, 0.72f, 0.94f, 0.94f);
            _chillBadgeText = CreateLabel(_chillBadgeObj.transform, "ChillText", "CHILL", 24, Color.white, _fontBlack);
            _chillBadgeObj.SetActive(false);

            // Prism Rainbow Laser indicator badge top-right below Chill
            _prismBadgeObj = new GameObject("PrismBadge", typeof(RectTransform), typeof(Image));
            _prismBadgeObj.transform.SetParent(_hudRoot.transform, false);
            RectTransform prismRt = _prismBadgeObj.GetComponent<RectTransform>();
            prismRt.anchorMin = new Vector2(1f, 1f);
            prismRt.anchorMax = new Vector2(1f, 1f);
            prismRt.pivot = new Vector2(1f, 1f);
            prismRt.anchoredPosition = new Vector2(-32f, -202f);
            prismRt.sizeDelta = new Vector2(204f, 52f);
            Image prismImg = _prismBadgeObj.GetComponent<Image>();
            SetSlicedSprite(prismImg, _sprites != null ? _sprites.uiPill : null);
            prismImg.color = new Color(0.68f, 0.34f, 0.98f, 0.95f);
            _prismBadgeText = CreateLabel(_prismBadgeObj.transform, "PrismText", "PRISM", 23, Color.white, _fontBlack);
            _prismBadgeObj.SetActive(false);

            // Level Progress Bar (Levels Mode only — sleek dark glass bar under Combo Pill)
            _levelProgressRoot = new GameObject("LevelProgressBar", typeof(RectTransform), typeof(Image));
            _levelProgressRoot.transform.SetParent(_hudRoot.transform, false);
            RectTransform lpRt = _levelProgressRoot.GetComponent<RectTransform>();
            lpRt.anchorMin = new Vector2(0.5f, 1f);
            lpRt.anchorMax = new Vector2(0.5f, 1f);
            lpRt.pivot = new Vector2(0.5f, 1f);
            lpRt.anchoredPosition = new Vector2(0f, -214f);
            lpRt.sizeDelta = new Vector2(360f, 44f);
            Image lpBg = _levelProgressRoot.GetComponent<Image>();
            SetSlicedSprite(lpBg, _sprites != null ? _sprites.glassPillDark : null);
            lpBg.color = Color.white;
            lpBg.raycastTarget = false;

            GameObject lpFill = new GameObject("LevelProgressFill", typeof(RectTransform), typeof(Image));
            lpFill.transform.SetParent(_levelProgressRoot.transform, false);
            _levelProgressFillRt = lpFill.GetComponent<RectTransform>();
            _levelProgressFillRt.anchorMin = new Vector2(0f, 0f);
            _levelProgressFillRt.anchorMax = new Vector2(0f, 1f);
            _levelProgressFillRt.pivot = new Vector2(0f, 0.5f);
            _levelProgressFillRt.offsetMin = new Vector2(4f, 4f);
            _levelProgressFillRt.offsetMax = new Vector2(-4f, -4f);
            _levelProgressFillImg = lpFill.GetComponent<Image>();
            SetSlicedSprite(_levelProgressFillImg, _sprites != null ? _sprites.uiPill : null);
            _levelProgressFillImg.color = AccentSky;
            _levelProgressFillImg.raycastTarget = false;

            _levelProgressText = CreateLabel(_levelProgressRoot.transform, "LevelProgressText", "0 / 5 TOWERS", 21, TextPrimary, _fontBlack);
            _levelProgressRoot.SetActive(false);

            // Event Toast Banner
            _toastObj = new GameObject("UnlockToast", typeof(RectTransform), typeof(Image));
            _toastObj.transform.SetParent(_hudRoot.transform, false);
            RectTransform toastRt = _toastObj.GetComponent<RectTransform>();
            toastRt.anchorMin = new Vector2(0.5f, 1f);
            toastRt.anchorMax = new Vector2(0.5f, 1f);
            toastRt.pivot = new Vector2(0.5f, 1f);
            toastRt.anchoredPosition = new Vector2(0f, -270f);
            toastRt.sizeDelta = new Vector2(600f, 66f);
            _toastBg = _toastObj.GetComponent<Image>();
            SetSlicedSprite(_toastBg, _sprites != null ? _sprites.uiPill : null);
            _toastBg.color = AccentEmerald;
            _toastText = CreateLabel(_toastObj.transform, "ToastText", "GREEN UNLOCKED!", 27, Color.white, _fontBlack);
            _toastObj.SetActive(false);

            // Interactive On-Demand Fever Bar / Pulsing Ready Button
            GameObject feverBgGo = new GameObject("FeverBarBg", typeof(RectTransform), typeof(Image), typeof(Button));
            feverBgGo.transform.SetParent(_hudRoot.transform, false);
            _feverBarRt = feverBgGo.GetComponent<RectTransform>();
            _feverBarRt.anchorMin = new Vector2(0.5f, 0f);
            _feverBarRt.anchorMax = new Vector2(0.5f, 0f);
            _feverBarRt.pivot = new Vector2(0.5f, 0f);
            _feverBarRt.anchoredPosition = new Vector2(0f, 216f);
            _feverBarRt.sizeDelta = new Vector2(480f, 48f);
            Image fBgImg = feverBgGo.GetComponent<Image>();
            SetSlicedSprite(fBgImg, _sprites != null ? _sprites.glassPillDark : null);
            fBgImg.color = Color.white;
            _feverButton = feverBgGo.GetComponent<Button>();
            _feverButton.onClick.AddListener(() =>
            {
                if (_isFeverReady) OnFeverButtonTapped?.Invoke();
            });

            GameObject feverFillGo = new GameObject("FeverBarFill", typeof(RectTransform), typeof(Image));
            feverFillGo.transform.SetParent(feverBgGo.transform, false);
            _feverFillRt = feverFillGo.GetComponent<RectTransform>();
            _feverFillRt.anchorMin = new Vector2(0f, 0f);
            _feverFillRt.anchorMax = new Vector2(0f, 1f);
            _feverFillRt.pivot = new Vector2(0f, 0.5f);
            _feverFillRt.offsetMin = new Vector2(5f, 5f);
            _feverFillRt.offsetMax = new Vector2(-5f, -5f);
            _feverFillImage = feverFillGo.GetComponent<Image>();
            SetSlicedSprite(_feverFillImage, _sprites != null ? _sprites.uiPill : null);
            _feverFillImage.color = AccentAmber;
            _feverFillImage.raycastTarget = false;

            if (_sprites != null && _sprites.iconBolt != null)
            {
                GameObject boltGo = new GameObject("FeverBoltIcon", typeof(RectTransform), typeof(Image));
                boltGo.transform.SetParent(feverBgGo.transform, false);
                RectTransform bRt = boltGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0f, 0.5f);
                bRt.anchorMax = new Vector2(0f, 0.5f);
                bRt.anchoredPosition = new Vector2(28f, 0f);
                bRt.sizeDelta = new Vector2(28f, 28f);
                Image bImg = boltGo.GetComponent<Image>();
                bImg.sprite = _sprites.iconBolt;
                bImg.color = Color.white;
                bImg.preserveAspect = true;
                bImg.raycastTarget = false;
            }

            _feverLabelText = CreateLabel(feverBgGo.transform, "FeverLabel", "FEVER", 26, TextPrimary, _fontBlack);

            // 4-Slot Candy-Crush In-Game Power-Up Dock right above the Fever Bar
            BuildPowerUpDock(_hudRoot.transform);

            // Bottom 3D Candy-Bubble Color Button Deck (sleek compact radius!)
            GameObject barGo = new GameObject("ColorButtonBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            barGo.transform.SetParent(_hudRoot.transform, false);
            _buttonBarContainer = barGo.GetComponent<RectTransform>();
            _buttonBarContainer.anchorMin = new Vector2(0.5f, 0f);
            _buttonBarContainer.anchorMax = new Vector2(0.5f, 0f);
            _buttonBarContainer.pivot = new Vector2(0.5f, 0f);
            _buttonBarContainer.anchoredPosition = new Vector2(0f, 42f);
            _buttonBarContainer.sizeDelta = new Vector2(860f, 162f);

            HorizontalLayoutGroup hlg = barGo.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 28f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            DiscColor[] order = { DiscColor.Red, DiscColor.Blue, DiscColor.Yellow, DiscColor.Green };
            for (int i = 0; i < order.Length; i++)
            {
                DiscColor c = order[i];
                GameObject btnGo = new GameObject($"ColorBtn_{c}", typeof(RectTransform), typeof(ColorArcadeButton));
                btnGo.transform.SetParent(_buttonBarContainer, false);
                btnGo.GetComponent<RectTransform>().sizeDelta = new Vector2(204f, 204f);

                Color capCol = _palette != null ? _palette.GetPrimaryColor(c) : Color.white;
                Color glowCol = _palette != null ? _palette.GetGlowColor(c) : Color.white;

                ColorArcadeButton btn = btnGo.GetComponent<ColorArcadeButton>();
                btn.Setup(c, capCol, glowCol, _sprites, _fontBlack);
                btn.OnPressed += HandleColorBtnPressed;
                _colorButtons.Add(btn);
            }
        }

        private void BuildTitleOverlay()
        {
            _titleOverlay = CreatePanel(_safeRoot, "TitleOverlay", new Color(0.02f, 0.03f, 0.08f, 0.28f));

            // Glowing Title Logo
            GameObject titleGo = new GameObject("TitleLogo", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(_titleOverlay.transform, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 1f);
            tRt.anchorMax = new Vector2(0.5f, 1f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.anchoredPosition = new Vector2(0f, -124f);
            tRt.sizeDelta = new Vector2(900f, 168f);
            Text titleTxt = titleGo.GetComponent<Text>();
            titleTxt.font = _fontBlack;
            titleTxt.text = "STACKPOP";
            titleTxt.fontSize = 114;
            titleTxt.alignment = TextAnchor.MiddleCenter;
            titleTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            titleTxt.verticalOverflow = VerticalWrapMode.Overflow;
            titleTxt.color = TextPrimary;
            Shadow sh = titleGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0.24f, 0.56f, 1.0f, 0.45f);
            sh.effectDistance = new Vector2(0f, -8f);

            // Top-left Pop Coins balance pill
            GameObject coinPill = new GameObject("TitleCoinsPill", typeof(RectTransform), typeof(Image), typeof(Button));
            coinPill.transform.SetParent(_titleOverlay.transform, false);
            RectTransform cpRt = coinPill.GetComponent<RectTransform>();
            cpRt.anchorMin = new Vector2(0f, 1f);
            cpRt.anchorMax = new Vector2(0f, 1f);
            cpRt.pivot = new Vector2(0f, 1f);
            cpRt.anchoredPosition = new Vector2(34f, -44f);
            cpRt.sizeDelta = new Vector2(246f, 76f);
            Image cpImg = coinPill.GetComponent<Image>();
            SetSlicedSprite(cpImg, _sprites != null ? _sprites.glassPillDark : null);
            cpImg.color = Color.white;
            if (_sprites != null && _sprites.iconCoin != null)
            {
                GameObject ci = new GameObject("CoinIc", typeof(RectTransform), typeof(Image));
                ci.transform.SetParent(coinPill.transform, false);
                RectTransform ciRt = ci.GetComponent<RectTransform>();
                ciRt.anchorMin = new Vector2(0f, 0.5f);
                ciRt.anchorMax = new Vector2(0f, 0.5f);
                ciRt.anchoredPosition = new Vector2(36f, 0f);
                ciRt.sizeDelta = new Vector2(36f, 36f);
                Image ciImg = ci.GetComponent<Image>();
                ciImg.sprite = _sprites.iconCoin;
                ciImg.color = AccentAmber;
                ciImg.preserveAspect = true;
            }
            _titleCoinsText = CreateLabel(coinPill.transform, "CoinsVal", "0", 30, AccentAmber, _fontBlack);
            _titleCoinsText.rectTransform.offsetMin = new Vector2(34f, 0f);
            _titleCoinsText.rectTransform.offsetMax = new Vector2(-42f, 0f);

            // Bright Emerald '+' mini-bubble indicating tap-to-open Coins Store!
            GameObject plusGo = new GameObject("PlusOrb", typeof(RectTransform), typeof(Image));
            plusGo.transform.SetParent(coinPill.transform, false);
            RectTransform plRt = plusGo.GetComponent<RectTransform>();
            plRt.anchorMin = new Vector2(1f, 0.5f);
            plRt.anchorMax = new Vector2(1f, 0.5f);
            plRt.pivot = new Vector2(1f, 0.5f);
            plRt.anchoredPosition = new Vector2(-10f, 0f);
            plRt.sizeDelta = new Vector2(44f, 44f);
            Image plImg = plusGo.GetComponent<Image>();
            plImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            plImg.color = AccentEmerald;
            plImg.raycastTarget = false;
            CreateLabel(plusGo.transform, "PlusTxt", "+", 30, Color.white, _fontBlack);

            coinPill.GetComponent<Button>().onClick.AddListener(() => { OnUiClickSound?.Invoke(); _shopModal?.Open(3); });

            // Top-right 3 Crisp Glass Icon Buttons: Shop | Missions & Stats | Settings
            Button shopBtn = CreateGlassIconButton(
                _titleOverlay.transform, "TitleShopBtn",
                _sprites != null ? _sprites.iconShop : null,
                new Vector2(1f, 1f), new Vector2(-234f, -40f),
                86f, AccentAmber);
            shopBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); _shopModal?.Open(); });

            Button statsBtn = CreateGlassIconButton(
                _titleOverlay.transform, "TitleStatsBtn",
                _sprites != null && _sprites.iconBadge != null ? _sprites.iconBadge : (_sprites != null ? _sprites.iconChart : null),
                new Vector2(1f, 1f), new Vector2(-134f, -40f),
                86f, AccentSky);
            statsBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); _statsModal?.Open(0); });

            // Pulsing Red Notification Dot for Claimable Clash Mission Stars
            _titleMissionBadgeObj = new GameObject("MissionNotifDot", typeof(RectTransform), typeof(Image));
            _titleMissionBadgeObj.transform.SetParent(statsBtn.transform, false);
            RectTransform ndRt = _titleMissionBadgeObj.GetComponent<RectTransform>();
            ndRt.anchorMin = new Vector2(1f, 1f);
            ndRt.anchorMax = new Vector2(1f, 1f);
            ndRt.pivot = new Vector2(0.5f, 0.5f);
            ndRt.anchoredPosition = new Vector2(-6f, -6f);
            ndRt.sizeDelta = new Vector2(36f, 36f);
            Image ndImg = _titleMissionBadgeObj.GetComponent<Image>();
            ndImg.sprite = _sprites != null ? _sprites.circle : null;
            ndImg.color = AccentCoral;
            ndImg.raycastTarget = false;
            _titleMissionBadgeText = CreateLabel(_titleMissionBadgeObj.transform, "DotNum", "1", 20, Color.white, _fontBlack);
            _titleMissionBadgeObj.SetActive(false);

            Button settingsBtn = CreateGlassIconButton(
                _titleOverlay.transform, "TitleSettingsBtn",
                _sprites != null ? _sprites.iconGear : null,
                new Vector2(1f, 1f), new Vector2(-34f, -40f),
                86f, TextPrimary);
            settingsBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OpenSettings(GameState.Title); });

            // Dynamic Tier Warning / Stars Pill above primary Level CTA
            GameObject tierPill = new GameObject("TitleTierPill", typeof(RectTransform), typeof(Image));
            tierPill.transform.SetParent(_titleOverlay.transform, false);
            RectTransform tpRt = tierPill.GetComponent<RectTransform>();
            tpRt.anchorMin = new Vector2(0.5f, 0f);
            tpRt.anchorMax = new Vector2(0.5f, 0f);
            tpRt.pivot = new Vector2(0.5f, 0f);
            tpRt.anchoredPosition = new Vector2(0f, 366f);
            tpRt.sizeDelta = new Vector2(450f, 62f);
            _titleTierPillBg = tierPill.GetComponent<Image>();
            SetSlicedSprite(_titleTierPillBg, _sprites != null ? _sprites.glassPillDark : null);
            _titleTierPillBg.color = Color.white;

            GameObject tpRow = new GameObject("TierRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            tpRow.transform.SetParent(tierPill.transform, false);
            StretchFull(tpRow.GetComponent<RectTransform>());
            HorizontalLayoutGroup tpHlg = tpRow.GetComponent<HorizontalLayoutGroup>();
            tpHlg.childAlignment = TextAnchor.MiddleCenter;
            tpHlg.spacing = 12f;
            tpHlg.childControlWidth = true;
            tpHlg.childControlHeight = true;
            tpHlg.childForceExpandWidth = false;
            tpHlg.childForceExpandHeight = false;

            GameObject tpIcGo = new GameObject("TierIcon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            tpIcGo.transform.SetParent(tpRow.transform, false);
            LayoutElement tpLe = tpIcGo.GetComponent<LayoutElement>();
            tpLe.preferredWidth = 30f;
            tpLe.preferredHeight = 30f;
            _titleTierIcon = tpIcGo.GetComponent<Image>();
            _titleTierIcon.sprite = _sprites != null ? _sprites.iconStar : null;
            _titleTierIcon.color = AccentAmber;
            _titleTierIcon.preserveAspect = true;
            _titleTierIcon.raycastTarget = false;

            GameObject tpLblGo = new GameObject("TierLabel", typeof(RectTransform), typeof(Text));
            tpLblGo.transform.SetParent(tpRow.transform, false);
            _titleTierText = tpLblGo.GetComponent<Text>();
            _titleTierText.font = _fontBlack;
            _titleTierText.text = "0 STARS";
            _titleTierText.fontSize = 25;
            _titleTierText.alignment = TextAnchor.MiddleCenter;
            _titleTierText.color = TextPrimary;
            _titleTierText.raycastTarget = false;

            // Primary 3D CTA Row — Campaign LEVEL N (444px) + Upward Snake Map Button (120px) = 580px flush!
            Button playLevelBtn = CreateCtaButton(
                _titleOverlay.transform, "PlayLevelButton", "LEVEL 1",
                _sprites != null ? _sprites.iconPlay : null,
                new Vector2(0.5f, 0f), new Vector2(-68f, 224f),
                new Vector2(444f, 124f), AccentCoral, Color.white, 42);
            _titlePlayLevelBg = playLevelBtn.GetComponent<Image>();
            _titlePlayLevelLabel = playLevelBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            playLevelBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); _boosterModal?.OpenForLevel(SaveManager.CurrentLevel); });

            // Dedicated Snake & Ladder Level Map Button right beside LEVEL N
            GameObject mapBtnGo = new GameObject("TitleMapButton", typeof(RectTransform), typeof(Image), typeof(Button));
            mapBtnGo.transform.SetParent(_titleOverlay.transform, false);
            RectTransform mRt = mapBtnGo.GetComponent<RectTransform>();
            mRt.anchorMin = new Vector2(0.5f, 0f);
            mRt.anchorMax = new Vector2(0.5f, 0f);
            mRt.pivot = new Vector2(0.5f, 0f);
            mRt.anchoredPosition = new Vector2(230f, 224f);
            mRt.sizeDelta = new Vector2(120f, 124f);
            Image mBg = mapBtnGo.GetComponent<Image>();
            SetSlicedSprite(mBg, _sprites != null ? _sprites.glassRowDark : null);
            mBg.color = Color.white;
            if (_sprites != null && _sprites.iconMap != null)
            {
                GameObject mic = new GameObject("MapIc", typeof(RectTransform), typeof(Image));
                mic.transform.SetParent(mapBtnGo.transform, false);
                RectTransform miRt = mic.GetComponent<RectTransform>();
                miRt.anchorMin = new Vector2(0.5f, 0.5f);
                miRt.anchorMax = new Vector2(0.5f, 0.5f);
                miRt.anchoredPosition = new Vector2(0f, 16f);
                miRt.sizeDelta = new Vector2(48f, 48f);
                Image miImg = mic.GetComponent<Image>();
                miImg.sprite = _sprites.iconMap;
                miImg.color = AccentSky;
                miImg.preserveAspect = true;
                miImg.raycastTarget = false;
            }
            Text mapLbl = CreateAnchoredLabel(mapBtnGo.transform, "MapLbl", "MAP", 21, TextPrimary, new Vector2(0f, -94f), _fontBlack);
            mapLbl.rectTransform.sizeDelta = new Vector2(110f, 30f);
            mapBtnGo.GetComponent<Button>().onClick.AddListener(() => { OnUiClickSound?.Invoke(); _levelMapModal?.Open(); });

            // Secondary Dark-Glass Endless (Infinity) Mode Button + Best Score badge
            GameObject endlessGo = new GameObject("EndlessModeButton", typeof(RectTransform), typeof(Image), typeof(Button));
            endlessGo.transform.SetParent(_titleOverlay.transform, false);
            RectTransform eRt = endlessGo.GetComponent<RectTransform>();
            eRt.anchorMin = new Vector2(0.5f, 0f);
            eRt.anchorMax = new Vector2(0.5f, 0f);
            eRt.pivot = new Vector2(0.5f, 0f);
            eRt.anchoredPosition = new Vector2(0f, 102f);
            eRt.sizeDelta = new Vector2(580f, 98f);
            Image eBg = endlessGo.GetComponent<Image>();
            SetSlicedSprite(eBg, _sprites != null ? _sprites.glassRowDark : null);
            eBg.color = Color.white;

            // Left: Infinity icon + ENDLESS
            if (_sprites != null && _sprites.iconInfinity != null)
            {
                GameObject infGo = new GameObject("InfIcon", typeof(RectTransform), typeof(Image));
                infGo.transform.SetParent(endlessGo.transform, false);
                RectTransform iRt = infGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0f, 0.5f);
                iRt.anchorMax = new Vector2(0f, 0.5f);
                iRt.pivot = new Vector2(0f, 0.5f);
                iRt.anchoredPosition = new Vector2(30f, 0f);
                iRt.sizeDelta = new Vector2(44f, 44f);
                Image iImg = infGo.GetComponent<Image>();
                iImg.sprite = _sprites.iconInfinity;
                iImg.color = AccentSky;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            GameObject eLblGo = new GameObject("EndlessLabel", typeof(RectTransform), typeof(Text));
            eLblGo.transform.SetParent(endlessGo.transform, false);
            RectTransform elRt = eLblGo.GetComponent<RectTransform>();
            elRt.anchorMin = new Vector2(0f, 0f);
            elRt.anchorMax = new Vector2(0.62f, 1f);
            elRt.offsetMin = new Vector2(88f, 0f);
            elRt.offsetMax = Vector2.zero;
            Text eTxt = eLblGo.GetComponent<Text>();
            eTxt.font = _fontBlack;
            eTxt.text = "ENDLESS";
            eTxt.fontSize = 32;
            eTxt.alignment = TextAnchor.MiddleLeft;
            eTxt.color = TextPrimary;
            eTxt.raycastTarget = false;

            // Right: Best Score Trophy pill inside Endless button
            GameObject bestPill = new GameObject("BestScorePill", typeof(RectTransform), typeof(Image));
            bestPill.transform.SetParent(endlessGo.transform, false);
            RectTransform bRt = bestPill.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 0.5f);
            bRt.anchorMax = new Vector2(1f, 0.5f);
            bRt.pivot = new Vector2(1f, 0.5f);
            bRt.anchoredPosition = new Vector2(-22f, 0f);
            bRt.sizeDelta = new Vector2(226f, 58f);
            Image bImg = bestPill.GetComponent<Image>();
            SetSlicedSprite(bImg, _sprites != null ? _sprites.glassPillDark : null);
            bImg.color = Color.white;
            bImg.raycastTarget = false;

            if (_sprites != null && _sprites.iconTrophy != null)
            {
                GameObject trGo = new GameObject("TrophyIcon", typeof(RectTransform), typeof(Image));
                trGo.transform.SetParent(bestPill.transform, false);
                RectTransform trRt = trGo.GetComponent<RectTransform>();
                trRt.anchorMin = new Vector2(0f, 0.5f);
                trRt.anchorMax = new Vector2(0f, 0.5f);
                trRt.anchoredPosition = new Vector2(28f, 0f);
                trRt.sizeDelta = new Vector2(26f, 26f);
                Image trImg = trGo.GetComponent<Image>();
                trImg.sprite = _sprites.iconTrophy;
                trImg.color = AccentAmber;
                trImg.preserveAspect = true;
                trImg.raycastTarget = false;
            }

            _titleBestText = CreateLabel(bestPill.transform, "BestText", "0", 25, AccentAmber, _fontBlack);
            _titleBestText.rectTransform.offsetMin = new Vector2(28f, 0f);

            endlessGo.GetComponent<Button>().onClick.AddListener(() => { OnUiClickSound?.Invoke(); _boosterModal?.OpenForEndless(); });
        }

        private void BuildPauseOverlay()
        {
            _pauseOverlay = CreatePanel(_safeRoot, "PauseOverlay", ScrimDark);
            _pauseCardRt = CreateDarkGlassCard(_pauseOverlay.transform, "PauseCard", new Vector2(760f, 740f));
            RectTransform card = _pauseCardRt;

            BuildModalHeader(card, "Paused", _sprites != null ? _sprites.iconPause : null, AccentSky, () =>
            {
                OnUiClickSound?.Invoke();
                OnResumeRequested?.Invoke();
            });

            Button resumeBtn = CreateCtaButton(card, "ResumeBtn", "RESUME", _sprites != null ? _sprites.iconPlay : null,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 118f), new Vector2(580f, 108f), AccentEmerald, Color.white, 38);
            resumeBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); BeginResumeCountdown(); });

            Button restartBtn = CreateCtaButton(card, "RestartBtn", "RESTART", _sprites != null ? _sprites.iconRestart : null,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(580f, 100f), AccentIndigo, Color.white, 34);
            restartBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnRestartRequested?.Invoke(); });

            Button settingsBtn = CreateSecondaryGlassButton(card, "SettingsBtn", "Settings", _sprites != null ? _sprites.iconGear : null,
                AccentViolet, new Vector2(0f, -130f), new Vector2(580f, 94f));
            settingsBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OpenSettings(GameState.Paused); });

            Button titleBtn = CreateSecondaryGlassButton(card, "TitleBtn", "Main Menu", _sprites != null ? _sprites.iconHome : null,
                TextMuted, new Vector2(0f, -244f), new Vector2(580f, 90f));
            titleBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnTitleRequested?.Invoke(); });

            _pauseOverlay.SetActive(false);
        }

        private void BuildSettingsOverlay()
        {
            _settingsOverlay = CreatePanel(_safeRoot, "SettingsOverlay", ScrimDark);
            _settingsCardRt = CreateDarkGlassCard(_settingsOverlay.transform, "SettingsCard", new Vector2(880f, 1170f));
            RectTransform card = _settingsCardRt;

            BuildModalHeader(card, "Settings", _sprites != null ? _sprites.iconGear : null, AccentIndigo, CloseSettings);

            _sfxSwitch = CreateToggleRow(card, "SfxRow", "Sound FX", "Pop chimes & impact audio",
                _sprites != null ? _sprites.iconSound : null, AccentSky,
                SaveManager.SfxEnabled, new Vector2(0f, 336f), val =>
                {
                    SaveManager.SfxEnabled = val;
                    OnUiClickSound?.Invoke();
                });

            _musicSwitch = CreateToggleRow(card, "MusicRow", "Music", "Ambient arcade synth loop",
                _sprites != null ? _sprites.iconMusic : null, AccentViolet,
                SaveManager.MusicEnabled, new Vector2(0f, 202f), val =>
                {
                    SaveManager.MusicEnabled = val;
                    OnUiClickSound?.Invoke();
                    GameManager.Instance?.NotifySettingsChanged();
                });

            _hapticsSwitch = CreateToggleRow(card, "HapticsRow", "Vibration", "Tactile haptic feedback",
                _sprites != null ? _sprites.iconVibrate : null, AccentAmber,
                SaveManager.HapticsEnabled, new Vector2(0f, 68f), val =>
                {
                    SaveManager.HapticsEnabled = val;
                    OnUiClickSound?.Invoke();
                    if (val) HapticsManager.LightPop();
                });

            _colorblindSwitch = CreateToggleRow(card, "SymbolsRow", "Color Symbols", "Show ● ▲ ★ ■ accessibility marks",
                _sprites != null ? _sprites.iconShapes : null, AccentCoral,
                SaveManager.ColorblindSymbols, new Vector2(0f, -66f), val =>
                {
                    SaveManager.ColorblindSymbols = val;
                    OnUiClickSound?.Invoke();
                    for (int i = 0; i < _colorButtons.Count; i++) _colorButtons[i].RefreshColorblindSymbol();
                    GameManager.Instance?.NotifySettingsChanged();
                });

            // Controls Mode Dark Glass Row with Lightning Badge + Mode Pill
            BuildControlModeRow(card, new Vector2(0f, -200f));

            // Restore Google Play Purchases Button (Required by Store Guidelines)
            Button restoreBtn = CreateSecondaryGlassButton(card, "RestorePurchasesBtn", "Restore Purchases",
                _sprites != null ? _sprites.iconShop : null, AccentAmber, new Vector2(0f, -326f), new Vector2(540f, 82f));
            _settingsRestoreBtnText = restoreBtn.transform.Find("Content/Lbl")?.GetComponent<Text>();
            restoreBtn.onClick.AddListener(() =>
            {
                OnUiClickSound?.Invoke();
                IapManager.Instance?.RestorePurchases((_, msg) =>
                {
                    if (_settingsRestoreBtnText != null) _settingsRestoreBtnText.text = msg;
                });
            });

            Button closeBtn = CreateCtaButton(card, "CloseSettingsBtn", "DONE", null,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -456f),
                new Vector2(440f, 102f), AccentIndigo, Color.white, 36);
            closeBtn.onClick.AddListener(CloseSettings);

            RefreshSettingsLabels();
            _settingsOverlay.SetActive(false);
        }

        private void BuildControlModeRow(Transform parent, Vector2 centerPos)
        {
            GameObject rowGo = new GameObject("ControlsRow", typeof(RectTransform), typeof(Image), typeof(Button));
            rowGo.transform.SetParent(parent, false);
            RectTransform rt = rowGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = centerPos;
            rt.sizeDelta = new Vector2(760f, 114f);

            Image rowBg = rowGo.GetComponent<Image>();
            SetSlicedSprite(rowBg, _sprites != null ? _sprites.glassRowDark : null);
            rowBg.color = Color.white;

            // Left bolt icon badge
            GameObject badgeGo = new GameObject("IconBadge", typeof(RectTransform), typeof(Image));
            badgeGo.transform.SetParent(rowGo.transform, false);
            RectTransform bRt = badgeGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0.5f);
            bRt.anchorMax = new Vector2(0f, 0.5f);
            bRt.pivot = new Vector2(0f, 0.5f);
            bRt.anchoredPosition = new Vector2(24f, 0f);
            bRt.sizeDelta = new Vector2(68f, 68f);
            Image bImg = badgeGo.GetComponent<Image>();
            bImg.sprite = _sprites != null ? _sprites.glassIconBox : null;
            bImg.color = new Color(AccentEmerald.r, AccentEmerald.g, AccentEmerald.b, 0.22f);
            bImg.raycastTarget = false;

            if (_sprites != null && _sprites.iconBolt != null)
            {
                GameObject icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(badgeGo.transform, false);
                RectTransform iRt = icGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(38f, 38f);
                Image iImg = icGo.GetComponent<Image>();
                iImg.sprite = _sprites.iconBolt;
                iImg.color = AccentEmerald;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            // Title & subtitle
            GameObject tGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            tGo.transform.SetParent(rowGo.transform, false);
            RectTransform tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0.5f);
            tRt.anchorMax = new Vector2(0.66f, 1f);
            tRt.offsetMin = new Vector2(110f, -2f);
            tRt.offsetMax = new Vector2(0f, -12f);
            Text tTxt = tGo.GetComponent<Text>();
            tTxt.font = _fontBold;
            tTxt.text = "Fire Mode";
            tTxt.fontSize = 31;
            tTxt.alignment = TextAnchor.LowerLeft;
            tTxt.color = TextPrimary;
            tTxt.raycastTarget = false;

            GameObject sGo = new GameObject("Subtitle", typeof(RectTransform), typeof(Text));
            sGo.transform.SetParent(rowGo.transform, false);
            RectTransform sRt = sGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0f);
            sRt.anchorMax = new Vector2(0.66f, 0.5f);
            sRt.offsetMin = new Vector2(110f, 12f);
            sRt.offsetMax = new Vector2(0f, 2f);
            _controlModeSubText = sGo.GetComponent<Text>();
            _controlModeSubText.font = _fontMedium;
            _controlModeSubText.fontSize = 22;
            _controlModeSubText.alignment = TextAnchor.UpperLeft;
            _controlModeSubText.color = TextMuted;
            _controlModeSubText.raycastTarget = false;

            // Right mode badge pill
            GameObject pillGo = new GameObject("ModePill", typeof(RectTransform), typeof(Image));
            pillGo.transform.SetParent(rowGo.transform, false);
            RectTransform pRt = pillGo.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-24f, 0f);
            pRt.sizeDelta = new Vector2(196f, 56f);
            _controlModeBadgeBg = pillGo.GetComponent<Image>();
            SetSlicedSprite(_controlModeBadgeBg, _sprites != null ? _sprites.uiPill : null);
            _controlModeBadgeBg.raycastTarget = false;
            _controlModeBadgeText = CreateLabel(pillGo.transform, "ModeText", "FAST-FIRE", 23, Color.white, _fontBlack);

            rowGo.GetComponent<Button>().onClick.AddListener(() =>
            {
                SaveManager.ControlMode = SaveManager.ControlMode == FireControlMode.HybridFastFire
                    ? FireControlMode.SelectThenTap
                    : FireControlMode.HybridFastFire;
                OnUiClickSound?.Invoke();
                RefreshSettingsLabels();
            });
        }

        private void CloseSettings()
        {
            OnUiClickSound?.Invoke();
            _settingsOverlay.SetActive(false);
            if (_stateBeforeSettings == GameState.Paused)
            {
                _pauseOverlay.SetActive(true);
                TriggerCardPopIn(_pauseCardRt);
            }
        }

        private void BuildGameOverOverlay()
        {
            _gameOverOverlay = CreatePanel(_safeRoot, "GameOverOverlay", ScrimDark);
            _gameOverCardRt = CreateDarkGlassCard(_gameOverOverlay.transform, "GameOverCard", new Vector2(820f, 920f));
            RectTransform card = _gameOverCardRt;

            _goTitleText = CreateAnchoredLabel(card, "GoTitle", "TOWER BREACHED", 46, AccentCoral, new Vector2(0f, -68f), _fontBlack);
            _goScoreText = CreateAnchoredLabel(card, "GoScore", "0", 112, TextPrimary, new Vector2(0f, -184f), _fontBlack);

            _goNewBestBadge = new GameObject("NewBestBadge", typeof(RectTransform), typeof(Image));
            _goNewBestBadge.transform.SetParent(card, false);
            RectTransform nbRt = _goNewBestBadge.GetComponent<RectTransform>();
            nbRt.anchorMin = new Vector2(0.5f, 1f);
            nbRt.anchorMax = new Vector2(0.5f, 1f);
            nbRt.anchoredPosition = new Vector2(0f, -284f);
            nbRt.sizeDelta = new Vector2(270f, 54f);
            Image nbImg = _goNewBestBadge.GetComponent<Image>();
            SetSlicedSprite(nbImg, _sprites != null ? _sprites.uiPill : null);
            nbImg.color = AccentAmber;
            CreateLabel(_goNewBestBadge.transform, "NewBestLabel", "NEW RECORD!", 26, new Color(0.06f, 0.08f, 0.14f, 1f), _fontBlack);

            _goBestText = CreateAnchoredLabel(card, "GoBest", "BEST  0", 30, TextMuted, new Vector2(0f, -346f), _fontBold);
            _goCoinsEarnedText = CreateAnchoredLabel(card, "GoCoins", "+0 COINS  •  100% ACC", 26, AccentAmber, new Vector2(0f, -390f), _fontBlack);

            // 3 Tailwind Stat Cards Row (WAVE/LEVEL | MAX COMBO | TOWERS)
            GameObject statsRow = new GameObject("StatsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            statsRow.transform.SetParent(card, false);
            RectTransform srRt = statsRow.GetComponent<RectTransform>();
            srRt.anchorMin = new Vector2(0.5f, 1f);
            srRt.anchorMax = new Vector2(0.5f, 1f);
            srRt.anchoredPosition = new Vector2(0f, -505f);
            srRt.sizeDelta = new Vector2(700f, 134f);
            HorizontalLayoutGroup shlg = statsRow.GetComponent<HorizontalLayoutGroup>();
            shlg.spacing = 20f;
            shlg.childControlWidth = true;
            shlg.childControlHeight = true;
            shlg.childForceExpandWidth = true;
            shlg.childForceExpandHeight = true;

            _goWaveStatText = CreateStatTile(statsRow.transform, "WAVE", "1", AccentSky, out _goWaveStatLabel);
            _goComboStatText = CreateStatTile(statsRow.transform, "MAX COMBO", "x1", AccentAmber, out _);
            _goTowersStatText = CreateStatTile(statsRow.transform, "TOWERS", "0", AccentEmerald, out _);

            Button replayBtn = CreateCtaButton(card, "PlayAgainBtn", "PLAY AGAIN", _sprites != null ? _sprites.iconRestart : null,
                new Vector2(0.5f, 0f), new Vector2(0f, 200f), new Vector2(560f, 118f), AccentCoral, Color.white, 40);
            _goReplayBtnLabel = replayBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            replayBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnRestartRequested?.Invoke(); });

            Button menuBtn = CreateSecondaryGlassButton(card, "GoMenuBtn", "Main Menu", _sprites != null ? _sprites.iconHome : null,
                TextMuted, new Vector2(0f, -385f), new Vector2(400f, 84f));
            menuBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnTitleRequested?.Invoke(); });

            _gameOverOverlay.SetActive(false);
        }

        private void BuildLevelCompleteOverlay()
        {
            _levelCompleteOverlay = CreatePanel(_safeRoot, "LevelCompleteOverlay", ScrimDark);
            _levelCompleteCardRt = CreateDarkGlassCard(_levelCompleteOverlay.transform, "LevelCompleteCard", new Vector2(840f, 1110f));
            RectTransform card = _levelCompleteCardRt;

            // Top Tier Badge Pill
            GameObject tierBadge = new GameObject("LcTierBadge", typeof(RectTransform), typeof(Image));
            tierBadge.transform.SetParent(card, false);
            RectTransform tbRt = tierBadge.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0.5f, 1f);
            tbRt.anchorMax = new Vector2(0.5f, 1f);
            tbRt.anchoredPosition = new Vector2(0f, -66f);
            tbRt.sizeDelta = new Vector2(420f, 54f);
            _lcTierBadgeBg = tierBadge.GetComponent<Image>();
            SetSlicedSprite(_lcTierBadgeBg, _sprites != null ? _sprites.uiPill : null);
            _lcTierBadgeBg.color = AccentEmerald;
            _lcTierBadgeText = CreateLabel(tierBadge.transform, "TierBadgeLbl", "LEVEL CLEARED", 24, Color.white, _fontBlack);

            _lcTitleText = CreateAnchoredLabel(card, "LcTitle", "LEVEL 1 COMPLETE!", 46, TextPrimary, new Vector2(0f, -142f), _fontBlack);

            // 3 GIANT 3D Puffed Bubbly Stars Row (Candy-Crush curved victory arc!)
            GameObject starsRow = new GameObject("StarsRow", typeof(RectTransform));
            starsRow.transform.SetParent(card, false);
            RectTransform stRt = starsRow.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0.5f, 1f);
            stRt.anchorMax = new Vector2(0.5f, 1f);
            stRt.anchoredPosition = new Vector2(0f, -250f);
            stRt.sizeDelta = new Vector2(460f, 156f);

            _lcStarImages.Clear();
            Vector2[] lcStarPos = { new Vector2(-132f, -10f), new Vector2(0f, 14f), new Vector2(132f, -10f) };
            float[] lcStarSz = { 118f, 146f, 118f };
            float[] lcStarRot = { 12f, 0f, -12f };
            for (int i = 0; i < 3; i++)
            {
                GameObject sGo = new GameObject($"VictoryStar_{i}", typeof(RectTransform), typeof(Image));
                sGo.transform.SetParent(starsRow.transform, false);
                RectTransform vsRt = sGo.GetComponent<RectTransform>();
                vsRt.anchorMin = new Vector2(0.5f, 0.5f);
                vsRt.anchorMax = new Vector2(0.5f, 0.5f);
                vsRt.anchoredPosition = lcStarPos[i];
                vsRt.sizeDelta = new Vector2(lcStarSz[i], lcStarSz[i]);
                vsRt.localRotation = Quaternion.Euler(0f, 0f, lcStarRot[i]);
                Image sImg = sGo.GetComponent<Image>();
                sImg.sprite = (_sprites != null && _sprites.star3D != null) ? _sprites.star3D : (_sprites != null ? _sprites.iconStar : null);
                sImg.color = Color.white;
                sImg.preserveAspect = true;
                sImg.raycastTarget = false;
                _lcStarImages.Add(sImg);
            }

            _lcScoreText = CreateAnchoredLabel(card, "LcScore", "0", 84, TextPrimary, new Vector2(0f, -378f), _fontBlack);
            _lcCoinsText = CreateAnchoredLabel(card, "LcCoins", "+10 COINS   •   100% ACC", 26, AccentAmber, new Vector2(0f, -448f), _fontBlack);
            _lcDropsText = CreateAnchoredLabel(card, "LcDrops", "+1 POWER-UP DROP!", 23, AccentSky, new Vector2(0f, -486f), _fontBlack);

            // 3 Tailwind Stat Cards (CLEAR BONUS | MAX COMBO | TOWERS)
            GameObject statsRow = new GameObject("LcStatsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            statsRow.transform.SetParent(card, false);
            RectTransform srRt = statsRow.GetComponent<RectTransform>();
            srRt.anchorMin = new Vector2(0.5f, 1f);
            srRt.anchorMax = new Vector2(0.5f, 1f);
            srRt.anchoredPosition = new Vector2(0f, -586f);
            srRt.sizeDelta = new Vector2(720f, 130f);
            HorizontalLayoutGroup shlg = statsRow.GetComponent<HorizontalLayoutGroup>();
            shlg.spacing = 20f;
            shlg.childControlWidth = true;
            shlg.childControlHeight = true;
            shlg.childForceExpandWidth = true;
            shlg.childForceExpandHeight = true;

            _lcBonusStatText = CreateStatTile(statsRow.transform, "COINS", "+8", AccentAmber, out _);
            _lcComboStatText = CreateStatTile(statsRow.transform, "MAX COMBO", "x1", AccentSky, out _);
            _lcTowersStatText = CreateStatTile(statsRow.transform, "TOWERS", "5", AccentEmerald, out _);

            // Optional Rewarded Ad 2x Coins Multiplier Button!
            _lcDoubleCoinsBtn = CreateCtaButton(card, "DoubleCoinsAdBtn", "2x COINS  •  WATCH AD",
                _sprites != null ? (_sprites.iconVideoAd ?? _sprites.iconCoin) : null,
                new Vector2(0.5f, 0f), new Vector2(0f, 268f), new Vector2(580f, 96f), AccentSky, Color.white, 32);
            _lcDoubleCoinsBg = _lcDoubleCoinsBtn.GetComponent<Image>();
            _lcDoubleCoinsLabel = _lcDoubleCoinsBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            _lcDoubleCoinsBtn.onClick.AddListener(HandleDoubleLevelCoinsAdClicked);

            Button nextBtn = CreateCtaButton(card, "NextLevelBtn", "NEXT • LVL 2", _sprites != null ? _sprites.iconPlay : null,
                new Vector2(0.5f, 0f), new Vector2(0f, 144f), new Vector2(580f, 108f), AccentEmerald, Color.white, 38);
            _lcNextBtnLabel = nextBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            nextBtn.onClick.AddListener(() =>
            {
                OnUiClickSound?.Invoke();
                int nextLvl = SaveManager.CurrentLevel;
                if (AdManager.Instance != null)
                    AdManager.Instance.NotifyRunEndedForPacing(nextLvl, () => _boosterModal?.OpenForLevel(nextLvl));
                else
                    _boosterModal?.OpenForLevel(nextLvl);
            });

            Button menuBtn = CreateSecondaryGlassButton(card, "LcMenuBtn", "Main Menu", _sprites != null ? _sprites.iconHome : null,
                TextMuted, new Vector2(0f, -478f), new Vector2(400f, 78f));
            menuBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnTitleRequested?.Invoke(); });

            _levelCompleteOverlay.SetActive(false);
        }

        private void BuildPowerUpDock(Transform hudParent)
        {
            // Horizontal 4-Bubble Candy-Crush Power-Up Dock right above the Fever Bar
            GameObject dock = new GameObject("PowerUpDock", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            dock.transform.SetParent(hudParent, false);
            RectTransform rt = dock.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 280f);
            rt.sizeDelta = new Vector2(540f, 114f);

            HorizontalLayoutGroup hlg = dock.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 30f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            Color[] tints = { AccentSky, AccentCoral, AccentOrange, AccentViolet };
            _powerUpSlots.Clear();

            for (int i = 0; i < 4; i++)
            {
                PowerUpType pu = (PowerUpType)i;
                Color tint = tints[i];

                GameObject slot = new GameObject($"PowerUp_{pu}", typeof(RectTransform), typeof(Button));
                slot.transform.SetParent(dock.transform, false);
                slot.GetComponent<RectTransform>().sizeDelta = new Vector2(96f, 112f);

                // Glossy 3D Candy Bubble Sphere
                GameObject orbGo = new GameObject("BubbleOrb", typeof(RectTransform), typeof(Image));
                orbGo.transform.SetParent(slot.transform, false);
                RectTransform oRt = orbGo.GetComponent<RectTransform>();
                oRt.anchorMin = new Vector2(0.5f, 1f);
                oRt.anchorMax = new Vector2(0.5f, 1f);
                oRt.pivot = new Vector2(0.5f, 1f);
                oRt.anchoredPosition = Vector2.zero;
                oRt.sizeDelta = new Vector2(88f, 88f);
                Image bg = orbGo.GetComponent<Image>();
                bg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
                bg.color = tint;
                bg.preserveAspect = true;

                // Crisp white vector icon centered inside the glossy bubble
                GameObject icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(orbGo.transform, false);
                RectTransform iRt = icGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 2f);
                iRt.sizeDelta = new Vector2(42f, 42f);
                Image icImg = icGo.GetComponent<Image>();
                icImg.sprite = _sprites != null ? _sprites.GetPowerUpIcon(pu) : null;
                icImg.color = Color.white;
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;

                // Floating count / coin-buy pill tucked cleanly at top-right of the bubble (zero overlap with label)
                GameObject badgeGo = new GameObject("CountBadge", typeof(RectTransform), typeof(Image));
                badgeGo.transform.SetParent(orbGo.transform, false);
                RectTransform bRt = badgeGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(1f, 1f);
                bRt.anchorMax = new Vector2(1f, 1f);
                bRt.pivot = new Vector2(0.72f, 0.72f);
                bRt.anchoredPosition = new Vector2(8f, 4f);
                bRt.sizeDelta = new Vector2(72f, 32f);
                Image bBg = badgeGo.GetComponent<Image>();
                SetSlicedSprite(bBg, _sprites != null ? _sprites.uiPill : null);
                bBg.color = AccentEmerald;
                bBg.raycastTarget = false;
                Text bTxt = CreateLabel(badgeGo.transform, "Cnt", "x1", 20, Color.white, _fontBlack);

                // Clean short label underneath the bubble
                GameObject lblGo = new GameObject("Lbl", typeof(RectTransform), typeof(Text));
                lblGo.transform.SetParent(slot.transform, false);
                RectTransform lRt = lblGo.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0f, 0f);
                lRt.anchorMax = new Vector2(1f, 0f);
                lRt.pivot = new Vector2(0.5f, 0f);
                lRt.anchoredPosition = new Vector2(0f, -2f);
                lRt.sizeDelta = new Vector2(0f, 26f);
                Text lt = lblGo.GetComponent<Text>();
                lt.font = _fontBlack;
                lt.text = EconomyCatalog.GetPowerUpShortName(pu);
                lt.fontSize = 19;
                lt.alignment = TextAnchor.MiddleCenter;
                lt.color = TextPrimary;
                lt.raycastTarget = false;

                _powerUpSlots.Add((pu, bg, icImg, bBg, bTxt));

                PowerUpType captured = pu;
                slot.GetComponent<Button>().onClick.AddListener(() =>
                {
                    OnUiClickSound?.Invoke();
                    OnPowerUpTapped?.Invoke(captured);
                });
            }
        }

        private void BuildReviveOverlay()
        {
            // Visual, game-first Second Chance popup — big glowing 3D Bubble, Free Ad Revive + Coin Revive, crisp × close!
            _reviveOverlay = CreatePanel(_safeRoot, "ReviveOverlay", ScrimDark);
            _reviveCardRt = CreateDarkGlassCard(_reviveOverlay.transform, "ReviveCard", new Vector2(780f, 820f));
            RectTransform card = _reviveCardRt;

            // Soft emerald celebration glow behind Shield Bubble
            GameObject glow = new GameObject("RevGlow", typeof(RectTransform), typeof(Image));
            glow.transform.SetParent(card, false);
            RectTransform gRt = glow.GetComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0.5f, 1f);
            gRt.anchorMax = new Vector2(0.5f, 1f);
            gRt.anchoredPosition = new Vector2(0f, -142f);
            gRt.sizeDelta = new Vector2(320f, 320f);
            Image gImg = glow.GetComponent<Image>();
            gImg.sprite = _sprites != null ? _sprites.softGlow : null;
            gImg.color = new Color(AccentEmerald.r, AccentEmerald.g, AccentEmerald.b, 0.45f);
            gImg.raycastTarget = false;

            // Top-right glossy × close bubble (skips cleanly to Game Over)
            Button closeBtn = CreateGlassIconButton(card, "ReviveCloseBtn",
                _sprites != null ? _sprites.iconClose : null,
                new Vector2(1f, 1f), new Vector2(-34f, -34f), 72f, Color.white);
            closeBtn.GetComponent<Image>().color = AccentCoral;
            closeBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnReviveDeclinedRequested?.Invoke(); });

            // Big glossy 3D Emerald Shield-Heart Bubble
            GameObject icBox = new GameObject("ReviveBubble", typeof(RectTransform), typeof(Image));
            icBox.transform.SetParent(card, false);
            RectTransform ibRt = icBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0.5f, 1f);
            ibRt.anchorMax = new Vector2(0.5f, 1f);
            ibRt.anchoredPosition = new Vector2(0f, -138f);
            ibRt.sizeDelta = new Vector2(156f, 156f);
            Image ibImg = icBox.GetComponent<Image>();
            ibImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            ibImg.color = AccentEmerald;

            Sprite shSp = (_sprites != null && _sprites.iconShield != null) ? _sprites.iconShield : (_sprites != null ? _sprites.heartFull : null);
            if (shSp != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(icBox.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(78f, 78f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = shSp;
                ii.color = Color.white;
                ii.preserveAspect = true;
            }

            CreateAnchoredLabel(card, "RevTitle", "CONTINUE?", 54, TextPrimary, new Vector2(0f, -264f), _fontBlack);

            // Compact visual 2-pill info row: [♥ 3/3]  [🪙 1,601]
            GameObject infoRow = new GameObject("RevInfoRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            infoRow.transform.SetParent(card, false);
            RectTransform irRt = infoRow.GetComponent<RectTransform>();
            irRt.anchorMin = new Vector2(0.5f, 1f);
            irRt.anchorMax = new Vector2(0.5f, 1f);
            irRt.anchoredPosition = new Vector2(0f, -352f);
            irRt.sizeDelta = new Vector2(520f, 64f);
            HorizontalLayoutGroup irHlg = infoRow.GetComponent<HorizontalLayoutGroup>();
            irHlg.childAlignment = TextAnchor.MiddleCenter;
            irHlg.spacing = 24f;
            irHlg.childControlWidth = true;
            irHlg.childControlHeight = true;
            irHlg.childForceExpandWidth = true;
            irHlg.childForceExpandHeight = true;

            GameObject leftPill = new GameObject("LeftPill", typeof(RectTransform), typeof(Image));
            leftPill.transform.SetParent(infoRow.transform, false);
            SetSlicedSprite(leftPill.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);
            _reviveRemainingText = CreateLabel(leftPill.transform, "Rem", "3 / 3 LEFT", 26, AccentSky, _fontBlack);

            GameObject rightPill = new GameObject("RightPill", typeof(RectTransform), typeof(Image));
            rightPill.transform.SetParent(infoRow.transform, false);
            SetSlicedSprite(rightPill.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);
            _reviveCoinsText = CreateLabel(rightPill.transform, "Coins", "0 COINS", 26, AccentAmber, _fontBlack);

            // 1. FREE REWARDED AD REVIVE (1x per run!)
            _reviveAdBtn = CreateCtaButton(card, "ReviveFreeAdBtn", "FREE REVIVE  •  WATCH AD",
                _sprites != null ? (_sprites.iconVideoAd ?? _sprites.iconPlay) : null,
                new Vector2(0.5f, 0f), new Vector2(0f, 266f), new Vector2(580f, 108f), AccentSky, Color.white, 34);
            _reviveAdBtnBg = _reviveAdBtn.GetComponent<Image>();
            _reviveAdBtnLabel = _reviveAdBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            _reviveAdBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnFreeAdReviveRequested?.Invoke(); });

            // 2. COIN REVIVE (750 -> 1,000 -> 1,200)
            _reviveBuyBtn = CreateCtaButton(card, "ReviveBuyBtn", "REVIVE  •  750",
                _sprites != null ? _sprites.iconCoin : null,
                new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(580f, 108f), AccentEmerald, Color.white, 36);
            _reviveBuyBtnBg = _reviveBuyBtn.GetComponent<Image>();
            _reviveBuyBtnLabel = _reviveBuyBtn.transform.Find("Content/Label")?.GetComponent<Text>();
            _reviveBuyBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnReviveAcceptedRequested?.Invoke(); });

            Button skipBtn = CreateSecondaryGlassButton(card, "ReviveSkipBtn", "SKIP",
                null, TextMuted, new Vector2(0f, -338f), new Vector2(260f, 74f));
            skipBtn.onClick.AddListener(() => { OnUiClickSound?.Invoke(); OnReviveDeclinedRequested?.Invoke(); });

            _reviveOverlay.SetActive(false);
        }

        private void BuildResumeCountdownOverlay()
        {
            _countdownOverlay = CreatePanel(_safeRoot, "ResumeCountdownOverlay", new Color(0.015f, 0.024f, 0.065f, 0.42f));
            _countdownText = CreateLabel(_countdownOverlay.transform, "CountdownNum", "3", 190, TextPrimary, _fontBlack);
            Shadow sh = _countdownText.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.24f, 0.56f, 1.0f, 0.55f);
            sh.effectDistance = new Vector2(0f, -10f);
            _countdownOverlay.SetActive(false);
        }

        private void BeginResumeCountdown()
        {
            _pauseOverlay?.SetActive(false);
            _countdownOverlay?.SetActive(true);
            _isCountingDownResume = true;
            _countdownTimer = 1.26f; // 3 crisp beats x 0.42s
            if (_countdownText != null) _countdownText.text = "3";
        }

        private Text CreateStatTile(Transform parent, string label, string value, Color accent, out Text labelTxt)
        {
            GameObject tile = new GameObject($"Stat_{label}", typeof(RectTransform), typeof(Image));
            tile.transform.SetParent(parent, false);
            Image bg = tile.GetComponent<Image>();
            SetSlicedSprite(bg, _sprites != null ? _sprites.glassRowDark : null);
            bg.color = Color.white;

            Text valTxt = CreateAnchoredLabel(tile.transform, "Val", value, 50, accent, new Vector2(0f, -48f), _fontBlack);
            labelTxt = CreateAnchoredLabel(tile.transform, "Lbl", label, 23, TextMuted, new Vector2(0f, -104f), _fontBlack);
            return valTxt;
        }

        private void BuildModalHeader(Transform card, string title, Sprite icon, Color iconColor, Action onClose)
        {
            // Left squircle icon + title
            GameObject badge = new GameObject("HeaderIconBadge", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(card, false);
            RectTransform bRt = badge.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(0f, 1f);
            bRt.pivot = new Vector2(0f, 1f);
            bRt.anchoredPosition = new Vector2(54f, -46f);
            bRt.sizeDelta = new Vector2(72f, 72f);
            Image bImg = badge.GetComponent<Image>();
            bImg.sprite = _sprites != null ? _sprites.glassIconBox : null;
            bImg.color = new Color(iconColor.r, iconColor.g, iconColor.b, 0.22f);

            if (icon != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(badge.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(40f, 40f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = icon;
                iImg.color = iconColor;
                iImg.preserveAspect = true;
            }

            GameObject titleGo = new GameObject("HeaderTitle", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(card, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(0.8f, 1f);
            tRt.pivot = new Vector2(0f, 1f);
            tRt.anchoredPosition = new Vector2(146f, -48f);
            tRt.sizeDelta = new Vector2(0f, 68f);
            Text txt = titleGo.GetComponent<Text>();
            txt.font = _fontBlack;
            txt.text = title;
            txt.fontSize = 48;
            txt.alignment = TextAnchor.MiddleLeft;
            txt.color = TextPrimary;

            // Top-right crisp × close button
            Button closeBtn = CreateGlassIconButton(card, "HeaderCloseBtn",
                _sprites != null ? _sprites.iconClose : null,
                new Vector2(1f, 1f), new Vector2(-46f, -46f), 72f, TextMuted);
            closeBtn.onClick.AddListener(() => onClose?.Invoke());

            // Subtle hairline divider below header
            GameObject div = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            div.transform.SetParent(card, false);
            RectTransform dRt = div.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0f, 1f);
            dRt.anchorMax = new Vector2(1f, 1f);
            dRt.pivot = new Vector2(0.5f, 1f);
            dRt.anchoredPosition = new Vector2(0f, -142f);
            dRt.offsetMin = new Vector2(48f, -144f);
            dRt.offsetMax = new Vector2(-48f, -142f);
            div.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.08f);
        }

        private SettingsToggleSwitch CreateToggleRow(
            Transform parent, string name, string title, string subtitle,
            Sprite icon, Color accent, bool initial, Vector2 centerPos, Action<bool> onChanged)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(SettingsToggleSwitch));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = centerPos;
            rt.sizeDelta = new Vector2(760f, 114f);
            SettingsToggleSwitch sw = go.GetComponent<SettingsToggleSwitch>();
            sw.Build(title, subtitle, icon, accent, initial, _sprites, _fontBold, _fontMedium, onChanged);
            return sw;
        }

        private void OpenSettings(GameState returnState)
        {
            _stateBeforeSettings = returnState;
            RefreshSettingsLabels();
            if (returnState == GameState.Paused) _pauseOverlay.SetActive(false);
            _settingsOverlay.SetActive(true);
            TriggerCardPopIn(_settingsCardRt);
        }

        private void TriggerCardPopIn(RectTransform cardRt)
        {
            if (cardRt == null) return;
            _animatingCardRt = cardRt;
            _activeCardPopT = 0f;
            cardRt.localScale = Vector3.one * 0.88f;
        }

        private void RefreshSettingsLabels()
        {
            _sfxSwitch?.SetValueSilently(SaveManager.SfxEnabled);
            _musicSwitch?.SetValueSilently(SaveManager.MusicEnabled);
            _hapticsSwitch?.SetValueSilently(SaveManager.HapticsEnabled);
            _colorblindSwitch?.SetValueSilently(SaveManager.ColorblindSymbols);

            bool fastFire = SaveManager.ControlMode == FireControlMode.HybridFastFire;
            if (_controlModeBadgeText != null)
                _controlModeBadgeText.text = fastFire ? "FAST-FIRE" : "SELECT+TAP";
            if (_controlModeBadgeBg != null)
                _controlModeBadgeBg.color = fastFire ? AccentIndigo : new Color(0.28f, 0.34f, 0.44f, 1f);
            if (_controlModeSubText != null)
                _controlModeSubText.text = fastFire ? "Tap color button to shoot instantly" : "Pick color first, then tap a stack";
        }

        private void HandleColorBtnPressed(DiscColor color)
        {
            OnColorButtonTapped?.Invoke(color);
        }

        public void ApplyGameState(GameState state)
        {
            _settingsOverlay?.SetActive(false);
            _titleOverlay?.SetActive(state == GameState.Title);
            _hudRoot?.SetActive(state == GameState.Playing || state == GameState.Paused || state == GameState.ReviveOffer);
            _pauseOverlay?.SetActive(state == GameState.Paused);
            _gameOverOverlay?.SetActive(state == GameState.GameOver);
            _levelCompleteOverlay?.SetActive(state == GameState.LevelComplete);
            _reviveOverlay?.SetActive(state == GameState.ReviveOffer);

            if (state == GameState.Paused) TriggerCardPopIn(_pauseCardRt);
            if (state == GameState.GameOver) TriggerCardPopIn(_gameOverCardRt);
            if (state == GameState.LevelComplete) TriggerCardPopIn(_levelCompleteCardRt);
            if (state == GameState.ReviveOffer) TriggerCardPopIn(_reviveCardRt);

            if (state == GameState.Title)
            {
                RefreshTitleForCurrentLevel();
                RefreshTitleNotificationBadge();
                UpdateCoinsDisplay(SaveManager.Coins);
            }
            else if (state == GameState.Playing)
            {
                RefreshPowerUpDock();
            }
        }

        public void RequestReplayWithBoosterModal(GameMode mode, int levelNumber)
        {
            if (mode == GameMode.Levels)
                _boosterModal?.OpenForLevel(levelNumber);
            else
                _boosterModal?.OpenForEndless();
        }

        public void ShowReviveOffer(int costCoins, int revivesRemaining)
        {
            ApplyGameState(GameState.ReviveOffer);
            int curCoins = SaveManager.Coins;
            bool canAfford = costCoins > 0 && curCoins >= costCoins && revivesRemaining > 0;
            bool canFreeAd = GameManager.Instance != null && GameManager.Instance.CanUseAdReviveThisRun;

            if (_reviveRemainingText != null)
                _reviveRemainingText.text = $"{revivesRemaining} / {EconomyCatalog.MaxRevivesPerRun} LEFT";
            if (_reviveCoinsText != null)
                _reviveCoinsText.text = $"{curCoins:N0} COINS";

            if (_reviveAdBtn != null)
            {
                _reviveAdBtn.gameObject.SetActive(canFreeAd);
                _reviveAdBtn.interactable = canFreeAd;
            }

            if (_reviveBuyBtn != null)
            {
                _reviveBuyBtn.gameObject.SetActive(revivesRemaining > 0);
                _reviveBuyBtn.interactable = canAfford;
            }
            if (_reviveBuyBtnBg != null)
                _reviveBuyBtnBg.color = canAfford ? AccentEmerald : new Color(0.22f, 0.27f, 0.36f, 0.85f);
            if (_reviveBuyBtnLabel != null)
                _reviveBuyBtnLabel.text = canAfford ? $"REVIVE  •  {costCoins:N0}" : $"NEED {costCoins:N0}";
        }

        private void HandleDoubleLevelCoinsAdClicked()
        {
            if (_lcDoubleCoinsClaimed || _lastLevelCoinsEarned <= 0 || AdManager.Instance == null) return;
            OnUiClickSound?.Invoke();
            AdManager.Instance.ShowRewardedAd(RewardedAdPlacement.DoubleLevelCoins, onRewardEarned: () =>
            {
                _lcDoubleCoinsClaimed = true;
                GameManager.Instance?.AwardBonusCoinsDirect(_lastLevelCoinsEarned);
                if (_lcDoubleCoinsBtn != null) _lcDoubleCoinsBtn.interactable = false;
                if (_lcDoubleCoinsBg != null) _lcDoubleCoinsBg.color = new Color(0.20f, 0.28f, 0.38f, 0.90f);
                if (_lcDoubleCoinsLabel != null) _lcDoubleCoinsLabel.text = $"2x CLAIMED (+{_lastLevelCoinsEarned})";
                if (_lcBonusStatText != null) _lcBonusStatText.text = $"+{_lastLevelCoinsEarned * 2}";
                _rewardPopups?.EnqueueCoins(_lastLevelCoinsEarned);
                UpdateCoinsDisplay(SaveManager.Coins);
            });
        }

        private void HandleIapPurchaseCompleted(IapPurchaseResult res)
        {
            if (!res.Succeeded) return;
            if (res.CoinsGranted > 0) _rewardPopups?.EnqueueCoins(res.CoinsGranted);
            if (res.PowerUpsGranted != null && res.PowerUpsGranted.Length > 0) _rewardPopups?.EnqueuePowerUps(res.PowerUpsGranted);
            if (res.AdsRemovedGranted)
                ShowBanner("FORCED ADS REMOVED FOREVER!", AccentEmerald, 3.0f);
            UpdateCoinsDisplay(SaveManager.Coins);
            RefreshPowerUpDock();
            _shopModal?.RefreshContent(resetScroll: false);
        }

        public void RefreshPowerUpDock()
        {
            int coins = SaveManager.Coins;
            Color[] tints = { AccentSky, AccentCoral, AccentOrange, AccentViolet };
            for (int i = 0; i < _powerUpSlots.Count; i++)
            {
                var slot = _powerUpSlots[i];
                Color baseTint = tints[Mathf.Clamp((int)slot.type, 0, tints.Length - 1)];
                int owned = SaveManager.GetPowerUpCount(slot.type);
                int buyCost = EconomyCatalog.GetPowerUpBuyCost(slot.type);
                bool canBuy = coins >= buyCost;

                if (owned > 0)
                {
                    slot.badgeBg.color = AccentEmerald;
                    slot.badgeText.text = $"x{owned}";
                    slot.badgeText.color = Color.white;
                    slot.bg.color = baseTint;
                    slot.icon.color = Color.white;
                }
                else
                {
                    slot.badgeBg.color = canBuy ? AccentAmber : new Color(0.18f, 0.22f, 0.30f, 0.92f);
                    slot.badgeText.text = $"{buyCost}c";
                    slot.badgeText.color = canBuy ? new Color(0.06f, 0.08f, 0.14f, 1f) : TextMuted;
                    slot.bg.color = canBuy
                        ? new Color(baseTint.r * 0.85f, baseTint.g * 0.85f, baseTint.b * 0.85f, 0.92f)
                        : new Color(baseTint.r * 0.42f, baseTint.g * 0.42f, baseTint.b * 0.42f, 0.65f);
                    slot.icon.color = canBuy ? Color.white : new Color(0.7f, 0.74f, 0.84f, 0.65f);
                }
            }
        }

        public void UpdatePrism(bool active, float secondsRemaining)
        {
            if (_prismBadgeObj == null) return;
            _prismBadgeObj.SetActive(active);
            if (active && _prismBadgeText != null)
                _prismBadgeText.text = $"PRISM {secondsRemaining:0.0}s";
        }

        private void RefreshTitleNotificationBadge()
        {
            if (_titleMissionBadgeObj == null) return;
            int unclaimed = ClashMissionCatalog.CountAllUnclaimedStars();
            _titleMissionBadgeObj.SetActive(unclaimed > 0);
            if (unclaimed > 0 && _titleMissionBadgeText != null)
                _titleMissionBadgeText.text = unclaimed > 9 ? "9+" : unclaimed.ToString();
        }

        private void RefreshTitleForCurrentLevel()
        {
            int curLvl = SaveManager.CurrentLevel;
            LevelDifficultyTier tier = LevelGenerator.GetTierForLevel(curLvl);

            if (_titleBestText != null)
                _titleBestText.text = SaveManager.BestScore.ToString("N0");

            if (_titlePlayLevelLabel != null)
                _titlePlayLevelLabel.text = $"LEVEL {curLvl}";

            if (_titlePlayLevelBg != null)
            {
                _titlePlayLevelBg.color = tier switch
                {
                    LevelDifficultyTier.SuperHard => AccentCrimson,
                    LevelDifficultyTier.Hard => AccentOrange,
                    _ => AccentCoral
                };
            }

            if (_titleTierPillBg != null && _titleTierIcon != null && _titleTierText != null)
            {
                if (tier == LevelDifficultyTier.SuperHard)
                {
                    SetSlicedSprite(_titleTierPillBg, _sprites != null ? _sprites.uiPill : null);
                    _titleTierPillBg.color = AccentCrimson;
                    _titleTierIcon.sprite = _sprites != null ? _sprites.iconFlame : null;
                    _titleTierIcon.color = Color.white;
                    _titleTierText.text = "SUPER HARD  •  3x COINS";
                    _titleTierText.color = Color.white;
                }
                else if (tier == LevelDifficultyTier.Hard)
                {
                    SetSlicedSprite(_titleTierPillBg, _sprites != null ? _sprites.uiPill : null);
                    _titleTierPillBg.color = AccentOrange;
                    _titleTierIcon.sprite = _sprites != null ? _sprites.iconFlame : null;
                    _titleTierIcon.color = Color.white;
                    _titleTierText.text = "HARD LEVEL  •  2x COINS";
                    _titleTierText.color = Color.white;
                }
                else
                {
                    SetSlicedSprite(_titleTierPillBg, _sprites != null ? _sprites.glassPillDark : null);
                    _titleTierPillBg.color = Color.white;
                    _titleTierIcon.sprite = (_sprites != null && _sprites.star3D != null) ? _sprites.star3D : (_sprites != null ? _sprites.iconStar : null);
                    _titleTierIcon.color = Color.white;
                    _titleTierText.text = $"{SaveManager.TotalStars:N0}   •   LVL {curLvl}";
                    _titleTierText.color = TextPrimary;
                }
            }
        }

        public void ConfigureForLevel(LevelBlueprint blueprint)
        {
            if (blueprint == null) return;
            _levelProgressRoot?.SetActive(true);
            _levelProgressDisplayedFill = 0f;
            _levelProgressTargetFill = 0f;

            Color tierColor = blueprint.Tier switch
            {
                LevelDifficultyTier.SuperHard => AccentCrimson,
                LevelDifficultyTier.Hard => AccentOrange,
                _ => AccentSky
            };

            if (_waveText != null)
            {
                _waveText.text = blueprint.Tier switch
                {
                    LevelDifficultyTier.SuperHard => $"SUPER {blueprint.LevelNumber}",
                    LevelDifficultyTier.Hard => $"HARD {blueprint.LevelNumber}",
                    _ => $"LVL {blueprint.LevelNumber}"
                };
                _waveText.color = tierColor;
            }

            if (_levelProgressFillImg != null)
                _levelProgressFillImg.color = tierColor;

            UpdateLevelProgress(0, blueprint.TotalTowers);
            SetVisibleColorCount(blueprint.ActiveColorCount);
        }

        public void ConfigureForEndless()
        {
            _levelProgressRoot?.SetActive(false);
            if (_waveText != null)
            {
                _waveText.text = "WAVE 1";
                _waveText.color = AccentSky;
            }
            SetVisibleColorCount(3);
        }

        public void UpdateLevelProgress(int cleared, int total)
        {
            _levelProgressTargetFill = total > 0 ? Mathf.Clamp01((float)cleared / total) : 0f;
            if (cleared == 0) _levelProgressDisplayedFill = 0f;
            if (_levelProgressText != null)
                _levelProgressText.text = $"{cleared} / {total} TOWERS";
        }

        public void ShowLevelComplete(LevelResultSummary result)
        {
            ApplyGameState(GameState.LevelComplete);

            Color tierColor = result.Tier switch
            {
                LevelDifficultyTier.SuperHard => AccentCrimson,
                LevelDifficultyTier.Hard => AccentOrange,
                _ => AccentEmerald
            };

            if (_lcTierBadgeBg != null) _lcTierBadgeBg.color = tierColor;
            if (_lcTierBadgeText != null)
            {
                _lcTierBadgeText.text = result.Tier switch
                {
                    LevelDifficultyTier.SuperHard => "SUPER HARD  •  3x COINS",
                    LevelDifficultyTier.Hard => "HARD CLEARED  •  2x COINS",
                    _ => "LEVEL CLEARED"
                };
            }

            if (_lcTitleText != null) _lcTitleText.text = $"LEVEL {result.LevelNumber}";
            if (_lcScoreText != null) _lcScoreText.text = result.Score.ToString("N0");
            if (_lcCoinsText != null)
            {
                _lcCoinsText.text = result.WasFlawless ? "100% FLAWLESS!" : $"{result.AccuracyPercent}% ACC";
            }
            if (_lcDropsText != null) _lcDropsText.gameObject.SetActive(false);
            if (_lcBonusStatText != null) _lcBonusStatText.text = $"+{result.CoinsEarned}";
            if (_lcComboStatText != null) _lcComboStatText.text = $"x{Mathf.Max(1, result.MaxCombo)}";
            if (_lcTowersStatText != null) _lcTowersStatText.text = result.TowersCleared.ToString();

            // Setup Optional 2x Coins Rewarded Ad Button
            _lastLevelCoinsEarned = Mathf.Max(0, result.CoinsEarned);
            _lcDoubleCoinsClaimed = false;
            if (_lcDoubleCoinsBtn != null)
            {
                bool showDouble = _lastLevelCoinsEarned > 0;
                _lcDoubleCoinsBtn.gameObject.SetActive(showDouble);
                _lcDoubleCoinsBtn.interactable = showDouble;
                if (_lcDoubleCoinsBg != null) _lcDoubleCoinsBg.color = AccentSky;
                if (_lcDoubleCoinsLabel != null) _lcDoubleCoinsLabel.text = $"2x COINS (+{_lastLevelCoinsEarned})";
            }

            // Pop sequential visual Reward Modals (Coins Modal -> Power-Up Bubbles Modal) that user can cross out!
            _rewardPopups?.EnqueueCoins(result.CoinsEarned);
            if (result.DroppedPowerUps != null && result.DroppedPowerUps.Length > 0)
                _rewardPopups?.EnqueuePowerUps(result.DroppedPowerUps);

            for (int i = 0; i < _lcStarImages.Count; i++)
            {
                bool earned = i < result.StarsEarned;
                _lcStarImages[i].sprite = _sprites != null
                    ? (earned ? (_sprites.star3D ?? _sprites.iconStar) : (_sprites.star3DEmpty ?? _sprites.iconStar))
                    : null;
                _lcStarImages[i].color = Color.white;
                _lcStarImages[i].transform.localScale = earned ? Vector3.one : Vector3.one * 0.88f;
            }

            int nextLvl = SaveManager.CurrentLevel;
            if (_lcNextBtnLabel != null)
            {
                LevelDifficultyTier nextTier = LevelGenerator.GetTierForLevel(nextLvl);
                string tag = nextTier == LevelDifficultyTier.SuperHard ? " (SUPER!)" :
                             nextTier == LevelDifficultyTier.Hard ? " (HARD!)" : string.Empty;
                _lcNextBtnLabel.text = $"NEXT • LVL {nextLvl}{tag}";
            }
        }

        public void UpdateScore(int score)
        {
            _targetScore = score;
            if (score == 0)
            {
                _displayedScore = 0;
                if (_scoreText != null) _scoreText.text = "0";
            }
            else
            {
                _scorePunch = 0.22f;
            }
        }

        public void UpdateCombo(int combo, DiscColor accentColor)
        {
            if (_comboPillObj == null) return;

            if (combo >= 2)
            {
                _comboPillObj.SetActive(true);
                _comboText.text = $"x{combo} COMBO!";
                Color c = _palette != null ? _palette.GetPrimaryColor(accentColor) : AccentCoral;
                _comboPillBg.color = c;
                _comboPunch = 0.28f;
            }
            else
            {
                _comboPillObj.SetActive(false);
            }
        }

        public void UpdateWave(int wave, int activeColorCount)
        {
            if (_waveText != null)
                _waveText.text = $"WAVE {wave}";
            SetVisibleColorCount(activeColorCount);
        }

        public void ShowToast(string message, float duration = 2.4f)
        {
            ShowBanner(message, AccentEmerald, duration);
        }

        public void ShowBanner(string message, Color bgColor, float duration = 2.4f)
        {
            if (_toastObj == null) return;
            _toastText.text = message;
            if (_toastBg != null) _toastBg.color = bgColor;
            _toastObj.SetActive(true);
            _toastTimer = duration;
        }

        public void UpdateShields(int current, int max)
        {
            _currentShields = current;
            int clampedMax = Mathf.Clamp(max, 1, _heartImages.Count);
            if (_lifeCapsuleRt != null)
                _lifeCapsuleRt.sizeDelta = new Vector2(clampedMax >= 4 ? 260f : 210f, 68f);

            for (int i = 0; i < _heartImages.Count; i++)
            {
                bool visible = i < clampedMax;
                _heartImages[i].gameObject.SetActive(visible);
                if (!visible) continue;
                bool isFull = i < current;
                _heartImages[i].sprite = _sprites != null
                    ? (isFull ? _sprites.heartFull : _sprites.heartEmpty)
                    : null;
                _heartImages[i].transform.localScale = isFull ? Vector3.one : Vector3.one * 0.82f;
            }
        }

        public void UpdateFever(int charge, int required, bool isReady)
        {
            _feverTargetFill = required > 0 ? Mathf.Clamp01((float)charge / required) : 0f;
            _isFeverReady = isReady;
            if (charge == 0) _feverDisplayedFill = 0f;

            if (_feverLabelText != null)
            {
                _feverLabelText.text = isReady ? "FEVER READY — TAP!" : "FEVER";
                _feverLabelText.color = isReady ? new Color(0.06f, 0.08f, 0.14f, 1f) : TextPrimary;
            }
        }

        public void UpdateComboTimer(float normalized)
        {
            if (_comboTimerFillRt != null)
                _comboTimerFillRt.anchorMax = new Vector2(Mathf.Clamp01(normalized), 1f);
        }

        public void UpdateCoinsDisplay(int totalCoins)
        {
            if (_titleCoinsText != null)
                _titleCoinsText.text = totalCoins.ToString("N0");
        }

        public void UpdateChill(bool active, float secondsRemaining)
        {
            if (_chillBadgeObj == null) return;
            _chillBadgeObj.SetActive(active);
            if (active && _chillBadgeText != null)
                _chillBadgeText.text = $"CHILL {secondsRemaining:0.0}s";
        }

        public void SetOnboardingHintColor(DiscColor? hintColor)
        {
            for (int i = 0; i < _colorButtons.Count; i++)
            {
                bool shouldHint = hintColor.HasValue && _colorButtons[i].discColor == hintColor.Value;
                _colorButtons[i].SetOnboardingHint(shouldHint);
            }
        }

        public void SetActiveColor(DiscColor activeColor)
        {
            for (int i = 0; i < _colorButtons.Count; i++)
                _colorButtons[i].SetSelected(_colorButtons[i].discColor == activeColor);
        }

        public void SetVisibleColorCount(int count)
        {
            int clamped = Mathf.Clamp(count, 3, _colorButtons.Count);
            float btnSize = clamped >= 4 ? 134f : 146f;

            for (int i = 0; i < _colorButtons.Count; i++)
            {
                bool show = i < clamped;
                _colorButtons[i].gameObject.SetActive(show);
                _colorButtons[i].GetComponent<RectTransform>().sizeDelta = new Vector2(btnSize, btnSize);
            }
        }

        public void ShowGameOver(RunSummary summary)
        {
            ApplyGameState(GameState.GameOver);

            bool isLevelMode = summary.Mode == GameMode.Levels;
            if (_goTitleText != null)
            {
                _goTitleText.text = isLevelMode
                    ? (summary.LevelTier == LevelDifficultyTier.SuperHard ? $"SUPER LEVEL {summary.LevelNumber} FAILED"
                      : summary.LevelTier == LevelDifficultyTier.Hard ? $"HARD LEVEL {summary.LevelNumber} FAILED"
                      : $"LEVEL {summary.LevelNumber} FAILED")
                    : "TOWER BREACHED";
            }

            if (_goReplayBtnLabel != null)
                _goReplayBtnLabel.text = isLevelMode ? "RETRY LEVEL" : "PLAY AGAIN";

            if (_goWaveStatLabel != null)
                _goWaveStatLabel.text = isLevelMode ? "LEVEL" : "WAVE";

            if (_goScoreText != null) _goScoreText.text = summary.Score.ToString("N0");
            if (_goBestText != null) _goBestText.text = $"BEST  {summary.BestScore:N0}";
            if (_goCoinsEarnedText != null) _goCoinsEarnedText.text = $"{summary.AccuracyPercent}% ACC";
            if (_goNewBestBadge != null) _goNewBestBadge.SetActive(summary.IsNewBest && !isLevelMode);
            if (_goWaveStatText != null) _goWaveStatText.text = (isLevelMode ? summary.LevelNumber : summary.WaveReached).ToString();
            if (_goComboStatText != null) _goComboStatText.text = $"x{Mathf.Max(1, summary.MaxCombo)}";
            if (_goTowersStatText != null) _goTowersStatText.text = summary.TowersCollapsed.ToString();

            if (summary.CoinsEarned > 0)
                _rewardPopups?.EnqueueCoins(summary.CoinsEarned);
        }

        public void EnqueueBadgesPopup(System.Collections.Generic.List<AchievementBadgeDefinition> badges)
        {
            if (badges == null || _rewardPopups == null) return;
            for (int i = 0; i < badges.Count; i++)
                _rewardPopups.EnqueueBadge(badges[i]);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (_displayedScore != _targetScore)
            {
                int diff = _targetScore - _displayedScore;
                int step = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(diff) * dt * 14f));
                _displayedScore = diff > 0
                    ? Mathf.Min(_targetScore, _displayedScore + step)
                    : Mathf.Max(_targetScore, _displayedScore - step);
                if (_scoreText != null)
                    _scoreText.text = _displayedScore.ToString("N0");
            }

            if (_scorePunch > 0f && _scoreText != null)
            {
                _scorePunch = Mathf.MoveTowards(_scorePunch, 0f, dt * 1.8f);
                _scoreText.transform.localScale = Vector3.one * (1f + _scorePunch);
            }

            if (_comboPunch > 0f && _comboPillObj != null)
            {
                _comboPunch = Mathf.MoveTowards(_comboPunch, 0f, dt * 2.2f);
                _comboPillObj.transform.localScale = Vector3.one * (1f + _comboPunch);
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= dt;
                if (_toastTimer <= 0f && _toastObj != null)
                    _toastObj.SetActive(false);
            }

            if (_levelProgressFillRt != null && _levelProgressRoot != null && _levelProgressRoot.activeSelf)
            {
                _levelProgressDisplayedFill = Mathf.Lerp(_levelProgressDisplayedFill, _levelProgressTargetFill, 1f - Mathf.Exp(-12f * dt));
                _levelProgressFillRt.anchorMax = new Vector2(Mathf.Clamp(_levelProgressDisplayedFill, 0.015f, 1f), 1f);
                if (_levelProgressFillImg != null)
                    _levelProgressFillImg.enabled = _levelProgressDisplayedFill > 0.02f;
            }

            if (_feverFillRt != null)
            {
                _feverDisplayedFill = Mathf.Lerp(_feverDisplayedFill, _feverTargetFill, 1f - Mathf.Exp(-14f * dt));
                _feverFillRt.anchorMax = new Vector2(Mathf.Clamp(_feverDisplayedFill, 0.02f, 1f), 1f);
                if (_feverFillImage != null)
                {
                    _feverFillImage.enabled = _feverDisplayedFill > 0.025f;
                    _feverFillImage.color = _isFeverReady
                        ? AccentAmber
                        : Color.Lerp(AccentAmber, AccentCoral, _feverDisplayedFill);
                }

                if (_feverBarRt != null)
                {
                    if (_isFeverReady)
                    {
                        _feverReadyPulse += dt * 8.5f;
                        float s = 1.0f + Mathf.Sin(_feverReadyPulse) * 0.055f;
                        _feverBarRt.localScale = Vector3.one * s;
                    }
                    else
                    {
                        _feverBarRt.localScale = Vector3.Lerp(_feverBarRt.localScale, Vector3.one, 1f - Mathf.Exp(-12f * dt));
                    }
                }
            }

            // Unscaled 3-2-1 Resume Countdown
            if (_isCountingDownResume)
            {
                _countdownTimer -= dt;
                if (_countdownTimer <= 0f)
                {
                    _isCountingDownResume = false;
                    _countdownOverlay?.SetActive(false);
                    OnResumeRequested?.Invoke();
                }
                else if (_countdownText != null)
                {
                    int beat = Mathf.Clamp(Mathf.CeilToInt(_countdownTimer / 0.42f), 1, 3);
                    _countdownText.text = beat.ToString();
                    float frac = (_countdownTimer % 0.42f) / 0.42f;
                    _countdownText.transform.localScale = Vector3.one * (0.95f + frac * 0.35f);
                }
            }

            if (_animatingCardRt != null && _activeCardPopT < 1f)
            {
                _activeCardPopT = Mathf.Min(1f, _activeCardPopT + dt * 6.5f);
                float t = _activeCardPopT;
                float overshoot = Mathf.Sin(t * Mathf.PI) * (1f - t) * 0.08f;
                float sc = Mathf.Lerp(0.88f, 1.0f, 1f - Mathf.Pow(1f - t, 3f)) + overshoot;
                _animatingCardRt.localScale = Vector3.one * sc;
            }

            if (_currentShields == 1 && _heartImages.Count > 0 && _heartImages[0] != null)
            {
                _lowLifePulseTime += dt * 7.5f;
                float pulse = 1f + Mathf.Sin(_lowLifePulseTime) * 0.14f;
                _heartImages[0].transform.localScale = Vector3.one * pulse;
            }
        }

        #region UI Factory Helpers

        private static void SetSlicedSprite(Image img, Sprite sprite)
        {
            if (img == null || sprite == null) return;
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            if (bgColor.a > 0.001f)
            {
                Image img = go.AddComponent<Image>();
                img.color = bgColor;
            }
            return go;
        }

        private RectTransform CreateDarkGlassCard(Transform parent, string name, Vector2 size)
        {
            GameObject cardGo = new GameObject(name, typeof(RectTransform), typeof(Image));
            cardGo.transform.SetParent(parent, false);
            RectTransform rt = cardGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            Image img = cardGo.GetComponent<Image>();
            SetSlicedSprite(img, _sprites != null ? _sprites.glassCardDark : null);
            img.color = Color.white;
            Shadow sh = cardGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.52f);
            sh.effectDistance = new Vector2(0f, -18f);
            return rt;
        }

        private Button CreateGlassIconButton(
            Transform parent, string name, Sprite icon,
            Vector2 anchor, Vector2 anchoredPos, float size, Color iconTint)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(size, size);

            Image bg = go.GetComponent<Image>();
            // Glossy Candy-Crush 3D Bubble circular button across Title, HUD Pause, & Modals!
            bg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            bg.color = iconTint == TextPrimary || iconTint == TextMuted
                ? new Color(0.20f, 0.27f, 0.42f, 0.96f)
                : new Color(iconTint.r * 0.92f, iconTint.g * 0.92f, iconTint.b * 0.92f, 0.96f);

            if (icon != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(go.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(size * 0.48f, size * 0.48f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = icon;
                iImg.color = Color.white;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            return go.GetComponent<Button>();
        }

        private Button CreateCtaButton(
            Transform parent, string name, string label, Sprite icon,
            Vector2 anchor, Vector2 anchoredPos, Vector2 size,
            Color bgColor, Color textColor, int fontSize)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = go.GetComponent<Image>();
            SetSlicedSprite(img, _sprites != null ? _sprites.uiPill3D : null);
            img.color = bgColor;

            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(bgColor.r * 0.5f, bgColor.g * 0.5f, bgColor.b * 0.5f, 0.45f);
            sh.effectDistance = new Vector2(0f, -10f);

            // Centered icon + label row
            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            content.transform.SetParent(go.transform, false);
            RectTransform cRt = content.GetComponent<RectTransform>();
            StretchFull(cRt);
            cRt.offsetMin = new Vector2(0f, 6f);
            HorizontalLayoutGroup hlg = content.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 18f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            if (icon != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                ic.transform.SetParent(content.transform, false);
                LayoutElement icLe = ic.GetComponent<LayoutElement>();
                icLe.preferredWidth = fontSize * 0.92f;
                icLe.preferredHeight = fontSize * 0.92f;
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = icon;
                iImg.color = textColor;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            GameObject lblGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            lblGo.transform.SetParent(content.transform, false);
            Text t = lblGo.GetComponent<Text>();
            t.font = _fontBlack;
            t.text = label;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = textColor;
            t.raycastTarget = false;

            return go.GetComponent<Button>();
        }

        private Button CreateSecondaryGlassButton(
            Transform parent, string name, string label, Sprite icon, Color iconColor,
            Vector2 centerPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = centerPos;
            rt.sizeDelta = size;

            Image bg = go.GetComponent<Image>();
            SetSlicedSprite(bg, _sprites != null ? _sprites.glassRowDark : null);
            bg.color = Color.white;

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            content.transform.SetParent(go.transform, false);
            StretchFull(content.GetComponent<RectTransform>());
            HorizontalLayoutGroup hlg = content.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 16f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            if (icon != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                ic.transform.SetParent(content.transform, false);
                LayoutElement icLe = ic.GetComponent<LayoutElement>();
                icLe.preferredWidth = 34f;
                icLe.preferredHeight = 34f;
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = icon;
                iImg.color = iconColor;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            GameObject lblGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            lblGo.transform.SetParent(content.transform, false);
            Text t = lblGo.GetComponent<Text>();
            t.font = _fontBold;
            t.text = label;
            t.fontSize = 31;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = TextPrimary;
            t.raycastTarget = false;

            return go.GetComponent<Button>();
        }

        private Text CreateLabel(Transform parent, string name, string text, int fontSize, Color color, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private Text CreateAnchoredLabel(Transform parent, string name, string text, int fontSize, Color color, Vector2 topOffset, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = topOffset;
            rt.sizeDelta = new Vector2(720f, fontSize * 1.4f);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        #endregion
    }
}
