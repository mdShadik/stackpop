using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace StackPop.Editor
{
    public static class ProjectSetupCLI
    {
        public const string ConfigsDir = "Assets/_Project/ScriptableObjects";
        public const string ScenesDir = "Assets/_Project/Scenes";
        public const string MainScenePath = ScenesDir + "/MainGame.unity";

        [MenuItem("StackPop/Full Project Setup (Sprites + Configs + MainGame Scene)")]
        public static void GenerateAssetsAndScene()
        {
            Directory.CreateDirectory(ConfigsDir);
            Directory.CreateDirectory(ScenesDir);

            // 1. Configure Android Player Settings
            AndroidProjectConfigurator.ConfigureAndroidSettings();

            // 2. Generate crisp procedural 2.5D sprites & SpriteAtlas
            ProceduralSpriteGenerator.GenerateAllSprites();

            // 3. Assign generated AppIcon to Android & Default PlayerSettings
            AssignAppIcon();

            // 4. Create / refresh ScriptableObject configs with latest Night Mode & balanced defaults
            ColorPaletteConfig palette = RecreateConfigAsset<ColorPaletteConfig>($"{ConfigsDir}/ColorPaletteConfig.asset");
            GameBalanceConfig balance = RecreateConfigAsset<GameBalanceConfig>($"{ConfigsDir}/GameBalanceConfig.asset");
            DifficultyConfig difficulty = RecreateConfigAsset<DifficultyConfig>($"{ConfigsDir}/DifficultyConfig.asset");
            SpriteLibrary library = CreateOrLoadAsset<SpriteLibrary>($"{ConfigsDir}/SpriteLibrary.asset");

            // Create MonetizationConfig in Resources if missing (never overwrites user Production IDs!)
            Directory.CreateDirectory("Assets/_Project/Resources");
            CreateOrLoadAsset<MonetizationConfig>("Assets/_Project/Resources/MonetizationConfig.asset");

            PopulateSpriteLibrary(library);
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();

            // 5. Build and save MainGame.unity
            BuildMainGameScene(palette, balance, difficulty, library);

            // 6. Set MainGame.unity as active Build Scene
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[StackPop] Full project setup completed successfully.");
        }

        public static void AssignAppIcon()
        {
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>($"{ProceduralSpriteGenerator.SpritesDir}/AppIcon.png");
            if (icon == null) return;

            var androidTarget = UnityEditor.Build.NamedBuildTarget.Android;
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            PlayerSettings.SetIcons(androidTarget, new[] { icon }, IconKind.Application);

            // Populate Android Legacy, Round, and Adaptive platform icons
            var kinds = PlayerSettings.GetSupportedIconKinds(androidTarget);
            foreach (var kind in kinds)
            {
                PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(androidTarget, kind);
                for (int i = 0; i < icons.Length; i++)
                {
                    int layers = Mathf.Max(1, icons[i].maxLayerCount);
                    if (layers == 1)
                    {
                        icons[i].SetTexture(icon);
                    }
                    else
                    {
                        Texture2D[] layerTextures = new Texture2D[layers];
                        for (int l = 0; l < layers; l++)
                            layerTextures[l] = icon;
                        icons[i].SetTextures(layerTextures);
                    }
                }
                PlayerSettings.SetPlatformIcons(androidTarget, kind, icons);
            }

            Debug.Log("[StackPop] Assigned generated AppIcon to Android Legacy/Round/Adaptive icons.");
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }

        private static T RecreateConfigAsset<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            T defaults = ScriptableObject.CreateInstance<T>();
            if (existing != null)
            {
                EditorUtility.CopySerialized(defaults, existing);
                Object.DestroyImmediate(defaults);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            AssetDatabase.CreateAsset(defaults, path);
            return defaults;
        }

        private static void PopulateSpriteLibrary(SpriteLibrary lib)
        {
            lib.fontBlack = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Fonts/Roboto-Black.ttf");
            lib.fontBold = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Fonts/Roboto-Bold.ttf");
            lib.fontMedium = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Fonts/Roboto-Medium.ttf");

            string dir = ProceduralSpriteGenerator.SpritesDir;
            lib.discRed = LoadSprite($"{dir}/Disc_Red.png");
            lib.discBlue = LoadSprite($"{dir}/Disc_Blue.png");
            lib.discYellow = LoadSprite($"{dir}/Disc_Yellow.png");
            lib.discGreen = LoadSprite($"{dir}/Disc_Green.png");
            lib.armorOverlay = LoadSprite($"{dir}/ArmorOverlay.png");
            lib.armorCrackOverlay = LoadSprite($"{dir}/ArmorCrackOverlay.png");
            lib.iceOverlay = LoadSprite($"{dir}/IceOverlay.png");
            lib.bombOverlay = LoadSprite($"{dir}/BombOverlay.png");
            lib.bossCrown = LoadSprite($"{dir}/BossCrown.png");

            lib.shadow = LoadSprite($"{dir}/Shadow.png");
            lib.turretBase = LoadSprite($"{dir}/TurretBase.png");
            lib.turretBarrel = LoadSprite($"{dir}/TurretBarrel.png");
            lib.turretBarrelGlow = LoadSprite($"{dir}/TurretBarrelGlow.png");
            lib.muzzleFlash = LoadSprite($"{dir}/MuzzleFlash.png");
            lib.dashedRing = LoadSprite($"{dir}/DashedRing.png");
            lib.targetReticle = LoadSprite($"{dir}/TargetReticle.png");
            lib.arenaGridTile = LoadSprite($"{dir}/ArenaGridTile.png");
            lib.studioVignette = LoadSprite($"{dir}/StudioVignette.png");
            lib.ambientMote = LoadSprite($"{dir}/AmbientMote.png");

            lib.projectileOrb = LoadSprite($"{dir}/ProjectileOrb.png");
            lib.popRing = LoadSprite($"{dir}/PopRing.png");
            lib.splashDroplet = LoadSprite($"{dir}/SplashDroplet.png");
            lib.edgeChevron = LoadSprite($"{dir}/EdgeChevron.png");

            lib.arcadeBtnBase = LoadSprite($"{dir}/ArcadeBtnBase.png");
            lib.arcadeBtnCap = LoadSprite($"{dir}/ArcadeBtnCap.png");
            lib.softGlow = LoadSprite($"{dir}/SoftGlow.png");
            lib.uiPill = LoadSprite($"{dir}/UiPill.png");
            lib.uiPill3D = LoadSprite($"{dir}/UiPill3D.png");
            lib.heartFull = LoadSprite($"{dir}/HeartFull.png");
            lib.heartEmpty = LoadSprite($"{dir}/HeartEmpty.png");
            lib.roundedCard = LoadSprite($"{dir}/RoundedCard.png");
            lib.circle = LoadSprite($"{dir}/Circle.png");
            lib.bubbleOrb = LoadSprite($"{dir}/BubbleOrb.png");
            lib.star3D = LoadSprite($"{dir}/Star3D.png");
            lib.star3DEmpty = LoadSprite($"{dir}/Star3DEmpty.png");
            lib.sagaMapBg = LoadSprite($"{dir}/SagaMapBg.png");
            lib.glassCardDark = LoadSprite($"{dir}/GlassCardDark.png");
            lib.glassRowDark = LoadSprite($"{dir}/GlassRowDark.png");
            lib.glassPillDark = LoadSprite($"{dir}/GlassPillDark.png");
            lib.glassIconBox = LoadSprite($"{dir}/GlassIconBox.png");

            lib.iconGear = LoadSprite($"{dir}/Icon_Gear.png");
            lib.iconPause = LoadSprite($"{dir}/Icon_Pause.png");
            lib.iconPlay = LoadSprite($"{dir}/Icon_Play.png");
            lib.iconRestart = LoadSprite($"{dir}/Icon_Restart.png");
            lib.iconHome = LoadSprite($"{dir}/Icon_Home.png");
            lib.iconSound = LoadSprite($"{dir}/Icon_Sound.png");
            lib.iconMusic = LoadSprite($"{dir}/Icon_Music.png");
            lib.iconVibrate = LoadSprite($"{dir}/Icon_Vibrate.png");
            lib.iconShapes = LoadSprite($"{dir}/Icon_Shapes.png");
            lib.iconBolt = LoadSprite($"{dir}/Icon_Bolt.png");
            lib.iconTrophy = LoadSprite($"{dir}/Icon_Trophy.png");
            lib.iconClose = LoadSprite($"{dir}/Icon_Close.png");
            lib.iconShop = LoadSprite($"{dir}/Icon_Shop.png");
            lib.iconCoin = LoadSprite($"{dir}/Icon_Coin.png");
            lib.iconChart = LoadSprite($"{dir}/Icon_Chart.png");
            lib.iconCheck = LoadSprite($"{dir}/Icon_Check.png");
            lib.iconStar = LoadSprite($"{dir}/Icon_Star.png");
            lib.iconInfinity = LoadSprite($"{dir}/Icon_Infinity.png");
            lib.iconFlame = LoadSprite($"{dir}/Icon_Flame.png");
            lib.iconSnowflake = LoadSprite($"{dir}/Icon_Snowflake.png");
            lib.iconCrosshair = LoadSprite($"{dir}/Icon_Crosshair.png");
            lib.iconExplosion = LoadSprite($"{dir}/Icon_Explosion.png");
            lib.iconPrism = LoadSprite($"{dir}/Icon_Prism.png");
            lib.iconMap = LoadSprite($"{dir}/Icon_Map.png");
            lib.iconShield = LoadSprite($"{dir}/Icon_Shield.png");
            lib.iconBadge = LoadSprite($"{dir}/Icon_Badge.png");
            lib.iconVideoAd = LoadSprite($"{dir}/Icon_VideoAd.png");
            lib.iconNoAds = LoadSprite($"{dir}/Icon_NoAds.png");

            lib.themePreviews = new Sprite[ThemeCatalog.Themes.Length];
            for (int i = 0; i < ThemeCatalog.Themes.Length; i++)
                lib.themePreviews[i] = LoadSprite($"{dir}/Preview_Theme_{i}.png");

            lib.skinPreviews = new Sprite[ThemeCatalog.TurretSkins.Length];
            for (int i = 0; i < ThemeCatalog.TurretSkins.Length; i++)
                lib.skinPreviews[i] = LoadSprite($"{dir}/Preview_Skin_{i}.png");
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null)
                Debug.LogWarning($"[StackPop] Missing sprite at {path}");
            return s;
        }

        private static void BuildMainGameScene(
            ColorPaletteConfig palette,
            GameBalanceConfig balance,
            DifficultyConfig difficulty,
            SpriteLibrary library)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Main Camera (Portrait Orthographic + URP 2D)
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.8f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = palette.arenaBackgroundColor;
            UniversalAdditionalCameraData camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camGo.AddComponent<AudioListener>();
            CameraJuice camJuice = camGo.AddComponent<CameraJuice>();

            // Subtle URP 2D Neon Bloom Post-Processing Volume (Night Mode arcade glow!)
            string bloomProfilePath = $"{ConfigsDir}/NightModeVolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(bloomProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, bloomProfilePath);
            }
            if (!profile.TryGet(out Bloom bloom))
            {
                bloom = profile.Add<Bloom>(true);
            }
            bloom.threshold.Override(0.86f);
            bloom.intensity.Override(0.38f);
            bloom.scatter.Override(0.62f);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            GameObject volGo = new GameObject("PostProcessVolume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;

            // Global Light 2D (required so URP 2D sprites render brightly!)
            GameObject lightGo = new GameObject("Global Light 2D");
            Light2D globalLight = lightGo.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.intensity = 1f;
            globalLight.color = Color.white;

            // Root StackPop Coordinator + GameManager
            GameObject rootGo = new GameObject("StackPopGame");
            GameManager gm = rootGo.AddComponent<GameManager>();
            gm.paletteConfig = palette;
            gm.balanceConfig = balance;
            gm.difficultyConfig = difficulty;

            GameplayCoordinator coord = rootGo.AddComponent<GameplayCoordinator>();
            coord.spriteLibrary = library;
            coord.gameManager = gm;
            coord.cameraJuice = camJuice;

            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log($"[StackPop] Saved playable scene to {MainScenePath}");
        }
    }
}
