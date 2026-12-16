# StackPop — Master Plan & Implementation Steps

> **Genre:** Sprite-Stacked Color Tower Arcade Shooter  
> **Platform:** Android Only (Google Play Store — `.aab`, IL2CPP ARM64)  
> **Engine:** Unity `6000.7.0f1` (URP 2D, New Input System `6.7.0`, UGUI `2.7.0`)  
> **Progress Tracker:** See [PROGRESS.md](./PROGRESS.md)

---

## 1. Game Vision & Visual Direction

### The Core Hook
Enemies are tall, fake-3D **color stacks** (glossy cylindrical discs stacked vertically) marching inward from all sides toward a central turret.
- **Correct Color Hit:** Matching the tower's **top disc color** pops that disc off in a juicy spinning parabolic arc, shrinking the tower physically, exposing the next color underneath, and building a combo multiplier.
- **Wrong Color Hit:** Firing the wrong color **adds a new disc layer on top** (making the tower taller) and **increases its march speed**, breaking your combo.
- **Height = Health:** No health bars needed — every tower's silhouette immediately communicates both its remaining HP and exact kill sequence (e.g., Red → Blue → Yellow → Green).

### Art Style (from Concept Reference)
- **Bright Tactile Toy Aesthetic:** Crisp off-white subtle grid arena, bold dark charcoal outlines on all sprites, glossy top highlights, solid beveled cylindrical sides, and soft elliptical drop shadows beneath towers and the turret.
- **Central Turret:** Mechanical white/grey base with 4 feet and a rotating barrel whose glowing core & indicator slot dynamically tint to the currently active shot color. Surrounded by a **dashed circular perimeter ring** (danger boundary + active color accent) and a **dashed aim trajectory line** locking onto the active target tower.
- **Color Palette (High-Contrast + Colorblind Symbols Option):**
  - **Red** (`#FF4D4D`) — Circle / Dot symbol (optional)
  - **Blue** (`#2D8CFF`) — Triangle symbol (optional)
  - **Yellow** (`#FFC933`) — Star / Diamond symbol (optional)
  - **Green** (`#39C463`) — Square / Plus symbol (optional)
  - *Progression Note:* Waves 1–2 start with **3 colors (Red, Blue, Yellow)** for instant onboarding; Wave 3+ unlocks **Green** (4th button smoothly animates into the bottom bar).

---

## 2. Mobile Controls & UX Design (Android)

Designed for effortless, ultra-fast rhythm chains (`Red → Blue → Yellow` in < 0.5s) on touchscreens:

1. **Smart Auto-Target + Manual Override:**
   - The turret's dashed laser automatically locks onto the **closest threatening tower** (and immediately switches when a tower collapses).
   - Tapping anywhere on another tower **manually locks onto that tower** and fires immediately.
2. **Tactile Bottom Color Buttons (Arcade Push-Buttons):**
   - Chunky 3D-styled push-buttons with metallic rims, press-down animation, and an active glow halo.
   - **Hybrid Fast-Fire Mode (Default):** Tapping a color button immediately switches the barrel color **and fires a shot** at the locked target tower — enabling blazing-fast two-thumb combos without lifting focus.
   - **Optional Two-Step Mode (Settings Toggle):** Select color button, then tap a tower to fire (for players who prefer deliberate manual aiming).
3. **Orientation & Safe Area (Locked: Portrait):**
   - Locked to **Portrait (`9:16` reference, `1080×1920`)** with responsive orthographic camera framing + `SafeAreaFitter` for Android punch-hole cameras, notches, and gesture navigation bars.
   - Turret centered slightly above vertical center (`y = +0.4`) so the bottom color button deck sits comfortably in the natural thumb zone without obstructing approaching bottom towers.
4. **Android-Specific UX:**
   - Hardware/gesture **Back button** pauses during gameplay, closes modals, or prompts exit on title screen.
   - Native Android **Haptics** (`VibrationEffect` light tick on layer pop, heavy thud on tower collapse, error buzz on wrong color; toggleable in Settings).
   - 60 FPS lock (`Application.targetFrameRate = 60`), zero GC allocations during active play.

---

## 3. Technical Architecture

