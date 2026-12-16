using UnityEngine;

namespace StackPop
{
    [CreateAssetMenu(fileName = "SpriteLibrary", menuName = "StackPop/Sprite Library")]
    public class SpriteLibrary : ScriptableObject
    {
        [Header("Typography")]
        public Font fontBlack;
        public Font fontBold;
        public Font fontMedium;

        [Header("Discs & Modifiers")]
        public Sprite discRed;
        public Sprite discBlue;
        public Sprite discYellow;
        public Sprite discGreen;
        public Sprite armorOverlay;
        public Sprite armorCrackOverlay;
        public Sprite iceOverlay;
        public Sprite bombOverlay;
        public Sprite bossCrown;

        [Header("Arena & Turret")]
        public Sprite shadow;
        public Sprite turretBase;
        public Sprite turretBarrel;
        public Sprite turretBarrelGlow;
        public Sprite muzzleFlash;
        public Sprite dashedRing;
        public Sprite targetReticle;
        public Sprite arenaGridTile;
        public Sprite studioVignette;
        public Sprite ambientMote;

        [Header("Projectiles & VFX")]
        public Sprite projectileOrb;
        public Sprite popRing;
        public Sprite splashDroplet;
        public Sprite edgeChevron;

        [Header("UI Surfaces & Buttons")]
        public Sprite arcadeBtnBase;
        public Sprite arcadeBtnCap;
        public Sprite softGlow;
        public Sprite uiPill;
        public Sprite uiPill3D;
        public Sprite heartFull;
        public Sprite heartEmpty;
        public Sprite roundedCard;
        public Sprite circle;
        public Sprite bubbleOrb;
        public Sprite star3D;
        public Sprite star3DEmpty;
        public Sprite sagaMapBg;
        public Sprite glassCardDark;
        public Sprite glassRowDark;
        public Sprite glassPillDark;
        public Sprite glassIconBox;

        [Header("UI Vector Icons (Lucide-Style)")]
        public Sprite iconGear;
        public Sprite iconPause;
        public Sprite iconPlay;
        public Sprite iconRestart;
        public Sprite iconHome;
        public Sprite iconSound;
        public Sprite iconMusic;
        public Sprite iconVibrate;
        public Sprite iconShapes;
        public Sprite iconBolt;
        public Sprite iconTrophy;
        public Sprite iconClose;
        public Sprite iconShop;
        public Sprite iconCoin;
        public Sprite iconChart;
        public Sprite iconCheck;
        public Sprite iconStar;
        public Sprite iconInfinity;
        public Sprite iconFlame;
        public Sprite iconSnowflake;
        public Sprite iconCrosshair;
        public Sprite iconExplosion;
        public Sprite iconPrism;
        public Sprite iconMap;
        public Sprite iconShield;
        public Sprite iconBadge;
        public Sprite iconVideoAd;
        public Sprite iconNoAds;

        public Sprite GetPowerUpIcon(PowerUpType type)
        {
            return type switch
            {
                PowerUpType.Freeze => iconSnowflake,
                PowerUpType.ColorPop => iconCrosshair,
                PowerUpType.Blast => iconExplosion,
                PowerUpType.Prism => iconPrism,
                _ => iconBolt
            };
        }

        [Header("Shop Custom Preview Artwork")]
        public Sprite[] themePreviews;
        public Sprite[] skinPreviews;

        public Sprite GetThemePreview(ArenaThemeId id)
        {
            int idx = (int)id;
            if (themePreviews != null && idx >= 0 && idx < themePreviews.Length)
                return themePreviews[idx];
            return null;
        }

        public Sprite GetSkinPreview(TurretSkinId id)
        {
            int idx = (int)id;
            if (skinPreviews != null && idx >= 0 && idx < skinPreviews.Length)
                return skinPreviews[idx];
            return null;
        }

        public Sprite GetDiscSprite(DiscColor color)
        {
            return color switch
            {
                DiscColor.Red => discRed,
                DiscColor.Blue => discBlue,
                DiscColor.Yellow => discYellow,
                DiscColor.Green => discGreen,
                _ => discRed
            };
        }
    }
}
