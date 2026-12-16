using System.IO;
using UnityEditor;
using UnityEngine;

namespace StackPop.Editor
{
    /// <summary>
    /// Generates crisp Tailwind dark-glassmorphic UI surfaces, perfect circles,
    /// and 12 anti-aliased Lucide-style vector UI icons for Night Mode StackPop.
    /// </summary>
    public static class ProceduralIconGenerator
    {
        public static void GenerateAllUiSurfacesAndIcons(string spritesDir)
        {
            // Tailwind Dark Glassmorphic Surfaces, Candy-Crush 3D Bubble Orb, 3D Bubbly Stars & Circle
            SaveUiSprite(CreateCircleTexture(128, 128), $"{spritesDir}/Circle.png", null);
            SaveUiSprite(CreateBubbleOrbTexture(192), $"{spritesDir}/BubbleOrb.png", null);
            SaveUiSprite(CreateStar3DTexture(192, filled: true), $"{spritesDir}/Star3D.png", null);
            SaveUiSprite(CreateStar3DTexture(192, filled: false), $"{spritesDir}/Star3DEmpty.png", null);
            SaveUiSprite(CreateGlassCardDarkTexture(256, 256, 38f), $"{spritesDir}/GlassCardDark.png", new Vector4(48f, 48f, 48f, 48f));
            SaveUiSprite(CreateGlassRowDarkTexture(256, 128, 22f), $"{spritesDir}/GlassRowDark.png", new Vector4(28f, 28f, 28f, 28f));
            SaveUiSprite(CreateGlassPillDarkTexture(192, 84), $"{spritesDir}/GlassPillDark.png", new Vector4(24f, 24f, 24f, 24f));
            SaveUiSprite(CreateSquircleTexture(128, 128, 30f), $"{spritesDir}/GlassIconBox.png", null);

            // 12 Crisp Anti-Aliased White Vector Icons (tinted via UI Image.color)
            SaveUiSprite(CreateGearIcon(128), $"{spritesDir}/Icon_Gear.png", null);
            SaveUiSprite(CreatePauseIcon(128), $"{spritesDir}/Icon_Pause.png", null);
            SaveUiSprite(CreatePlayIcon(128), $"{spritesDir}/Icon_Play.png", null);
            SaveUiSprite(CreateRestartIcon(128), $"{spritesDir}/Icon_Restart.png", null);
            SaveUiSprite(CreateHomeIcon(128), $"{spritesDir}/Icon_Home.png", null);
            SaveUiSprite(CreateSoundIcon(128), $"{spritesDir}/Icon_Sound.png", null);
            SaveUiSprite(CreateMusicIcon(128), $"{spritesDir}/Icon_Music.png", null);
            SaveUiSprite(CreateVibrateIcon(128), $"{spritesDir}/Icon_Vibrate.png", null);
            SaveUiSprite(CreateShapesIcon(128), $"{spritesDir}/Icon_Shapes.png", null);
            SaveUiSprite(CreateBoltIcon(128), $"{spritesDir}/Icon_Bolt.png", null);
            SaveUiSprite(CreateTrophyIcon(128), $"{spritesDir}/Icon_Trophy.png", null);
            SaveUiSprite(CreateCloseIcon(128), $"{spritesDir}/Icon_Close.png", null);
            SaveUiSprite(CreateShopIcon(128), $"{spritesDir}/Icon_Shop.png", null);
            SaveUiSprite(CreateCoinIcon(128), $"{spritesDir}/Icon_Coin.png", null);
            SaveUiSprite(CreateChartIcon(128), $"{spritesDir}/Icon_Chart.png", null);
            SaveUiSprite(CreateCheckIcon(128), $"{spritesDir}/Icon_Check.png", null);
            SaveUiSprite(CreateStarIcon(128), $"{spritesDir}/Icon_Star.png", null);
            SaveUiSprite(CreateInfinityIcon(128), $"{spritesDir}/Icon_Infinity.png", null);
            SaveUiSprite(CreateFlameIcon(128), $"{spritesDir}/Icon_Flame.png", null);
            SaveUiSprite(CreateSnowflakeIcon(128), $"{spritesDir}/Icon_Snowflake.png", null);
            SaveUiSprite(CreateCrosshairIcon(128), $"{spritesDir}/Icon_Crosshair.png", null);
            SaveUiSprite(CreateExplosionIcon(128), $"{spritesDir}/Icon_Explosion.png", null);
            SaveUiSprite(CreatePrismIcon(128), $"{spritesDir}/Icon_Prism.png", null);
            SaveUiSprite(CreateMapIcon(128), $"{spritesDir}/Icon_Map.png", null);
            SaveUiSprite(CreateShieldIcon(128), $"{spritesDir}/Icon_Shield.png", null);
            SaveUiSprite(CreateBadgeIcon(128), $"{spritesDir}/Icon_Badge.png", null);
            SaveUiSprite(CreateVideoAdIcon(128), $"{spritesDir}/Icon_VideoAd.png", null);
            SaveUiSprite(CreateNoAdsIcon(128), $"{spritesDir}/Icon_NoAds.png", null);

            // 20 Custom Miniature Preview Artworks for Shop (10 Arena Themes + 10 Turret Skins)
            GenerateShopPreviewArtwork(spritesDir);

            // Painterly Seamless Vertical Winding Saga Map Tile (Candy Crush Style)
            ProceduralSagaMapGenerator.GenerateSagaMapBackground(spritesDir);
        }

