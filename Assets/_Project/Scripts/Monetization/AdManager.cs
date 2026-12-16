using System;
using UnityEngine;
#if STACKPOP_ADMOB
using GoogleMobileAds.Api;
#endif

namespace StackPop
{
    /// <summary>
    /// Google AdMob manager for StackPop (Rewarded Video + Paced Interstitials).
    /// Compiles natively against GoogleMobileAds.Api when STACKPOP_ADMOB is defined,
    /// and cleanly falls back to an interactive full-screen Test Ad overlay for safe QA on emulators.
    /// Automatically suppresses all forced interstitials when SaveManager.AdsRemoved is true.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        [SerializeField] private MonetizationConfig config;

        private MonetizationOverlayController _overlay;
        private float _lastInterstitialRealtime = -999f;
        private float _lastShopFreeCoinsRealtime = -999f;
        private bool _isShowingAd;

#if STACKPOP_ADMOB
        private RewardedAd _rewardedAd;
        private InterstitialAd _interstitialAd;
#endif

        public MonetizationConfig Config
        {
            get
            {
                if (config == null)
                {
                    config = Resources.Load<MonetizationConfig>("MonetizationConfig");
                    if (config == null) config = MonetizationConfig.CreateRuntimeDefaults();
                }
                return config;
            }
        }

        public bool IsLiveAdMobActive
        {
            get
            {
#if STACKPOP_ADMOB
                return true;
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(MonetizationConfig cfg, MonetizationOverlayController overlay)
        {
            if (cfg != null) config = cfg;
            _overlay = overlay;

#if STACKPOP_ADMOB
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
            MobileAds.Initialize(_ =>
            {
                PreloadRewarded();
                if (!SaveManager.AdsRemoved) PreloadInterstitial();
            });
#endif
        }

        public float GetShopFreeCoinsCooldownRemaining()
        {
            float cd = Config.shopFreeCoinsCooldownSeconds;
            float elapsed = Time.realtimeSinceStartup - _lastShopFreeCoinsRealtime;
            return Mathf.Max(0f, cd - elapsed);
        }

        public bool IsRewardedReady()
        {
            if (_isShowingAd) return false;
#if STACKPOP_ADMOB
            if (_rewardedAd != null && _rewardedAd.CanShowAd()) return true;
#endif
            return true; // Test Ad fallback always ready for QA!
        }

        /// <summary>
        /// Pure testable interstitial pacing gate (Google Play & retention friendly).
        /// </summary>
        public static bool ShouldShowInterstitial(
            int currentLevelOrWave,
            bool adsRemoved,
            int runsSinceLast,
            float secondsSinceLast,
            MonetizationConfig cfg)
        {
            if (adsRemoved) return false;
            int minLvl = cfg != null ? cfg.minLevelForInterstitials : 3;
            int everyN = cfg != null ? Mathf.Max(1, cfg.interstitialEveryNRuns) : 3;
            float cooldown = cfg != null ? cfg.interstitialCooldownSeconds : 90f;

            if (currentLevelOrWave < minLvl) return false;
            if (runsSinceLast < everyN) return false;
            if (secondsSinceLast < cooldown) return false;
            return true;
        }

        public void NotifyRunEndedForPacing(int currentLevelOrWave, Action onComplete)
        {
            if (SaveManager.AdsRemoved)
            {
                onComplete?.Invoke();
                return;
            }

            int runs = SaveManager.RunsSinceLastInterstitial + 1;
            SaveManager.RunsSinceLastInterstitial = runs;

            float elapsed = Time.realtimeSinceStartup - _lastInterstitialRealtime;
            if (!ShouldShowInterstitial(currentLevelOrWave, SaveManager.AdsRemoved, runs, elapsed, Config))
            {
                onComplete?.Invoke();
                return;
            }

            SaveManager.RunsSinceLastInterstitial = 0;
            _lastInterstitialRealtime = Time.realtimeSinceStartup;
            ShowInterstitialInternal(onComplete);
        }

        public void ShowRewardedAd(RewardedAdPlacement placement, Action onRewardEarned, Action onCancelledOrFailed = null)
        {
            if (_isShowingAd)
            {
                onCancelledOrFailed?.Invoke();
                return;
            }

            if (placement == RewardedAdPlacement.ShopFreeCoins && GetShopFreeCoinsCooldownRemaining() > 0.1f)
            {
                onCancelledOrFailed?.Invoke();
                return;
            }

            _isShowingAd = true;
            float prevScale = Time.timeScale;
            Time.timeScale = 0f;

            void Finish(bool earned)
            {
                _isShowingAd = false;
                Time.timeScale = prevScale;
                if (earned)
                {
                    SaveManager.TotalRewardedAdsWatched++;
                    if (placement == RewardedAdPlacement.ShopFreeCoins)
                        _lastShopFreeCoinsRealtime = Time.realtimeSinceStartup;
                    onRewardEarned?.Invoke();
                }
                else
                {
                    onCancelledOrFailed?.Invoke();
                }
            }

#if STACKPOP_ADMOB
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                bool earnedFlag = false;
                _rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    PreloadRewarded();
                    Finish(earnedFlag);
                };
                _rewardedAd.OnAdFullScreenContentFailed += _ =>
                {
                    PreloadRewarded();
                    Finish(false);
                };
                _rewardedAd.Show(_ => { earnedFlag = true; });
                return;
            }
            PreloadRewarded();
            if (!Config.useTestAds)
            {
                // In live production mode, never show a simulated test ad when offline or unfilled
                Finish(false);
                return;
            }
#endif

            // Interactive AdMob Test Rewarded Ad overlay (QA / Emulator safe)
            if (_overlay != null)
            {
                string rewardLabel = placement switch
                {
                    RewardedAdPlacement.FreeRevive => "+1 SHIELD REVIVE",
                    RewardedAdPlacement.DoubleLevelCoins => "2x LEVEL COINS",
                    RewardedAdPlacement.ShopFreeCoins => $"+{Config.shopFreeCoinsReward} FREE COINS",
                    _ => "REWARD"
                };

                _overlay.ShowTestAd(
                    isRewarded: true,
                    rewardLabel: rewardLabel,
                    durationSeconds: Config.simulatedTestAdSeconds,
                    adUnitId: Config.ActiveRewardedUnitId,
                    onFinished: Finish);
            }
            else
            {
                Finish(true);
            }
        }