### Folder Structure (`Assets/_Project/`)
```text
Assets/_Project/
├── Art/
│   ├── Sprites/          # Disc sprites, turret base/barrel, shadow, ring, orb, splash, buttons
│   ├── Atlas/            # SpriteAtlas for single-batch mobile rendering
│   └── Materials/        # Flash/hit material, dashed line material
├── Audio/
│   ├── SFX/              # Procedurally generated or authored pop, collapse, wrong-hit, UI clicks
│   └── Music/            # Optional lightweight upbeat loop
├── Prefabs/
│   ├── Gameplay/         # Turret, ColorTower, DiscLayer, Projectile, PoppedDisc, ArenaRing
│   ├── VFX/              # PopRingVFX, PaintSplashVFX, FloatingScoreText
│   └── UI/               # ColorButton, HUDCanvas, GameOverPanel, SettingsPanel
├── Scenes/
│   ├── Boot.unity        # Lightweight bootstrap / settings init (optional)
│   └── MainGame.unity    # Core playable scene (Title overlay -> Gameplay -> Game Over)
├── ScriptableObjects/
│   ├── ColorPaletteConfig.asset
│   ├── DifficultyConfig.asset
│   └── GameBalanceConfig.asset
├── Scripts/
│   ├── Core/             # GameManager, GameState, ObjectPool, EventBus, SaveManager
│   ├── Gameplay/         # TurretController, ColorTower, DiscLayerView, Projectile, PoppedDisc, WaveSpawner, TargetingSystem
│   ├── Juice/            # CameraShake, HitStop, VFXManager, AudioManager, HapticsManager, TowerWobble
│   ├── UI/               # HUDController, ColorButtonBar, SafeAreaFitter, TitleOverlay, GameOverUI, SettingsUI
│   └── Editor/           # ProceduralSpriteGenerator, SceneBuilder, AndroidBuildScript
└── Tests/
    ├── EditMode/         # Stack logic, scoring/combo, wave generator, color match/penalty tests
    └── PlayMode/         # Tower pop/grow simulation, turret targeting, collision tests
```

### Core Systems Breakdown
- **Sprite-Stacking Engine (`ColorTower` + `DiscLayerView`):**
  - Logical stack stored as `List<DiscColor>` (bottom index `0`, top index `Count - 1`).
  - Visual discs stacked vertically with fixed `layerYOffset` (e.g., `0.24f` units).
  - **Depth Sorting:** Every tower updates its `SortingGroup` or base `sortingOrder` from `Mathf.RoundToInt(-transform.position.y * 100f)`, and disc `i` renders at `baseOrder + i + 1` (shadow at `baseOrder`). Lower towers always overlap higher towers cleanly.
  - **Spring Wobble:** Top-heavy horizontal sway scaled by normalized stack height (`(i / maxHeight)^1.5`), kicked on every hit, pop, or growth.
- **Pooling (`PoolManager`):**
  - Pre-warmed pools for `ColorTower`, `DiscLayerView`, `Projectile`, `PoppedDisc`, `PopRingVFX`, `FloatingText` to eliminate frame hitches on low/mid-tier Android phones.
- **Scoring & Combo System:**
  - Base layer pop = `100 × comboMultiplier`.
  - Full tower collapse bonus = `250 × towerInitialHeight × comboMultiplier`.
  - Rapid-fire streak timer (e.g., `2.2s` window) increments combo (`x1` → `x2` → ... → `x20`).
  - Wrong-color hit resets combo to `x1`, pushes a new disc onto the hit tower, and applies a stacking speed multiplier (`+20%`, capped).

---

## 4. Unity CLI & Automation Workflow

**Installed Unity Binary (Verified):**
```bash
UNITY="/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity"
PROJECT="/Users/usl-sz-0745/StackPop"
```
> **Note:** Unity Editor cannot open the same project simultaneously in GUI and CLI (`Temp/UnityLockfile`). Close the Unity Editor GUI before running `-batchmode` CLI commands.

### Planned CLI Commands
1. **Compile & Asset Generation / Scene Assembly:**
   ```bash
   "$UNITY" -batchmode -quit -projectPath "$PROJECT" \
     -executeMethod StackPop.Editor.ProjectSetupCLI.GenerateAssetsAndScene \
     -logFile Logs/cli-setup.log
   ```
2. **Run EditMode Unit Tests:**
   ```bash
   "$UNITY" -batchmode -runTests -projectPath "$PROJECT" \
     -testPlatform EditMode \
     -testResults Logs/editmode-results.xml \
     -logFile Logs/cli-editmode.log
   ```
3. **Run PlayMode Tests:**
   ```bash
   "$UNITY" -batchmode -runTests -projectPath "$PROJECT" \
     -testPlatform PlayMode \
     -testResults Logs/playmode-results.xml \
     -logFile Logs/cli-playmode.log
   ```
4. **Build Android Debug APK (for device testing):**
   ```bash
   "$UNITY" -batchmode -quit -projectPath "$PROJECT" \
     -buildTarget Android \
     -executeMethod StackPop.Editor.AndroidBuildScript.BuildDebugApk \
     -logFile Logs/cli-build-apk.log
   ```
