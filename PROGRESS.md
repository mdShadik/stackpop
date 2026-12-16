# StackPop — Completion Progress Tracker

> **Master Plan:** [PLAN.md](./PLAN.md)  
> **Target Platform:** Android (Google Play Store)  
> **Unity Version:** `6000.7.0f1` (URP 2D + Android Build Support Verified)  
> **Last Updated:** 2026-12-15

---

## Overall Status

| Phase | Name | Status | Completion |
| :--- | :--- | :--- | :---: |
| **Phase 0** | Environment & Workspace Discovery | ✅ Complete | `100%` |
| **Phase 1** | Project Foundation & Android Configuration | ✅ Complete | `100%` |
| **Phase 2** | Crisp Tactile Visual Assets & Sprite Atlas | ✅ Complete | `100%` |
| **Phase 3** | Core Gameplay Loop (Towers, Turret, Projectiles, Waves) | ✅ Complete | `100%` |
| **Phase 4** | Game Feel ("Juice"), Audio & Android Haptics | ✅ Complete | `100%` |
| **Phase 5** | Mobile UI, HUD & Full Scene Flow | ✅ Complete | `100%` |
| **Phase 6** | Automated Testing (EditMode/PlayMode) & Optimization | ✅ Complete | `100%` |
| **Phase 7** | Android Build (`.apk` / `.aab`) & Play Store Prep | 🔄 Debug APK Verified (Release Keystore/AAB Pending) | `75%` |
| **Phase 8** | Gameplay & Depth Overhaul (Pacing, Shields, Fever, Specials) | ✅ Complete | `100%` |
| **Phase 9** | 3D Visuals, Mech Gun, Flowing BG & Settings Polish (v0.3) | ✅ Complete | `100%` |
| **Phase 10** | Midnight Night Mode & React/Tailwind Icon UI (v0.4) | ✅ Complete | `100%` |
| **Phase 11** | Retention, Bomb Discs, On-Demand Fever & URP Bloom (v0.5) | ✅ Complete | `100%` |
| **Phase 12** | Tightened Economy & 20-Item Illustrated Shop (v0.6) | ✅ Complete | `100%` |
| **Phase 13** | Infinite Auto-Level System & Dual Mode (v0.7) | ✅ Complete | `100%` |
| **Phase 14** | Revives, Pre-Run Booster Modal & 4 Candy-Crush Power-Ups (v0.8) | ✅ Complete | `100%` |
| **Phase 15** | Snake-Ladder Map, 20×3 Clash Missions & 100 Badges (v0.8) | ✅ Complete | `100%` |
| **Phase 16** | Illustrated Saga Map, Candy-Bubble UI & Tap Button Fix (v0.9) | ✅ Complete | `100%` |

**Legend:** ⬜ Not Started · 🔄 In Progress · ✅ Complete · ⏸️ Blocked / Needs Decision

---

## Locked Decisions
- [x] **Screen Orientation:** Portrait (`9:16` mobile-first, `1080×1920` reference)
- [x] **Android Package ID & Studio Name:** `com.shaanoo.stackpop` (Company: `Shaanoo`)
- [x] **Button Fire Behavior:** Hybrid Fast-Fire (tapping a color button immediately switches color AND fires at the locked/nearest tower; tapping any tower locks & fires)

---

## Detailed Checklist

### Phase 0 — Environment & Workspace Discovery
- [x] Inspect Unity workspace structure (`Assets/`, `Packages/`, `ProjectSettings/`)
- [x] Verify Unity Editor CLI binary (`/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity`)
- [x] Verify Android Build Support (`AndroidPlayer`, bundled `SDK`, `NDK`, `OpenJDK`, `il2cpp`)
- [x] Create [PLAN.md](./PLAN.md) and [PROGRESS.md](./PROGRESS.md)

