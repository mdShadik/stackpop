using System.IO;
using UnityEditor;
using UnityEngine;

namespace StackPop.Editor
{
    /// <summary>
    /// Generates a rich, painterly, 100% vertically seamless Candy-Crush-inspired Saga World Map tile
    /// (540x1080) with winding cobblestone road, raised coral-terracotta curbs, lush curved gardens,
    /// glowing cyan water fountain, crystal garden shrine, mini StackPop pavilion, and glowing warm lanterns.
    /// Road centerline follows: x(t) = 0.50 + 0.24 * sin(t * 2 * PI) for t in [0, 1],
    /// guaranteeing pixel-perfect alignment with interactive Level Bubble nodes!
    /// </summary>
    public static class ProceduralSagaMapGenerator
    {
        public const float RoadAmplitudeNormalized = 0.24f;

        public static void GenerateSagaMapBackground(string spritesDir)
        {
            const int w = 540;
            const int h = 1080;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[w * h];

            // Precompute road centerline & tangent normals per scanline (100% periodic in y!)
            float[] roadX = new float[h];
            float[] roadSlope = new float[h];
            float[] roadArc = new float[h];
            float accumArc = 0f;

            for (int y = 0; y < h; y++)
            {
                float t = (float)y / h;
                float phase = t * Mathf.PI * 2f;
                roadX[y] = w * (0.50f + RoadAmplitudeNormalized * Mathf.Sin(phase));
                // dx/dy = (w * amp * 2*PI / h) * cos(phase)
                roadSlope[y] = (w * RoadAmplitudeNormalized * Mathf.PI * 2f / h) * Mathf.Cos(phase);
                if (y > 0)
                {
                    float dx = roadX[y] - roadX[y - 1];
                    accumArc += Mathf.Sqrt(dx * dx + 1f);
                }
                roadArc[y] = accumArc;
            }
            float totalArc = accumArc + 1f;

            // Palette: Vibrant Twilight Candy-Arcade Kingdom (matches reference warmth + Night Mode pop!)
            Color plazaBase = new Color(0.24f, 0.29f, 0.47f, 1f);
            Color plazaLight = new Color(0.32f, 0.38f, 0.58f, 1f);
            Color plazaGrout = new Color(0.14f, 0.18f, 0.32f, 1f);

            Color grassMid = new Color(0.24f, 0.62f, 0.26f, 1f);
            Color grassBright = new Color(0.46f, 0.78f, 0.24f, 1f);
            Color grassDeep = new Color(0.12f, 0.38f, 0.22f, 1f);

            Color roadStoneA = new Color(0.35f, 0.40f, 0.60f, 1f);
            Color roadStoneB = new Color(0.46f, 0.51f, 0.72f, 1f);
            Color roadGrout = new Color(0.17f, 0.20f, 0.35f, 1f);

            Color curbTop = new Color(0.95f, 0.62f, 0.50f, 1f);
            Color curbWarm = new Color(0.86f, 0.48f, 0.39f, 1f);
            Color curbDark = new Color(0.56f, 0.27f, 0.25f, 1f);

            const float roadHalfW = 54f;
            const float curbW = 16f;

            // Landmark centers (tucked cleanly into the wide outer & inner bends of the S-curve!)
            // Upper-left meadow fountain (road bends right at y=0.25, left at y=0.75 -> wait:
            // sin(0.25*2pi) = +1 (RIGHT!), sin(0.75*2pi) = -1 (LEFT!)
            // So at y=0.25 (bottom-quarter), road is RIGHT -> LEFT side is wide open!
            // At y=0.75 (top-quarter), road is LEFT -> RIGHT side is wide open!
            Vector2 fountainPos = new Vector2(w * 0.22f, h * 0.26f);   // Lower-left glowing Cyan Plasma Fountain!
            Vector2 gardenPos = new Vector2(w * 0.79f, h * 0.74f);     // Upper-right Crystal Shrine & Hedge!
            Vector2 pavilionPos = new Vector2(w * 0.78f, h * 0.51f);   // Mid-right Mini StackPop Plaza!
            Vector2 towerSculpPos = new Vector2(w * 0.19f, h * 0.55f); // Mid-left Glossy Stack Sculpture!

            Vector2[] lanternPos =
            {
                new Vector2(w * 0.87f, h * 0.33f),
                new Vector2(w * 0.14f, h * 0.82f),
                new Vector2(w * 0.42f, h * 0.08f)
            };

            // Pass 1: Terrain (Stone Plaza, Curved Meadows, Winding Cobblestone Road, Raised Coral Curbs)
            for (int y = 0; y < h; y++)
            {
                float rcx = roadX[y];
                float slope = roadSlope[y];
                float invCos = Mathf.Sqrt(1f + slope * slope);
                float arcU = roadArc[y];

                for (int x = 0; x < w; x++)
                {
                    float dxRoad = x - rcx;
                    // Perpendicular distance to curved road centerline
                    float perpDist = Mathf.Abs(dxRoad) / invCos;
                    float signedPerp = dxRoad / invCos;

                    // 1. Base Twilight Beveled Stone Courtyard
                    float diagU = (x * 0.82f + y * 0.57f) / 46f;
                    float diagV = (-x * 0.57f + y * 0.82f) / 46f;
                    float cellX = Mathf.Abs(Frac(diagU) - 0.5f);
                    float cellY = Mathf.Abs(Frac(diagV) - 0.5f);
                    float groutMask = SmoothStep(0.45f, 0.495f, Mathf.Max(cellX, cellY));
                    float tileHash = Hash2(Mathf.Floor(diagU), Mathf.Floor(diagV));
                    Color col = Color.Lerp(plazaBase, plazaLight, tileHash * 0.75f + (1f - cellY) * 0.25f);
                    col = Color.Lerp(col, plazaGrout, groutMask * 0.75f);

                    // 2. Lush Stylized Curved Emerald Gardens tucked into the wide S-curve pockets!
                    float meadowL = Vector2.Distance(new Vector2(x, y), new Vector2(w * 0.16f, h * 0.26f)) - 178f
                                  + Mathf.Sin(y * 0.025f) * 14f;
                    float meadowR = Vector2.Distance(new Vector2(x, y), new Vector2(w * 0.84f, h * 0.74f)) - 182f
                                  + Mathf.Cos(y * 0.025f) * 14f;
                    float meadowD = Mathf.Min(meadowL, meadowR);
                    float grassMask = SmoothStep(4f, -4f, meadowD);
                    if (grassMask > 0.001f)
                    {
                        float grassShade = Mathf.Clamp01(0.5f + Mathf.Sin(x * 0.018f + y * 0.012f) * 0.35f + (y % h) * 0.0002f);
                        Color gCol = Color.Lerp(grassMid, grassBright, grassShade);
                        // Dark lush rim along grass edge
                        float grassEdge = SmoothStep(-24f, -2f, meadowD);
                        gCol = Color.Lerp(gCol, grassDeep, grassEdge * 0.55f);
                        // Subtle stylized bush blobs
                        float blob = SmoothStep(0.62f, 0.85f, Mathf.Sin(x * 0.09f) * Mathf.Cos(y * 0.09f));
                        gCol = Color.Lerp(gCol, grassBright * 1.08f, blob * 0.28f);
                        col = Color.Lerp(col, gCol, grassMask);
                    }

                    // 3. Soft Ambient Occlusion Shadow cast by raised road curbs onto terrain
                    float aoBand = SmoothStep(roadHalfW + curbW + 24f, roadHalfW + curbW - 2f, perpDist);
                    col = Color.Lerp(col, col * 0.52f, aoBand * 0.65f);

                    // 4. Raised Warm Coral-Terracotta Curbs (with segmented bricks!)
                    if (perpDist <= roadHalfW + curbW + 2f)
                    {
                        float curbOuter = SmoothStep(roadHalfW + curbW + 1.5f, roadHalfW + curbW - 1.5f, perpDist);
                        float curbInner = SmoothStep(roadHalfW - 1.5f, roadHalfW + 1.5f, perpDist);
                        float curbMask = curbOuter * curbInner;

                        if (curbMask > 0.001f)
                        {
                            float curbT = Mathf.Clamp01((perpDist - roadHalfW) / curbW);
                            float brickPhase = Frac(arcU / 28f);
                            float brickSeam = SmoothStep(0.42f, 0.50f, Mathf.Abs(brickPhase - 0.5f));
                            Color cCol = Color.Lerp(curbTop, curbWarm, curbT);
                            // Beveled darker outer drop face
                            cCol = Color.Lerp(cCol, curbDark, SmoothStep(0.68f, 0.96f, curbT));
                            // Bright inner lip highlight
                            cCol = Color.Lerp(cCol, new Color(1f, 0.84f, 0.74f, 1f), SmoothStep(0.28f, 0.05f, curbT) * 0.45f);
                            cCol = Color.Lerp(cCol, curbDark * 0.75f, brickSeam * 0.70f);
                            col = Color.Lerp(col, cCol, curbMask);
                        }
                    }

                    // 5. Winding Beveled Cobblestone Road Interior
                    if (perpDist <= roadHalfW + 1.5f)
                    {
                        float roadMask = SmoothStep(roadHalfW + 1.5f, roadHalfW - 1.5f, perpDist);
                        // Periodic cobblestone coordinates aligned seamlessly with totalArc!
                        float rowsCount = Mathf.Round(totalArc / 24f);
                        float rowF = (arcU / totalArc) * rowsCount;
                        float rowIdx = Mathf.Floor(rowF);
                        float rowFrac = Frac(rowF);

                        float stagger = (Mathf.RoundToInt(rowIdx) % 2 == 0) ? 0f : 0.5f;
                        float colF = (signedPerp + roadHalfW) / 26f + stagger;
                        float colIdx = Mathf.Floor(colF);
                        float colFrac = Frac(colF);

                        // Rounded cobblestone pill SDF inside each cell
                        float sx = Mathf.Abs(colFrac - 0.5f) * 2f;
                        float sy = Mathf.Abs(rowFrac - 0.5f) * 2f;
                        float stoneEdge = Mathf.Sqrt(Mathf.Pow(Mathf.Max(0f, sx - 0.52f), 2f) + Mathf.Pow(Mathf.Max(0f, sy - 0.46f), 2f));
                        float stoneMask = SmoothStep(0.42f, 0.24f, stoneEdge);

                        float hVal = Hash2(colIdx, rowIdx);
                        Color stoneCol = Color.Lerp(roadStoneA, roadStoneB, hVal * 0.75f + (1f - rowFrac) * 0.25f);
                        // Subtle dome lighting on each stone + center road highlight
                        float centerGlow = 1f - Mathf.Clamp01(perpDist / roadHalfW) * 0.24f;
                        stoneCol *= centerGlow;
                        // Slight inner shadow right beside the raised coral curbs
                        float curbShadow = SmoothStep(roadHalfW - 16f, roadHalfW, perpDist);
                        stoneCol = Color.Lerp(stoneCol, roadGrout, curbShadow * 0.42f);

                        Color finalRoad = Color.Lerp(roadGrout, stoneCol, stoneMask);
                        col = Color.Lerp(col, finalRoad, roadMask);
                    }

                    pixels[y * w + x] = col;
                }
            }

            // Pass 2: Painterly 3D Landmarks!
            // A) Lower-Left Glowing Cyan Plasma Fountain (inspired directly by the Candy Crush fountain!)
            DrawPlasmaFountain(pixels, w, h, fountainPos);

            // B) Upper-Right Twilight Crystal Garden Shrine & Mossy Arch Hedge
            DrawCrystalShrine(pixels, w, h, gardenPos);

            // C) Mid-Right Miniature StackPop Toy Pavilion
            DrawStackPavilion(pixels, w, h, pavilionPos);

            // D) Mid-Left Miniature 3D Glossy Color-Stack Monument
            DrawMiniStackMonument(pixels, w, h, towerSculpPos);

            // E) 3 Warm Glowing Golden Street Lanterns casting golden light pools on the cobblestones!
            for (int i = 0; i < lanternPos.Length; i++)
                DrawGoldenLantern(pixels, w, h, lanternPos[i]);

            tex.SetPixels(pixels);
            tex.Apply();

            string path = $"{spritesDir}/SagaMapBg.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.alphaIsTransparency = false;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            Debug.Log($"[StackPop] Generated seamless painterly SagaMapBg at {path}");
        }