5. **Build Android Release AAB (for Google Play Store):**
   ```bash
   "$UNITY" -batchmode -quit -projectPath "$PROJECT" \
     -buildTarget Android \
     -executeMethod StackPop.Editor.AndroidBuildScript.BuildReleaseAab \
     -logFile Logs/cli-build-aab.log
   ```

---

## 5. Step-by-Step Implementation Plan

### Phase 1 — Project Foundation & Android Configuration
- **Step 1.1:** Create clean `Assets/_Project/` folder structure and Assembly Definitions (`StackPop.Runtime`, `StackPop.Editor`, `StackPop.Tests.EditMode`, `StackPop.Tests.PlayMode`).
- **Step 1.2:** Configure Unity Android Player Settings (Package Name `com.shaanoo.stackpop`, Company `Shaanoo`, IL2CPP, ARM64, Min API 26, Target API Auto/35, 60 FPS, Portrait orientation lock, URP 2D mobile quality profile).
- **Step 1.3:** Define core ScriptableObject configs (`ColorPaletteConfig`, `GameBalanceConfig`, `DifficultyConfig`).
- **Step 1.4:** Build `GameManager` state machine (`Title`, `Playing`, `Paused`, `GameOver`), `SaveManager` (high score, settings), and generic `ObjectPool<T>`.

### Phase 2 — Crisp Tactile Visual Assets (Procedural / Vector-Style Sprites)
- **Step 2.1:** Build a Unity Editor procedural high-res sprite generator (`ProceduralSpriteGenerator.cs`) that outputs crisp, anti-aliased, dark-outlined PNG sprites matching the concept art:
  - Glossy 2.5D disc sprite (grayscale/white base tinted per color OR per-color pre-shaded sprites with top highlight, beveled rim, dark outline)
  - Soft elliptical shadow sprite
  - Turret base (4-footed mechanical housing) + rotating barrel + color core glow overlay
  - Glowing orb projectile + dashed circle perimeter ring + dashed aim line texture
  - Pop ring, paint splash droplet particles, and tactile 3D arcade push-button states (idle / pressed / selected halo)
  - Subtle off-white grid arena background texture
- **Step 2.2:** Pack gameplay sprites into a `SpriteAtlas` with mobile-friendly compression (ASTC).

### Phase 3 — Core Gameplay Loop (Sprite-Stacked Towers & Turret)
- **Step 3.1:** Implement `ColorTower` & `DiscLayerView`:
  - Stack data structure (`PopTop()`, `PushPenaltyLayer()`, `PeekTopColor()`)
  - Fake-3D vertical stacking, Y-based dynamic sorting order, drop shadow scaling
  - Marching inward toward `(0, 0)` with speed-up on penalty and distance-to-turret tracking
  - Spring-damped top-heavy tower wobble physics
- **Step 3.2:** Implement `TargetingSystem` & `TurretController`:
  - Auto-lock nearest tower + tap-on-tower manual target override
  - Smooth barrel rotation toward target + dashed aim line renderer
  - Active color state, barrel core glow tinting, muzzle recoil animation, firing cooldown tuned for rapid chains
- **Step 3.3:** Implement `Projectile` & Collision Resolution:
  - Fast homing/aimed orb projectile with color trail
  - **Match Hit:** Pop top disc → spawn `PoppedDisc` flying arc, shrink tower, award score + combo, trigger collapse if empty
  - **Mismatch Hit:** Grow tower (+1 disc on top), boost tower speed, flash warning, reset combo
- **Step 3.4:** Implement `WaveSpawner` & Escalating Difficulty:
  - Spawn towers from off-screen/arena perimeter angles with spacing so towers don't stack on top of each other
  - Wave 1–2: 3 colors (Red, Blue, Yellow), heights 2–4
  - Wave 3+: Unlock 4th color (Green), taller stacks (3–7+), faster cadence, occasional mini-boss tall towers (8–10 layers)
  - Danger check: Tower enters turret perimeter ring → Game Over (or shield/heart system if desired)

### Phase 4 — Game Feel ("Juice"), Audio & Haptics
- **Step 4.1:** Popped disc parabolic physics arc (random outward impulse, upward pop, spin rotation, gravity fall, fade-out).
- **Step 4.2:** Hit VFX: radial shockwave ring, directional paint splash burst, tower squash-and-stretch on hit/grow, micro camera shake, subtle 20–30ms hit-stop on full tower collapse.
- **Step 4.3:** Floating score popups (`+300`, `COLLAPSE!`, `GROW!`) and perimeter ring warning pulse when any tower gets close.
- **Step 4.4:** Procedural / synthesized crisp AudioManager (musical ascending pitch-shifted pop chimes per combo step, collapse boom, wrong-hit buzz, button click) + Android HapticsManager.