        private void ShowInterstitialInternal(Action onClosed)
        {
            if (_isShowingAd)
            {
                onClosed?.Invoke();
                return;
            }

            _isShowingAd = true;
            float prevScale = Time.timeScale;
            Time.timeScale = 0f;

            void Done()
            {
                _isShowingAd = false;
                Time.timeScale = prevScale;
                onClosed?.Invoke();
            }

#if STACKPOP_ADMOB
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                _interstitialAd.OnAdFullScreenContentClosed += () =>
                {
                    PreloadInterstitial();
                    Done();
                };
                _interstitialAd.OnAdFullScreenContentFailed += _ =>
                {
                    PreloadInterstitial();
                    Done();
                };
                _interstitialAd.Show();
                return;
            }
            PreloadInterstitial();
            if (!Config.useTestAds)
            {
                Done();
                return;
            }
#endif

            if (_overlay != null)
            {
                _overlay.ShowTestAd(
                    isRewarded: false,
                    rewardLabel: "INTERSTITIAL BREAK",
                    durationSeconds: Mathf.Max(2f, Config.simulatedTestAdSeconds - 0.5f),
                    adUnitId: Config.ActiveInterstitialUnitId,
                    onFinished: _ => Done());
            }
            else
            {
                Done();
            }
        }

#if STACKPOP_ADMOB
        private void PreloadRewarded()
        {
            _rewardedAd?.Destroy();
            _rewardedAd = null;
            RewardedAd.Load(Config.ActiveRewardedUnitId, new AdRequest(), (ad, err) =>
            {
                if (err != null) return;
                _rewardedAd = ad;
            });
        }

        private void PreloadInterstitial()
        {
            if (SaveManager.AdsRemoved) return;
            _interstitialAd?.Destroy();
            _interstitialAd = null;
            InterstitialAd.Load(Config.ActiveInterstitialUnitId, new AdRequest(), (ad, err) =>
            {
                if (err != null) return;
                _interstitialAd = ad;
            });
        }
#endif
    }
}