        private static void DrawPlasmaFountain(Color[] px, int w, int h, Vector2 c)
        {
            // Soft outer cyan light halo on the emerald grass
            BlendRadialGlow(px, w, h, c, 128f, new Color(0.18f, 0.85f, 1.0f, 0.28f));
            // Drop shadow
            FillCircle(px, w, h, c + new Vector2(6f, -10f), 74f, new Color(0.05f, 0.14f, 0.12f, 0.45f), 8f);
            // Outer sculpted lavender-white marble basin
            FillShadedDisk(px, w, h, c, 70f, new Color(0.92f, 0.94f, 1.0f, 1f), new Color(0.58f, 0.62f, 0.80f, 1f));
            // Inner glowing cyan water pool
            FillShadedDisk(px, w, h, c + new Vector2(0f, 2f), 54f, new Color(0.45f, 0.96f, 1.0f, 1f), new Color(0.06f, 0.56f, 0.92f, 1f));
            // Bright water ripple ring
            DrawRing(px, w, h, c + new Vector2(0f, 3f), 38f, 3.5f, new Color(0.82f, 0.99f, 1f, 0.72f));
            // Upper fountain tier + glossy coral-red candy topper!
            FillShadedDisk(px, w, h, c + new Vector2(0f, 12f), 26f, new Color(0.68f, 0.98f, 1f, 1f), new Color(0.12f, 0.66f, 0.96f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 28f), 16f, new Color(1.0f, 0.46f, 0.52f, 1f), new Color(0.76f, 0.14f, 0.24f, 1f));
            FillCircle(px, w, h, c + new Vector2(-5f, 33f), 5f, new Color(1f, 1f, 1f, 0.85f), 2f);

            // 6 cute mini coral/white bollards around the fountain rim
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + 0.35f;
                Vector2 bp = c + new Vector2(Mathf.Cos(a) * 66f, Mathf.Sin(a) * 66f);
                FillShadedDisk(px, w, h, bp, 7.5f, new Color(1f, 0.94f, 0.90f, 1f), new Color(0.92f, 0.32f, 0.34f, 1f));
            }
        }