### Phase 5 — Mobile UI, HUD & Full Scene Flow
- **Step 5.1:** Build `MainGame.unity` via automated scene assembly + prefab wiring (verifiable via Unity CLI).
- **Step 5.2:** Implement HUD matching the mockup:
  - Top center: bold animated Score counter + glowing `xN COMBO!` pill badge + Wave indicator
  - Bottom center: tactile 3D arcade color buttons (3 buttons → smoothly reveals 4th Green button at Wave 3+) with active halo & press feedback
  - Pause button, `SafeAreaFitter` for all Android aspect ratios (16:9, 19.5:9, 20:9, tablets)
- **Step 5.3:** Implement Title Overlay (tap-to-play right over live animated arena), Pause Menu, Settings Modal (SFX, Music, Haptics, Colorblind Icons, Control Mode), and Game Over screen (Score, Best Score, Max Combo, Towers Popped, Instant Restart).

### Phase 6 — Automated Testing & Optimization
- **Step 6.1:** Write EditMode unit tests (stack pop/grow logic, combo/score math, wave difficulty curves, save persistence) and run via Unity CLI.
- **Step 6.2:** Write PlayMode integration tests (projectile match pops layer, mismatch grows & speeds up tower, turret auto-target switching, game over trigger) and run via Unity CLI.
- **Step 6.3:** Mobile performance pass: verify zero GC spikes, batch count / SetPass calls via SpriteAtlas, touch responsiveness, and memory footprint.

### Phase 7 — Android Build & Google Play Store Release Prep
- **Step 7.1:** Create `AndroidBuildScript.cs` supporting CLI builds for both Debug `.apk` and Release `.aab`.
- **Step 7.2:** Configure Android adaptive app icon, splash screen, versionCode/versionName, ProGuard/R8 & IL2CPP symbols export (`symbols.zip` for Play Console crash reporting).
- **Step 7.3:** Generate upload keystore (stored securely outside git) and produce a signed Release `.aab`.
- **Step 7.4:** Verify `.apk` on Android device/emulator and complete Google Play Console checklist (Store listing graphics, Data Safety form, Privacy Policy, Internal Testing track upload).

---

## 6. Phase 8 — Gameplay & Depth Enhancement Update (v0.2)

Based on live `Pixel_9` playtesting, the following depth and pacing upgrades elevate StackPop from prototype to addictive arcade loop:

1. **Silky-Smooth Capped Pacing Curve:**
   - **Wave 1 Gentle Start:** Begins with 1 tower (height 2–3) at `0.34` units/sec, max 2 simultaneous towers, `3.4s` spawn interval, plus a subtle onboarding pulse on the matching color button for the first 2 shots.
   - **Gradual Ramp → Fair Skill Cap:** Speed ramps smoothly (`+0.055`/wave) and **caps at `0.86` units/sec** (Wave 10+); spawn interval ramps from `3.4s` down to a **`1.25s` cap**; max simultaneous towers scales `2 → 6` cap. High waves get exciting through tower variety and stack height rather than impossible speed.
2. **3-Heart Shield + EMP Knockback:**
   - Player turret has 3 Shield Hearts. A tower breach costs 1 shield, destroys the breaching tower, and unleashes an EMP blast knocking all other towers backward for clutch comebacks. Collapsing a Boss Tower restores `+1` Shield (up to 3).
3. **Combo-Charged FEVER BURST:**
   - Every accurate pop charges the Fever bar (14 pops to fill). At 100%, a Golden Shockwave sweeps the arena, popping the top 2 layers off *every* active tower in a fountain of spinning discs + bonus points.
4. **Special Tower Archetypes & Modifiers:**
   - **Armored Discs (Wave 4+):** 2-HP metallic-rimmed layers that crack on the first matching hit and pop on the second (satisfying double-tap rhythm).
   - **Chill / Freeze Discs (Wave 2+):** Icy-rimmed bonus layers that slow all towers to `40%` speed for `3.5s` when popped.
   - **Speedster Towers (Wave 5+):** Short (`2–3` layers), swift (`1.35×` speed) priority targets that reward manual tap-to-lock sniping.
   - **Giant Wobbler Boss Stacks (Waves 3, 6, 9...):** Huge `8–10` disc crowned skyscrapers marching slowly (`0.62×` speed) with dramatic wobble, massive collapse payout, and `+1` Shield recovery.