        private static Texture2D CreateBubbleOrbTexture(int s)
        {
            // Glossy Candy-Crush 3D Bubble Sphere (white-neutral base tinted smoothly via Image.color!)
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            float r = s * 0.43f;

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                // Soft grounded shadow right beneath the bubble
                float shDist = Vector2.Distance(new Vector2(x, y), new Vector2(c, c - 6f)) - r;
                float shAlpha = SmoothStep(10f, -2f, shDist) * 0.36f;

                float alpha = SmoothStep(1.6f, -1.6f, dist - r);
                if (alpha <= 0.001f)
                {
                    tex.SetPixel(x, y, shAlpha > 0.001f ? new Color(0f, 0f, 0f, shAlpha) : Color.clear);
                    continue;
                }

                float nr = Mathf.Clamp01(dist / r);
                float nx = dx / r;
                float ny = dy / r;

                // Plump 3D candy-glass sphere shading: bright center-top, deeper rim, luminous bottom bounce crescent
                float sphereDepth = Mathf.Sqrt(Mathf.Max(0f, 1f - nr * nr));
                float baseLit = Mathf.Lerp(0.66f, 0.98f, sphereDepth * 0.65f + (ny * 0.5f + 0.5f) * 0.35f);

                // Bottom-edge translucent bounce-light crescent
                float botBounce = SmoothStep(0.55f, 0.88f, nr) * SmoothStep(-0.15f, -0.78f, ny) * 0.28f;

                // Crisp glossy top rim highlight
                float topRim = SmoothStep(0.76f, 0.94f, nr) * SmoothStep(0.10f, 0.75f, ny) * 0.34f;

                // Iconic Candy-Crush plump curved glossy highlight oval at top-left
                float hx = (nx + 0.30f) / 0.34f;
                float hy = (ny - 0.36f) / 0.21f;
                float rot = 0.45f;
                float rx = hx * Mathf.Cos(rot) - hy * Mathf.Sin(rot);
                float ry = hx * Mathf.Sin(rot) + hy * Mathf.Cos(rot);
                float mainSpec = SmoothStep(1.05f, 0.20f, Mathf.Sqrt(rx * rx + ry * ry)) * 0.72f;

                // Tiny crisp secondary sparkle dot beside main highlight
                float dotSpec = SmoothStep(0.14f, 0.03f, Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.56f, 0.06f))) * 0.52f;

                // Thin crisp dark outer contour for candy pop against any background
                float outerLine = SmoothStep(0.90f, 0.99f, nr) * 0.32f;

                float v = Mathf.Clamp01(baseLit + botBounce + topRim - outerLine);
                float whiteAdd = Mathf.Clamp01(mainSpec + dotSpec);
                // Blend toward pure white on specular highlights while preserving full color tint elsewhere
                float finalV = Mathf.Clamp01(v + whiteAdd * (1f - v) + whiteAdd * 0.35f);