        private static void DrawCrystalShrine(Color[] px, int w, int h, Vector2 c)
        {
            // Curved mossy hedge arc behind shrine
            for (int i = -3; i <= 3; i++)
            {
                float a = Mathf.PI * 0.5f + i * 0.28f;
                Vector2 hp = c + new Vector2(Mathf.Cos(a) * 58f, Mathf.Sin(a) * 46f + 10f);
                FillCircle(px, w, h, hp + new Vector2(3f, -6f), 24f, new Color(0.06f, 0.18f, 0.10f, 0.40f), 5f);
                FillShadedDisk(px, w, h, hp, 23f, new Color(0.56f, 0.86f, 0.24f, 1f), new Color(0.18f, 0.48f, 0.16f, 1f));
                if (i % 2 == 0)
                    FillShadedDisk(px, w, h, hp + new Vector2(0f, 4f), 6.5f, new Color(1f, 0.84f, 0.25f, 1f), new Color(0.96f, 0.44f, 0.12f, 1f));
            }

            // Glowing shrine basin + violet/cyan floating crystal orb
            BlendRadialGlow(px, w, h, c, 96f, new Color(0.45f, 0.65f, 1.0f, 0.30f));
            FillCircle(px, w, h, c + new Vector2(4f, -8f), 46f, new Color(0.05f, 0.08f, 0.18f, 0.42f), 6f);
            FillShadedDisk(px, w, h, c, 44f, new Color(0.92f, 0.95f, 1f, 1f), new Color(0.56f, 0.64f, 0.84f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 2f), 32f, new Color(0.32f, 0.92f, 1f, 1f), new Color(0.14f, 0.46f, 0.92f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 18f), 18f, new Color(0.86f, 0.72f, 1f, 1f), new Color(0.48f, 0.28f, 0.92f, 1f));
            FillCircle(px, w, h, c + new Vector2(-5f, 23f), 5.5f, new Color(1f, 1f, 1f, 0.85f), 2f);
        }