---

## 7. Phase 9 — 3D Visual, Machine Design, Flowing Background & Settings Polish (v0.3)

1. **Bug Fix (Verified):** Fixed Y-depth sorting order so upper-screen towers never hide behind `ArenaGridBackground`.
2. **Deeper Fake-3D Stacks:** Chunkier 2.5D cylindrical disc proportions, baked under-disc contact ambient occlusion shadow, multi-band specular plastic lighting, angled ground shadows, and springy drop-in spawn bounce.
3. **3D Isometric Mech Turret & Gun Design:** Sculpted beveled 2.5D pedestal with 4 armored legs, recessed glowing energy core, 3D dome + twin-rail cannon barrel + heavy muzzle brake, colored muzzle flash bursts, and gentle idle hydraulic breathing.
4. **Flowing Studio Tabletop Background:** Radial lit porcelain-to-slate studio vignette, dual-scale architectural grid with soft crosshair intersections, etched floor radar rings, and slow-drifting ambient light motes (shifting cyan during Chill and gold during high combos).
5. **Redesigned Life HUD & Flowing 3D Settings UI:** 3D beveled glossy push-buttons, spring-animated modal cards & banners, sleek capsule Life bar with beveled crystal Shield-Hearts + turret shield aura, proper sliding ON/OFF toggle switches in Settings, and a procedural upbeat background music loop.

---

## 8. Phase 10 — Midnight Neon Night Mode & React/Tailwind UI Overhaul (v0.4)

Complete visual transformation into a sleek, glowing **Night Mode** arcade experience styled like a modern **React + Tailwind CSS / shadcn** app:
1. **Midnight Obsidian Night Arena (`slate-950` `#080C18`):** Deep midnight cyber-navy floor, soft glowing indigo radial spotlight around the turret, glowing blueprint grid lines + crosshairs, and floating cyan/violet/gold starlight motes.
2. **High-Contrast Glowing 3D Stacks & Dark-Ops Mech Turret:** Vivid neon-glossy 3D discs (`Red #FF4757`, `Blue #3B82F6`, `Yellow #FBBF24`, `Green #10B981`) with bright specular rims & dark shadows that pop dramatically on dark mode; sleek gunmetal-titanium Night-Ops Mech turret with glowing plasma core.
3. **Tailwind Dark Glassmorphic UI System & Crisp Vector Icon Pack:**
   - Custom bundled `Roboto-Black`, `Roboto-Bold`, `Roboto-Medium` fonts (replacing default Arial).
   - 12 procedural anti-aliased Lucide-style icons (`Gear`, `Pause`, `Play`, `Restart`, `Home`, `Sound`, `Music`, `Vibrate`, `Shapes`, `Bolt`, `Trophy`, `Close`) + true circular toggle knobs (`Circle.png`).
   - Dark glassmorphic cards (`bg-slate-900/95 border border-white/10 rounded-3xl`), tinted icon badge rows (`bg-slate-800/80 rounded-2xl`) with titles + helpful subtitles, clean segmented control toggle for Fire Mode, and glowing dark-rim 3D arcade color buttons.

---

## 9. Phase 11 — Retention, Tactical Depth & Neon Bloom Overhaul (v0.5)

1. **Pop Coins, Theme/Skin Shop & Run Missions:**
   - Persistent Pop Coins earned from collapses, Bosses, Fever Bursts, and progressive Missions (`MissionManager`).
   - Tailwind dark-glass **Shop Modal** with 4 live-switching Arena Themes (*Midnight Neon*, *Synthwave Magenta*, *Emerald Matrix*, *Classic Daylight*) and 4 Turret Skins (*Night-Ops Titanium*, *Gold Prime*, *Cyber Crimson*, *Frost Striker*).
   - **Missions & Lifetime Stats Modal** tracking Total Towers, Total Layers, Bosses Defeated, Highest Wave, Best Combo, and Shot Accuracy %.
2. **Tactical Gameplay Upgrades:**
   - **Bomb / Chain-Reaction Discs (Wave 3+):** Glowing fiery-ringed layer that blasts nearby towers within `3.2` units on pop, stripping their top layer in a chain explosion.
   - **On-Demand FEVER Button:** Charges to 100% and transforms into a pulsing golden `FEVER READY! TAP!` button so players can fire the Golden Shockwave at the exact clutch moment.
   - **Combo Decay Timer Bar:** Crisp glowing countdown line right under `xN COMBO!`.
   - **Resume `3-2-1` Countdown & Wave Mechanic Intro Banners.**
