using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace StackPop.Editor
{
    /// <summary>
    /// Procedurally generates crisp, anti-aliased, dark-outlined toy-style 2.5D sprites
    /// matching the StackPop visual reference and packs them into a SpriteAtlas.
    /// </summary>
    public static class ProceduralSpriteGenerator
    {
        public const string SpritesDir = "Assets/_Project/Art/Sprites";
        public const string AtlasDir = "Assets/_Project/Art/Atlas";
        public const string AtlasPath = AtlasDir + "/GameplayAtlas.spriteatlasv2";

        private static readonly Color Outline = new Color(0.03f, 0.045f, 0.085f, 1f);

        [MenuItem("StackPop/Generate All Procedural Sprites")]
        public static void GenerateAllSprites()
        {
            Directory.CreateDirectory(SpritesDir);
            Directory.CreateDirectory(AtlasDir);

            ColorPaletteConfig palette = ScriptableObject.CreateInstance<ColorPaletteConfig>();

            // 1. Per-color glossy 2.5D cylindrical discs
            foreach (DiscColor c in new[] { DiscColor.Red, DiscColor.Blue, DiscColor.Yellow, DiscColor.Green })
            {
                var entry = palette.GetEntry(c);
                Texture2D discTex = CreateDiscTexture(256, 192, entry.topColor, entry.sideColor, entry.highlightColor);
                SaveSpritePng(discTex, $"{SpritesDir}/Disc_{c}.png", 170f, new Vector2(0.5f, 0.34f));
            }

            // 1b. Disc modifier overlays & Boss Crown
            SaveSpritePng(CreateArmorOverlayTexture(256, 192, cracked: false), $"{SpritesDir}/ArmorOverlay.png", 170f, new Vector2(0.5f, 0.34f));
            SaveSpritePng(CreateArmorOverlayTexture(256, 192, cracked: true), $"{SpritesDir}/ArmorCrackOverlay.png", 170f, new Vector2(0.5f, 0.34f));
            SaveSpritePng(CreateIceOverlayTexture(256, 192), $"{SpritesDir}/IceOverlay.png", 170f, new Vector2(0.5f, 0.34f));
            SaveSpritePng(CreateBombOverlayTexture(256, 192), $"{SpritesDir}/BombOverlay.png", 170f, new Vector2(0.5f, 0.34f));
            SaveSpritePng(CreateBossCrownTexture(192, 144), $"{SpritesDir}/BossCrown.png", 170f, new Vector2(0.5f, 0.25f));

            // 2. Soft elliptical drop shadow
            SaveSpritePng(CreateShadowTexture(256, 140), $"{SpritesDir}/Shadow.png", 170f, new Vector2(0.5f, 0.5f));

            // 3. 2.5D Isometric Mech Turret Base (extruded pedestal + 4 armored stabilizer legs)
            SaveSpritePng(CreateTurretBaseTexture(360, 360), $"{SpritesDir}/TurretBase.png", 195f, new Vector2(0.5f, 0.47f));

            // 4. Sculpted 3D Turret Cupola + Twin-Rail Plasma Cannon Barrel + Muzzle Flash (pointing +X)
            SaveSpritePng(CreateTurretBarrelTexture(320, 170), $"{SpritesDir}/TurretBarrel.png", 195f, new Vector2(0.28f, 0.5f));
            SaveSpritePng(CreateTurretBarrelGlowTexture(320, 170), $"{SpritesDir}/TurretBarrelGlow.png", 195f, new Vector2(0.28f, 0.5f));
            SaveSpritePng(CreateMuzzleFlashTexture(160, 160), $"{SpritesDir}/MuzzleFlash.png", 180f, new Vector2(0.22f, 0.5f));

            // 5. Glowing projectile orb
            SaveSpritePng(CreateProjectileOrbTexture(128, 128), $"{SpritesDir}/ProjectileOrb.png", 180f, new Vector2(0.5f, 0.5f));

            // 6. Dashed perimeter ring & target reticle
            SaveSpritePng(CreateDashedRingTexture(512, 512, 24, 0.45f, 0.022f), $"{SpritesDir}/DashedRing.png", 145f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateTargetReticleTexture(256, 180), $"{SpritesDir}/TargetReticle.png", 170f, new Vector2(0.5f, 0.5f));

            // 7. VFX: Pop shockwave ring, splash droplet & edge warning chevron
            SaveSpritePng(CreatePopRingTexture(256, 256), $"{SpritesDir}/PopRing.png", 180f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateSplashDropletTexture(96, 96), $"{SpritesDir}/SplashDroplet.png", 180f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateEdgeChevronTexture(128, 128), $"{SpritesDir}/EdgeChevron.png", 180f, new Vector2(0.5f, 0.5f));

            // 8. Tactile 3D arcade push-button assets (UI)
            SaveSpritePng(CreateArcadeButtonBaseTexture(256, 256), $"{SpritesDir}/ArcadeBtnBase.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateArcadeButtonCapTexture(256, 256), $"{SpritesDir}/ArcadeBtnCap.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateSoftGlowTexture(256, 256), $"{SpritesDir}/SoftGlow.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreatePillTexture(128, 64), $"{SpritesDir}/UiPill.png", 100f, new Vector2(0.5f, 0.5f), new Vector4(20f, 20f, 20f, 20f));
            SaveSpritePng(CreatePill3DTexture(256, 112), $"{SpritesDir}/UiPill3D.png", 100f, new Vector2(0.5f, 0.5f), new Vector4(34f, 32f, 34f, 32f));
            SaveSpritePng(CreateHeartTexture(128, 128, filled: true), $"{SpritesDir}/HeartFull.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateHeartTexture(128, 128, filled: false), $"{SpritesDir}/HeartEmpty.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateRoundedCardTexture(256, 256, 36f), $"{SpritesDir}/RoundedCard.png", 100f, new Vector2(0.5f, 0.5f), new Vector4(48f, 48f, 48f, 48f));

            // 9. Dual-scale studio blueprint grid + radial studio lighting vignette + ambient bokeh mote
            SaveTexturePng(CreateGridTileTexture(512, 512, palette.arenaBackgroundColor, palette.arenaGridLineColor),
                $"{SpritesDir}/ArenaGridTile.png", TextureWrapMode.Repeat, 180f);
            SaveSpritePng(CreateStudioVignetteTexture(512, 512), $"{SpritesDir}/StudioVignette.png", 100f, new Vector2(0.5f, 0.5f));
            SaveSpritePng(CreateAmbientMoteTexture(96, 96), $"{SpritesDir}/AmbientMote.png", 100f, new Vector2(0.5f, 0.5f));

            // 10. Android App Icon (512x512, Midnight Night Mode)
            SaveTexturePng(CreateAppIconTexture(512, 512, palette), $"{SpritesDir}/AppIcon.png", TextureWrapMode.Clamp, 100f);

            // 11. Tailwind Dark Glassmorphic Surfaces & 12 Crisp Vector UI Icons
            ProceduralIconGenerator.GenerateAllUiSurfacesAndIcons(SpritesDir);

            Object.DestroyImmediate(palette);
            AssetDatabase.Refresh();
            CreateOrUpdateSpriteAtlas();
            Debug.Log("[StackPop] Generated all procedural 2.5D sprites and SpriteAtlas.");
        }

        private static Texture2D CreateDiscTexture(int w, int h, Color topCol, Color sideCol, Color hiCol)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float rx = w * 0.415f;
            float ry = h * 0.245f;
            float topCy = h * 0.635f;
            float botCy = h * 0.355f;
            float outlinePx = 6.2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dyTop = (y - topCy) / ry;
                    float dyBot = (y - botCy) / ry;

                    float dTop = Mathf.Sqrt(dx * dx + dyTop * dyTop);
                    float dBot = Mathf.Sqrt(dx * dx + dyBot * dyBot);

                    float gradTop = Mathf.Max(0.0001f, Mathf.Sqrt((dx * dx) / (rx * rx) + (dyTop * dyTop) / (ry * ry)));
                    float gradBot = Mathf.Max(0.0001f, Mathf.Sqrt((dx * dx) / (rx * rx) + (dyBot * dyBot) / (ry * ry)));
                    float topEdgePx = (dTop - 1f) / gradTop;
                    float botEdgePx = (dBot - 1f) / gradBot;

                    bool inTop = dTop <= 1f;
                    bool inBot = dBot <= 1f;
                    bool inSideBand = Mathf.Abs(x - cx) <= rx && y >= botCy && y <= topCy;
                    float sideXDistPx = Mathf.Abs(x - cx) - rx;

                    float bodySdf;
                    if (y > topCy) bodySdf = topEdgePx;
                    else if (y < botCy) bodySdf = botEdgePx;
                    else bodySdf = sideXDistPx;

                    float outerAlpha = SmoothStep(1.2f, -1.2f, bodySdf - outlinePx);

                    // Baked soft 3D contact ambient occlusion shadow directly beneath the bottom curve
                    if (outerAlpha <= 0.001f)
                    {
                        float dyAo = (y - (botCy - 7f)) / (ry * 1.07f);
                        float dxAo = (x - cx) / (rx * 1.04f);
                        float dAo = Mathf.Sqrt(dxAo * dxAo + dyAo * dyAo);
                        if (y < botCy && dAo < 1.08f)
                        {
                            float aoAlpha = SmoothStep(1.08f, 0.88f, dAo) * 0.24f;
                            tex.SetPixel(x, y, new Color(0.08f, 0.11f, 0.18f, aoAlpha));
                        }
                        else
                        {
                            tex.SetPixel(x, y, Color.clear);
                        }
                        continue;
                    }

                    Color innerCol;
                    if (inTop)
                    {
                        // Sculpted 3D domed top face lighting
                        float dome = Mathf.Clamp01(0.50f + dyTop * 0.36f - dx * 0.16f);
                        innerCol = Color.Lerp(topCol * 0.90f, topCol * 1.09f, dome);

                        // Subtle glossy beveled outer ring highlight
                        float bevelRim = SmoothStep(0.80f, 0.96f, dTop) * (1f - SmoothStep(0.96f, 1.0f, dTop));
                        innerCol = Color.Lerp(innerCol, hiCol, bevelRim * 0.55f);

                        // Curved toy-plastic specular crescent top-left
                        float hx = (x - (cx - rx * 0.24f)) / (rx * 0.52f);
                        float hy = (y - (topCy + ry * 0.34f)) / (ry * 0.30f);
                        float hd = Mathf.Sqrt(hx * hx + hy * hy);
                        float spec = SmoothStep(1.0f, 0.35f, hd) * (1f - SmoothStep(0.76f, 0.94f, dTop));
                        innerCol = Color.Lerp(innerCol, Color.white, spec * 0.50f);

                        // Secondary crisp highlight dot
                        float h2 = Vector2.Distance(new Vector2(x, y), new Vector2(cx - rx * 0.45f, topCy + ry * 0.12f)) / (rx * 0.16f);
                        innerCol = Color.Lerp(innerCol, Color.white, SmoothStep(1f, 0.1f, h2) * 0.32f);

                        // Clean front bevel lip separating top face from curved cylinder side
                        if (dyTop < -0.04f)
                        {
                            float lip = SmoothStep(-3.4f, 0f, topEdgePx) * SmoothStep(-0.04f, -0.32f, dyTop);
                            innerCol = Color.Lerp(innerCol, Outline, lip * 0.58f);
                        }
                    }
                    else if (inBot || inSideBand)
                    {
                        // Multi-band 3D cylindrical lighting: key light left, deep shadow right, soft bounce light far-right
                        float keyLight = Mathf.Clamp01(0.56f - dx * 0.48f);
                        innerCol = Color.Lerp(sideCol * 0.72f, topCol * 0.98f, keyLight);

                        // Glossy vertical specular highlight stripe along left curve
                        float sheen = Mathf.Exp(-Mathf.Pow((dx + 0.46f) * 4.8f, 2f));
                        innerCol = Color.Lerp(innerCol, hiCol, sheen * 0.58f);

                        // Subtle rim bounce light on right edge for true 3D curvature
                        float rimBounce = Mathf.Exp(-Mathf.Pow((dx - 0.84f) * 6.0f, 2f));
                        innerCol = Color.Lerp(innerCol, hiCol, rimBounce * 0.28f);

                        // Under-lip micro occlusion directly below top ellipse
                        float lipShadow = SmoothStep(14f, 0f, topEdgePx) * 0.22f;
                        innerCol = Color.Lerp(innerCol, sideCol * 0.55f, lipShadow);
                    }
                    else
                    {
                        innerCol = Outline;
                    }

                    float innerMask = SmoothStep(1.2f, -1.2f, bodySdf);
                    Color finalCol = Color.Lerp(Outline, innerCol, innerMask);
                    finalCol.a = outerAlpha;
                    tex.SetPixel(x, y, finalCol);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateShadowTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rx = w * 0.45f;
            float ry = h * 0.42f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = SmoothStep(1.0f, 0.20f, d) * 0.56f;
                    tex.SetPixel(x, y, new Color(0.01f, 0.02f, 0.05f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTurretBaseTexture(int w, int h)
        {
            // True 2.5D Isometric Mech Pedestal with extruded metallic side skirt & 4 armored stabilizer legs
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float topCy = h * 0.54f;
            float botCy = h * 0.43f;
            float rOuter = w * 0.31f;
            float rDeck = w * 0.25f;
            float rCore = w * 0.145f;

            // Night-Ops Dark Titanium Mech Pedestal palette
            Color metalBright = new Color(0.56f, 0.65f, 0.78f, 1f);
            Color metalMid = new Color(0.24f, 0.31f, 0.44f, 1f);
            Color metalSkirt = new Color(0.13f, 0.18f, 0.28f, 1f);
            Color armorDark = new Color(0.08f, 0.11f, 0.19f, 1f);
            Color armorMid = new Color(0.18f, 0.24f, 0.35f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = x - cx;
                    float pyTop = y - topCy;
                    float pyBot = y - botCy;
                    float rTop = Mathf.Sqrt(px * px + pyTop * pyTop);
                    float rBot = Mathf.Sqrt(px * px + pyBot * pyBot);

                    // 4 heavy angled mechanical stabilizer legs (extruded downward slightly for 3D depth)
                    float footTopSd = 999f;
                    float footSideSd = 999f;
                    for (int f = 0; f < 4; f++)
                    {
                        float fa = (f * 90f + 45f) * Mathf.Deg2Rad;
                        float fx = Mathf.Cos(fa) * (rOuter * 1.02f);
                        float fyTop = Mathf.Sin(fa) * (rOuter * 0.96f);
                        float lx = (px - fx) * Mathf.Cos(-fa) - (pyTop - fyTop) * Mathf.Sin(-fa);
                        float ly = (px - fx) * Mathf.Sin(-fa) + (pyTop - fyTop) * Mathf.Cos(-fa);
                        footTopSd = Mathf.Min(footTopSd, BoxSdf(lx, ly, 27f, 20f, 7f));

                        float lxB = (px - fx) * Mathf.Cos(-fa) - (pyBot - fyTop) * Mathf.Sin(-fa);
                        float lyB = (px - fx) * Mathf.Sin(-fa) + (pyBot - fyTop) * Mathf.Cos(-fa);
                        footSideSd = Mathf.Min(footSideSd, BoxSdf(lxB, lyB, 27f, 20f, 7f));
                    }

                    // 3D cylindrical pedestal silhouette (top circle + side wall + bottom circle)
                    float pedTopSd = rTop - rOuter;
                    float pedBotSd = rBot - rOuter;
                    float pedSideSd = (y >= botCy && y <= topCy) ? (Mathf.Abs(px) - rOuter) : Mathf.Min(pedTopSd, pedBotSd);
                    float pedSd = Mathf.Min(pedTopSd, Mathf.Min(pedBotSd, pedSideSd));

                    float allFeetSd = Mathf.Min(footTopSd, footSideSd);
                    float combinedSd = Mathf.Min(pedSd, allFeetSd);
                    float alpha = SmoothStep(1.5f, -1.5f, combinedSd - 6.2f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    Color col = Outline;
                    if (pedTopSd < 0f)
                    {
                        // Top armored metallic deck
                        float shade = Mathf.Clamp01(0.55f + (pyTop / rOuter) * 0.36f - (px / rOuter) * 0.24f);
                        col = Color.Lerp(metalMid, metalBright, shade);

                        // Recessed machined ring groove
                        if (Mathf.Abs(rTop - rDeck) < 4.5f)
                        {
                            col = Color.Lerp(armorDark, Outline, 0.55f);
                        }
                        else if (rTop < rDeck)
                        {
                            col = Color.Lerp(metalMid * 0.90f, metalBright, shade);
                            // 8 brushed metallic rivets around deck
                            for (int b = 0; b < 8; b++)
                            {
                                float ba = b * 45f * Mathf.Deg2Rad;
                                float bx = Mathf.Cos(ba) * ((rDeck + rCore) * 0.52f);
                                float by = Mathf.Sin(ba) * ((rDeck + rCore) * 0.52f);
                                float bd = Vector2.Distance(new Vector2(px, pyTop), new Vector2(bx, by));
                                if (bd < 5.5f) col = bd < 3.2f ? metalBright : armorDark;
                            }

                            if (rTop < rCore)
                            {
                                // Inner recessed rotating turret well
                                float wellShade = Mathf.Clamp01(0.45f - (pyTop / rCore) * 0.4f);
                                col = Color.Lerp(armorDark, armorMid, wellShade);
                                if (Mathf.Abs(rTop - rCore) < 3.5f) col = Outline;
                            }
                        }

                        // Specular crescent on upper-left rim
                        float rimSpec = SmoothStep(rOuter * 0.78f, rOuter * 0.96f, rTop) * Mathf.Clamp01((pyTop - px * 0.5f) / rOuter);
                        col = Color.Lerp(col, Color.white, rimSpec * 0.5f);

                        // Crisp dark front lip between top deck & 3D vertical skirt
                        if (pyTop < 0f && pedTopSd > -4.2f)
                            col = Color.Lerp(col, Outline, 0.65f);

                        col = Color.Lerp(Outline, col, SmoothStep(1.2f, -1.2f, pedTopSd));
                    }
                    else if (pedSd < 0f)
                    {
                        // 3D cylindrical pedestal side skirt!
                        float sideLight = Mathf.Clamp01(0.55f - (px / rOuter) * 0.45f);
                        col = Color.Lerp(metalSkirt * 0.72f, metalMid * 1.05f, sideLight);
                        float sheen = Mathf.Exp(-Mathf.Pow((px / rOuter + 0.45f) * 4.5f, 2f));
                        col = Color.Lerp(col, metalBright, sheen * 0.55f);
                        col = Color.Lerp(Outline, col, SmoothStep(1.2f, -1.2f, pedSd));
                    }
                    else if (footTopSd < 0f)
                    {
                        // Top face of armored stabilizer leg
                        float shade = Mathf.Clamp01(0.52f + (pyTop / (w * 0.4f)) * 0.4f);
                        col = Color.Lerp(armorDark * 1.1f, armorMid * 1.25f, shade);
                        col = Color.Lerp(Outline, col, SmoothStep(1.2f, -1.2f, footTopSd));
                    }
                    else if (footSideSd < 0f)
                    {
                        // Extruded 3D side wall of stabilizer leg
                        col = armorDark * 0.78f;
                        col = Color.Lerp(Outline, col, SmoothStep(1.2f, -1.2f, footSideSd));
                    }

                    col.a = alpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTurretBarrelTexture(int w, int h)
        {
            // Sculpted 3D Toy-Mech Turret Dome + Twin-Rail Plasma Cannon + Heavy Flared Muzzle Brake
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float pivotX = w * 0.28f;
            float cy = h * 0.5f;

            // Night-Ops Sleek Gunmetal-Titanium Turret Cupola & Plasma Cannon palette
            Color whiteBright = new Color(0.68f, 0.77f, 0.90f, 1f);
            Color metalMid = new Color(0.30f, 0.38f, 0.52f, 1f);
            Color metalDeep = new Color(0.15f, 0.21f, 0.32f, 1f);
            Color gunMetal = new Color(0.09f, 0.13f, 0.22f, 1f);
            Color gunLight = new Color(0.26f, 0.33f, 0.46f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = x - pivotX;
                    float py = y - cy;

                    // Rear armored 3D dome cupola + twin side trunnion cheeks
                    float domeSd = Mathf.Sqrt(px * px + py * py) - 47f;
                    float cheekSd = BoxSdf(px - 6f, Mathf.Abs(py) - 44f, 18f, 9f, 5f);
                    // Main plasma cannon barrel body + twin outer rails
                    float barrelSd = BoxSdf(px - 86f, py, 74f, 20f, 7f);
                    float collarSd = BoxSdf(px - 62f, py, 12f, 25f, 5f);
                    // Heavy flared muzzle brake at tip
                    float muzzleSd = BoxSdf(px - 166f, py, 20f, 26f, 7f);

                    float combinedSd = Mathf.Min(
                        Mathf.Min(domeSd, cheekSd),
                        Mathf.Min(barrelSd, Mathf.Min(collarSd, muzzleSd)));

                    float alpha = SmoothStep(1.5f, -1.5f, combinedSd - 5.5f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    // 3D cylindrical vertical shading across barrel & spherical dome shading
                    float cylShade = Mathf.Clamp01(0.52f + (py / 28f) * 0.48f);
                    Color col = Outline;

                    if (muzzleSd < 0f)
                    {
                        col = Color.Lerp(gunMetal * 0.75f, gunLight * 1.15f, cylShade);
                        // Highlight groove on muzzle brake
                        if (Mathf.Abs(px - 164f) < 3.5f) col = Color.Lerp(col, Outline, 0.65f);
                        float spec = Mathf.Exp(-Mathf.Pow((py - 12f) * 0.14f, 2f));
                        col = Color.Lerp(col, whiteBright, spec * 0.35f);
                    }
                    else if (collarSd < 0f)
                    {
                        col = Color.Lerp(gunMetal * 0.85f, gunLight * 1.1f, cylShade);
                    }
                    else if (domeSd < 0f)
                    {
                        // 3D spherical lighting on turret cupola
                        float nx = px / 47f;
                        float ny = py / 47f;
                        float nz = Mathf.Sqrt(Mathf.Max(0.05f, 1f - nx * nx - ny * ny));
                        float diff = Mathf.Clamp01(nx * -0.25f + ny * 0.55f + nz * 0.78f);
                        col = Color.Lerp(metalDeep, whiteBright, diff);

                        // Armored dark center crest stripe with side bevels
                        if (Mathf.Abs(py) < 15f)
                        {
                            col = Color.Lerp(gunMetal * 0.82f, gunLight * 1.1f, diff);
                            if (Mathf.Abs(Mathf.Abs(py) - 14f) < 2.2f) col = Outline;
                        }

                        // Specular dome gloss top-left
                        float specD = Vector2.Distance(new Vector2(px, py), new Vector2(-14f, 18f)) / 24f;
                        col = Color.Lerp(col, Color.white, SmoothStep(1f, 0.1f, specD) * 0.42f);
                    }
                    else if (cheekSd < 0f)
                    {
                        col = Color.Lerp(gunMetal, gunLight, cylShade);
                    }
                    else if (barrelSd < 0f)
                    {
                        // Twin metallic side rails framing the glowing energy core
                        col = Color.Lerp(metalDeep * 0.9f, whiteBright, cylShade);
                        if (Mathf.Abs(py) < 11.5f)
                        {
                            // Dark recessed energy channel inside barrel
                            col = gunMetal * 0.72f;
                        }
                        else
                        {
                            float spec = Mathf.Exp(-Mathf.Pow((py - 15f) * 0.22f, 2f));
                            col = Color.Lerp(col, Color.white, spec * 0.5f);
                        }
                    }

                    // Crisp dark outline & part seam lines
                    float inner = SmoothStep(1.2f, -1.2f, combinedSd);
                    col = Color.Lerp(Outline, col, inner);
                    if (Mathf.Abs(domeSd) < 2.4f && px > 0f) col = Outline;
                    if (Mathf.Abs(collarSd) < 2.2f) col = Outline;
                    if (Mathf.Abs(muzzleSd) < 2.4f) col = Outline;

                    col.a = alpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTurretBarrelGlowTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float pivotX = w * 0.28f;
            float cy = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = x - pivotX;
                    float py = y - cy;

                    // Glowing energy plasma tube inside barrel
                    float coreSd = BoxSdf(px - 108f, py, 46f, 8.5f, 4.5f);
                    // Glowing rear dome power indicator crystal
                    float slotSd = BoxSdf(px - 0f, py, 18f, 7f, 3.5f);
                    // Glowing inner muzzle bore tip
                    float tipSd = BoxSdf(px - 181f, py, 6f, 11f, 3f);

                    float sd = Mathf.Min(coreSd, Mathf.Min(slotSd, tipSd));
                    float a = SmoothStep(2.0f, -1.5f, sd);
                    if (a <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float centerBoost = Mathf.Clamp01(1f - Mathf.Abs(py) / 9f);
                    float val = Mathf.Lerp(0.84f, 1.0f, centerBoost);
                    tex.SetPixel(x, y, new Color(val, val, val, a));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateMuzzleFlashTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float ox = w * 0.22f;
            float cy = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - ox) / (w * 0.72f);
                    float dy = (y - cy) / (h * 0.44f);
                    if (dx < -0.18f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);

                    // Energetic forward star-burst spikes
                    float spikes = 0.55f + 0.45f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 2f);
                    float forwardMask = SmoothStep(-0.18f, 0.08f, dx);
                    float burst = SmoothStep(spikes, 0.08f, r) * forwardMask;
                    float hotCore = SmoothStep(0.32f, 0.02f, r);

                    float alpha = Mathf.Clamp01(Mathf.Max(burst * 0.92f, hotCore));
                    float brightness = Mathf.Lerp(0.88f, 1.0f, hotCore);
                    tex.SetPixel(x, y, new Color(brightness, brightness, brightness, alpha));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateProjectileOrbTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float coreR = w * 0.28f;
            float glowR = w * 0.48f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    if (r > glowR)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float glowA = SmoothStep(glowR, coreR * 0.85f, r) * 0.45f;
                    float coreA = SmoothStep(coreR + 1.5f, coreR - 1.5f, r);
                    float totalA = Mathf.Clamp01(Mathf.Max(glowA, coreA));

                    // Specular white highlight top-left
                    float specDist = Vector2.Distance(new Vector2(dx, dy), new Vector2(-coreR * 0.28f, coreR * 0.28f));
                    float spec = SmoothStep(coreR * 0.55f, 0f, specDist);
                    float brightness = Mathf.Lerp(0.88f, 1f, Mathf.Max(spec, SmoothStep(coreR, 0f, r) * 0.4f));

                    tex.SetPixel(x, y, new Color(brightness, brightness, brightness, totalA));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateDashedRingTexture(int w, int h, int dashCount, float radiusNorm, float thicknessNorm)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rTarget = w * radiusNorm;
            float halfThick = w * thicknessNorm * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float radialDist = Mathf.Abs(r - rTarget);

                    if (radialDist > halfThick + 2f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float ang = Mathf.Atan2(dy, dx);
                    if (ang < 0f) ang += Mathf.PI * 2f;
                    float seg = (ang / (Mathf.PI * 2f)) * dashCount;
                    float frac = seg - Mathf.Floor(seg);

                    float dashMask = SmoothStep(0.03f, 0.08f, frac) * SmoothStep(0.66f, 0.61f, frac);
                    float ringMask = SmoothStep(halfThick + 1.5f, halfThick - 1.5f, radialDist);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, dashMask * ringMask));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTargetReticleTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rx = w * 0.44f;
            float ry = h * 0.36f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ringDist = Mathf.Abs(d - 1f) * Mathf.Min(rx, ry);
                    float ringMask = SmoothStep(5.5f, 2.5f, ringDist);

                    // 4 corner bracket gaps
                    float ang = Mathf.Atan2(dy, dx);
                    float s = Mathf.Abs(Mathf.Sin(ang * 2f));
                    float bracketMask = SmoothStep(0.25f, 0.38f, s);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, ringMask * bracketMask));
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePopRingTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rTarget = w * 0.40f;
            float thick = w * 0.045f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float d = Mathf.Abs(r - rTarget);
                    float core = SmoothStep(thick, 0f, d);
                    float glow = SmoothStep(thick * 2.5f, 0f, d) * 0.4f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(core + glow)));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSplashDropletTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rx = w * 0.42f;
            float ry = h * 0.24f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    // Teardrop taper toward -X
                    float taper = Mathf.Lerp(0.45f, 1.15f, Mathf.Clamp01((dx + 1f) * 0.5f));
                    float d = Mathf.Sqrt(dx * dx + (dy / taper) * (dy / taper));
                    float a = SmoothStep(1.05f, 0.85f, d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateArcadeButtonBaseTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.45f;
            float rOuter = w * 0.44f;

            // Dark-Mode sleek slate bezel for bottom glowing 3D arcade push-buttons
            Color rimLight = new Color(0.30f, 0.38f, 0.52f, 1f);
            Color rimDark = new Color(0.10f, 0.14f, 0.24f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float sd = r - rOuter;
                    float alpha = SmoothStep(1.5f, -1.5f, sd - 5.5f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float shade = Mathf.Clamp01(0.55f + (dy / rOuter) * 0.45f);
                    Color col = Color.Lerp(rimDark, rimLight, shade);
                    float inner = SmoothStep(1.5f, -1.5f, sd);
                    col = Color.Lerp(Outline, col, inner);
                    col.a = alpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateArcadeButtonCapTexture(int w, int h)
        {
            // White glossy 3D button dome tinted by UI Image.color
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float topCy = h * 0.57f;
            float botCy = h * 0.44f;
            float r = w * 0.34f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dTop = Mathf.Sqrt(dx * dx + (y - topCy) * (y - topCy));
                    float dBot = Mathf.Sqrt(dx * dx + (y - botCy) * (y - botCy));

                    float bodySd;
                    if (y > topCy) bodySd = dTop - r;
                    else if (y < botCy) bodySd = dBot - r;
                    else bodySd = Mathf.Min(Mathf.Abs(dx) - r, Mathf.Min(dTop - r, dBot - r));

                    float alpha = SmoothStep(1.5f, -1.5f, bodySd - 4.5f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    Color innerCol;
                    if (dTop <= r)
                    {
                        float grad = Mathf.Clamp01(0.86f + ((y - topCy) / r) * 0.14f);
                        float specDist = Vector2.Distance(new Vector2(x, y), new Vector2(cx - r * 0.25f, topCy + r * 0.35f));
                        float spec = SmoothStep(r * 0.45f, 0f, specDist) * 0.28f;
                        float v = Mathf.Clamp01(grad + spec);
                        innerCol = new Color(v, v, v, 1f);
                    }
                    else
                    {
                        float sideShade = Mathf.Lerp(0.65f, 0.78f, Mathf.Clamp01(0.5f - dx / (r * 2f)));
                        innerCol = new Color(sideShade, sideShade, sideShade, 1f);
                    }

                    float innerMask = SmoothStep(1.2f, -1.2f, bodySd);
                    Color finalCol = Color.Lerp(new Color(0.2f, 0.22f, 0.28f, 1f), innerCol, innerMask);
                    finalCol.a = alpha;
                    tex.SetPixel(x, y, finalCol);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateSoftGlowTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float maxR = w * 0.44f; // Guarantees 100% zero-alpha border buffer to prevent atlas bleed
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) / maxR;
                    float a = r >= 1f ? 0f : Mathf.Pow(Mathf.Clamp01(1f - r), 2.1f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePillTexture(int w, int h)
        {
            // Clean soft-rounded candy badge (balanced corner radius, zero football squashing!)
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float bx = w * 0.5f - 2f;
            float by = h * 0.5f - 2f;
            float radius = 15f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float qx = Mathf.Abs(x - cx) - bx + radius;
                    float qy = Mathf.Abs(y - cy) - by + radius;
                    float d = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                            + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    float a = SmoothStep(1.4f, -1.4f, d);
                    if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }
                    // Subtle bubbly top sheen
                    float ny = (float)y / h;
                    float sheen = Mathf.Lerp(0.92f, 1.0f, ny) + SmoothStep(0.72f, 0.94f, ny) * 0.08f;
                    float v = Mathf.Clamp01(sheen);
                    tex.SetPixel(x, y, new Color(v, v, v, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePill3DTexture(int w, int h)
        {
            // Juicy Candy-Crush 3D Glossy Bubble Button (balanced 26px corners + plump glossy dome + 3D extruded base!)
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float topCy = h * 0.55f;
            float botCy = h * 0.44f;
            float bx = w * 0.5f - 4f;
            float by = h * 0.39f;
            float radius = 26f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float qx = Mathf.Abs(x - cx) - bx + radius;
                    float qyTop = Mathf.Abs(y - topCy) - by + radius;
                    float dTop = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qyTop, 0f) * Mathf.Max(qyTop, 0f))
                               + Mathf.Min(Mathf.Max(qx, qyTop), 0f) - radius;

                    float qyBot = Mathf.Abs(y - botCy) - by + radius;
                    float dBot = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qyBot, 0f) * Mathf.Max(qyBot, 0f))
                               + Mathf.Min(Mathf.Max(qx, qyBot), 0f) - radius;

                    float dAll = Mathf.Min(dTop, dBot);
                    float a = SmoothStep(1.5f, -1.5f, dAll);
                    if (a <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float val;
                    if (dTop <= 0f)
                    {
                        float ny = Mathf.Clamp01((y - (topCy - by)) / (by * 2f));
                        // Plump candy dome lighting + bright glossy upper reflection bar + inner rim
                        val = Mathf.Lerp(0.84f, 1.00f, ny);
                        float glossStrip = SmoothStep(0.62f, 0.86f, ny) * SmoothStep(-2.5f, -8f, dTop) * 0.22f;
                        float botGlow = SmoothStep(0.20f, 0.04f, ny) * 0.08f;
                        float borderShade = SmoothStep(-2.5f, 0f, dTop) * 0.10f;
                        val = Mathf.Clamp01(val + glossStrip + botGlow - borderShade);
                    }
                    else
                    {
                        // Rich darker extruded 3D candy lip
                        val = 0.66f;
                    }

                    tex.SetPixel(x, y, new Color(val, val, val, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateGridTileTexture(int w, int h, Color bg, Color line)
        {
            // Dual-scale architectural studio blueprint grid with major/minor lines & subtle corner dots
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color minorLine = Color.Lerp(bg, line, 0.45f);
            Color majorLine = Color.Lerp(bg, line, 0.92f);
            Color dotCol = Color.Lerp(bg, line, 1.45f);
            int half = w / 2;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isMajor = x < 3 || y < 3;
                    bool isMinor = Mathf.Abs(x - half) < 1 || Mathf.Abs(y - half) < 1;
                    bool isCornerCross = (x < 10 && y < 3) || (y < 10 && x < 3) || (x > w - 8 && y < 3) || (y > h - 8 && x < 3);

                    Color col = bg;
                    if (isMinor) col = minorLine;
                    if (isMajor) col = majorLine;
                    if (isCornerCross) col = dotCol;
                    tex.SetPixel(x, y, col);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateStudioVignetteTexture(int w, int h)
        {
            // Midnight Night Mode dramatic radial spotlight (soft indigo-blue glow at center -> obsidian corners)
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.54f;
            float maxR = w * 0.66f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / maxR;
                    float dy = (y - cy) / (maxR * 1.15f);
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    // Soft glowing cyber-indigo halo near center turret
                    float centerGlow = SmoothStep(0.68f, 0.0f, r);
                    // Deep dark edge vignette
                    float edgeDark = SmoothStep(0.42f, 1.12f, r);

                    if (centerGlow > edgeDark)
                    {
                        tex.SetPixel(x, y, new Color(0.16f, 0.28f, 0.58f, centerGlow * 0.26f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.01f, 0.015f, 0.04f, edgeDark * 0.62f));
                    }
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateAmbientMoteTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float maxR = w * 0.46f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) / maxR;
                    float a = SmoothStep(1f, 0.15f, r);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateAppIconTexture(int w, int h, ColorPaletteConfig palette)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            // Midnight Night Mode glowing indigo-slate backdrop with subtle blueprint grid
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(w * 0.5f, h * 0.5f)) / (w * 0.72f);
                    Color bg = Color.Lerp(new Color(0.11f, 0.17f, 0.32f, 1f), new Color(0.03f, 0.045f, 0.10f, 1f), Mathf.Clamp01(d));
                    if (x % 64 < 3 || y % 64 < 3) bg = Color.Lerp(bg, new Color(0.22f, 0.34f, 0.58f, 1f), 0.35f);
                    tex.SetPixel(x, y, bg);
                }
            }

            // Composite 3 stacked discs (Yellow bottom, Blue middle, Red popping slightly up & right)
            DiscColor[] stack = { DiscColor.Yellow, DiscColor.Blue, DiscColor.Red };
            Vector2Int[] offsets =
            {
                new Vector2Int(w / 2, (int)(h * 0.30f)),
                new Vector2Int(w / 2, (int)(h * 0.45f)),
                new Vector2Int((int)(w * 0.54f), (int)(h * 0.68f))
            };

            for (int i = 0; i < stack.Length; i++)
            {
                var entry = palette.GetEntry(stack[i]);
                Texture2D disc = CreateDiscTexture(320, 240, entry.topColor, entry.sideColor, entry.highlightColor);
                BlitAlpha(tex, disc, offsets[i].x - disc.width / 2, offsets[i].y - disc.height / 2);
                Object.DestroyImmediate(disc);
            }

            tex.Apply();
            return tex;
        }

        private static void BlitAlpha(Texture2D dst, Texture2D src, int ox, int oy)
        {
            for (int y = 0; y < src.height; y++)
            {
                int dy = oy + y;
                if (dy < 0 || dy >= dst.height) continue;
                for (int x = 0; x < src.width; x++)
                {
                    int dx = ox + x;
                    if (dx < 0 || dx >= dst.width) continue;
                    Color sc = src.GetPixel(x, y);
                    if (sc.a <= 0.001f) continue;
                    Color dc = dst.GetPixel(dx, dy);
                    Color outC = Color.Lerp(dc, sc, sc.a);
                    outC.a = 1f;
                    dst.SetPixel(dx, dy, outC);
                }
            }
        }

        private static float BoxSdf(float px, float py, float bx, float by, float r)
        {
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                   + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static Texture2D CreateArmorOverlayTexture(int w, int h, bool cracked)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float rx = w * 0.41f;
            float ry = h * 0.25f;
            float topCy = h * 0.61f;
            float botCy = h * 0.37f;

            Color steelLight = new Color(0.92f, 0.95f, 0.98f, 1f);
            Color steelDark = new Color(0.52f, 0.58f, 0.66f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dyTop = (y - topCy) / ry;
                    float dyBot = (y - botCy) / ry;
                    float dTop = Mathf.Sqrt(dx * dx + dyTop * dyTop);
                    float dBot = Mathf.Sqrt(dx * dx + dyBot * dyBot);

                    Color col = Color.clear;

                    // Metallic steel collar wrapping the bottom half of the cylindrical side wall
                    bool inBand = Mathf.Abs(x - cx) <= rx + 1f && y <= topCy - ry * 0.12f && (dBot <= 1.02f || y >= botCy);
                    if (inBand && dTop > 0.96f)
                    {
                        float bandTopY = topCy - ry * 0.62f * Mathf.Sqrt(Mathf.Max(0f, 1f - dx * dx)) - 14f;
                        float bandBotY = botCy - ry * Mathf.Sqrt(Mathf.Max(0f, 1f - dx * dx));
                        if (y <= bandTopY && y >= bandBotY - 2f)
                        {
                            float light = Mathf.Clamp01(0.55f - dx * 0.4f);
                            col = Color.Lerp(steelDark, steelLight, light);
                            if (Mathf.Abs(y - bandTopY) < 3.5f) col = Outline;

                            // Rivets along metallic band
                            float[] rivetXs = { -0.68f, -0.24f, 0.24f, 0.68f };
                            for (int r = 0; r < rivetXs.Length; r++)
                            {
                                float rvx = cx + rivetXs[r] * rx;
                                float rvy = (bandTopY + bandBotY) * 0.52f;
                                if (Vector2.Distance(new Vector2(x, y), new Vector2(rvx, rvy)) < 5.5f)
                                    col = Outline;
                            }
                        }
                    }

                    // Crisp metallic outer ring lip on top face (leaving center color clearly visible!)
                    if (dTop <= 1.0f && dTop >= 0.78f)
                    {
                        float light = Mathf.Clamp01(0.55f + dyTop * 0.35f - dx * 0.2f);
                        col = Color.Lerp(steelDark * 1.1f, steelLight, light);
                        if (dTop < 0.83f || dTop > 0.96f) col = Color.Lerp(col, Outline, 0.7f);
                    }

                    // Jagged crack lightning lines when armor has been hit once!
                    if (cracked && dTop <= 0.96f)
                    {
                        float crack1 = Mathf.Abs((dyTop - 0.1f) - Mathf.Sin(dx * 5.2f) * 0.24f);
                        float crack2 = Mathf.Abs((dx + 0.15f) - Mathf.Sin(dyTop * 6.0f) * 0.18f);
                        if (crack1 < 0.08f || (crack2 < 0.08f && dyTop < 0.25f))
                        {
                            col = Outline;
                        }
                        else if (crack1 < 0.14f || (crack2 < 0.14f && dyTop < 0.25f))
                        {
                            col = new Color(1f, 1f, 1f, 0.85f);
                        }
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateIceOverlayTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float rx = w * 0.41f;
            float ry = h * 0.25f;
            float topCy = h * 0.61f;

            Color iceCyan = new Color(0.45f, 0.94f, 1.0f, 1f);
            Color iceWhite = new Color(0.92f, 0.99f, 1.0f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / rx;
                    float dyTop = (y - topCy) / ry;
                    float dTop = Mathf.Sqrt(dx * dx + dyTop * dyTop);
                    float ang = Mathf.Atan2(dyTop, dx);

                    Color col = Color.clear;
                    // Frosted crystalline rim on top ellipse
                    float frostWave = 0.72f + 0.08f * Mathf.Sin(ang * 8f);
                    if (dTop <= 1.02f && dTop >= frostWave)
                    {
                        float t = Mathf.Clamp01((dTop - frostWave) / (1.02f - frostWave));
                        col = Color.Lerp(iceCyan, iceWhite, t * 0.65f);
                        col.a = SmoothStep(frostWave, frostWave + 0.08f, dTop) * 0.9f;
                    }

                    // Crisp 6-point snowflake star sparkle in center of top face
                    if (dTop < 0.48f)
                    {
                        float r = dTop;
                        float spoke = Mathf.Abs(Mathf.Sin(ang * 3f));
                        if (spoke < 0.14f / Mathf.Max(0.12f, r))
                        {
                            col = new Color(1f, 1f, 1f, SmoothStep(0.48f, 0.12f, r) * 0.88f);
                        }
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBombOverlayTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float rx = w * 0.41f;
            float ry = h * 0.25f;
            float topCy = h * 0.635f;

            Color fireOrange = new Color(1.0f, 0.44f, 0.08f, 1f);
            Color fireYellow = new Color(1.0f, 0.90f, 0.28f, 1f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = (x - cx) / rx;
                float dyTop = (y - topCy) / ry;
                float dTop = Mathf.Sqrt(dx * dx + dyTop * dyTop);
                float ang = Mathf.Atan2(dyTop, dx);

                Color col = Color.clear;
                // Glowing fiery hazard band around top rim
                if (dTop <= 1.0f && dTop >= 0.76f)
                {
                    float stripe = 0.5f + 0.5f * Mathf.Sin(ang * 12f);
                    col = Color.Lerp(fireOrange, fireYellow, stripe);
                    col.a = SmoothStep(0.76f, 0.84f, dTop) * 0.92f;
                }

                // Crisp 8-point starburst explosion icon in the center of the top face
                if (dTop < 0.54f)
                {
                    float starR = 0.26f + 0.24f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 4f)), 2.5f);
                    float a = SmoothStep(starR + 0.04f, starR - 0.04f, dTop);
                    if (a > 0.01f)
                    {
                        Color core = Color.Lerp(fireOrange, Color.white, SmoothStep(0.32f, 0.02f, dTop));
                        core.a = a;
                        col = core;
                    }
                }

                tex.SetPixel(x, y, col);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateEdgeChevronTexture(int w, int h)
        {
            // Pointing +X glowing warning chevron arrow
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f, cy = h * 0.5f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float px = x - cx, py = y - cy;
                float ay = Mathf.Abs(py);
                // Thick V-chevron pointing right (+X)
                float lineX = 28f - ay * 0.92f;
                float dist = Mathf.Abs(px - lineX);
                float a = SmoothStep(12f, 7f, dist) * SmoothStep(38f, 30f, ay);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBossCrownTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color goldTop = new Color(1.0f, 0.86f, 0.20f, 1f);
            Color goldBot = new Color(0.90f, 0.62f, 0.06f, 1f);
            Color gemRed = new Color(1.0f, 0.28f, 0.30f, 1f);

            float cx = w * 0.5f;
            float baseBot = h * 0.18f;
            float baseTop = h * 0.44f;
            float peakH = h * 0.84f;
            float halfW = w * 0.36f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / halfW; // -1 to 1
                    float maxCrownY = baseTop;
                    // 3 crown prongs (left, center tallest, right)
                    float centerProng = Mathf.Max(0f, 1f - Mathf.Abs(nx) / 0.42f) * (peakH - baseTop);
                    float leftProng = Mathf.Max(0f, 1f - Mathf.Abs(nx + 0.82f) / 0.38f) * (peakH * 0.88f - baseTop);
                    float rightProng = Mathf.Max(0f, 1f - Mathf.Abs(nx - 0.82f) / 0.38f) * (peakH * 0.88f - baseTop);
                    maxCrownY += Mathf.Max(centerProng, Mathf.Max(leftProng, rightProng));

                    float sideTapering = Mathf.Lerp(0.86f, 1.06f, Mathf.Clamp01((y - baseBot) / (peakH - baseBot)));
                    float dxEdge = (Mathf.Abs(x - cx) - halfW * sideTapering);
                    float dyBot = baseBot - y;
                    float dyTop = y - maxCrownY;
                    float sd = Mathf.Max(dxEdge, Mathf.Max(dyBot, dyTop));

                    float alpha = SmoothStep(1.5f, -1.5f, sd - 5.5f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float shade = Mathf.Clamp01((y - baseBot) / (peakH - baseBot));
                    Color col = Color.Lerp(goldBot, goldTop, shade);
                    // Ruby gem in center band
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(cx, (baseBot + baseTop) * 0.55f)) < 11f)
                        col = gemRed;

                    float inner = SmoothStep(1.2f, -1.2f, sd);
                    col = Color.Lerp(Outline, col, inner);
                    col.a = alpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateHeartTexture(int w, int h, bool filled)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color fillTop = new Color(1.0f, 0.38f, 0.42f, 1f);
            Color fillBot = new Color(0.86f, 0.18f, 0.25f, 1f);
            Color emptyCol = new Color(0.80f, 0.84f, 0.90f, 0.72f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Exact Inigo Quilez Euclidean heart SDF (uniform outline thickness!)
                    float px = Mathf.Abs((x - w * 0.5f) / (w * 0.40f));
                    float py = (y - h * 0.17f) / (h * 0.64f);
                    float sd;
                    if (py + px > 1.0f)
                    {
                        float dx = px - 0.25f;
                        float dy = py - 0.75f;
                        sd = Mathf.Sqrt(dx * dx + dy * dy) - 0.35355339f;
                    }
                    else
                    {
                        float d1 = px * px + (py - 1f) * (py - 1f);
                        float m = 0.5f * Mathf.Max(px + py, 0f);
                        float d2 = (px - m) * (px - m) + (py - m) * (py - m);
                        sd = Mathf.Sqrt(Mathf.Min(d1, d2)) * Mathf.Sign(px - py);
                    }

                    float sdPx = sd * (w * 0.40f);
                    float alpha = SmoothStep(1.5f, -1.5f, sdPx - 4.5f);
                    if (alpha <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    Color inner;
                    if (filled)
                    {
                        inner = Color.Lerp(fillBot, fillTop, Mathf.Clamp01(py));
                        float sx = (x - w * 0.36f) / (w * 0.16f);
                        float sy = (y - h * 0.62f) / (h * 0.16f);
                        float spec = SmoothStep(1.0f, 0f, Mathf.Sqrt(sx * sx + sy * sy));
                        inner = Color.Lerp(inner, Color.white, spec * 0.48f);
                    }
                    else
                    {
                        inner = emptyCol;
                    }

                    float innerMask = SmoothStep(1.2f, -1.2f, sdPx);
                    Color col = Color.Lerp(filled ? Outline : new Color(0.55f, 0.60f, 0.68f, 0.85f), inner, innerMask);
                    col.a = alpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateRoundedCardTexture(int w, int h, float radius)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float bx = w * 0.5f - 4f;
            float by = h * 0.5f - 4f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float sd = BoxSdf(x - cx, y - cy, bx, by, radius);
                    float a = SmoothStep(1.5f, -1.5f, sd);
                    if (a <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    float border = SmoothStep(-4f, -1f, sd);
                    Color col = Color.Lerp(Color.white, new Color(0.86f, 0.90f, 0.95f, 1f), border);
                    col.a = a;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return tex;
        }

        private static void SaveSpritePng(Texture2D tex, string assetPath, float ppu, Vector2 pivot, Vector4? border = null)
        {
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(assetPath, png);
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.spritePivot = pivot;
                if (border.HasValue) importer.spriteBorder = border.Value;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;

                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                if (border.HasValue) settings.spriteBorder = border.Value;
                importer.SetTextureSettings(settings);

                importer.SaveAndReimport();
            }
        }

        private static void SaveTexturePng(Texture2D tex, string assetPath, TextureWrapMode wrapMode, float ppu)
        {
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(assetPath, png);
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = wrapMode;
                importer.SaveAndReimport();
            }
        }

        private static void CreateOrUpdateSpriteAtlas()
        {
            SpriteAtlasAsset atlas = new SpriteAtlasAsset();
            atlas.SetPackingSettings(new SpriteAtlasPackingSettings
            {
                blockOffset = 1,
                enableRotation = false,
                enableTightPacking = false,
                padding = 8
            });

            atlas.SetTextureSettings(new SpriteAtlasTextureSettings
            {
                readable = false,
                generateMipMaps = false,
                sRGB = true,
                filterMode = FilterMode.Bilinear
            });

            Object spritesFolder = AssetDatabase.LoadAssetAtPath<Object>(SpritesDir);
            if (spritesFolder != null)
            {
                atlas.Add(new[] { spritesFolder });
            }

            SpriteAtlasAsset.Save(atlas, AtlasPath);
            AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceUpdate);
        }
    }
}