        private static void DrawStackPavilion(Color[] px, int w, int h, Vector2 c)
        {
            // Cute rounded miniature arcade kiosk with striped coral/amber awning & glossy dome!
            FillCircle(px, w, h, c + new Vector2(6f, -10f), 56f, new Color(0.05f, 0.07f, 0.16f, 0.45f), 8f);
            FillRoundedBox(px, w, h, c, 46f, 38f, 16f, new Color(0.90f, 0.84f, 0.92f, 1f), new Color(0.58f, 0.54f, 0.72f, 1f));
            // Striped warm awning roof on bottom edge
            for (int i = -2; i <= 2; i++)
            {
                Color stripe = (i % 2 == 0) ? new Color(0.98f, 0.34f, 0.38f, 1f) : new Color(0.99f, 0.78f, 0.22f, 1f);
                FillRoundedBox(px, w, h, c + new Vector2(i * 15f, -26f), 7f, 11f, 4f, stripe, stripe * 0.78f);
            }
            // Glossy turquoise/pink candy orb topper on the roof
            FillShadedDisk(px, w, h, c + new Vector2(0f, 10f), 22f, new Color(1.0f, 0.56f, 0.76f, 1f), new Color(0.78f, 0.22f, 0.48f, 1f));
            FillCircle(px, w, h, c + new Vector2(-6f, 16f), 6f, new Color(1f, 1f, 1f, 0.82f), 2f);
        }