                Color bubbleCol = new Color(finalV, finalV, finalV, 1f);
                // Subtle glass bevel rim
                bubbleCol.a = alpha;
                tex.SetPixel(x, y, bubbleCol);
            }
            tex.Apply();
            return tex;
        }

        private static void GenerateShopPreviewArtwork(string spritesDir)
        {
            for (int i = 0; i < ThemeCatalog.Themes.Length; i++)
            {
                ArenaThemeSpec theme = ThemeCatalog.Themes[i];
                SaveUiSprite(CreateThemePreviewCard(160, theme), $"{spritesDir}/Preview_Theme_{i}.png", null);
            }

            // Load generated TurretBase, TurretBarrel & TurretBarrelGlow PNGs to composite authentic 3D turret portraits!
            Texture2D baseTex = LoadRawPng($"{spritesDir}/TurretBase.png");
            Texture2D barrelTex = LoadRawPng($"{spritesDir}/TurretBarrel.png");
            Texture2D glowTex = LoadRawPng($"{spritesDir}/TurretBarrelGlow.png");

            for (int i = 0; i < ThemeCatalog.TurretSkins.Length; i++)
            {
                TurretSkinSpec skin = ThemeCatalog.TurretSkins[i];
                SaveUiSprite(CreateSkinPreviewCard(160, skin, baseTex, barrelTex, glowTex), $"{spritesDir}/Preview_Skin_{i}.png", null);
            }

            if (baseTex != null) Object.DestroyImmediate(baseTex);
            if (barrelTex != null) Object.DestroyImmediate(barrelTex);
            if (glowTex != null) Object.DestroyImmediate(glowTex);
        }

        private static Texture2D LoadRawPng(string path)
        {
            if (!File.Exists(path)) return null;
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(File.ReadAllBytes(path));
            return tex;
        }

        private static Texture2D CreateThemePreviewCard(int s, ArenaThemeSpec theme)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            float half = s * 0.47f;
            Color rarityCol = ThemeCatalog.GetRarityColor(theme.Rarity);

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float cardSd = BoxSdf(px, py, half, half, 28f);
                float cardAlpha = SmoothStep(1.4f, -1.4f, cardSd);
                if (cardAlpha <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float dist = Mathf.Sqrt(px * px + py * py) / (s * 0.65f);
                // Base dark arena color + glowing radial spotlight in theme accent
                Color col = Color.Lerp(Color.Lerp(theme.CameraBg, theme.PreviewAccent, 0.34f), theme.CameraBg * 0.72f, Mathf.Clamp01(dist));

                // Crisp neon blueprint grid lines
                bool gridX = (x % 26) < 2;
                bool gridY = (y % 26) < 2;
                if (gridX || gridY)
                {
                    Color gLine = Color.Lerp(theme.PreviewAccent, Color.white, 0.2f);
                    col = Color.Lerp(col, gLine, 0.28f);
                }

                // Glowing dashed miniature radar ring around center
                float r = Mathf.Sqrt(px * px + py * py);
                float ang = Mathf.Atan2(py, px);
                if (Mathf.Abs(r - 36f) < 2.2f && Mathf.Sin(ang * 8f) > -0.15f)
                {
                    col = Color.Lerp(col, theme.MoteTint, 0.78f);
                }

                // Glowing center core orb + 3 mini neon stack dots around radar
                if (r < 11f)
                {
                    float core = SmoothStep(11f, 3f, r);
                    col = Color.Lerp(col, Color.Lerp(theme.PreviewAccent, Color.white, 0.45f), core);
                }

                Vector2[] miniStacks = { new Vector2(-36f, 24f), new Vector2(38f, 18f), new Vector2(-28f, -32f) };
                Color[] dotCols = { new Color(1f, 0.32f, 0.38f), new Color(0.24f, 0.60f, 1f), new Color(1f, 0.80f, 0.18f) };
                for (int d = 0; d < miniStacks.Length; d++)
                {
                    float dd = Vector2.Distance(new Vector2(px, py), miniStacks[d]);
                    if (dd < 11f)
                        col = Color.Lerp(col, dotCols[d], SmoothStep(11f, 7f, dd));
                }

                // Sleek glass border tinted with rarity/theme glow
                float rim = SmoothStep(-4.0f, -0.5f, cardSd);
                col = Color.Lerp(col, Color.Lerp(rarityCol, Color.white, 0.35f), rim * 0.75f);
                col.a = cardAlpha;
                tex.SetPixel(x, y, col);
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSkinPreviewCard(int s, TurretSkinSpec skin, Texture2D baseTex, Texture2D barrelTex, Texture2D glowTex)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            float half = s * 0.47f;
            Color rarityCol = ThemeCatalog.GetRarityColor(skin.Rarity);

            // 1. Sleek dark showcase card backdrop with glowing radial halo in skin accent
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float cardSd = BoxSdf(px, py, half, half, 28f);
                float cardAlpha = SmoothStep(1.4f, -1.4f, cardSd);
                if (cardAlpha <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float r = Mathf.Sqrt(px * px + py * py) / (s * 0.62f);
                Color bg = Color.Lerp(new Color(0.11f, 0.15f, 0.25f, 1f), new Color(0.045f, 0.065f, 0.125f, 1f), Mathf.Clamp01(r));
                float halo = SmoothStep(0.85f, 0.05f, r);
                bg = Color.Lerp(bg, skin.PreviewAccent, halo * 0.32f);
                bg.a = cardAlpha;
                tex.SetPixel(x, y, bg);
            }

            // 2. Composite miniature 2.5D Mech Turret Base (tinted with skin.BaseTint)
            if (baseTex != null)
            {
                BlitScaledRotated(tex, baseTex, new Vector2(c - 6f, c - 4f), 0.33f, 0f, skin.BaseTint, new Vector2(0.5f, 0.47f));
            }

            // 3. Composite angled (+28°) Sculpted Plasma Barrel (tinted with skin.BarrelTint) + glowing plasma tube
            if (barrelTex != null)
            {
                BlitScaledRotated(tex, barrelTex, new Vector2(c - 6f, c + 1f), 0.34f, 28f, skin.BarrelTint, new Vector2(0.28f, 0.5f));
            }
            if (glowTex != null)
            {
                BlitScaledRotated(tex, glowTex, new Vector2(c - 6f, c + 1f), 0.34f, 28f, skin.PreviewAccent, new Vector2(0.28f, 0.5f));
            }

            // 4. Crisp rounded outer mask & rarity rim border
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float cardSd = BoxSdf(x - c, y - c, half, half, 28f);
                float a = SmoothStep(1.4f, -1.4f, cardSd);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }
                Color cur = tex.GetPixel(x, y);
                float rim = SmoothStep(-4.0f, -0.5f, cardSd);
                cur = Color.Lerp(cur, Color.Lerp(rarityCol, Color.white, 0.3f), rim * 0.80f);
                cur.a = a;
                tex.SetPixel(x, y, cur);
            }

            tex.Apply();
            return tex;
        }

        private static void BlitScaledRotated(Texture2D dst, Texture2D src, Vector2 dstCenter, float scale, float angleDeg, Color tint, Vector2 srcPivotNorm)
        {
            float rad = -angleDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            float invScale = 1f / Mathf.Max(0.001f, scale);

            for (int y = 0; y < dst.height; y++)
            for (int x = 0; x < dst.width; x++)
            {
                float dx = x - dstCenter.x;
                float dy = y - dstCenter.y;
                float rx = (dx * cos - dy * sin) * invScale;
                float ry = (dx * sin + dy * cos) * invScale;

                float u = (rx / src.width) + srcPivotNorm.x;
                float v = (ry / src.height) + srcPivotNorm.y;
                if (u < 0f || u > 1f || v < 0f || v > 1f) continue;

                Color sc = src.GetPixelBilinear(u, v) * tint;
                if (sc.a <= 0.01f) continue;
                Color dc = dst.GetPixel(x, y);
                Color outC = Color.Lerp(dc, sc, sc.a);
                outC.a = Mathf.Max(dc.a, sc.a);
                dst.SetPixel(x, y, outC);
            }
        }

        private static Texture2D CreateCircleTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f, r = w * 0.46f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - r;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSquircleTexture(int w, int h, float radius)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f, bx = w * 0.46f, by = h * 0.46f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = BoxSdf(x - cx, y - cy, bx, by, radius);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateGlassCardDarkTexture(int w, int h, float radius)
        {
            // Tailwind bg-slate-900/95 + crisp top-lit border-white/15 + subtle indigo top sheen
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f, bx = w * 0.5f - 3f, by = h * 0.5f - 3f;
            Color slateTop = new Color(0.085f, 0.118f, 0.210f, 0.97f);
            Color slateBot = new Color(0.052f, 0.075f, 0.145f, 0.98f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float sd = BoxSdf(x - cx, y - cy, bx, by, radius);
                float a = SmoothStep(1.4f, -1.4f, sd);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float ny = (float)y / h;
                Color bg = Color.Lerp(slateBot, slateTop, ny);
                // Crisp 2.5px glass rim border (brighter at top like Tailwind ring-white/15)
                float rimMask = SmoothStep(-3.5f, -0.5f, sd);
                float rimIntensity = Mathf.Lerp(0.09f, 0.24f, ny);
                Color col = Color.Lerp(bg, new Color(0.75f, 0.86f, 1.0f, 1f), rimMask * rimIntensity);
                col.a = bg.a * a;
                tex.SetPixel(x, y, col);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateGlassRowDarkTexture(int w, int h, float radius)
        {
            // Tailwind bg-slate-800/80 border border-white/10 rounded-2xl
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f, bx = w * 0.5f - 2f, by = h * 0.5f - 2f;
            Color rowBg = new Color(0.115f, 0.160f, 0.265f, 0.90f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float sd = BoxSdf(x - cx, y - cy, bx, by, radius);
                float a = SmoothStep(1.4f, -1.4f, sd);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float ny = (float)y / h;
                float rim = SmoothStep(-2.6f, -0.3f, sd);
                Color col = Color.Lerp(rowBg, new Color(0.75f, 0.85f, 1f, 1f), rim * Mathf.Lerp(0.06f, 0.15f, ny));
                col.a = rowBg.a * a;
                tex.SetPixel(x, y, col);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateGlassPillDarkTexture(int w, int h)
        {
            // Clean soft-rounded dark glass container (balanced 18px corners — no excessive radius!)
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f, bx = w * 0.5f - 2f, by = h * 0.5f - 2f;
            float radius = 18f;
            Color pillBg = new Color(0.085f, 0.120f, 0.220f, 0.92f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float sd = BoxSdf(x - cx, y - cy, bx, by, radius);
                float a = SmoothStep(1.4f, -1.4f, sd);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float ny = (float)y / h;
                float rim = SmoothStep(-2.6f, -0.3f, sd);
                Color col = Color.Lerp(pillBg, new Color(0.75f, 0.86f, 1f, 1f), rim * Mathf.Lerp(0.08f, 0.22f, ny));
                col.a = pillBg.a * a;
                tex.SetPixel(x, y, col);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateStar3DTexture(int s, bool filled)
        {
            // Plump 3D Puffed Bubbly Candy-Crush Star (golden glossy or frosted 3D empty socket!)
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            Vector2 origin = new Vector2(0f, -4f);

            Vector2[] verts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float rad = (90f + i * 36f) * Mathf.Deg2Rad;
                float r = (i % 2 == 0) ? 62f : 31f;
                verts[i] = new Vector2(Mathf.Cos(rad) * r, Mathf.Sin(rad) * r - 4f);
            }

            float StarSdf(Vector2 p)
            {
                float d = 999f;
                for (int i = 0; i < 10; i++)
                    d = Mathf.Min(d, TriangleSdf(p, origin, verts[i], verts[(i + 1) % 10]));
                return d - 9.5f; // plump rounded pillowy tips!
            }

            Color colTop = filled ? new Color(1.00f, 0.94f, 0.42f, 1f) : new Color(0.32f, 0.39f, 0.54f, 1f);
            Color colMid = filled ? new Color(1.00f, 0.72f, 0.12f, 1f) : new Color(0.20f, 0.25f, 0.37f, 1f);
            Color colDeep = filled ? new Color(0.84f, 0.42f, 0.04f, 1f) : new Color(0.11f, 0.15f, 0.24f, 1f);
            Color colOutline = filled ? new Color(0.56f, 0.25f, 0.02f, 1f) : new Color(0.08f, 0.11f, 0.19f, 1f);

            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float sd = StarSdf(pt);

                // Soft grounded shadow underneath the 3D star
                float shSd = StarSdf(pt - new Vector2(0f, -7f));
                float shA = SmoothStep(10f, -2f, shSd) * 0.42f;

                float alpha = SmoothStep(1.6f, -1.6f, sd - 2.5f);
                if (alpha <= 0.001f)
                {
                    tex.SetPixel(x, y, shA > 0.001f ? new Color(0f, 0f, 0f, shA) : Color.clear);
                    continue;
                }

                // True 3D puffed dome heightfield & numerical normal from SDF depth!
                float depth = Mathf.Clamp01(-sd / 34f);
                float puff = Mathf.Sqrt(depth);

                float eps = 2.0f;
                float hx = Mathf.Sqrt(Mathf.Clamp01(-StarSdf(pt + new Vector2(eps, 0f)) / 34f))
                         - Mathf.Sqrt(Mathf.Clamp01(-StarSdf(pt - new Vector2(eps, 0f)) / 34f));
                float hy = Mathf.Sqrt(Mathf.Clamp01(-StarSdf(pt + new Vector2(0f, eps)) / 34f))
                         - Mathf.Sqrt(Mathf.Clamp01(-StarSdf(pt - new Vector2(0f, eps)) / 34f));
                Vector3 normal = new Vector3(-hx * 1.6f, -hy * 1.6f, 0.48f).normalized;

                Vector3 lightDir = new Vector3(-0.42f, 0.65f, 0.64f).normalized;
                float diff = Mathf.Clamp01(Vector3.Dot(normal, lightDir));
                Vector3 halfVec = (lightDir + Vector3.forward).normalized;
                float spec = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(normal, halfVec)), filled ? 14f : 10f);

                Color body = Color.Lerp(colDeep, colMid, Mathf.Clamp01(diff * 0.85f + puff * 0.35f));
                body = Color.Lerp(body, colTop, Mathf.Clamp01(puff * 0.55f + diff * 0.45f));

                // Glossy Candy-Crush specular highlight on top-left lobe + crisp center crown shine
                body = Color.Lerp(body, Color.white, spec * (filled ? 0.72f : 0.25f));

                // Crisp outer candy bevel contour
                float outlineMask = SmoothStep(-3.2f, 0.2f, sd);
                Color finalCol = Color.Lerp(body, colOutline, outlineMask * 0.85f);
                finalCol.a = alpha;
                tex.SetPixel(x, y, finalCol);
            }
            tex.Apply();
            return tex;
        }

        // === 12 CRISP ANTI-ALIASED LUCIDE-STYLE VECTOR ICONS ===

        private static Texture2D CreateGearIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float r = Mathf.Sqrt(px * px + py * py);
                float ang = Mathf.Atan2(py, px);

                float ring = Mathf.Abs(r - 27f) - 8.5f;
                // 8 clean rounded gear teeth
                float toothSd = 999f;
                for (int i = 0; i < 8; i++)
                {
                    float a = i * (Mathf.PI * 2f / 8f);
                    float lx = px * Mathf.Cos(-a) - py * Mathf.Sin(-a);
                    float ly = px * Mathf.Sin(-a) + py * Mathf.Cos(-a);
                    toothSd = Mathf.Min(toothSd, BoxSdf(lx - 37f, ly, 8.5f, 6.5f, 3.5f));
                }
                float d = Mathf.Min(ring, toothSd);
                // Keep clean center cutout
                d = Mathf.Max(d, 17f - r);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePauseIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float d = Mathf.Min(BoxSdf(px + 15f, py, 8.5f, 28f, 5f), BoxSdf(px - 15f, py, 8.5f, 28f, 5f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePlayIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            Vector2 a = new Vector2(-20f, 28f), b = new Vector2(-20f, -28f), p = new Vector2(28f, 0f);
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = TriangleSdf(new Vector2(x - c, y - c), a, b, p) - 4.5f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateRestartIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float r = Mathf.Sqrt(px * px + py * py);
                float ang = Mathf.Atan2(py, px) * Mathf.Rad2Deg; // -180 to 180
                bool inArc = !(ang > 20f && ang < 95f);
                float arcD = inArc ? (Mathf.Abs(r - 30f) - 5.5f) : 999f;

                // Arrowhead at top-right of arc
                float arrowD = TriangleSdf(new Vector2(px, py), new Vector2(6f, 43f), new Vector2(6f, 17f), new Vector2(26f, 30f)) - 1.5f;
                float d = Mathf.Min(arcD, arrowD);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateHomeIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float roof = TriangleSdf(new Vector2(px, py), new Vector2(-36f, 4f), new Vector2(36f, 4f), new Vector2(0f, 36f)) - 3f;
                float body = BoxSdf(px, py + 14f, 25f, 20f, 4f);
                float door = BoxSdf(px, py + 22f, 8.5f, 13f, 2f);
                float d = Mathf.Max(Mathf.Min(roof, body), -door);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSoundIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float box = BoxSdf(px + 22f, py, 10f, 13f, 3f);
                float cone = TriangleSdf(new Vector2(px, py), new Vector2(-18f, 0f), new Vector2(4f, 26f), new Vector2(4f, -26f)) - 2f;
                float spk = Mathf.Min(box, cone);

                float r = Vector2.Distance(new Vector2(px, py), new Vector2(2f, 0f));
                float ang = Mathf.Atan2(py, px - 2f) * Mathf.Rad2Deg;
                float w1 = Mathf.Abs(ang) < 42f ? (Mathf.Abs(r - 19f) - 3.8f) : 999f;
                float w2 = Mathf.Abs(ang) < 46f ? (Mathf.Abs(r - 32f) - 3.8f) : 999f;

                float d = Mathf.Min(spk, Mathf.Min(w1, w2));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateMusicIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float head1 = Vector2.Distance(new Vector2(px, py), new Vector2(-18f, -22f)) - 11.5f;
                float head2 = Vector2.Distance(new Vector2(px, py), new Vector2(20f, -16f)) - 11.5f;
                float stem1 = BoxSdf(px + 10f, py - 5f, 4f, 27f, 2f);
                float stem2 = BoxSdf(px - 28f, py - 11f, 4f, 27f, 2f);
                // Angled top beam
                float beam = SegmentSdf(new Vector2(px, py), new Vector2(-10f, 28f), new Vector2(28f, 35f)) - 5.5f;
                float d = Mathf.Min(Mathf.Min(head1, head2), Mathf.Min(beam, Mathf.Min(stem1, stem2)));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateVibrateIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float outer = BoxSdf(px, py, 18f, 30f, 6f);
                float screen = BoxSdf(px, py - 1f, 12f, 21f, 2f);
                float phone = Mathf.Max(outer, -screen);

                float waveL = BoxSdf(px + 29f, py, 3.2f, 18f, 2.5f);
                float waveR = BoxSdf(px - 29f, py, 3.2f, 18f, 2.5f);
                float waveL2 = BoxSdf(px + 39f, py, 3.0f, 11f, 2.5f);
                float waveR2 = BoxSdf(px - 39f, py, 3.0f, 11f, 2.5f);
                float d = Mathf.Min(phone, Mathf.Min(Mathf.Min(waveL, waveR), Mathf.Min(waveL2, waveR2)));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateShapesIcon(int s)
        {
            // 4 clean geometric symbols (circle, square, triangle, diamond) representing Color Symbols!
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float circ = Vector2.Distance(new Vector2(px, py), new Vector2(-18f, 18f)) - 12f;
                float sq = BoxSdf(px - 18f, py - 18f, 11f, 11f, 3f);
                float tri = TriangleSdf(new Vector2(px + 18f, py + 18f), new Vector2(-12f, -10f), new Vector2(12f, -10f), new Vector2(0f, 13f)) - 1.5f;
                float diam = (Mathf.Abs(px - 18f) + Mathf.Abs(py + 18f)) * 0.707f - 10.5f;
                float d = Mathf.Min(Mathf.Min(circ, sq), Mathf.Min(tri, diam));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBoltIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float t1 = TriangleSdf(pt, new Vector2(8f, 38f), new Vector2(-24f, -3f), new Vector2(3f, -3f));
                float t2 = TriangleSdf(pt, new Vector2(-8f, -38f), new Vector2(24f, 3f), new Vector2(-3f, 3f));
                float d = Mathf.Min(t1, t2) - 1.5f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTrophyIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float cup = BoxSdf(px, py - 12f, 20f, 20f, 9f);
                float stem = BoxSdf(px, py + 14f, 5f, 12f, 2f);
                float baseBar = BoxSdf(px, py + 28f, 18f, 5.5f, 3f);
                float hL = Mathf.Abs(Vector2.Distance(new Vector2(px, py), new Vector2(-24f, 14f)) - 10f) - 3.2f;
                float hR = Mathf.Abs(Vector2.Distance(new Vector2(px, py), new Vector2(24f, 14f)) - 10f) - 3.2f;
                float d = Mathf.Min(Mathf.Min(cup, Mathf.Min(stem, baseBar)), Mathf.Min(hL, hR));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCloseIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float s1 = SegmentSdf(pt, new Vector2(-22f, -22f), new Vector2(22f, 22f)) - 5.5f;
                float s2 = SegmentSdf(pt, new Vector2(-22f, 22f), new Vector2(22f, -22f)) - 5.5f;
                float d = Mathf.Min(s1, s2);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateShopIcon(int s)
        {
            // Clean shopping bag / palette store icon
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float bag = BoxSdf(px, py + 9f, 28f, 24f, 7f);
                float inner = BoxSdf(px, py + 9f, 20f, 16f, 3f);
                float handleR = Vector2.Distance(new Vector2(px, py), new Vector2(0f, 16f));
                float handle = py > 12f ? (Mathf.Abs(handleR - 15f) - 4.5f) : 999f;
                float d = Mathf.Min(Mathf.Max(bag, -inner * 0.25f), handle);
                // Solid crisp bag with handle
                d = Mathf.Min(bag, handle);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCoinIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float r = Mathf.Sqrt(px * px + py * py);
                float ring = Mathf.Abs(r - 32f) - 6.5f;
                float diam = (Mathf.Abs(px) + Mathf.Abs(py)) * 0.707f - 13f;
                float d = Mathf.Min(ring, diam);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateChartIcon(int s)
        {
            // 3 ascending rounded stats bars
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float b1 = BoxSdf(px + 24f, py + 14f, 8f, 18f, 4f);
                float b2 = BoxSdf(px, py + 4f, 8f, 28f, 4f);
                float b3 = BoxSdf(px - 24f, py - 6f, 8f, 38f, 4f);
                float d = Mathf.Min(b1, Mathf.Min(b2, b3));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCheckIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float s1 = SegmentSdf(pt, new Vector2(-26f, -2f), new Vector2(-8f, -20f)) - 6.5f;
                float s2 = SegmentSdf(pt, new Vector2(-8f, -20f), new Vector2(28f, 20f)) - 6.5f;
                float d = Mathf.Min(s1, s2);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateStarIcon(int s)
        {
            // Crisp upright 5-point star icon (slightly rounded vertices for modern Tailwind/Lucide feel)
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;

            Vector2[] verts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float rad = (90f + i * 36f) * Mathf.Deg2Rad;
                float r = (i % 2 == 0) ? 43f : 19.5f;
                verts[i] = new Vector2(Mathf.Cos(rad) * r, Mathf.Sin(rad) * r - 2f);
            }

            Vector2 origin = new Vector2(0f, -2f);
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float d = 999f;
                for (int i = 0; i < 10; i++)
                {
                    Vector2 v1 = verts[i];
                    Vector2 v2 = verts[(i + 1) % 10];
                    d = Mathf.Min(d, TriangleSdf(pt, origin, v1, v2));
                }
                d -= 2.2f; // subtle rounded tips
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateInfinityIcon(int s)
        {
            // Crisp horizontal infinity loop (∞)
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                float rL = Vector2.Distance(new Vector2(px, py), new Vector2(-21f, 0f));
                float rR = Vector2.Distance(new Vector2(px, py), new Vector2(21f, 0f));
                float dL = Mathf.Abs(rL - 19f) - 5.2f;
                float dR = Mathf.Abs(rR - 19f) - 5.2f;
                float d = Mathf.Min(dL, dR);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateFlameIcon(int s)
        {
            // Crisp modern Lucide-style flame icon with inner flame cutout
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = x - c, py = y - c;
                Vector2 pt = new Vector2(px, py);

                // Rounded fire base
                float baseCircle = Vector2.Distance(pt, new Vector2(0f, -12f)) - 27f;

                // Main upper flame body curving gently right then tapering up to peak
                float ny = Mathf.Clamp01((py + 12f) / 56f);
                float mainCenter = Mathf.Sin(ny * Mathf.PI) * 5.5f - ny * 2.5f;
                float mainHalfW = Mathf.Pow(1f - ny, 0.72f) * 26.5f;
                float mainFlame = (py >= -12f && py <= 44f)
                    ? (Mathf.Abs(px - mainCenter) - mainHalfW)
                    : 999f;

                // Secondary smaller lick on left shoulder
                float nyL = Mathf.Clamp01((py + 10f) / 36f);
                float leftCenter = -15f - Mathf.Sin(nyL * Mathf.PI) * 3f;
                float leftHalfW = Mathf.Pow(1f - nyL, 0.8f) * 12f;
                float leftFlame = (py >= -10f && py <= 26f)
                    ? (Mathf.Abs(px - leftCenter) - leftHalfW)
                    : 999f;

                float outer = Mathf.Min(baseCircle, Mathf.Min(mainFlame, leftFlame));

                // Inner teardrop cutout at bottom-center for unmistakable fire icon look
                float innerBase = Vector2.Distance(pt, new Vector2(1f, -20f)) - 11.5f;
                float inNy = Mathf.Clamp01((py + 20f) / 28f);
                float inHalfW = Mathf.Pow(1f - inNy, 0.75f) * 11.2f;
                float innerTop = (py >= -20f && py <= 8f)
                    ? (Mathf.Abs(px - (1f + Mathf.Sin(inNy * Mathf.PI) * 2f)) - inHalfW)
                    : 999f;
                float innerCutout = Mathf.Min(innerBase, innerTop);

                float finalSd = Mathf.Max(outer, -innerCutout);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, finalSd)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSnowflakeIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float d = 999f;
                for (int i = 0; i < 6; i++)
                {
                    float a = i * (Mathf.PI / 3f);
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    Vector2 perp = new Vector2(-dir.y, dir.x);
                    d = Mathf.Min(d, SegmentSdf(pt, Vector2.zero, dir * 39f) - 4.2f);
                    Vector2 branchBase = dir * 24f;
                    d = Mathf.Min(d, SegmentSdf(pt, branchBase, dir * 34f + perp * 10f) - 3.6f);
                    d = Mathf.Min(d, SegmentSdf(pt, branchBase, dir * 34f - perp * 10f) - 3.6f);
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCrosshairIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float r = pt.magnitude;
                float ring = Mathf.Abs(r - 28f) - 4.5f;
                float dot = r - 7.5f;
                float h1 = SegmentSdf(pt, new Vector2(-42f, 0f), new Vector2(-18f, 0f)) - 4.2f;
                float h2 = SegmentSdf(pt, new Vector2(18f, 0f), new Vector2(42f, 0f)) - 4.2f;
                float v1 = SegmentSdf(pt, new Vector2(0f, -42f), new Vector2(0f, -18f)) - 4.2f;
                float v2 = SegmentSdf(pt, new Vector2(0f, 18f), new Vector2(0f, 42f)) - 4.2f;
                float d = Mathf.Min(Mathf.Min(ring, dot), Mathf.Min(Mathf.Min(h1, h2), Mathf.Min(v1, v2)));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateExplosionIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            Vector2[] verts = new Vector2[16];
            for (int i = 0; i < 16; i++)
            {
                float rad = (90f + i * 22.5f) * Mathf.Deg2Rad;
                float r = (i % 2 == 0) ? 43f : 20f;
                verts[i] = new Vector2(Mathf.Cos(rad) * r, Mathf.Sin(rad) * r);
            }
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float d = 999f;
                for (int i = 0; i < 16; i++)
                    d = Mathf.Min(d, TriangleSdf(pt, Vector2.zero, verts[i], verts[(i + 1) % 16]));
                float innerHole = 10f - pt.magnitude;
                d = Mathf.Max(d - 1.5f, innerHole);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePrismIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            Vector2 top = new Vector2(0f, 42f);
            Vector2 right = new Vector2(36f, 0f);
            Vector2 bot = new Vector2(0f, -42f);
            Vector2 left = new Vector2(-36f, 0f);
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float t1 = TriangleSdf(pt, top, right, left);
                float t2 = TriangleSdf(pt, bot, left, right);
                float outer = Mathf.Min(t1, t2) - 2.5f;
                // Crisp inner facet lines cutout
                float lineV = SegmentSdf(pt, new Vector2(0f, -26f), new Vector2(0f, 26f)) - 2.6f;
                float lineH = SegmentSdf(pt, new Vector2(-22f, 0f), new Vector2(22f, 0f)) - 2.6f;
                float cut = Mathf.Min(lineV, lineH);
                float d = Mathf.Max(outer, -cut);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateMapIcon(int s)
        {
            // Winding Snake-Path Saga Map icon with glowing milestone dots
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            Vector2[] pts =
            {
                new Vector2(-26f, -32f),
                new Vector2(24f, -22f),
                new Vector2(-22f, 4f),
                new Vector2(22f, 30f)
            };
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float d = 999f;
                for (int i = 0; i < pts.Length - 1; i++)
                    d = Mathf.Min(d, SegmentSdf(pt, pts[i], pts[i + 1]) - 5.2f);
                // Start & Goal node circles
                d = Mathf.Min(d, Vector2.Distance(pt, pts[0]) - 10f);
                d = Mathf.Min(d, Vector2.Distance(pt, pts[pts.Length - 1]) - 12.5f);
                // Crisp hole inside top goal pin
                d = Mathf.Max(d, 5.2f - Vector2.Distance(pt, pts[pts.Length - 1]));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateShieldIcon(int s)
        {
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float px = Mathf.Abs(x - c), py = y - c;
                // Heraldic shield profile: broad top, curving cleanly to bottom point
                float ny = (py + 40f) / 80f; // 0 bottom tip -> 1 top
                float d;
                if (ny < -0.05f || ny > 1.05f)
                {
                    d = 99f;
                }
                else
                {
                    float halfW = ny >= 0.62f
                        ? 35f
                        : 35f * Mathf.Pow(Mathf.Clamp01(ny / 0.62f), 0.62f);
                    float sideD = px - halfW;
                    float topD = py - (34f + (1f - px / 38f) * 6f);
                    float botD = -(py + 40f);
                    d = Mathf.Max(sideD, Mathf.Max(topD, botD));
                }
                // Crisp center vertical split highlight cutout (small plus sign inside shield!)
                float plusV = BoxSdf(x - c, py - 2f, 4.5f, 15f, 2f);
                float plusH = BoxSdf(x - c, py - 2f, 15f, 4.5f, 2f);
                float plus = Mathf.Min(plusV, plusH);
                d = Mathf.Max(d, -plus);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.5f, -1.5f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBadgeIcon(int s)
        {
            // Medallion Award Ribbon Icon
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                Vector2 mc = new Vector2(0f, 12f);
                float r = Vector2.Distance(pt, mc);
                float outerRing = r - 28f;
                float innerCut = Mathf.Abs(r - 16.5f) - 2.6f;
                float medal = Mathf.Max(outerRing, -innerCut);

                // Two angled ribbons beneath medallion
                float ribL = SegmentSdf(pt, new Vector2(-11f, -10f), new Vector2(-19f, -38f)) - 7.5f;
                float ribR = SegmentSdf(pt, new Vector2(11f, -10f), new Vector2(19f, -38f)) - 7.5f;
                float d = Mathf.Min(medal, Mathf.Min(ribL, ribR));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateVideoAdIcon(int s)
        {
            // Crisp Play-in-Screen Rewarded Video icon (Lucide-style clapper/play monitor)
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float outerBox = BoxSdf(pt.x, pt.y, 44f, 34f, 12f);
                float innerBox = BoxSdf(pt.x, pt.y, 35f, 25f, 7f);
                float frame = Mathf.Max(outerBox, -innerBox);

                // Crisp centered Play triangle inside the screen
                float playTri = TriangleSdf(pt, new Vector2(-10f, 15f), new Vector2(18f, 0f), new Vector2(-10f, -15f)) - 1.6f;

                float d = Mathf.Min(frame, playTri);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateNoAdsIcon(int s)
        {
            // Crisp Prohibited Circle with Diagonal Slash ("No Ads")
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float c = s * 0.5f;
            for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                Vector2 pt = new Vector2(x - c, y - c);
                float r = pt.magnitude;
                float ring = Mathf.Abs(r - 36f) - 5.2f;
                float slash = SegmentSdf(pt, new Vector2(-24f, 24f), new Vector2(24f, -24f)) - 5.2f;
                float d = Mathf.Min(ring, slash);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, SmoothStep(1.4f, -1.4f, d)));
            }
            tex.Apply();
            return tex;
        }

        #region Math & Save Helpers

        private static float BoxSdf(float px, float py, float bx, float by, float r)
        {
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                   + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static float SegmentSdf(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Mathf.Max(0.0001f, Vector2.Dot(ba, ba)));
            return (pa - ba * h).magnitude;
        }

        private static float TriangleSdf(Vector2 p, Vector2 p0, Vector2 p1, Vector2 p2)
        {
            Vector2 e0 = p1 - p0, e1 = p2 - p1, e2 = p0 - p2;
            Vector2 v0 = p - p0, v1 = p - p1, v2 = p - p2;
            Vector2 pq0 = v0 - e0 * Mathf.Clamp01(Vector2.Dot(v0, e0) / Vector2.Dot(e0, e0));
            Vector2 pq1 = v1 - e1 * Mathf.Clamp01(Vector2.Dot(v1, e1) / Vector2.Dot(e1, e1));
            Vector2 pq2 = v2 - e2 * Mathf.Clamp01(Vector2.Dot(v2, e2) / Vector2.Dot(e2, e2));
            float s = Mathf.Sign(e0.x * e2.y - e0.y * e2.x);
            Vector2 d = Vector2.Min(Vector2.Min(
                new Vector2(Vector2.Dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x)),
                new Vector2(Vector2.Dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x))),
                new Vector2(Vector2.Dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x)));
            return -Mathf.Sqrt(d.x) * Mathf.Sign(d.y);
        }

        private static float SmoothStep(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }

        private static void SaveUiSprite(Texture2D tex, string assetPath, Vector4? border)
        {
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;

                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                if (border.HasValue)
                {
                    importer.spriteBorder = border.Value;
                    settings.spriteBorder = border.Value;
                }
                importer.SetTextureSettings(settings);

                importer.SaveAndReimport();
            }
        }

        #endregion
    }
}