### Phase 1 — Project Foundation & Android Configuration
- [x] **1.1** Create `Assets/_Project/` folder structure & Assembly Definitions (`Runtime`, `Editor`, `EditMode`, `PlayMode`)
- [x] **1.2** Configure Android Player Settings (`com.shaanoo.stackpop`, Portrait, IL2CPP, ARM64, Min API 26, Target API Auto/35, 60 FPS)
- [x] **1.3** Create ScriptableObject configs (`ColorPaletteConfig`, `GameBalanceConfig`, `DifficultyConfig`, `SpriteLibrary`)
- [x] **1.4** Implement `GameManager`, `SaveManager`, `ScoreComboSystem`, `TowerStackModel`, and `ComponentPool<T>`

### Phase 2 — Crisp Tactile Visual Assets & Sprite Atlas
- [x] **2.1** Build `ProceduralSpriteGenerator.cs` and generate all crisp toy-style 2.5D sprites (glossy discs, shadows, turret, barrel + glow, orbs, dashed ring, reticle, pop ring, splashes, 3D arcade buttons, grid tile, 512×512 App Icon)
- [x] **2.2** Generate & pack `GameplayAtlas.spriteatlasv2` via Unity CLI

### Phase 3 — Core Gameplay Loop
- [x] **3.1** Implement `ColorTower`, `DiscLayerView`, pooled layers, Y-depth sorting, and spring wobble physics
- [x] **3.2** Implement `TargetingSystem` (auto-nearest + tap override) & `TurretController` (rotation, barrel color glow, dashed laser, Hybrid Fast-Fire)
- [x] **3.3** Implement `Projectile` & hit resolution (correct color pop vs. wrong color grow + speed boost)
- [x] **3.4** Implement `WaveSpawner` (3 colors → 4 colors unlock at Wave 3+, escalating tower height & speed, danger ring Game Over) & `ArenaTouchInput`

### Phase 4 — Game Feel ("Juice"), Audio & Android Haptics
- [x] **4.1** Implement `PoppedDisc` parabolic spin-out arc physics
- [x] **4.2** Implement hit VFX (`VFXManager`: radial pop ring, paint droplets, squash-stretch, `CameraJuice` shake & collapse hit-stop)
- [x] **4.3** Implement floating score/penalty popups & danger perimeter pulse
- [x] **4.4** Implement `AudioManager` (synthesized pentatonic combo-pitch pops, collapse boom, penalty buzz, unlock fanfare) & `HapticsManager` (native Android `VibrationEffect`)

### Phase 5 — Mobile UI, HUD & Full Scene Flow
- [x] **5.1** Assemble & save `Assets/_Project/Scenes/MainGame.unity` via `ProjectSetupCLI.cs` and register in Build Settings
- [x] **5.2** Build Gameplay HUD (`GameUIController`, `ColorArcadeButton`, `SafeAreaFitter`: Score, glowing Combo pill, Wave badge, 3→4 tactile Color Buttons)
- [x] **5.3** Build Title Overlay, Pause Menu, Settings Modal (SFX/Haptics/Colorblind Symbols/Control Mode), and Game Over UI + Android Back button support

### Phase 6 — Automated Testing & Optimization
- [x] **6.1** Run & pass EditMode unit tests (`StackPopCoreTests.cs` — **5/5 Passed**) via Unity CLI
- [x] **6.2** Run & pass PlayMode integration tests (`StackPopGameplayPlayTests.cs` — **2/2 Passed**) via Unity CLI
- [x] **6.3** Remove unused `com.unity.ai.inference` shader bloat and verify pooled zero-alloc gameplay loop + SpriteAtlas

### Phase 7 — Android Build & Google Play Store Release Prep
- [x] **7.1** Create `AndroidBuildScript.cs` for CLI `.apk` and `.aab` builds
- [x] **7.2** Configure Android App Icon assignment, Portrait lock, Version Code/Name, and IL2CPP Symbols export
- [x] **7.3** Build & verify Debug Android `.apk` (`Builds/Android/StackPop-debug.apk`, 30 MB, IL2CPP ARM64) via Unity CLI
- [ ] **7.4** Generate upload keystore, build signed Release `.aab`, test on Android device, and upload to Google Play Console Internal Testing track