3. **Neon Bloom & Adaptive Audio-Visual Juice:**
   - **URP 2D Bloom Post-Processing** (`Volume` + `Bloom` enabled on `Main Camera`) for true neon arcade glow.
   - **Adaptive Dynamic Music** (synchronized high-combo synth arpeggio layer at `x5+` + dreamy pitch dip during Chill Slow-Mo).
   - **Edge Warning Chevrons** highlighting approaching Bosses & Speedsters at the arena perimeter.

---

## 10. Phase 12 — Tightened Coin Economy & 20-Item Illustrated Cosmetic Shop (v0.6)

1. **Balanced Coin Economy:** Reduced earn rates (`1` coin/tower, `12`/Boss, `4`/Fever, `15–45`/Mission) so every unlock feels meaningful and rewarding.
2. **Expanded Cosmetic Roster (20 Collectibles):**
   - **10 Arena Themes** (`Free` → `250` → `450` → `700` → `1,000` → `1,400` → `1,900` → `2,600` → `3,500` → `5,000` Coins) across Rare, Epic, Legendary, and Mythic tiers.
   - **10 Turret Skins** (`Free` → `300` → `550` → `850` → `1,200` → `1,650` → `2,200` → `3,000` → `4,000` → `5,500` Coins).
3. **Custom Rendered Shop Preview Art & Smooth Scroll UI:**
   - Procedurally generates 20 crisp `144×144` rounded preview thumbnails (each Theme shows its real glowing grid, radial spotlight & mini-stack; each Skin shows its real painted 2.5D mech turret + cannon!).
   - Smooth touch-scrollable `ScrollRect` Shop list with rarity badges (`RARE` / `EPIC` / `LEGENDARY` / `MYTHIC`) and crisp coin icons on price buttons.

---

## 11. Phase 13 — Infinite Auto-Level Builder & Dual Mode (v0.7)

1. **Dual Game Modes:**
   - **Levels Mode (Campaign):** Infinite deterministic stages (`Level 1 → ∞`) with per-level tower objectives, progress bar, 1–3 Star victory ratings, and bonus Coins.
   - **Endless Mode (Infinity):** Preserves infinite wave survival alongside Levels from the Title screen.
2. **Sawtooth Auto-Level Algorithm (`LevelGenerator`):**
   - **Cadence Rule:** Levels `1–5` Normal → **`6` HARD** → `7–10` Normal (post-spike breather then climbing) → **`11` SUPER HARD** → `12–15` Normal → **`16` HARD** → `17–20` Normal → **`21` SUPER HARD** → repeating infinitely (`(level - 1) % 10 == 5` Hard; `(level - 1) % 10 == 0 && level > 1` Super Hard).
   - **Tier-Scoped Mechanics:** Hard/Super Hard spikes only combine mechanics unlocked up to that level (1–2: 3 colors; 3–4: +Chill; 5–6: +Green & Bombs + Mini-Boss; 7–8: +Armor; 9–11: +Speedsters + Giant Boss Finale).
   - **Deterministic Seed & Fair Speed Cap:** Same level number always generates the same fair challenge on retry, with humanly playable speed plateaus on high levels and `2×` / `3×` Coin clear bonuses on Hard / Super Hard levels.

---

## 12. Phase 14 — Second Chance Revives, Pre-Run Booster Modal & 4 Candy-Crush Power-Ups (v0.8)

1. **Second Chance Revive ("Buy Extra Life" on Defeat):**
   - Triggers in both **Levels Mode** and **Endless Mode** when the last Shield Heart breaks.
   - Up to **3 Revives per run** with escalating coin prices: **1st: `750` Coins**, **2nd: `1,000` Coins**, **3rd: `1,200` Coins**.
   - Restores `+1` Shield Heart, triggers a safety **EMP Shockwave** (destroys breaching tower & pushes others back), and plays a `3-2-1` resume beat. Includes `"NO THANKS"` skip to Game Over.
2. **Pre-Run Tactical Booster Pop-Up Modal (Every Game Run):**
   - Appears whenever launching a Campaign Level or Endless Run so players can arm optional Coin boosters before hitting `START`:
     - **Cryo Freeze Start (`250` Coins):** Towers spawn slower for 10s + adds `+1` Freeze charge.
     - **Aegis +1 Shield (`400` Coins):** Start with **4 Shield Hearts** instead of 3 (HUD adapts cleanly to 4 hearts).
     - **Instant Fever (`300` Coins):** Start with the Fever Bar **100% charged** & pulsing ready immediately.
     - **2× Coin Surge (`350` Coins):** Doubles (`2×`) all Pop Coins earned during that run.
