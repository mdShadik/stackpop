using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Pre-Run Tactical Booster Modal — Candy-Crush Horizontal 4-Bubble Picker Design!
    /// Displays 4 glossy 3D bubbles side-by-side (Cryo, Aegis, Fever, 2x Coins) with instant toggle
    /// checkmarks, price pills, live info bar, and glowing PLAY button.
    /// </summary>
    public class PreRunBoosterModalController : MonoBehaviour
    {
        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color TextMuted = new Color(0.58f, 0.64f, 0.75f, 1f);
        private static readonly Color AccentSky = new Color(0.22f, 0.74f, 0.97f, 1f);
        private static readonly Color AccentAmber = new Color(0.98f, 0.75f, 0.14f, 1f);
        private static readonly Color AccentOrange = new Color(0.98f, 0.45f, 0.09f, 1f);
        private static readonly Color AccentCrimson = new Color(0.88f, 0.11f, 0.32f, 1f);
        private static readonly Color AccentEmerald = new Color(0.06f, 0.73f, 0.51f, 1f);
        private static readonly Color AccentViolet = new Color(0.66f, 0.45f, 0.98f, 1f);
        private static readonly Color ScrimDark = new Color(0.015f, 0.024f, 0.065f, 0.80f);

        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Font _fontMedium;

        private GameObject _root;
        private RectTransform _cardRt;
        private Image _headerBadgeBg;
        private Text _headerBadgeText;
        private Text _titleText;
        private Text _subtitleText;
        private Text _coinsText;
        private GameObject _infoTipObj;
        private Text _infoTipText;
        private Text _playBtnText;
        private Image _playBtnBg;

        private readonly List<BoosterBubbleUI> _bubbles = new List<BoosterBubbleUI>(4);
        private BoosterFlags _armedBoosters = BoosterFlags.None;
        private GameMode _pendingMode = GameMode.Levels;
        private int _pendingLevel = 1;
        private string _lastTappedDesc = string.Empty;

        private Action<GameMode, int, BoosterFlags> _onConfirmPlay;
        private Action _onClickSfx;
        private float _popT = 1f;

        private class BoosterBubbleUI
        {
            public BoosterFlags Flag;
            public int Cost;
            public string Desc;
            public Color Accent;
            public RectTransform OrbRt;
            public Image HaloImg;
            public Image OrbImg;
            public Image IconImg;
            public GameObject CheckBadgeObj;
            public Image PricePillBg;
            public Text PriceText;
        }

        public bool IsOpen => _root != null && _root.activeSelf;

        public void Build(
            RectTransform parent,
            SpriteLibrary sprites,
            Font fontBlack,
            Font fontBold,
            Font fontMedium,
            Action<GameMode, int, BoosterFlags> onConfirmPlay,
            Action onClickSfx)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _fontMedium = fontMedium;
            _onConfirmPlay = onConfirmPlay;
            _onClickSfx = onClickSfx;

            _root = new GameObject("PreRunBoosterOverlay", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(parent, false);
            StretchFull(_root.GetComponent<RectTransform>());
            _root.GetComponent<Image>().color = ScrimDark;

            GameObject cardGo = new GameObject("BoosterCard", typeof(RectTransform), typeof(Image));
            cardGo.transform.SetParent(_root.transform, false);
            _cardRt = cardGo.GetComponent<RectTransform>();
            _cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            _cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            _cardRt.sizeDelta = new Vector2(920f, 790f);
            Image cardImg = cardGo.GetComponent<Image>();
            SetSliced(cardImg, _sprites != null ? _sprites.glassCardDark : null);
            cardImg.color = Color.white;
            Shadow sh = cardGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(0f, -18f);

            // Top-left Tier Badge Pill
            GameObject tbGo = new GameObject("TierBadge", typeof(RectTransform), typeof(Image));
            tbGo.transform.SetParent(_cardRt, false);
            RectTransform tbRt = tbGo.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0f, 1f);
            tbRt.anchorMax = new Vector2(0f, 1f);
            tbRt.pivot = new Vector2(0f, 1f);
            tbRt.anchoredPosition = new Vector2(44f, -42f);
            tbRt.sizeDelta = new Vector2(310f, 52f);
            _headerBadgeBg = tbGo.GetComponent<Image>();
            SetSliced(_headerBadgeBg, _sprites != null ? _sprites.uiPill : null);
            _headerBadgeText = CreateLabel(tbGo.transform, "BadgeTxt", "CAMPAIGN LEVEL", 21, Color.white, _fontBlack);

            // Top-right Coin Balance Pill
            GameObject coinPill = new GameObject("BoosterCoins", typeof(RectTransform), typeof(Image));
            coinPill.transform.SetParent(_cardRt, false);
            RectTransform cpRt = coinPill.GetComponent<RectTransform>();
            cpRt.anchorMin = new Vector2(1f, 1f);
            cpRt.anchorMax = new Vector2(1f, 1f);
            cpRt.pivot = new Vector2(1f, 1f);
            cpRt.anchoredPosition = new Vector2(-128f, -38f);
            cpRt.sizeDelta = new Vector2(182f, 60f);
            SetSliced(coinPill.GetComponent<Image>(), _sprites != null ? _sprites.glassPillDark : null);
            if (_sprites != null && _sprites.iconCoin != null)
            {
                GameObject ic = new GameObject("CoinIc", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(coinPill.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0f, 0.5f);
                iRt.anchorMax = new Vector2(0f, 0.5f);
                iRt.anchoredPosition = new Vector2(28f, 0f);
                iRt.sizeDelta = new Vector2(26f, 26f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = _sprites.iconCoin;
                ii.color = AccentAmber;
                ii.preserveAspect = true;
            }
            _coinsText = CreateLabel(coinPill.transform, "Val", "0", 24, AccentAmber, _fontBlack);
            _coinsText.rectTransform.offsetMin = new Vector2(28f, 0f);

            // Glossy Coral Close Bubble Button
            GameObject closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(_cardRt, false);
            RectTransform clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 1f);
            clRt.anchorMax = new Vector2(1f, 1f);
            clRt.pivot = new Vector2(1f, 1f);
            clRt.anchoredPosition = new Vector2(-36f, -34f);
            clRt.sizeDelta = new Vector2(72f, 72f);
            Image clImg = closeGo.GetComponent<Image>();
            clImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            clImg.color = new Color(1.00f, 0.28f, 0.38f, 1f);
            if (_sprites != null && _sprites.iconClose != null)
            {
                GameObject ic = new GameObject("X", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(closeGo.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(30f, 30f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = _sprites.iconClose;
                ii.color = Color.white;
                ii.preserveAspect = true;
            }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // Title & Subtitle
            _titleText = CreateAnchoredLabel(_cardRt, "Title", "LEVEL 1", 52, TextPrimary, new Vector2(0f, -142f), _fontBlack);
            _subtitleText = CreateAnchoredLabel(_cardRt, "Sub", "7 TOWERS  •  3 COLORS", 23, TextMuted, new Vector2(0f, -198f), _fontBold);

            // HORIZONTAL 4-BUBBLE BOOSTER PICKER ROW (Candy-Crush Style!)
            GameObject rowGo = new GameObject("HorizontalBubbleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            rowGo.transform.SetParent(_cardRt, false);
            RectTransform rowRt = rowGo.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 1f);
            rowRt.anchorMax = new Vector2(0.5f, 1f);
            rowRt.pivot = new Vector2(0.5f, 1f);
            rowRt.anchoredPosition = new Vector2(0f, -242f);
            rowRt.sizeDelta = new Vector2(844f, 268f);

            HorizontalLayoutGroup hlg = rowGo.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 18f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            _bubbles.Clear();
            BuildBubbleSlot(rowGo.transform, BoosterFlags.CryoStart, "CRYO",
                "Cryo Start: 10s slow start + 1 bonus Freeze charge",
                EconomyCatalog.BoosterCryoCost, _sprites != null ? _sprites.iconSnowflake : null, AccentSky);
            BuildBubbleSlot(rowGo.transform, BoosterFlags.AegisShield, "+1 LIFE",
                "Aegis Shield: Start this run with 4 Shield Hearts",
                EconomyCatalog.BoosterAegisCost, _sprites != null ? _sprites.iconShield : null, AccentEmerald);
            BuildBubbleSlot(rowGo.transform, BoosterFlags.InstantFever, "FEVER",
                "Instant Fever: Start with Fever Bar 100% ready",
                EconomyCatalog.BoosterFeverCost, _sprites != null ? _sprites.iconBolt : null, AccentAmber);
            BuildBubbleSlot(rowGo.transform, BoosterFlags.DoubleCoins, "2x COINS",
                "2x Coin Surge: Doubles all Pop Coins earned this run",
                EconomyCatalog.BoosterDoubleCoinsCost, _sprites != null ? _sprites.iconCoin : null, AccentViolet);

            // Dynamic Info Tip Pill (hidden until a bubble is tapped — zero clutter!)
            _infoTipObj = new GameObject("InfoTipPill", typeof(RectTransform), typeof(Image));
            _infoTipObj.transform.SetParent(_cardRt, false);
            RectTransform tipRt = _infoTipObj.GetComponent<RectTransform>();
            tipRt.anchorMin = new Vector2(0.5f, 1f);
            tipRt.anchorMax = new Vector2(0.5f, 1f);
            tipRt.pivot = new Vector2(0.5f, 1f);
            tipRt.anchoredPosition = new Vector2(0f, -526f);
            tipRt.sizeDelta = new Vector2(780f, 52f);
            SetSliced(_infoTipObj.GetComponent<Image>(), _sprites != null ? _sprites.glassPillDark : null);
            _infoTipText = CreateLabel(_infoTipObj.transform, "TipTxt", string.Empty, 21, TextPrimary, _fontBold);
            _infoTipObj.SetActive(false);

            // Bottom Primary PLAY CTA Button
            GameObject playGo = new GameObject("ConfirmPlayBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            playGo.transform.SetParent(_cardRt, false);
            RectTransform pRt = playGo.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0f);
            pRt.anchorMax = new Vector2(0.5f, 0f);
            pRt.pivot = new Vector2(0.5f, 0f);
            pRt.anchoredPosition = new Vector2(0f, 56f);
            pRt.sizeDelta = new Vector2(620f, 118f);
            _playBtnBg = playGo.GetComponent<Image>();
            SetSliced(_playBtnBg, _sprites != null ? _sprites.uiPill3D : null);
            _playBtnBg.color = AccentEmerald;

            _playBtnText = CreateLabel(playGo.transform, "PlayLbl", "PLAY NOW", 38, Color.white, _fontBlack);
            _playBtnText.rectTransform.offsetMin = new Vector2(0f, 6f);

            playGo.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                BoosterFlags chosen = _armedBoosters;
                GameMode mode = _pendingMode;
                int lvl = _pendingLevel;
                _root.SetActive(false);
                _onConfirmPlay?.Invoke(mode, lvl, chosen);
            });

            _root.SetActive(false);
        }

        private void BuildBubbleSlot(
            Transform parent, BoosterFlags flag, string shortTitle, string desc, int cost, Sprite icon, Color accent)
        {
            GameObject slotGo = new GameObject($"BubbleSlot_{flag}", typeof(RectTransform), typeof(Button));
            slotGo.transform.SetParent(parent, false);

            // Soft glow halo behind the 3D Candy Bubble (visible when armed!)
            GameObject haloGo = new GameObject("Halo", typeof(RectTransform), typeof(Image));
            haloGo.transform.SetParent(slotGo.transform, false);
            RectTransform hRt = haloGo.GetComponent<RectTransform>();
            hRt.anchorMin = new Vector2(0.5f, 1f);
            hRt.anchorMax = new Vector2(0.5f, 1f);
            hRt.pivot = new Vector2(0.5f, 1f);
            hRt.anchoredPosition = new Vector2(0f, 6f);
            hRt.sizeDelta = new Vector2(174f, 174f);
            Image haloImg = haloGo.GetComponent<Image>();
            haloImg.sprite = _sprites != null ? _sprites.softGlow : null;
            haloImg.color = new Color(accent.r, accent.g, accent.b, 0.85f);
            haloImg.raycastTarget = false;
            haloImg.enabled = false;

            // Glossy 3D Candy-Crush Bubble Orb
            GameObject orbGo = new GameObject("BubbleOrb", typeof(RectTransform), typeof(Image));
            orbGo.transform.SetParent(slotGo.transform, false);
            RectTransform oRt = orbGo.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0.5f, 1f);
            oRt.anchorMax = new Vector2(0.5f, 1f);
            oRt.pivot = new Vector2(0.5f, 1f);
            oRt.anchoredPosition = new Vector2(0f, -10f);
            oRt.sizeDelta = new Vector2(142f, 142f);
            Image orbImg = orbGo.GetComponent<Image>();
            orbImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            orbImg.color = accent;
            orbImg.preserveAspect = true;

            // Crisp Vector Icon inside the Bubble
            Image icImg = null;
            if (icon != null)
            {
                GameObject icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(orbGo.transform, false);
                RectTransform iRt = icGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 2f);
                iRt.sizeDelta = new Vector2(64f, 64f);
                icImg = icGo.GetComponent<Image>();
                icImg.sprite = icon;
                icImg.color = Color.white;
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
            }

            // Armed Checkmark Bubble Badge (top-right of the orb)
            GameObject chkGo = new GameObject("ArmedCheck", typeof(RectTransform), typeof(Image));
            chkGo.transform.SetParent(orbGo.transform, false);
            RectTransform chkRt = chkGo.GetComponent<RectTransform>();
            chkRt.anchorMin = new Vector2(1f, 1f);
            chkRt.anchorMax = new Vector2(1f, 1f);
            chkRt.pivot = new Vector2(0.5f, 0.5f);
            chkRt.anchoredPosition = new Vector2(-14f, -14f);
            chkRt.sizeDelta = new Vector2(46f, 46f);
            Image chkBg = chkGo.GetComponent<Image>();
            chkBg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            chkBg.color = AccentEmerald;
            chkBg.raycastTarget = false;
            if (_sprites != null && _sprites.iconCheck != null)
            {
                GameObject ci = new GameObject("Check", typeof(RectTransform), typeof(Image));
                ci.transform.SetParent(chkGo.transform, false);
                ci.GetComponent<RectTransform>().sizeDelta = new Vector2(24f, 24f);
                Image cii = ci.GetComponent<Image>();
                cii.sprite = _sprites.iconCheck;
                cii.color = Color.white;
                cii.preserveAspect = true;
                cii.raycastTarget = false;
            }
            chkGo.SetActive(false);

            // Short bold title right beneath the bubble
            Text lbl = CreateAnchoredLabel(slotGo.transform, "Lbl", shortTitle, 28, TextPrimary, new Vector2(0f, -172f), _fontBlack);
            lbl.rectTransform.sizeDelta = new Vector2(196f, 38f);

            // Clean soft-rounded Price Badge at bottom of slot (no squeezed oval!)
            GameObject pill = new GameObject("PricePill", typeof(RectTransform), typeof(Image));
            pill.transform.SetParent(slotGo.transform, false);
            RectTransform pRt = pill.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0f);
            pRt.anchorMax = new Vector2(0.5f, 0f);
            pRt.pivot = new Vector2(0.5f, 0f);
            pRt.anchoredPosition = new Vector2(0f, 8f);
            pRt.sizeDelta = new Vector2(146f, 48f);
            Image pillBg = pill.GetComponent<Image>();
            SetSliced(pillBg, _sprites != null ? _sprites.uiPill : null);
            pillBg.raycastTarget = false;
            Text pTxt = CreateLabel(pill.transform, "Price", $"{cost}c", 25, AccentAmber, _fontBlack);

            _bubbles.Add(new BoosterBubbleUI
            {
                Flag = flag,
                Cost = cost,
                Desc = desc,
                Accent = accent,
                OrbRt = oRt,
                HaloImg = haloImg,
                OrbImg = orbImg,
                IconImg = icImg,
                CheckBadgeObj = chkGo,
                PricePillBg = pillBg,
                PriceText = pTxt
            });

            slotGo.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                ToggleBooster(flag, desc);
            });
        }

        public void OpenForLevel(int levelNumber)
        {
            _pendingMode = GameMode.Levels;
            _pendingLevel = Mathf.Max(1, levelNumber);
            _armedBoosters = BoosterFlags.None;
            _lastTappedDesc = string.Empty;

            LevelDifficultyTier tier = LevelGenerator.GetTierForLevel(_pendingLevel);
            LevelBlueprint bp = LevelGenerator.Generate(_pendingLevel);
            int prevStars = SaveManager.GetLevelStars(_pendingLevel);

            if (_headerBadgeBg != null)
            {
                _headerBadgeBg.color = tier switch
                {
                    LevelDifficultyTier.SuperHard => AccentCrimson,
                    LevelDifficultyTier.Hard => AccentOrange,
                    _ => AccentSky
                };
            }
            if (_headerBadgeText != null)
            {
                _headerBadgeText.text = tier switch
                {
                    LevelDifficultyTier.SuperHard => "SUPER HARD • 3x COINS",
                    LevelDifficultyTier.Hard => "HARD LEVEL • 2x COINS",
                    _ => "CAMPAIGN LEVEL"
                };
            }
            if (_titleText != null) _titleText.text = $"LEVEL {_pendingLevel}";
            if (_subtitleText != null)
            {
                string starTxt = prevStars > 0 ? $"  •  BEST {prevStars}/3 STARS" : string.Empty;
                _subtitleText.text = $"{bp.TotalTowers} TOWERS  •  {bp.ActiveColorCount} COLORS{starTxt}";
            }

            Show();
        }

        public void OpenForEndless()
        {
            _pendingMode = GameMode.Endless;
            _pendingLevel = 1;
            _armedBoosters = BoosterFlags.None;
            _lastTappedDesc = string.Empty;

            if (_headerBadgeBg != null) _headerBadgeBg.color = AccentSky;
            if (_headerBadgeText != null) _headerBadgeText.text = "ENDLESS INFINITY";
            if (_titleText != null) _titleText.text = "ENDLESS MODE";
            if (_subtitleText != null) _subtitleText.text = $"BEST SCORE {SaveManager.BestScore:N0}";

            Show();
        }

        private void Show()
        {
            RefreshVisuals();
            _root.SetActive(true);
            _popT = 0f;
            if (_cardRt != null) _cardRt.localScale = Vector3.one * 0.90f;
        }

        public void Close()
        {
            _onClickSfx?.Invoke();
            _root?.SetActive(false);
        }

        private void ToggleBooster(BoosterFlags flag, string desc)
        {
            _lastTappedDesc = desc;
            bool currentlyArmed = (_armedBoosters & flag) != 0;
            if (currentlyArmed)
            {
                _armedBoosters &= ~flag;
            }
            else
            {
                BoosterFlags candidate = _armedBoosters | flag;
                if (EconomyCatalog.CalculateTotalBoostersCost(candidate) <= SaveManager.Coins)
                    _armedBoosters = candidate;
            }
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            int coins = SaveManager.Coins;
            int totalCost = EconomyCatalog.CalculateTotalBoostersCost(_armedBoosters);
            int remainingCoins = coins - totalCost;

            if (_coinsText != null) _coinsText.text = coins.ToString("N0");

            for (int i = 0; i < _bubbles.Count; i++)
            {
                var b = _bubbles[i];
                bool armed = (_armedBoosters & b.Flag) != 0;
                bool canAfford = armed || remainingCoins >= b.Cost;

                b.HaloImg.enabled = armed;
                b.CheckBadgeObj.SetActive(armed);
                b.OrbRt.localScale = armed ? Vector3.one * 1.07f : Vector3.one * 0.96f;
                b.OrbImg.color = canAfford
                    ? b.Accent
                    : new Color(b.Accent.r * 0.45f, b.Accent.g * 0.45f, b.Accent.b * 0.45f, 0.65f);
                if (b.IconImg != null)
                    b.IconImg.color = canAfford ? Color.white : new Color(0.7f, 0.75f, 0.85f, 0.6f);

                if (armed)
                {
                    b.PricePillBg.color = AccentEmerald;
                    b.PriceText.text = "ARMED";
                    b.PriceText.color = Color.white;
                }
                else
                {
                    b.PricePillBg.color = canAfford
                        ? new Color(0.16f, 0.22f, 0.34f, 1f)
                        : new Color(0.10f, 0.13f, 0.20f, 0.70f);
                    b.PriceText.text = $"{b.Cost}c";
                    b.PriceText.color = canAfford ? AccentAmber : TextMuted;
                }
            }

            if (_infoTipObj != null && _infoTipText != null)
            {
                bool hasTip = !string.IsNullOrEmpty(_lastTappedDesc);
                _infoTipObj.SetActive(hasTip);
                if (hasTip) _infoTipText.text = _lastTappedDesc;
            }

            if (_playBtnText != null)
            {
                _playBtnText.text = totalCost > 0
                    ? $"PLAY  •  {totalCost:N0} COINS"
                    : "PLAY NOW";
            }
            if (_playBtnBg != null)
            {
                _playBtnBg.color = totalCost > 0 ? AccentAmber : AccentEmerald;
                if (_playBtnText != null)
                    _playBtnText.color = totalCost > 0 ? new Color(0.06f, 0.08f, 0.14f, 1f) : Color.white;
            }
        }

        private void Update()
        {
            if (_root == null || !_root.activeSelf || _popT >= 1f || _cardRt == null) return;
            _popT = Mathf.Min(1f, _popT + Time.unscaledDeltaTime * 7f);
            float s = Mathf.Lerp(0.90f, 1f, 1f - Mathf.Pow(1f - _popT, 3f));
            _cardRt.localScale = Vector3.one * s;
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
            t.color = col;
            t.raycastTarget = false;
            return t;
        }

        private Text CreateAnchoredLabel(Transform parent, string name, string text, int size, Color col, Vector2 offset, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(760f, size * 1.45f);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = col;
            t.raycastTarget = false;
            return t;
        }
    }
}
