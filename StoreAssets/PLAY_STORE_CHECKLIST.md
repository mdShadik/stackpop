# StackPop — Google Play Console 11-Task Setup Checklist

Use this copy-paste guide to complete every single item under **Dashboard → Finish setting up your game** in ~5 minutes!

---

## 1. Set privacy policy
- **Privacy policy URL:** `https://<your-vercel-domain>/privacy`
  *(Deploy the `website/` folder to Vercel — takes 60 seconds, 100% free — then paste `https://<your-site>.vercel.app/privacy` here!)*

## 2. Sign-in details (App access)
- Select: **"All functionality in my app is available without any access restrictions"**
  *(StackPop requires zero login/signup — players jump straight into gameplay!)*

## 3. Ads
- Select: **"Yes, my app contains ads"** *(we integrate Google AdMob Rewarded & Interstitial ads).*

## 4. Content rating (IARC Questionnaire)
- Enter your developer support email address.
- **Category:** **Game**
- Answer **No** to: Violence (cartoon/abstract arcade popping of colored rings is *not* realistic violence — if asked about cartoon/fantasy violence with no characters/blood, answer **No**), Sexuality, Language, Controlled Substances, Gambling, User Interaction, Shares Location, Digital Purchases → **Yes** *(we have in-app purchases of virtual Pop Coins & Remove Ads!)*, Unrestricted Web Access → **No**.
- Click **Save → Next → Submit** → Rated **Everyone / PEGI 3 / 3+**.

## 5. Target audience
- **Target age group:** Check **`13–15`**, **`16–17`**, and **`18 and over`**.
  > **IMPORTANT:** Do **NOT** check ages under 13 (`5 and under`, `6–8`, `9–12`)! Keeping target audience `13+` keeps StackPop compliant with standard Google AdMob without triggering strict Google Play Families Policy ad-SDK restrictions.
- **Could your store listing unintentionally appeal to children?** Select **"No"**.

## 6. Data safety
1. **Does your app collect or share any of the required user data types?** → Select **Yes** *(required because Google AdMob & Google Play Billing SDKs process Advertising ID, Purchase History, and Crash/Diagnostic data)*.
2. **Is all of the user data collected by your app encrypted in transit?** → **Yes** *(HTTPS/TLS used by Google Play Billing & Google AdMob)*.
3. **Do you provide a way for users to request that their data is deleted?** → Select **"My app does not allow users to create an account"** *(all game progress is stored strictly on-device via Unity PlayerPrefs)*.
4. **Data Types to check:**
   - **Device or other IDs** → *Collected & Shared* → Purposes: **Advertising or marketing**, **Analytics**, **Fraud prevention, security, and compliance** *(used by Google AdMob)*.
   - **Financial info → Purchase history** → *Collected* → Purposes: **App functionality**, **Fraud prevention, security, and compliance** *(used by Google Play Billing for IAPs & Restore Purchases)*.
   - **App info and performance → Crash logs & Diagnostics** → *Collected* → Purposes: **Analytics**, **App functionality** *(Google Play & AdMob SDK stability)*.
   - Mark collected data as **Processed ephemerally / Not linked to user identity** where prompted, and **User cannot opt out of required billing/diagnostic collection** (or opt-out available via Android Reset Advertising ID).

## 7. Government apps
- Select: **"No"**

## 8. Financial features
- Select: **"My app doesn't provide any financial features"** *(in-game virtual coins sold via Google Play Billing are NOT financial services)*.

## 9. Health
- Select: **"My app doesn't have any health features"**

## 10. Select an app category and provide contact details
- **App or game:** **Game**
- **Category:** **Arcade**
- **Tags (pick up to 5):** `Arcade`, `Casual`, `Shooter`, `Single player`, `Offline`
- **Store listing contact details:**
  - **Email address:** Your developer support email
  - **Website:** `https://<your-vercel-domain>` *(CRITICAL: Putting your Vercel URL here allows Google AdMob to automatically verify `https://<your-vercel-domain>/app-ads.txt`!)*
  - **Phone:** Optional (leave blank)

## 11. Set up your Store Listing

- **App name (max 30 chars):**
  ```
  StackPop: Color Tower Shooter
  ```
- **Short description (max 80 chars — 74 chars used):**
  ```
  Aim, shoot & pop 3D color towers layer by layer! Infinite levels & combos!
  ```
- **Full description (copy-paste ready):**
  ```
  STACKPOP — Aim, Pop & Collapse 3D Color Stacks!

  Enemies aren't flat circles — they are towering 3D-looking color stacks marching straight toward your defense turret! Tap the matching color to blast the top layer flying off in a juicy arc, physically shrinking the tower and exposing the next color underneath. Hit the wrong color and the tower grows taller and charges faster!

  Rapid-firing Red → Blue → Yellow → Green to collapse a giant wobbling stack in half a second feels incredible.

  KEY FEATURES
  • Infinite Saga Campaign & Illustrated Map — Battle through endless hand-balanced levels with Hard (2x Coins) and Super Hard (3x Coins) boss milestones, and earn 3D golden stars on every stage!
  • Endless Infinity Mode — Test your reflexes against escalating waves featuring Ice Chill discs, Explosive Chain Bombs, 2-Hit Armored discs, Speedsters, and Giant Boss Towers.
  • Tap-to-Lock Precision Targeting — Auto-targets the closest threat, or tap any stack directly to lock on and snipe dangerous Bosses first!
  • Tactical Power-Ups & Boosters — Freeze the arena with Cryo Freeze, wipe matching tops with Color Nuke, push back swarms with Shockwave Blast, or unleash Prism Rainbow wildcard shots!
  • 60-Star Missions & 100 Collectible Badges — Track 20 multi-tier missions and unlock 100 Bronze-to-Mythic achievement badges.
  • Midnight Neon Customization Shop — Unlock 10 glowing Arena Themes and 10 custom 3D Mech Turret Skins using Pop Coins earned through play.
  • Play Anywhere — Crisp 60 FPS portrait arcade gameplay built for one-handed or two-thumb sessions, plus Colorblind Symbols accessibility mode.

  Ready to collapse the stack? Download StackPop and start popping!
  ```

- **Upload Graphics (from `StoreAssets/`):**
  - **App icon (`512×512`):** `StoreAssets/AppIcon-512x512.png`
  - **Feature graphic (`1024×500`):** `StoreAssets/FeatureGraphic-1024x500.png`
  - **Phone screenshots (upload all 6):** `StoreAssets/Screenshots/01_Title.png` through `06_Shop.png`