3. **4 Candy-Crush-Style In-Game Power-Ups (Auto-Earned via Gameplay & Missions):**
   - Sleek **4-slot Power-Up Dock** on the Gameplay HUD with live inventory counts (`×N`):
     - **❄️ Cryo Freeze (`Freeze`):** Instantly slows all active towers by 70% for `5.0s`.
     - **🎯 Color Nuke (`ColorPop`):** Instantly pops every top disc matching your active turret color across the entire arena.
     - **💥 Shockwave Blast (`Blast`):** EMP pulse pushing all towers back and stripping 1 top layer off every active tower.
     - **🌈 Prism Rainbow (`Prism`):** `6.0s` of Rainbow Wildcard shots — every shot pops ANY top color (and cracks armor) with zero wrong-color penalties!
   - **Automatic Drop Loop:** Starter pack (`1×` each) + automatic drop on every Level Clear (`+1` Normal, `+2` Hard, `+3` Super Hard) + `+1` drop every 3 Endless Waves survived + Mission Star rewards!

---

## 13. Phase 15 — Upward Snake-Ladder Level Map, 20×3 Clash Missions & 100 Achievement Badges (v0.9)

1. **Upward Snake & Ladder Saga Level Map:**
   - Dedicated **Map** button on the Title Screen opening a vertical scrollable S-curve winding path ascending **upwards** (`Level 1` at the bottom → infinite unlocked frontier upward).
   - Glowing neon path connectors linking each node, per-level **`★ ★ ★`** rating persistence, fiery Orange **`HARD • 2x`** milestone nodes (`6, 16, 26…`), Crimson **`SUPER • 3x`** boss nodes (`11, 21, 31…`), pulsing active frontier indicator, and **tap-any-unlocked-level** replay (opens Pre-Run Booster Modal without regressing frontier progress).
2. **Clash-of-Clans-Style 20 Missions × 3 Stars (`60` Total Star Tiers):**
   - All **20 Missions** track simultaneously across **★ / ★★ / ★★★** progressive tiers (`60` claimable milestones total).
   - Mission cards feature 3 filling Star slots, live progress bar, **Coins + Power-Up Drops** rewards, manual emerald **`CLAIM`** button, and a pulsing red notification dot on the Title Screen when rewards await.
3. **100 Collectible Achievement Badges (Trophy Wall):**
   - **100 distinct Badges** organized into **10 Categories × 10 Badges** across 6 visual rarity tiers (**Bronze → Silver → Gold → Platinum → Diamond → Mythic**): Popping Mastery, Tower Demolition, Campaign Saga, Hard/Super Hard Slayer, Star Perfectionist, Combo & Precision, Endless Legend, Specials & Boss Hunter, Tactics & Survival, and Collector & Wealth.
   - Dedicated **Badges Tab** with category filter pills, `UNLOCKED X / 100` progress bar, tiered badge emblems, bonus Coins per unlock, and live `"BADGE UNLOCKED!"` gameplay toasts.

---

## 14. Phase 16 — Illustrated Saga World Map, Candy-Crush Bubble UI & Ergonomic Tap Buttons (v0.9)

1. **Full-Screen Illustrated Winding Cobblestone Saga Map (`ProceduralSagaMapGenerator` + `LevelMapModalController`):**
   - Seamlessly vertically-tiling painterly world artwork (`SagaMapBg.png`) featuring a beveled cobblestone S-curve road, warm coral raised curbs, curved emerald gardens, glowing cyan plasma fountain, twilight crystal shrine, miniature StackPop monument, arcade pavilion, and glowing warm golden street lanterns.
   - Glossy 3D Candy-Bubble level nodes aligned pixel-perfectly along the exact road centerline with floating top glass header, 3-Star pill badges, and pulsing active level beacon.
2. **Glossy 3D Candy-Crush Bubble Language (`BubbleOrb.png`):**
   - Translucent 3D candy-glass sphere with curved top-left specular crescent, sparkle dot, bottom bounce light, and drop shadow applied across Level Map Nodes, Pre-Run Booster Bubbles, In-Game 4-Slot HUD Power-Up Bubbles, and Bottom Color Tap Buttons.
3. **Redesigned Horizontal Pre-Run Power-Up Picker (`PreRunBoosterModalController`):**
   - Compact horizontal 4-Bubble row (Cryo, +1 Shield, Instant Fever, 2× Coins) with glow halo, armed emerald checkmark bubble, coin price pills, and live info strip.