        private static void DrawMiniStackMonument(Color[] px, int w, int h, Vector2 c)
        {
            // Iconic miniature StackPop glossy 3-disc color stack monument!
            BlendRadialGlow(px, w, h, c + new Vector2(0f, 12f), 74f, new Color(0.98f, 0.72f, 0.22f, 0.20f));
            FillCircle(px, w, h, c + new Vector2(4f, -8f), 42f, new Color(0.04f, 0.06f, 0.14f, 0.45f), 6f);
            FillShadedDisk(px, w, h, c, 38f, new Color(0.84f, 0.88f, 0.96f, 1f), new Color(0.46f, 0.52f, 0.68f, 1f));
            // 3 stacked glossy discs (Green -> Yellow -> Blue -> Red)
            FillShadedDisk(px, w, h, c + new Vector2(0f, 4f), 24f, new Color(0.18f, 0.88f, 0.62f, 1f), new Color(0.06f, 0.54f, 0.38f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 15f), 24f, new Color(1.0f, 0.84f, 0.22f, 1f), new Color(0.82f, 0.54f, 0.06f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 26f), 24f, new Color(0.32f, 0.68f, 1.0f, 1f), new Color(0.12f, 0.36f, 0.78f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 37f), 24f, new Color(1.0f, 0.40f, 0.46f, 1f), new Color(0.76f, 0.12f, 0.22f, 1f));
            FillCircle(px, w, h, c + new Vector2(-7f, 43f), 6f, new Color(1f, 1f, 1f, 0.82f), 2f);
        }

        private static void DrawGoldenLantern(Color[] px, int w, int h, Vector2 c)
        {
            // Warm inviting golden lantern glow pool on the stone plaza & road!
            BlendRadialGlow(px, w, h, c, 118f, new Color(1.0f, 0.74f, 0.26f, 0.38f));
            BlendRadialGlow(px, w, h, c + new Vector2(0f, 18f), 42f, new Color(1.0f, 0.92f, 0.50f, 0.55f));
            // Lantern base + post + glowing lamp head
            FillShadedDisk(px, w, h, c, 13f, new Color(0.95f, 0.52f, 0.42f, 1f), new Color(0.56f, 0.20f, 0.22f, 1f));
            FillRoundedBox(px, w, h, c + new Vector2(0f, 11f), 4f, 11f, 2f, new Color(0.98f, 0.90f, 0.86f, 1f), new Color(0.84f, 0.36f, 0.32f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 22f), 12f, new Color(1.0f, 0.98f, 0.78f, 1f), new Color(1.0f, 0.66f, 0.14f, 1f));
            FillShadedDisk(px, w, h, c + new Vector2(0f, 32f), 8f, new Color(0.96f, 0.42f, 0.36f, 1f), new Color(0.60f, 0.18f, 0.20f, 1f));
        }