### Phase 8 — Gameplay & Depth Overhaul (v0.2)
- [x] **8.1** Rebalance `DifficultyConfig` & `WaveSpawner` (gentle Wave 1 start, gradual ramp, hard speed/spawn cap at Wave 10)
- [x] **8.2** Upgrade `TowerStackModel` & `ColorTower` for Armored (2-HP cracked) discs, Chill (Slow-Mo) discs, Speedster, and Giant Boss towers
- [x] **8.3** Implement 3-Heart Shield system with EMP Knockback & Boss `+1` Shield restore
- [x] **8.4** Implement Combo-Charged FEVER BURST shockwave (pops top 2 layers off every active tower)
- [x] **8.5** Generate new sprites (Armor, Crack, Ice, Crown, Hearts, Rounded Card) & audio cues (Armor Clank, Ice Chime, Fever Boom, EMP Blast, Boss Fanfare)
- [x] **8.6** Update Portrait HUD (Hearts, Fever Bar, Chill Tint, Boss Banner, Wave 1 button onboarding hint)
- [x] **8.7** Expand EditMode unit tests (**8/8 Passed**), run Unity CLI, rebuild v0.2 APK (**30 MB**), and install on `Pixel_9`

### Phase 9 — 3D Visuals, Mech Gun, Flowing BG & Settings Polish (v0.3)
- [x] **9.1** Fix Y-depth sorting order bug so upper-screen towers always render above arena background
- [x] **9.2** Upgrade procedural 3D sprites (chunkier glossy discs w/ contact AO, 2.5D mech turret + twin-rail barrel + muzzle flash, 3D shield-hearts, 3D beveled pill buttons, studio vignette & dual-scale grid)
- [x] **9.3** Add flowing tabletop background (`ArenaAtmosphere`: studio vignette, etched radar rings, drifting ambient motes reacting to Chill/Combo)
- [x] **9.4** Add turret idle breathing, colored muzzle flash, shield energy aura, tower drop-in spawn bounce, and procedural background music loop
- [x] **9.5** Redesign Settings modal (animated sliding toggle switches + Music toggle), Life capsule HUD, and spring-animated UI transitions
- [x] **9.6** Regenerate assets, run Unity CLI tests (**8/8 Passed**), rebuild v0.3 APK (**30 MB**), and install live on `Pixel_9`

### Phase 10 — Midnight Night Mode & React/Tailwind Icon UI (v0.4)
- [x] **10.1** Bundle `Roboto-Black`, `Roboto-Bold`, `Roboto-Medium` fonts in `Assets/_Project/Fonts/`
- [x] **10.2** Generate Midnight Night Mode sprites (Dark-Ops Mech Turret, glowing dark-rim arcade buttons, deep obsidian blueprint grid, indigo radial studio glow) & 12 crisp vector UI icons + `Circle.png` + Tailwind dark glassmorphic surfaces
- [x] **10.3** Upgrade `ColorPaletteConfig` & `ArenaAtmosphere` for vivid Night Mode glow
- [x] **10.4** Rebuild entire UI (`GameUIController`, `SettingsToggleSwitch`) with React/Tailwind dark glass styling, icon badges, circular sliding knobs, subtitles, and icon buttons everywhere
- [x] **10.5** Regenerate assets, visually inspect generated icons & dark UI sprites, run Unity CLI tests (**8/8 Passed**), build v0.4 APK (**30 MB**), and launch on `Pixel_9`

### Phase 11 — Retention, Tactical Depth & Neon Bloom Overhaul (v0.5)
- [x] **11.1** Add `DiscModifier.Bomb`, Pop Coins, Lifetime Stats, Theme/Skin unlocks (`SaveManager`, `ThemeCatalog`, `MissionManager`)
- [x] **11.2** Implement Bomb chain-reaction blast (`WaveSpawner`, `ColorTower`), On-Demand Fever Ready state (`GameManager`), and Edge Warning Chevrons (`EdgeWarningIndicator`)
- [x] **11.3** Add URP 2D Neon Bloom post-processing (`ProjectSetupCLI`), adaptive combo/chill music (`AudioManager`), and new sprites/icons (`BombOverlay`, `Chevron`, `Icon_Shop`, `Icon_Coin`, `Icon_Chart`, `Icon_Check`)
- [x] **11.4** Build Tailwind Shop Modal (4 Themes + 4 Turret Skins), Missions & Stats Modal, Combo Countdown Bar, On-Demand Fever Button, and Resume `3-2-1` Countdown
- [x] **11.5** Expand EditMode unit tests (**11/11 Passed**), run Unity CLI setup & tests, build v0.5 APK (**30 MB**), and install on `Pixel_9`