4. **Tighter, Cleaner Tap Color Buttons (`ColorArcadeButton` + `GameUIController`):**
   - Reduced button radius (`146px` for 3 colors / `134px` for 4 colors), replaced oversized outer socket with sleek tight dark-glass ring + glossy `BubbleOrb` cap, and tightened bottom HUD spacing for maximum arena visibility.

---

## 15. Phase 17 — Full UI Polish, 3D Bubbly Stars, Balanced Pill Radii & Safe Area Pass (v0.10.0)

1. **Balanced Pill Radii & Glossy 3D Candy-Bubble Buttons (`ProceduralSpriteGenerator` + `ProceduralIconGenerator`):**
   - Rebuilt `UiPill.png`, `UiPill3D.png`, and `GlassPillDark.png` with balanced 4-side 9-slice corner borders (eliminating squashed football-shaped coin/price/badge pills app-wide) and glossy 3D Candy-Crush bubble bevels on all primary CTAs and circular icon buttons (`BubbleOrb`).
   - Enforced `SpriteMeshType.FullRect`, 10% transparent perimeter buffer on `SoftGlow.png`, and `8px` SpriteAtlas padding to guarantee zero edge-bleed artifacts on glowing halos.
2. **3D Puffed Bubbly Stars (`Star3D.png` & `Star3DEmpty.png`):**
   - Procedurally generated beveled, glossy 3D golden candy stars and recessed 3D dark-slate empty sockets, deployed across the **Saga Level Map** (curved 3-star arc beneath cleared pins), **Progress Hub** (`20×3` Clash Missions), **Level Complete**, and **Title Screen**.
3. **Progress Hub & Shop Clipping Fix + Larger Mobile Typography:**
   - Fixed `ScrollRect` content rect offset (`offsetMin/offsetMax/sizeDelta = Vector2.zero`) across Progress Hub and Shop so cards render symmetrically with zero left-edge clipping, enlarged fonts across cards and modals for effortless mobile readability, and cleanly hid `0%` progress fill slivers.
4. **Upgraded Saga Map Medallion Pins & Visual Low-Text Popups:**
   - Upgraded Saga Map nodes into white/gold-rimmed 3D Bubble Medallions with clearly legible frosted locked pins and curved 3D stars.
   - Streamlined Second Chance (`CONTINUE?`) and all modals into low-text, visual-first cards, moved HUD Power-Up count badges to the top-right corner (zero label overlap), and enforced guaranteed top & bottom Android safe-area margins (`SafeAreaFitter`).

---

## 16. Phase 18 — Google Play Billing (Unity IAP) & Google AdMob Monetization (v0.11.0)

1. **Google Play Policy–Compliant Billing Architecture (`IapCatalog` + `IapManager`):**
   - Auto-activates native `UnityEngine.Purchasing` (`STACKPOP_UNITY_IAP` via `StackPop.Runtime.asmdef` `versionDefines`) once `com.unity.purchasing` is installed, with built-in UPI/GPay/PhonePe/Cards support via Google Play Billing + safe interactive **Google Play Test Checkout** fallback for local QA.
   - **6 Play Store SKUs:** `Remove Ads` (`₹149`, permanent interstitial removal + `500` Coins), One-Time `Starter Pack` (`₹99`, `1,200` Coins + `2×` all 4 Power-Ups), and 4 Coin Packs (`500` `₹49`, `1,500` `₹129`, `4,000` `₹299` *POPULAR*, `10,000` `₹599` *BEST VALUE*).
   - Full **`Restore Purchases`** support inside both **Shop → COINS** and **Settings**.
2. **Google AdMob Rewarded & Paced Interstitials (`AdManager` + `MonetizationConfig`):**
   - Native `GoogleMobileAds.Api` bindings (`#if STACKPOP_ADMOB`) pre-configured with Google's official Android Test Ad Unit IDs in `Assets/_Project/Resources/MonetizationConfig.asset` + interactive full-screen **AdMob Test Ad Player** fallback for safe emulator QA.
   - **3 High-Value Rewarded Placements:** Shop **`+150 FREE COINS`** (45s cooldown), Second Chance **`FREE REVIVE • WATCH AD`** (`1×` per run alongside Coin Revives), and Level Complete **`2× COINS` Multiplier**.
   - **Gentle Interstitial Pacing:** Between runs only (every 3 runs after Level 2, 90s cooldown, **permanently suppressed** once `Remove Ads` is owned).
3. **Go-Live Documentation (`MONETIZATION_SETUP.md`):**
   - Complete 3-step Play Console & AdMob console launch guide covering SKU creation, AdMob App/Unit ID wiring, License Testing, and Play Store Data Safety checklist.
