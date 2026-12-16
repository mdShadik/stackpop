using System;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Full-Screen Illustrated Candy-Crush-Style Saga Level Map!
    /// Tiles our painterly winding cobblestone world map (`SagaMapBg`) seamlessly upwards,
    /// placing glossy white/gold-rimmed 3D Candy-Bubble Level Pins dead-center along the road
    /// with curved 3D Puffed Bubbly Stars, vibrant frosted locked nodes, and glowing milestone beacons.
    /// </summary>
    public class LevelMapModalController : MonoBehaviour
    {
        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color AccentSky = new Color(0.18f, 0.78f, 1.00f, 1f);
        private static readonly Color AccentCoral = new Color(1.00f, 0.28f, 0.42f, 1f);
        private static readonly Color AccentAmber = new Color(0.99f, 0.78f, 0.14f, 1f);
        private static readonly Color AccentOrange = new Color(0.99f, 0.48f, 0.10f, 1f);
        private static readonly Color AccentCrimson = new Color(0.92f, 0.14f, 0.40f, 1f);
        private static readonly Color AccentEmerald = new Color(0.08f, 0.80f, 0.50f, 1f);
        private static readonly Color LockedIceBubble = new Color(0.46f, 0.54f, 0.72f, 1f);
        private static readonly Color LockedHardBubble = new Color(0.80f, 0.44f, 0.24f, 1f);
        private static readonly Color LockedSuperBubble = new Color(0.74f, 0.24f, 0.44f, 1f);

        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Font _fontMedium;

        private GameObject _root;
        private ScrollRect _scrollRect;
        private RectTransform _contentRt;
        private Text _starsHeaderText;
        private RectTransform _currentBeaconRt;
        private float _beaconPulseTime;

        private Action<int> _onLevelSelected;
        private Action _onClickSfx;

        public bool IsOpen => _root != null && _root.activeSelf;

        public void Build(
            RectTransform parent,
            SpriteLibrary sprites,
            Font fontBlack,
            Font fontBold,
            Font fontMedium,
            Action<int> onLevelSelected,
            Action onClickSfx)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _fontMedium = fontMedium;
            _onLevelSelected = onLevelSelected;
            _onClickSfx = onClickSfx;

            _root = new GameObject("LevelMapOverlay", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(parent, false);
            StretchFull(_root.GetComponent<RectTransform>());
            _root.GetComponent<Image>().color = new Color(0.08f, 0.11f, 0.22f, 1f);

            GameObject scrollGo = new GameObject("SagaMapScroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D), typeof(Image));
            scrollGo.transform.SetParent(_root.transform, false);
            RectTransform scRt = scrollGo.GetComponent<RectTransform>();
            StretchFull(scRt);
            scrollGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            GameObject contentGo = new GameObject("SagaWorldContent", typeof(RectTransform));
            contentGo.transform.SetParent(scrollGo.transform, false);
            _contentRt = contentGo.GetComponent<RectTransform>();
            _contentRt.anchorMin = new Vector2(0f, 0f);
            _contentRt.anchorMax = new Vector2(1f, 0f);
            _contentRt.pivot = new Vector2(0.5f, 0f);
            _contentRt.offsetMin = Vector2.zero;
            _contentRt.offsetMax = Vector2.zero;

            _scrollRect = scrollGo.GetComponent<ScrollRect>();
            _scrollRect.viewport = scRt;
            _scrollRect.content = _contentRt;
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.scrollSensitivity = 42f;
            _scrollRect.decelerationRate = 0.10f;

            BuildFloatingTopBar(_root.transform);
            _root.SetActive(false);
        }

        private void BuildFloatingTopBar(Transform parent)
        {
            GameObject bar = new GameObject("MapTopBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);
            RectTransform bRt = bar.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(0.5f, 1f);
            bRt.offsetMin = new Vector2(28f, -124f);
            bRt.offsetMax = new Vector2(-28f, -16f);
            SetSliced(bar.GetComponent<Image>(), _sprites != null ? _sprites.glassPillDark : null);

            if (_sprites != null && _sprites.iconMap != null)
            {
                GameObject ic = new GameObject("MapIc", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(bar.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0f, 0.5f);
                iRt.anchorMax = new Vector2(0f, 0.5f);
                iRt.anchoredPosition = new Vector2(54f, 0f);
                iRt.sizeDelta = new Vector2(46f, 46f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = _sprites.iconMap;
                ii.color = AccentSky;
                ii.preserveAspect = true;
            }

            GameObject titleGo = new GameObject("MapTitle", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(bar.transform, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0f);
            tRt.anchorMax = new Vector2(0.54f, 1f);
            tRt.offsetMin = new Vector2(96f, 0f);
            tRt.offsetMax = Vector2.zero;
            Text tt = titleGo.GetComponent<Text>();
            tt.font = _fontBlack;
            tt.text = "SAGA MAP";
            tt.fontSize = 40;
            tt.alignment = TextAnchor.MiddleLeft;
            tt.color = TextPrimary;

            // 3D Bubbly Star total pill
            GameObject stPill = new GameObject("StarsPill", typeof(RectTransform), typeof(Image));
            stPill.transform.SetParent(bar.transform, false);
            RectTransform stRt = stPill.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(1f, 0.5f);
            stRt.anchorMax = new Vector2(1f, 0.5f);
            stRt.pivot = new Vector2(1f, 0.5f);
            stRt.anchoredPosition = new Vector2(-112f, 0f);
            stRt.sizeDelta = new Vector2(184f, 64f);
            SetSliced(stPill.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);

            Sprite starSp = (_sprites != null && _sprites.star3D != null) ? _sprites.star3D : (_sprites != null ? _sprites.iconStar : null);
            if (starSp != null)
            {
                GameObject si = new GameObject("StarIc", typeof(RectTransform), typeof(Image));
                si.transform.SetParent(stPill.transform, false);
                RectTransform siRt = si.GetComponent<RectTransform>();
                siRt.anchorMin = new Vector2(0f, 0.5f);
                siRt.anchorMax = new Vector2(0f, 0.5f);
                siRt.anchoredPosition = new Vector2(34f, 0f);
                siRt.sizeDelta = new Vector2(40f, 40f);
                Image siImg = si.GetComponent<Image>();
                siImg.sprite = starSp;
                siImg.color = Color.white;
                siImg.preserveAspect = true;
            }
            _starsHeaderText = CreateLabel(stPill.transform, "Val", "0", 30, AccentAmber, _fontBlack);
            _starsHeaderText.rectTransform.offsetMin = new Vector2(34f, 0f);

            // Glossy Coral Close Bubble Button
            GameObject closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(bar.transform, false);
            RectTransform clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 0.5f);
            clRt.anchorMax = new Vector2(1f, 0.5f);
            clRt.pivot = new Vector2(1f, 0.5f);
            clRt.anchoredPosition = new Vector2(-20f, 0f);
            clRt.sizeDelta = new Vector2(72f, 72f);
            Image clImg = closeGo.GetComponent<Image>();
            clImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            clImg.color = AccentCoral;
            if (_sprites != null && _sprites.iconClose != null)
            {
                GameObject ci = new GameObject("X", typeof(RectTransform), typeof(Image));
                ci.transform.SetParent(closeGo.transform, false);
                ci.GetComponent<RectTransform>().sizeDelta = new Vector2(30f, 30f);
                Image cImg = ci.GetComponent<Image>();
                cImg.sprite = _sprites.iconClose;
                cImg.color = Color.white;
                cImg.preserveAspect = true;
            }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);
        }

        public void Open()
        {
            _root.SetActive(true);
            Canvas.ForceUpdateCanvases();
            RebuildSagaWorld();
        }

        public void Close()
        {
            _onClickSfx?.Invoke();
            _root?.SetActive(false);
        }

        private void RebuildSagaWorld()
        {
            if (_contentRt == null) return;
            for (int i = _contentRt.childCount - 1; i >= 0; i--)
                Destroy(_contentRt.GetChild(i).gameObject);
            _currentBeaconRt = null;

            if (_starsHeaderText != null)
                _starsHeaderText.text = SaveManager.TotalStars.ToString("N0");

            float mapWidth = _scrollRect != null && _scrollRect.viewport.rect.width > 100f
                ? _scrollRect.viewport.rect.width
                : 1080f;

            float tileH = mapWidth * 2.0f;
            float roadAmplitudePx = mapWidth * 0.24f;

            int currentFrontier = SaveManager.CurrentLevel;
            int highestCleared = SaveManager.HighestLevelCleared;
            int totalNodes = Mathf.Max(27, currentFrontier + 18);

            const int levelsPerTile = 9;
            float stepY = tileH / levelsPerTile;
            float bottomOffset = stepY * 0.90f;
            float requiredHeight = bottomOffset + totalNodes * stepY + 280f;
            int tileCount = Mathf.Max(2, Mathf.CeilToInt(requiredHeight / tileH));
            float totalHeight = tileCount * tileH;
            _contentRt.sizeDelta = new Vector2(0f, totalHeight);

            // 1. Tile painterly winding cobblestone world seamlessly bottom-to-top
            for (int t = 0; t < tileCount; t++)
            {
                GameObject tileGo = new GameObject($"SagaTile_{t}", typeof(RectTransform), typeof(Image));
                tileGo.transform.SetParent(_contentRt, false);
                RectTransform tRt = tileGo.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0f, 0f);
                tRt.anchorMax = new Vector2(1f, 0f);
                tRt.pivot = new Vector2(0.5f, 0f);
                tRt.anchoredPosition = new Vector2(0f, t * tileH);
                tRt.sizeDelta = new Vector2(0f, tileH + 2f);
                Image img = tileGo.GetComponent<Image>();
                img.sprite = _sprites != null ? _sprites.sagaMapBg : null;
                img.color = Color.white;
                img.raycastTarget = false;
            }

            // 2. Place gleaming Candy-Crush 3D Bubble Pins dead-center on the painted cobblestone road
            float currentNodeY = bottomOffset;
            for (int i = 0; i < totalNodes; i++)
            {
                int lvl = i + 1;
                float y = bottomOffset + i * stepY;
                float tilePhase = (y / tileH) * Mathf.PI * 2f;
                float x = Mathf.Sin(tilePhase) * roadAmplitudePx;

                bool isCleared = lvl <= highestCleared;
                bool isCurrent = lvl == currentFrontier;
                bool isUnlocked = lvl <= currentFrontier;
                LevelDifficultyTier tier = LevelGenerator.GetTierForLevel(lvl);
                int stars = isCleared ? SaveManager.GetLevelStars(lvl) : 0;

                if (isCurrent) currentNodeY = y;
                BuildBubbleLevelPin(lvl, new Vector2(x, y), tier, isCleared, isCurrent, isUnlocked, stars);
            }

            float viewportH = _scrollRect.viewport.rect.height > 100f ? _scrollRect.viewport.rect.height : 1920f;
            float norm = Mathf.Clamp01((currentNodeY - viewportH * 0.42f) / Mathf.Max(1f, totalHeight - viewportH));
            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = norm;
        }

        private void BuildBubbleLevelPin(
            int lvl,
            Vector2 pos,
            LevelDifficultyTier tier,
            bool isCleared,
            bool isCurrent,
            bool isUnlocked,
            int stars)
        {
            float pinSize = isCurrent ? 142f : (tier != LevelDifficultyTier.Normal ? 126f : 114f);

            // Root container for shadow + halo + rim + bubble + curved 3D stars
            GameObject nodeGo = new GameObject($"LevelPin_{lvl}", typeof(RectTransform), typeof(Button));
            nodeGo.transform.SetParent(_contentRt, false);
            RectTransform rt = nodeGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(pinSize, pinSize);

            // Soft glowing radiant halo behind Current & Milestone pins
            if (isCurrent || (isUnlocked && tier != LevelDifficultyTier.Normal))
            {
                GameObject halo = new GameObject("Halo", typeof(RectTransform), typeof(Image));
                halo.transform.SetParent(nodeGo.transform, false);
                RectTransform hRt = halo.GetComponent<RectTransform>();
                hRt.anchorMin = new Vector2(0.5f, 0.5f);
                hRt.anchorMax = new Vector2(0.5f, 0.5f);
                hRt.sizeDelta = new Vector2(pinSize + 68f, pinSize + 68f);
                Image hImg = halo.GetComponent<Image>();
                hImg.sprite = _sprites != null ? _sprites.softGlow : null;
                Color hCol = isCurrent ? AccentAmber : (tier == LevelDifficultyTier.SuperHard ? AccentCrimson : AccentOrange);
                hImg.color = new Color(hCol.r, hCol.g, hCol.b, 0.92f);
                hImg.raycastTarget = false;
            }

            // Crisp grounded shadow beneath pin on the cobblestones
            GameObject shGo = new GameObject("PinShadow", typeof(RectTransform), typeof(Image));
            shGo.transform.SetParent(nodeGo.transform, false);
            RectTransform shRt = shGo.GetComponent<RectTransform>();
            shRt.anchorMin = new Vector2(0.5f, 0.5f);
            shRt.anchorMax = new Vector2(0.5f, 0.5f);
            shRt.anchoredPosition = new Vector2(0f, -8f);
            shRt.sizeDelta = new Vector2(pinSize + 10f, pinSize + 4f);
            Image shImg = shGo.GetComponent<Image>();
            shImg.sprite = _sprites != null ? _sprites.circle : null;
            shImg.color = new Color(0.03f, 0.05f, 0.12f, 0.50f);
            shImg.raycastTarget = false;

            // Glossy Candy-Crush White / Gold Outer Medallion Rim!
            GameObject rimGo = new GameObject("MedallionRim", typeof(RectTransform), typeof(Image));
            rimGo.transform.SetParent(nodeGo.transform, false);
            RectTransform rimRt = rimGo.GetComponent<RectTransform>();
            rimRt.anchorMin = new Vector2(0.5f, 0.5f);
            rimRt.anchorMax = new Vector2(0.5f, 0.5f);
            rimRt.sizeDelta = new Vector2(pinSize + 12f, pinSize + 12f);
            Image rimImg = rimGo.GetComponent<Image>();
            rimImg.sprite = _sprites != null ? _sprites.circle : null;
            rimImg.color = isCurrent ? AccentAmber
                         : isUnlocked ? new Color(0.95f, 0.97f, 1.0f, 0.96f)
                         : new Color(0.70f, 0.78f, 0.92f, 0.78f);
            rimImg.raycastTarget = true;

            // Inner Glossy 3D Candy-Crush Bubble Sphere!
            GameObject orbGo = new GameObject("BubbleBody", typeof(RectTransform), typeof(Image));
            orbGo.transform.SetParent(nodeGo.transform, false);
            RectTransform orbRt = orbGo.GetComponent<RectTransform>();
            orbRt.anchorMin = new Vector2(0.5f, 0.5f);
            orbRt.anchorMax = new Vector2(0.5f, 0.5f);
            orbRt.sizeDelta = new Vector2(pinSize - 6f, pinSize - 6f);
            Image bg = orbGo.GetComponent<Image>();
            bg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            bg.raycastTarget = false;

            if (!isUnlocked)
            {
                bg.color = tier == LevelDifficultyTier.SuperHard ? LockedSuperBubble
                         : tier == LevelDifficultyTier.Hard ? LockedHardBubble
                         : LockedIceBubble;
            }
            else if (isCurrent)
            {
                bg.color = tier == LevelDifficultyTier.SuperHard ? AccentCrimson
                         : tier == LevelDifficultyTier.Hard ? AccentOrange
                         : AccentCoral;
                _currentBeaconRt = rt;
            }
            else if (tier == LevelDifficultyTier.SuperHard)
            {
                bg.color = AccentCrimson;
            }
            else if (tier == LevelDifficultyTier.Hard)
            {
                bg.color = AccentOrange;
            }
            else
            {
                bg.color = isCleared ? AccentEmerald : AccentSky;
            }

            // Crisp bold Level Number with dark drop shadow
            Text numTxt = CreateLabel(orbGo.transform, "Num", lvl.ToString(), isCurrent ? 50 : 42, isUnlocked ? Color.white : new Color(0.88f, 0.92f, 1f, 0.90f), _fontBlack);
            Shadow nSh = numTxt.gameObject.AddComponent<Shadow>();
            nSh.effectColor = new Color(0f, 0f, 0f, 0.60f);
            nSh.effectDistance = new Vector2(0f, -4f);

            // Crisp soft-rounded Tier / Active Tag pill right above Hard / Super Hard / Current pins
            if (isCurrent || tier != LevelDifficultyTier.Normal)
            {
                GameObject tagGo = new GameObject("Tag", typeof(RectTransform), typeof(Image));
                tagGo.transform.SetParent(nodeGo.transform, false);
                RectTransform tagRt = tagGo.GetComponent<RectTransform>();
                tagRt.anchorMin = new Vector2(0.5f, 1f);
                tagRt.anchorMax = new Vector2(0.5f, 1f);
                tagRt.pivot = new Vector2(0.5f, 0f);
                tagRt.anchoredPosition = new Vector2(0f, 10f);
                tagRt.sizeDelta = new Vector2(tier == LevelDifficultyTier.SuperHard ? 170f : 144f, 40f);
                Image tagImg = tagGo.GetComponent<Image>();
                SetSliced(tagImg, _sprites != null ? _sprites.uiPill : null);
                tagImg.color = tier == LevelDifficultyTier.SuperHard ? AccentCrimson
                             : tier == LevelDifficultyTier.Hard ? AccentOrange
                             : AccentAmber;
                tagImg.raycastTarget = false;

                string tagLbl = tier == LevelDifficultyTier.SuperHard ? "SUPER 3x"
                              : tier == LevelDifficultyTier.Hard ? "HARD 2x"
                              : "PLAY";
                Color txtCol = tier == LevelDifficultyTier.Normal ? new Color(0.06f, 0.08f, 0.14f, 1f) : Color.white;
                CreateLabel(tagGo.transform, "TagLbl", tagLbl, 22, txtCol, _fontBlack);
            }

            // 3 CURVED 3D PUFFED BUBBLY STARS hugging the bottom rim of every cleared pin (Candy Crush style!)
            if (isCleared)
            {
                Vector2[] starOffsets =
                {
                    new Vector2(-42f, -10f),
                    new Vector2(0f, -20f),
                    new Vector2(42f, -10f)
                };
                float[] starSizes = { 44f, 54f, 44f };
                float[] starAngles = { 16f, 0f, -16f };

                for (int s = 0; s < 3; s++)
                {
                    bool earned = s < stars;
                    GameObject sg = new GameObject($"Star3D_{s}", typeof(RectTransform), typeof(Image));
                    sg.transform.SetParent(nodeGo.transform, false);
                    RectTransform sRt = sg.GetComponent<RectTransform>();
                    sRt.anchorMin = new Vector2(0.5f, 0f);
                    sRt.anchorMax = new Vector2(0.5f, 0f);
                    sRt.pivot = new Vector2(0.5f, 0.5f);
                    sRt.anchoredPosition = starOffsets[s];
                    sRt.sizeDelta = new Vector2(starSizes[s], starSizes[s]);
                    sRt.localRotation = Quaternion.Euler(0f, 0f, starAngles[s]);

                    Image si = sg.GetComponent<Image>();
                    si.sprite = _sprites != null
                        ? (earned ? (_sprites.star3D ?? _sprites.iconStar) : (_sprites.star3DEmpty ?? _sprites.iconStar))
                        : null;
                    si.color = Color.white;
                    si.preserveAspect = true;
                    si.raycastTarget = false;
                }
            }

            Button btn = nodeGo.GetComponent<Button>();
            btn.targetGraphic = rimImg;
            btn.interactable = isUnlocked;
            if (isUnlocked)
            {
                int capturedLvl = lvl;
                btn.onClick.AddListener(() =>
                {
                    _onClickSfx?.Invoke();
                    _root.SetActive(false);
                    _onLevelSelected?.Invoke(capturedLvl);
                });
            }
        }

        private void Update()
        {
            if (_root == null || !_root.activeSelf || _currentBeaconRt == null) return;
            _beaconPulseTime += Time.unscaledDeltaTime * 4.2f;
            float s = 1.0f + Mathf.Sin(_beaconPulseTime) * 0.06f;
            _currentBeaconRt.localScale = Vector3.one * s;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetSliced(Image img, Sprite sp)
        {
            if (img == null || sp == null) return;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
        }

        private Text CreateLabel(Transform parent, string name, string text, int size, Color col, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = col;
            t.raycastTarget = false;
            return t;
        }
    }
}