### Phase 12 — Tightened Coin Economy & 20-Item Illustrated Shop (v0.6)
- [x] **12.1** Tighten coin rewards (`GameBalanceConfig`, `MissionManager`) & expand `ThemeCatalog` to 10 Arena Themes + 10 Turret Skins with rarity tiers & escalating prices (`250`–`5,500`)
- [x] **12.2** Generate 20 custom `160×160` rounded miniature preview thumbnails (`Preview_Theme_*` & `Preview_Skin_*`) and wire into `SpriteLibrary`
- [x] **12.3** Upgrade `ShopModalController` with smooth touch `ScrollRect`, custom preview art thumbnails, rarity pills, and coin icon price buttons
- [x] **12.4** Update unit tests (**11/11 Passed**), run Unity CLI setup & tests, build v0.6 APK (**31 MB**), and install on `Pixel_9`

### Phase 13 — Infinite Auto-Level System & Dual Mode (v0.7)
- [x] **13.1** Build deterministic `LevelGenerator` (`1–5` Normal, `6` Hard, `7–10` Normal, `11` Super Hard, `16` Hard, `21` Super Hard… ∞) with tier-scoped mechanic unlocks & `2×`/`3×` coin rewards
- [x] **13.2** Wire Dual Mode (`Levels` & `Endless`) into `SaveManager`, `GameManager`, `WaveSpawner`, and `GameplayCoordinator`
- [x] **13.3** Generate `Icon_Star`, `Icon_Infinity`, and `Icon_Flame` vector icons & wire into `SpriteLibrary`
- [x] **13.4** Build Dual-Mode Title screen (`LEVEL N` + `ENDLESS MODE`), Level Progress HUD, Hard/Super Hard badges, and 3-Star Level Complete Victory Modal
- [x] **13.5** Add EditMode unit tests for `LevelGenerator` (**13/13 Passed**), run Unity CLI setup & tests, build v0.7 APK (**31 MB**), and install on `Pixel_9`

### Phase 14 — Revives, Pre-Run Booster Modal & 4 Candy-Crush Power-Ups (v0.8)
- [x] **14.1** Implement **Second Chance Revive** modal on defeat (max 3/run: `750`, `1,000`, `1,200` Coins; `+1` Heart + EMP Blast + `3-2-1` resume)
- [x] **14.2** Build **Pre-Run Tactical Booster Modal** before every run (`Cryo Start 250`, `Aegis +1 Shield 400`, `Instant Fever 300`, `2× Coin Surge 350`) + 4-heart HUD support
- [x] **14.3** Implement **4 Candy-Crush In-Game Power-Ups** (`Freeze`, `ColorPop`, `Blast`, `Prism Rainbow`) with HUD 4-slot dock, persistent inventory, Coin instant-buy & Shop Power-Ups tab, and automatic gameplay drop rewards
- [x] **14.4** Generate crisp vector icons (`Icon_Snowflake`, `Icon_Crosshair`, `Icon_Explosion`, `Icon_Prism`, `Icon_Map`, `Icon_Shield`, `Icon_Badge`) & wire into `SpriteLibrary`
- [x] **14.5** Add EditMode unit tests (**17/17 Passed**), run Unity CLI setup & tests, build v0.8 APK (**31 MB**), and verify live on `Pixel_9`

### Phase 15 — Snake-Ladder Map, 20×3 Clash Missions & 100 Achievement Badges (v0.8)
- [x] **15.1** Persist per-level `★ ★ ★` ratings and build the scrollable upward **Snake & Ladder Saga Level Map** (winding S-curve path, Hard/Super Hard nodes, replay-any-level)
- [x] **15.2** Build **Clash-of-Clans 20 Missions × 3 Stars (`60` tiers)** tracking simultaneously with Claim buttons, Coin + Power-Up rewards & notification dot
- [x] **15.3** Build **100 Collectible Achievement Badges** (`10` categories × `10` badges, Bronze→Mythic tiers), Trophy Wall tab with category filters, and live unlock toasts
- [x] **15.4** Expand EditMode unit tests (**17/17 Passed** — Revive pricing, Power-Up/Prism, 20×3 Mission tiers, 100 Badges), build v0.8 APK, and verify live on `Pixel_9`

