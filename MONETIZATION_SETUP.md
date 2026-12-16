# StackPop — Google Play Billing (Unity IAP) & Google AdMob Setup Guide

StackPop (`com.shaanoo.stackpop`) ships with a **100% Google Play Policy–compliant** monetization architecture built for **Google Play Billing** (which natively supports **UPI, GPay, PhonePe, Paytm, Debit/Credit Cards, and NetBanking** in India + global local currencies) and **Google AdMob**.

Right now, local/QA builds run cleanly in **Safe Test Mode** (interactive Google Play Test Checkout + AdMob Test Ad Player) so you can test every single purchase, revive, and rewarded ad flow on your emulator or phone without risking an AdMob policy violation.

Follow these **3 steps** when you are ready to switch to live Google Play Store revenue:

---

## Step 1 — Enable Live Google Play Billing (`Unity IAP`)

1. Open StackPop in **Unity Editor** (`6000.7.0f1`).
2. Go to **Window → Package Manager → Unity Registry**.
3. Search for **In-App Purchasing** (`com.unity.purchasing`, version `4.12+`) and click **Install**.
   - **Zero code changes required!** `Assets/_Project/Scripts/StackPop.Runtime.asmdef` automatically detects `com.unity.purchasing` via `versionDefines` and activates `#define STACKPOP_UNITY_IAP` inside `IapManager.cs`.
4. In **Google Play Console → Monetize → Products → In-app products**, create these **6 exact Product IDs**:

| Product ID (SKU) | Type | Recommended India Price | Global USD | Reward Granted Automatically |
| :--- | :--- | :--- | :--- | :--- |
| `com.shaanoo.stackpop.remove_ads` | **Non-Consumable** (One-time) | ₹149 | $1.99 | Removes all forced interstitials forever + **500 Coins** |
| `com.shaanoo.stackpop.starter_pack` | **Non-Consumable** (One-time) | ₹99 | $0.99 | **1,200 Coins** + **2× Every Power-Up** (8 Power-Ups) |
| `com.shaanoo.stackpop.coins_500` | **Consumable** | ₹49 | $0.49 | **500 Pop Coins** |
| `com.shaanoo.stackpop.coins_1500` | **Consumable** | ₹129 | $1.49 | **1,500 Pop Coins** (+20% bonus) |
| `com.shaanoo.stackpop.coins_4000` | **Consumable** | ₹299 | $2.99 | **4,000 Pop Coins** (Most Popular) |
| `com.shaanoo.stackpop.coins_10000` | **Consumable** | ₹599 | $6.99 | **10,000 Pop Coins** (Best Value) |

> **Note:** Prices shown in the Shop automatically switch to each user's live localized Google Play currency (`metadata.localizedPriceString`) once Play Billing connects!

---

## Step 2 — Enable Live Google AdMob (`Google Mobile Ads Unity Plugin`)

1. Create your Android app (`com.shaanoo.stackpop`) in the **[Google AdMob Console](https://admob.google.com/)** and create **2 Ad Units**:
   - **Rewarded Ad Unit** (used for *Free Ad Revive*, *Level Complete 2× Coins*, and *Shop +150 Free Coins*)
   - **Interstitial Ad Unit** (used for gentle between-run breaks — every 3 runs after Level 2, 90s cooldown, disabled permanently if *Remove Ads* is owned)
2. Download and import the official **`GoogleMobileAds.unitypackage`** from [Google Mobile Ads Unity Releases](https://github.com/googleads/googleads-mobile-unity/releases).
3. In Unity:
   - Go to **Assets → Google Mobile Ads → Settings**, enable **Google AdMob**, and paste your **Android AdMob App ID** (`ca-app-pub-XXXXXXXXXXXXXXXX~YYYYYYYYYY`).
   - Open `Assets/_Project/Resources/MonetizationConfig.asset` in the Inspector:
     - Paste your **Android Prod App ID**, **Prod Rewarded ID**, and **Prod Interstitial ID**.
     - Keep **`Use Test Ads = true`** while testing on your own devices (Google bans accounts that click live ads during dev!). Flip **`Use Test Ads = false`** right before generating your final Release `.aab`.
   - Go to **Project Settings → Player → Android → Other Settings → Scripting Define Symbols** and add:
     ```
     STACKPOP_ADMOB
     ```
   - `AdManager.cs` will automatically compile against `GoogleMobileAds.Api` (`RewardedAd` & `InterstitialAd`) with automatic preload/reload and main-thread reward callbacks!

---

## Step 3 — Pre-Launch Play Console Checklist

- **License Testers:** Add your Gmail account under **Play Console → Setup → License testing** so you can test real Google Play UPI/Card billing sheets for ₹0 before publishing!
- **AdMob Test Device:** Add your phone's Advertising ID as a Test Device in AdMob Console while verifying live builds.
- **Data Safety & Ads Declaration:** In Google Play Console → **App content**, mark **"Yes, my app contains ads"** and declare **AdMob** & **Google Play Billing** in the Data Safety form.
- **Restore Purchases:** Already wired inside both **Shop → COINS** and **Settings → Restore Purchases** for Play Store policy compliance.