        private static void BlendRadialGlow(Color[] px, int w, int h, Vector2 c, float radius, Color glow)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - radius));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + radius));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - radius));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + radius));

            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / radius;
                if (d >= 1f) continue;
                float f = Mathf.Pow(1f - d, 2.0f) * glow.a;
                int idx = y * w + x;
                Color cur = px[idx];
                px[idx] = new Color(
                    Mathf.Min(1f, cur.r + glow.r * f),
                    Mathf.Min(1f, cur.g + glow.g * f),
                    Mathf.Min(1f, cur.b + glow.b * f),
                    1f);
            }
        }

        private static void FillCircle(Color[] px, int w, int h, Vector2 c, float radius, Color col, float feather)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - radius - feather));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + radius + feather));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - radius - feather));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + radius + feather));

            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float sd = Vector2.Distance(new Vector2(x, y), c) - radius;
                float a = SmoothStep(feather, -feather, sd) * col.a;
                if (a <= 0.001f) continue;
                int idx = y * w + x;
                px[idx] = Color.Lerp(px[idx], new Color(col.r, col.g, col.b, 1f), a);
            }
        }

        private static void FillShadedDisk(Color[] px, int w, int h, Vector2 c, float radius, Color topCol, Color botCol)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - radius - 2f));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + radius + 2f));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - radius - 2f));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + radius + 2f));

            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float dx = x - c.x, dy = y - c.y;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = SmoothStep(1.5f, -1.5f, d - radius);
                if (a <= 0.001f) continue;
                float ny = Mathf.Clamp01(0.5f + (dy - dx * 0.25f) / (radius * 1.9f));
                Color col = Color.Lerp(botCol, topCol, ny);
                // Crisp subtle dark outer contour
                float rim = SmoothStep(-2.6f, -0.3f, d - radius);
                col = Color.Lerp(col, botCol * 0.55f, rim * 0.65f);
                int idx = y * w + x;
                px[idx] = Color.Lerp(px[idx], col, a);
            }
        }

        private static void DrawRing(Color[] px, int w, int h, Vector2 c, float radius, float thickness, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - radius - thickness - 2f));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + radius + thickness + 2f));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - radius - thickness - 2f));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + radius + thickness + 2f));

            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float d = Mathf.Abs(Vector2.Distance(new Vector2(x, y), c) - radius) - thickness * 0.5f;
                float a = SmoothStep(1.5f, -1.5f, d) * col.a;
                if (a <= 0.001f) continue;
                int idx = y * w + x;
                px[idx] = Color.Lerp(px[idx], new Color(col.r, col.g, col.b, 1f), a);
            }
        }

        private static void FillRoundedBox(Color[] px, int w, int h, Vector2 c, float bx, float by, float r, Color topCol, Color botCol)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - bx - 3f));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + bx + 3f));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - by - 3f));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + by + 3f));

            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float qx = Mathf.Abs(x - c.x) - bx + r;
                float qy = Mathf.Abs(y - c.y) - by + r;
                float sd = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                         + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                float a = SmoothStep(1.5f, -1.5f, sd);
                if (a <= 0.001f) continue;
                float ny = Mathf.Clamp01(0.5f + (y - c.y) / (by * 2f));
                Color col = Color.Lerp(botCol, topCol, ny);
                int idx = y * w + x;
                px[idx] = Color.Lerp(px[idx], col, a);
            }
        }

        private static float Frac(float v) => v - Mathf.Floor(v);

        private static float Hash2(float x, float y)
        {
            float n = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }

        private static float SmoothStep(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }
    }
}