### Phase 16 — Illustrated Saga Map, Candy-Bubble UI & Tap Button Fix (v0.9)
- [x] **16.1** Build seamless painterly `ProceduralSagaMapGenerator` (`SagaMapBg.png`) & glossy 3D `BubbleOrb.png`
- [x] **16.2** Upgrade `LevelMapModalController` to full-screen illustrated winding cobblestone Saga Map with 3D Bubble nodes
- [x] **16.3** Redesign `PreRunBoosterModalController` to compact Horizontal 4-Bubble Picker & HUD Power-Up Dock to 4 Glossy Bubbles
- [x] **16.4** Fix Tap Color Buttons (tighter `146px`/`134px` radius + sleek bubble push-button design & tighter bottom HUD)
- [x] **16.5** Build v0.9.0 Android APK (**32 MB**, IL2CPP ARM64) & verify all redesigned screens live on `Pixel_9`
- [x] **16.6** Fix per-tower stack disc sorting glitch (`SortingGroup`), add Tap-to-Lock Target override & build Sequential Visual Reward Popups (`v0.9.1`)

### Phase 17 — Full UI Polish, 3D Bubbly Stars, Balanced Pill Radii & Safe Area Pass (v0.10.0)
- [x] **17.1** Rebuild `UiPill.png`, `UiPill3D.png`, `GlassPillDark.png` with balanced 4-side 9-slice radii & glossy 3D Candy-Bubble surfaces; fix `SoftGlow` SpriteAtlas bleed (`FullRect` + `8px` padding)
- [x] **17.2** Generate 3D puffed glossy `Star3D.png` & recessed `Star3DEmpty.png` and apply across Saga Map, Clash Missions, Level Complete, and Title Screen
- [x] **17.3** Fix Progress Hub & Shop left-edge `ScrollRect` clipping, bump mobile font sizes app-wide, and hide `0%` progress bar fill slivers
- [x] **17.4** Upgrade Saga Map nodes to white/gold-rimmed 3D Bubble Medallion Pins with readable frosted locked pins & curved 3D star arcs
- [x] **17.5** Redesign Second Chance (`CONTINUE?`) & all popups with low-text game-first visuals, glossy circular `bubbleOrb` icon buttons, top-right HUD power-up count badges, and guaranteed top & bottom `SafeAreaFitter` margins
- [x] **17.6** Pass **17 / 17** EditMode unit tests, build `v0.10.0` (`versionCode 11`) Android APK (**31 MB**), and visually verify all screens live on `Pixel_9`

### Phase 18 — Google Play Billing (Unity IAP) & Google AdMob Monetization (v0.11.0)
- [x] **18.1** Generate crisp `Icon_VideoAd.png` & `Icon_NoAds.png`, add persistent IAP/Ad flags to `SaveManager`, and auto-wire `STACKPOP_UNITY_IAP` via `asmdef` `versionDefines`
- [x] **18.2** Build `MonetizationConfig`, `IapCatalog` (6 Play Store SKUs), `IapManager` (Unity IAP + Test Play Checkout), `AdManager` (AdMob + Test Ad Player), and `MonetizationOverlayController`
- [x] **18.3** Add Shop **4th Tab (`COINS`)** with `+150 Free Coins` Rewarded Ad, `Remove Ads`, `Starter Pack`, 4 Coin Packs, `Restore Purchases`, and emerald `+` button on Title Coin Pill
- [x] **18.4** Wire **Second Chance Free Ad Revive** (`1×/run`), **Level Complete `2× COINS` Rewarded Ad**, **Settings Restore Purchases**, and gentle **Between-Run Interstitial Pacing**
- [x] **18.5** Write 5 new `MonetizationTests` (**22 / 22** EditMode tests passed), create `MONETIZATION_SETUP.md`, build `v0.11.0` (`versionCode 12`) APK, and verify live on `Pixel_9`

---

## Verification & Build Log

| Date | Milestone / Command | Result | Notes |
| :--- | :--- | :--- | :--- |
| 2026-12-14 | Environment Audit | ✅ Pass | Unity `6000.7.0f1` + Android `SDK`/`NDK`/`OpenJDK`/`IL2CPP` verified |
| 2026-12-14 | Plan & Tracker Created | ✅ Pass | Created `PLAN.md` and `PROGRESS.md` in project root |
| 2026-12-14 | Unity CLI Project Setup | ✅ Pass | Compiled 0 errors; generated 18 sprites, `GameplayAtlas`, configs, & `MainGame.unity` |
| 2026-12-14 | Disc Silhouette Polish | ✅ Pass | Refined cylinder SDF outline & regenerated sprites + 512×512 App Icon |
| 2026-12-14 | EditMode Unit Tests | ✅ Pass | **5 / 5 passed** (`Logs/editmode-results.xml`) |
| 2026-12-14 | PlayMode Integration Tests | ✅ Pass | **2 / 2 passed** (`Logs/playmode-results.xml`) |
| 2026-12-14 | Android Debug APK Build | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**30 MB**, IL2CPP ARM64, `com.shaanoo.stackpop`, Adaptive Icon) |
| 2026-12-14 | Pixel_9 Emulator Playtest | ✅ Pass | Installed & verified live on `Pixel_9` (`-gpu host` Vulkan, zero crashes) |
| 2026-12-14 | Phase 8 v0.2 Unit Tests | ✅ Pass | **8 / 8 EditMode tests passed** (`Logs/editmode-v2-results.xml`) |
| 2026-12-14 | Phase 8 v0.2 Android APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**30 MB**, IL2CPP ARM64, v0.2 Depth & Pacing) |
| 2026-12-14 | Phase 9 v0.3 Unit Tests | ✅ Pass | **8 / 8 EditMode tests passed** (`Logs/editmode-v3-results.xml`) |
| 2026-12-14 | Phase 9 v0.3 Android APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**30 MB**, v0.3.0 3D Visuals + Sorting Fix) installed on `Pixel_9` |
| 2026-12-14 | Phase 10 v0.4 Unit Tests | ✅ Pass | **8 / 8 EditMode tests passed** (`Logs/editmode-v4-results.xml`) |
| 2026-12-14 | Phase 10 v0.4 Night Mode APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**30 MB**, v0.4.0 Night Mode + Tailwind Icon UI) installed on `Pixel_9` |
| 2026-12-15 | Phase 11 v0.5 Unit Tests | ✅ Pass | **11 / 11 EditMode tests passed** (`Logs/editmode-v5-results.xml`) |
| 2026-12-15 | Phase 11 v0.5 Android APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**30 MB**, v0.5.0 Shop/Missions/Bombs/URP Bloom) installed on `Pixel_9` |
| 2026-12-15 | Phase 12 v0.6 Unit Tests | ✅ Pass | **11 / 11 EditMode tests passed** (`Logs/editmode-v6-results.xml`) |
| 2026-12-15 | Phase 12 v0.6 Android APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**31 MB**, v0.6.0 20-Item Illustrated Shop & Economy) installed on `Pixel_9` |
| 2026-12-15 | Phase 13 v0.7 Unit Tests | ✅ Pass | **13 / 13 EditMode tests passed** (`Logs/editmode-v7-results.xml`, incl. `LevelGenerator` sawtooth & determinism) |
| 2026-12-15 | Phase 13 v0.7 Android APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**31 MB**, v0.7.0 Infinite Auto-Level System & Dual Mode) installed on `Pixel_9` |
| 2026-12-15 | Phases 14–15 v0.8 Unit Tests | ✅ Pass | **17 / 17 EditMode tests passed** (`Logs/editmode-v8-results.xml`, Revives, Boosters, Prism, 60-Star Missions, 100 Badges) |
| 2026-12-15 | Phases 14–15 v0.8 Mega APK | ✅ Pass | `Builds/Android/StackPop-debug.apk` (**31 MB**, v0.8.0 Revives, Boosters, Power-Ups, Snake Map, 60★ Missions & 100 Badges) installed on `Pixel_9` |
| 2026-12-15 | Phase 16 v0.9 Polish APK | ✅ Pass | **17 / 17 EditMode tests passed** (`Logs/editmode-v9-results.xml`); `Builds/Android/StackPop-debug.apk` (v0.9.0 Illustrated Saga Map, Candy-Crush Bubbles, Horizontal Picker & Tight Tap Buttons) installed on `Pixel_9` |
| 2026-12-15 | Phase 16.6 v0.9.1 Fixes & Visual Popups | ✅ Pass | **17 / 17 EditMode tests passed** (`Logs/editmode-v91-results.xml`); Fixed stack disc sorting glitch (`SortingGroup`), added Tap-to-Lock Target override, built Sequential Visual Reward Popups & decluttered game UI; installed on `Pixel_9` |
| 2026-12-15 | Phase 17 v0.10.0 Full UI Polish APK | ✅ Pass | **17 / 17 EditMode tests passed** (`Logs/editmode-v10b-results.xml`); `Builds/Android/StackPop-debug.apk` (**31 MB**, `v0.10.0` / `versionCode 11`, 3D Bubbly Stars, Balanced Pill Radii, Progress Hub Clipping Fix, Medallion Saga Pins, Safe Area Top/Bottom, Zero Atlas Bleed); visually verified live on `Pixel_9` |
| 2026-12-15 | Phase 18 v0.11.0 IAP & AdMob APK | ✅ Pass | **22 / 22 EditMode tests passed** (`Logs/editmode-v11-results.xml`); `Builds/Android/StackPop-debug.apk` (`v0.11.0` / `versionCode 12`, Google Play Billing 6 SKUs + AdMob Rewarded & Paced Interstitials + Test Checkout/Ad Overlay + `MONETIZATION_SETUP.md`); verified live on `Pixel_9` |
| 2026-12-15 | Release AAB + Live Unity IAP | ✅ Pass | Installed official `com.unity.purchasing 4.12.2` (`STACKPOP_UNITY_IAP` live), passed **22 / 22** EditMode tests (`Logs/editmode-v11-iap-results.xml`), generated Upload Keystore (`Keystores/stackpop-upload.keystore`), and built signed `Builds/Android/StackPop-release.aab` (**36 MB**) + IL2CPP symbols zip (**20 MB**) ready for Google Play Internal Testing |
| 2026-12-15 | Release AAB v0.12.0 + Live AdMob & IAP | ✅ Pass | Imported official `GoogleMobileAds v11.7.0`, wired App ID (`ca-app-pub-7237545349255079~1461491445`) + Rewarded (`3877745104`) + Interstitial (`1616569961`), enabled `STACKPOP_ADMOB`, passed **22 / 22** EditMode tests (`Logs/editmode-v12-results.xml`), and built signed `Builds/Android/StackPop-release.aab` (`v0.12.0` / `versionCode 13`, `useTestAds=true` for safe Internal/Closed Testing) |
| 2026-12-16 | Release AAB v0.12.1 (Play Billing 8.0.0) | ✅ Pass | Upgraded `com.unity.purchasing` `4.12.2 → 4.14.2` (`com.android.billingclient:billing:8.0.0`), passed **22 / 22** EditMode tests (`Logs/editmode-v121-results.xml`), cleaned 5.7 GB of Bee IL2CPP caches, and built signed `Builds/Android/StackPop-release.aab` (`v0.12.1` / `versionCode 14`) + symbols zip ready for Google Play Console |
| 2026-12-16 | Play Store Kit & Next.js Website | ✅ Pass | Generated `StoreAssets/` (`AppIcon-512x512.png`, `FeatureGraphic-1024x500.png`, 6 live `Pixel_9` screenshots, `PLAY_STORE_CHECKLIST.md`) and built verified Next.js 16 website (`website/`: `/`, `/privacy`, `/terms`, `/support`, `/app-ads.txt`, 0 vulnerabilities, 6/6 static pages compiled cleanly) |
