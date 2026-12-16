using System;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// React + Tailwind dark-glass scrollable Theme & Turret Skin Shop modal.
    /// Displays custom rendered miniature preview art, rarity badges, coin icons,
    /// and live-applies unlocked cosmetics immediately!
    /// </summary>
    public class ShopModalController : MonoBehaviour
    {
        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Font _fontMedium;

        private GameObject _overlayRoot;
        private RectTransform _cardRt;
        private Text _coinsHeaderText;
        private Image _themesTabBg;
        private Image _skinsTabBg;
        private Image _powerUpsTabBg;
        private Image _coinsTabBg;
        private Text _themesTabText;
        private Text _skinsTabText;
        private Text _powerUpsTabText;
        private Text _coinsTabText;
        private ScrollRect _scrollRect;
        private RectTransform _contentRt;

        private int _activeTab; // 0 = Themes, 1 = Skins, 2 = Power-Ups, 3 = Coins Store (IAP & Free Ad)
        private float _popT = 1f;
        private Action _onClose;
        private Action _onClickSfx;
        private Action<int, PowerUpType[], string> _onStoreReward;
        private Text _freeAdCooldownBtnText;
        private Image _freeAdBtnBg;
        private Text _restoreStatusText;

        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color TextMuted = new Color(0.58f, 0.64f, 0.75f, 1f);
        private static readonly Color AccentIndigo = new Color(0.39f, 0.40f, 0.95f, 1f);
        private static readonly Color AccentSky = new Color(0.22f, 0.74f, 0.97f, 1f);
        private static readonly Color AccentAmber = new Color(0.98f, 0.75f, 0.14f, 1f);
        private static readonly Color AccentEmerald = new Color(0.06f, 0.73f, 0.51f, 1f);
        private static readonly Color TabInactive = new Color(0.14f, 0.19f, 0.30f, 1f);

        public void Build(
            Transform safeRoot,
            SpriteLibrary sprites,
            Font fontBlack,
            Font fontBold,
            Font fontMedium,
            Action onClose,
            Action onClickSfx,
            Action<int, PowerUpType[], string> onStoreReward = null)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _fontMedium = fontMedium;
            _onClose = onClose;
            _onClickSfx = onClickSfx;
            _onStoreReward = onStoreReward;

            _overlayRoot = new GameObject("ShopOverlay", typeof(RectTransform), typeof(Image));
            _overlayRoot.transform.SetParent(safeRoot, false);
            StretchFull(_overlayRoot.GetComponent<RectTransform>());
            _overlayRoot.GetComponent<Image>().color = new Color(0.015f, 0.024f, 0.065f, 0.78f);

            GameObject cardGo = new GameObject("ShopCard", typeof(RectTransform), typeof(Image));
            cardGo.transform.SetParent(_overlayRoot.transform, false);
            _cardRt = cardGo.GetComponent<RectTransform>();
            _cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            _cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            _cardRt.sizeDelta = new Vector2(920f, 1340f);
            Image cardImg = cardGo.GetComponent<Image>();
            SetSliced(cardImg, _sprites != null ? _sprites.glassCardDark : null);
            cardImg.color = Color.white;
            Shadow sh = cardGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(0f, -18f);

            BuildHeader(_cardRt);
            BuildTabBar(_cardRt);
            BuildScrollList(_cardRt);

            // Done button at bottom
            GameObject doneGo = new GameObject("ShopDoneBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            doneGo.transform.SetParent(_cardRt, false);
            RectTransform dRt = doneGo.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0.5f, 0f);
            dRt.anchorMax = new Vector2(0.5f, 0f);
            dRt.pivot = new Vector2(0.5f, 0f);
            dRt.anchoredPosition = new Vector2(0f, 40f);
            dRt.sizeDelta = new Vector2(420f, 92f);
            Image dImg = doneGo.GetComponent<Image>();
            SetSliced(dImg, _sprites != null ? _sprites.uiPill3D : null);
            dImg.color = AccentIndigo;
            CreateLabel(doneGo.transform, "Lbl", "DONE", 34, Color.white, _fontBlack);
            doneGo.GetComponent<Button>().onClick.AddListener(Close);

            _overlayRoot.SetActive(false);
        }

        private void BuildHeader(Transform card)
        {
            GameObject badge = new GameObject("ShopIconBadge", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(card, false);
            RectTransform bRt = badge.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(0f, 1f);
            bRt.pivot = new Vector2(0f, 1f);
            bRt.anchoredPosition = new Vector2(48f, -44f);
            bRt.sizeDelta = new Vector2(72f, 72f);
            Image bImg = badge.GetComponent<Image>();
            bImg.sprite = _sprites != null ? _sprites.glassIconBox : null;
            bImg.color = new Color(AccentAmber.r, AccentAmber.g, AccentAmber.b, 0.22f);

            if (_sprites != null && _sprites.iconShop != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(badge.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(40f, 40f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = _sprites.iconShop;
                iImg.color = AccentAmber;
                iImg.preserveAspect = true;
            }

            GameObject titleGo = new GameObject("ShopTitle", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(card, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(0.52f, 1f);
            tRt.pivot = new Vector2(0f, 1f);
            tRt.anchoredPosition = new Vector2(138f, -46f);
            tRt.sizeDelta = new Vector2(0f, 68f);
            Text txt = titleGo.GetComponent<Text>();
            txt.font = _fontBlack;
            txt.text = "Shop";
            txt.fontSize = 48;
            txt.alignment = TextAnchor.MiddleLeft;
            txt.color = TextPrimary;

            // Coin balance pill
            GameObject coinPill = new GameObject("CoinBalancePill", typeof(RectTransform), typeof(Image));
            coinPill.transform.SetParent(card, false);
            RectTransform cRt = coinPill.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(1f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-134f, -48f);
            cRt.sizeDelta = new Vector2(236f, 64f);
            Image cImg = coinPill.GetComponent<Image>();
            SetSliced(cImg, _sprites != null ? _sprites.glassRowDark : null);
            cImg.color = Color.white;

            if (_sprites != null && _sprites.iconCoin != null)
            {
                GameObject ci = new GameObject("CoinIc", typeof(RectTransform), typeof(Image));
                ci.transform.SetParent(coinPill.transform, false);
                RectTransform ciRt = ci.GetComponent<RectTransform>();
                ciRt.anchorMin = new Vector2(0f, 0.5f);
                ciRt.anchorMax = new Vector2(0f, 0.5f);
                ciRt.anchoredPosition = new Vector2(34f, 0f);
                ciRt.sizeDelta = new Vector2(34f, 34f);
                Image ciImg = ci.GetComponent<Image>();
                ciImg.sprite = _sprites.iconCoin;
                ciImg.color = AccentAmber;
                ciImg.preserveAspect = true;
            }
            _coinsHeaderText = CreateLabel(coinPill.transform, "CoinsVal", "0", 30, AccentAmber, _fontBlack);
            _coinsHeaderText.rectTransform.offsetMin = new Vector2(36f, 0f);

            // Glossy Coral Close Bubble Button
            GameObject closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(card, false);
            RectTransform clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 1f);
            clRt.anchorMax = new Vector2(1f, 1f);
            clRt.pivot = new Vector2(1f, 1f);
            clRt.anchoredPosition = new Vector2(-40f, -40f);
            clRt.sizeDelta = new Vector2(72f, 72f);
            Image clBg = closeGo.GetComponent<Image>();
            clBg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            clBg.color = new Color(1.00f, 0.28f, 0.38f, 1f);
            if (_sprites != null && _sprites.iconClose != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(closeGo.transform, false);
                RectTransform iRt = ic.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(30f, 30f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = _sprites.iconClose;
                iImg.color = Color.white;
                iImg.preserveAspect = true;
            }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);
        }

        private void BuildTabBar(Transform card)
        {
            GameObject tabBg = new GameObject("TabBar", typeof(RectTransform), typeof(Image));
            tabBg.transform.SetParent(card, false);
            RectTransform tRt = tabBg.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 1f);
            tRt.anchorMax = new Vector2(0.5f, 1f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.anchoredPosition = new Vector2(0f, -148f);
            tRt.sizeDelta = new Vector2(824f, 82f);
            Image bgImg = tabBg.GetComponent<Image>();
            SetSliced(bgImg, _sprites != null ? _sprites.glassRowDark : null);
            bgImg.color = Color.white;

            (_themesTabBg, _themesTabText) = CreateTabButton(
                tabBg.transform, "ThemesTab", "THEMES",
                new Vector2(0f, 0f), new Vector2(0.25f, 1f), () =>
                {
                    _onClickSfx?.Invoke();
                    _activeTab = 0;
                    RefreshContent(resetScroll: true);
                });

            (_skinsTabBg, _skinsTabText) = CreateTabButton(
                tabBg.transform, "SkinsTab", "TURRETS",
                new Vector2(0.25f, 0f), new Vector2(0.50f, 1f), () =>
                {
                    _onClickSfx?.Invoke();
                    _activeTab = 1;
                    RefreshContent(resetScroll: true);
                });

            (_powerUpsTabBg, _powerUpsTabText) = CreateTabButton(
                tabBg.transform, "PowerUpsTab", "POWERS",
                new Vector2(0.50f, 0f), new Vector2(0.75f, 1f), () =>
                {
                    _onClickSfx?.Invoke();
                    _activeTab = 2;
                    RefreshContent(resetScroll: true);
                });

            (_coinsTabBg, _coinsTabText) = CreateTabButton(
                tabBg.transform, "CoinsTab", "COINS",
                new Vector2(0.75f, 0f), new Vector2(1f, 1f), () =>
                {
                    _onClickSfx?.Invoke();
                    _activeTab = 3;
                    RefreshContent(resetScroll: true);
                });
        }

        private void BuildScrollList(Transform card)
        {
            // Scroll viewport with RectMask2D for crisp silky-smooth touch swiping through all 10 items!
            GameObject scrollGo = new GameObject("ShopScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D), typeof(Image));
            scrollGo.transform.SetParent(card, false);
            RectTransform sRt = scrollGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.offsetMin = new Vector2(38f, 154f);
            sRt.offsetMax = new Vector2(-38f, -252f);

            // Transparent raycast target so touch-drag works even between rows
            Image hitImg = scrollGo.GetComponent<Image>();
            hitImg.color = new Color(0f, 0f, 0f, 0.001f);

            GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            _contentRt = contentGo.GetComponent<RectTransform>();
            _contentRt.anchorMin = new Vector2(0f, 1f);
            _contentRt.anchorMax = new Vector2(1f, 1f);
            _contentRt.pivot = new Vector2(0.5f, 1f);
            _contentRt.offsetMin = Vector2.zero;
            _contentRt.offsetMax = Vector2.zero;
            _contentRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.padding = new RectOffset(4, 4, 8, 22);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentGo.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scrollRect = scrollGo.GetComponent<ScrollRect>();
            _scrollRect.content = _contentRt;
            _scrollRect.viewport = sRt;
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Elastic;
            _scrollRect.scrollSensitivity = 36f;
            _scrollRect.decelerationRate = 0.12f;
        }

        private (Image, Text) CreateTabButton(Transform parent, string name, string label, Vector2 aMin, Vector2 aMax, Action onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = new Vector2(8f, 8f);
            rt.offsetMax = new Vector2(-8f, -8f);
            Image img = go.GetComponent<Image>();
            SetSliced(img, _sprites != null ? _sprites.uiPill : null);
            Text txt = CreateLabel(go.transform, "Lbl", label, 24, Color.white, _fontBlack);
            go.GetComponent<Button>().onClick.AddListener(() => onClick?.Invoke());
            return (img, txt);
        }

        public void Open(int initialTab = -1)
        {
            if (initialTab >= 0 && initialTab <= 3) _activeTab = initialTab;
            _overlayRoot.SetActive(true);
            _popT = 0f;
            _cardRt.localScale = Vector3.one * 0.88f;
            RefreshContent(resetScroll: true);
        }

        public void Close()
        {
            _onClickSfx?.Invoke();
            _overlayRoot.SetActive(false);
            _onClose?.Invoke();
        }

        public void RefreshContent(bool resetScroll = false)
        {
            if (_coinsHeaderText != null)
                _coinsHeaderText.text = SaveManager.Coins.ToString("N0");

            if (_themesTabBg != null) _themesTabBg.color = _activeTab == 0 ? AccentIndigo : Color.clear;
            if (_skinsTabBg != null) _skinsTabBg.color = _activeTab == 1 ? AccentIndigo : Color.clear;
            if (_powerUpsTabBg != null) _powerUpsTabBg.color = _activeTab == 2 ? AccentIndigo : Color.clear;
            if (_coinsTabBg != null) _coinsTabBg.color = _activeTab == 3 ? AccentAmber : Color.clear;
            if (_themesTabText != null) _themesTabText.color = _activeTab == 0 ? Color.white : TextMuted;
            if (_skinsTabText != null) _skinsTabText.color = _activeTab == 1 ? Color.white : TextMuted;
            if (_powerUpsTabText != null) _powerUpsTabText.color = _activeTab == 2 ? Color.white : TextMuted;
            if (_coinsTabText != null) _coinsTabText.color = _activeTab == 3 ? new Color(0.06f, 0.08f, 0.14f, 1f) : AccentAmber;

            _freeAdCooldownBtnText = null;
            _freeAdBtnBg = null;
            _restoreStatusText = null;

            for (int i = _contentRt.childCount - 1; i >= 0; i--)
                Destroy(_contentRt.GetChild(i).gameObject);

            if (_activeTab == 0)
            {
                for (int i = 0; i < ThemeCatalog.Themes.Length; i++)
                {
                    ArenaThemeSpec spec = ThemeCatalog.Themes[i];
                    bool unlocked = SaveManager.IsThemeUnlocked(spec.Id);
                    bool equipped = SaveManager.SelectedTheme == spec.Id;
                    Sprite preview = _sprites != null ? _sprites.GetThemePreview(spec.Id) : null;
                    BuildShopItemRow(spec.DisplayName, spec.Subtitle, spec.Rarity, spec.PreviewAccent, preview, spec.Price, unlocked, equipped, () =>
                    {
                        bool ok = GameManager.Instance != null && GameManager.Instance.TryBuyOrEquipTheme(spec.Id);
                        if (ok) _onClickSfx?.Invoke();
                        RefreshContent(resetScroll: false);
                    });
                }
            }
            else if (_activeTab == 1)
            {
                for (int i = 0; i < ThemeCatalog.TurretSkins.Length; i++)
                {
                    TurretSkinSpec spec = ThemeCatalog.TurretSkins[i];
                    bool unlocked = SaveManager.IsSkinUnlocked(spec.Id);
                    bool equipped = SaveManager.SelectedTurretSkin == spec.Id;
                    Sprite preview = _sprites != null ? _sprites.GetSkinPreview(spec.Id) : null;
                    BuildShopItemRow(spec.DisplayName, spec.Subtitle, spec.Rarity, spec.PreviewAccent, preview, spec.Price, unlocked, equipped, () =>
                    {
                        bool ok = GameManager.Instance != null && GameManager.Instance.TryBuyOrEquipTurretSkin(spec.Id);
                        if (ok) _onClickSfx?.Invoke();
                        RefreshContent(resetScroll: false);
                    });
                }
            }
            else if (_activeTab == 2)
            {
                BuildPowerUpShopRows();
            }
            else
            {
                BuildCoinsStoreRows();
            }

            if (resetScroll && _scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void BuildPowerUpShopRows()
        {
            Color[] accents =
            {
                new Color(0.22f, 0.74f, 0.97f, 1f), // Freeze
                new Color(1.00f, 0.28f, 0.36f, 1f), // ColorPop
                new Color(0.98f, 0.45f, 0.09f, 1f), // Blast
                new Color(0.66f, 0.42f, 0.98f, 1f)  // Prism
            };

            for (int i = 0; i < 4; i++)
            {
                PowerUpType pu = (PowerUpType)i;
                int owned = SaveManager.GetPowerUpCount(pu);
                int unitPrice = EconomyCatalog.GetPowerUpBuyCost(pu);
                int packPrice = Mathf.RoundToInt(unitPrice * 3 * 0.85f); // 15% off 3-pack!
                Color accent = accents[i];

                GameObject row = new GameObject($"PuShop_{pu}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                row.transform.SetParent(_contentRt, false);
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 168f);
                row.GetComponent<LayoutElement>().preferredHeight = 168f;
                SetSliced(row.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);

                // Icon box
                GameObject box = new GameObject("Box", typeof(RectTransform), typeof(Image));
                box.transform.SetParent(row.transform, false);
                RectTransform bRt = box.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0f, 0.5f);
                bRt.anchorMax = new Vector2(0f, 0.5f);
                bRt.pivot = new Vector2(0f, 0.5f);
                bRt.anchoredPosition = new Vector2(22f, 0f);
                bRt.sizeDelta = new Vector2(104f, 104f);
                Image bImg = box.GetComponent<Image>();
                bImg.sprite = _sprites != null ? _sprites.glassIconBox : null;
                bImg.color = new Color(accent.r, accent.g, accent.b, 0.24f);

                Sprite icSprite = _sprites != null ? _sprites.GetPowerUpIcon(pu) : null;
                if (icSprite != null)
                {
                    GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                    ic.transform.SetParent(box.transform, false);
                    ic.GetComponent<RectTransform>().sizeDelta = new Vector2(56f, 56f);
                    Image ii = ic.GetComponent<Image>();
                    ii.sprite = icSprite;
                    ii.color = accent;
                    ii.preserveAspect = true;
                }

                // Title + Owned badge + Description
                GameObject tGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
                tGo.transform.SetParent(row.transform, false);
                RectTransform tRt = tGo.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0f, 0.54f);
                tRt.anchorMax = new Vector2(0.68f, 0.90f);
                tRt.offsetMin = new Vector2(146f, 0f);
                tRt.offsetMax = Vector2.zero;
                Text tt = tGo.GetComponent<Text>();
                tt.font = _fontBlack;
                tt.text = $"{EconomyCatalog.GetPowerUpName(pu)}   (x{owned})";
                tt.fontSize = 27;
                tt.alignment = TextAnchor.LowerLeft;
                tt.color = TextPrimary;

                GameObject dGo = new GameObject("Desc", typeof(RectTransform), typeof(Text));
                dGo.transform.SetParent(row.transform, false);
                RectTransform dRt = dGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0f, 0.14f);
                dRt.anchorMax = new Vector2(0.66f, 0.52f);
                dRt.offsetMin = new Vector2(146f, 0f);
                dRt.offsetMax = Vector2.zero;
                Text dt = dGo.GetComponent<Text>();
                dt.font = _fontMedium;
                dt.text = EconomyCatalog.GetPowerUpDesc(pu);
                dt.fontSize = 20;
                dt.alignment = TextAnchor.UpperLeft;
                dt.color = TextMuted;

                // Two compact Buy Buttons on right: +1 and +3 Pack
                CreatePuBuyButton(row.transform, "Buy1", $"+1  ({unitPrice}c)", new Vector2(-22f, 34f), unitPrice, 1, pu);
                CreatePuBuyButton(row.transform, "Buy3", $"+3  ({packPrice}c)", new Vector2(-22f, -34f), packPrice, 3, pu);
            }
        }

        private void CreatePuBuyButton(Transform parent, string name, string label, Vector2 rightPos, int cost, int qty, PowerUpType pu)
        {
            bool canAfford = SaveManager.Coins >= cost;
            GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0.5f);
            rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.anchoredPosition = rightPos;
            rt.sizeDelta = new Vector2(214f, 56f);
            Image bg = btnGo.GetComponent<Image>();
            SetSliced(bg, _sprites != null ? _sprites.uiPill : null);
            bg.color = canAfford ? (qty > 1 ? AccentEmerald : AccentAmber) : new Color(0.18f, 0.22f, 0.30f, 0.7f);
            Color txtCol = canAfford ? (qty > 1 ? Color.white : new Color(0.06f, 0.08f, 0.14f, 1f)) : TextMuted;
            CreateLabel(btnGo.transform, "Lbl", label, 21, txtCol, _fontBlack);

            btnGo.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (GameManager.Instance != null && GameManager.Instance.TryBuyPowerUp(pu, qty, cost))
                {
                    _onClickSfx?.Invoke();
                    RefreshContent(resetScroll: false);
                }
            });
        }

        private void BuildShopItemRow(
            string title, string subtitle, CosmeticRarity rarity, Color previewAccent, Sprite previewSprite,
            int price, bool unlocked, bool equipped, Action onAction)
        {
            GameObject row = new GameObject($"ShopRow_{title}", typeof(RectTransform), typeof(Image), typeof(Button));
            row.transform.SetParent(_contentRt, false);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 150f);
            Image bg = row.GetComponent<Image>();
            SetSliced(bg, _sprites != null ? _sprites.glassRowDark : null);
            bg.color = Color.white;

            // Left: Custom rendered miniature 112x112 diorama preview image!
            GameObject artGo = new GameObject("PreviewArt", typeof(RectTransform), typeof(Image));
            artGo.transform.SetParent(row.transform, false);
            RectTransform artRt = artGo.GetComponent<RectTransform>();
            artRt.anchorMin = new Vector2(0f, 0.5f);
            artRt.anchorMax = new Vector2(0f, 0.5f);
            artRt.pivot = new Vector2(0f, 0.5f);
            artRt.anchoredPosition = new Vector2(20f, 0f);
            artRt.sizeDelta = new Vector2(112f, 112f);
            Image artImg = artGo.GetComponent<Image>();
            if (previewSprite != null)
            {
                artImg.sprite = previewSprite;
                artImg.color = Color.white;
                artImg.preserveAspect = true;
            }
            else
            {
                artImg.sprite = _sprites != null ? _sprites.glassIconBox : null;
                artImg.color = previewAccent;
            }
            artImg.raycastTarget = false;

            if (equipped && _sprites != null && _sprites.iconCheck != null)
            {
                GameObject ckBadge = new GameObject("EquippedBadge", typeof(RectTransform), typeof(Image));
                ckBadge.transform.SetParent(artGo.transform, false);
                RectTransform cbRt = ckBadge.GetComponent<RectTransform>();
                cbRt.anchorMin = new Vector2(1f, 0f);
                cbRt.anchorMax = new Vector2(1f, 0f);
                cbRt.pivot = new Vector2(0.85f, 0.15f);
                cbRt.sizeDelta = new Vector2(38f, 38f);
                Image cbImg = ckBadge.GetComponent<Image>();
                cbImg.sprite = _sprites.circle;
                cbImg.color = AccentEmerald;

                GameObject ck = new GameObject("Check", typeof(RectTransform), typeof(Image));
                ck.transform.SetParent(ckBadge.transform, false);
                RectTransform ckRt = ck.GetComponent<RectTransform>();
                ckRt.anchorMin = new Vector2(0.5f, 0.5f);
                ckRt.anchorMax = new Vector2(0.5f, 0.5f);
                ckRt.sizeDelta = new Vector2(22f, 22f);
                Image ckImg = ck.GetComponent<Image>();
                ckImg.sprite = _sprites.iconCheck;
                ckImg.color = Color.white;
                ckImg.preserveAspect = true;
            }

            // Rarity Pill Badge above title
            Color rarityCol = ThemeCatalog.GetRarityColor(rarity);
            GameObject rPill = new GameObject("RarityPill", typeof(RectTransform), typeof(Image));
            rPill.transform.SetParent(row.transform, false);
            RectTransform rRt = rPill.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0f, 1f);
            rRt.anchorMax = new Vector2(0f, 1f);
            rRt.pivot = new Vector2(0f, 1f);
            rRt.anchoredPosition = new Vector2(150f, -18f);
            rRt.sizeDelta = new Vector2(140f, 30f);
            Image rImg = rPill.GetComponent<Image>();
            SetSliced(rImg, _sprites != null ? _sprites.uiPill : null);
            rImg.color = new Color(rarityCol.r, rarityCol.g, rarityCol.b, 0.22f);
            rImg.raycastTarget = false;
            CreateLabel(rPill.transform, "RarityLbl", ThemeCatalog.GetRarityLabel(rarity), 17, rarityCol, _fontBlack);

            // Title text
            GameObject tGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            tGo.transform.SetParent(row.transform, false);
            RectTransform tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0.36f);
            tRt.anchorMax = new Vector2(0.70f, 0.72f);
            tRt.offsetMin = new Vector2(150f, 0f);
            tRt.offsetMax = Vector2.zero;
            Text tTxt = tGo.GetComponent<Text>();
            tTxt.font = _fontBlack;
            tTxt.text = title;
            tTxt.fontSize = 31;
            tTxt.alignment = TextAnchor.MiddleLeft;
            tTxt.color = TextPrimary;
            tTxt.raycastTarget = false;

            // Subtitle text
            GameObject sGo = new GameObject("Sub", typeof(RectTransform), typeof(Text));
            sGo.transform.SetParent(row.transform, false);
            RectTransform sRt = sGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0.08f);
            sRt.anchorMax = new Vector2(0.70f, 0.38f);
            sRt.offsetMin = new Vector2(150f, 0f);
            sRt.offsetMax = Vector2.zero;
            Text sTxt = sGo.GetComponent<Text>();
            sTxt.font = _fontMedium;
            sTxt.text = subtitle;
            sTxt.fontSize = 21;
            sTxt.alignment = TextAnchor.MiddleLeft;
            sTxt.color = TextMuted;
            sTxt.raycastTarget = false;

            // Right Action Pill (ACTIVE / EQUIP / Coin Icon + Price)
            GameObject pill = new GameObject("ActionPill", typeof(RectTransform), typeof(Image));
            pill.transform.SetParent(row.transform, false);
            RectTransform pRt = pill.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-22f, 0f);
            pRt.sizeDelta = new Vector2(198f, 68f);
            Image pImg = pill.GetComponent<Image>();
            SetSliced(pImg, _sprites != null ? _sprites.uiPill : null);
            pImg.raycastTarget = false;

            bool canAfford = SaveManager.Coins >= price;
            if (equipped)
            {
                pImg.color = AccentEmerald;
                CreateLabel(pill.transform, "Lbl", "ACTIVE", 25, Color.white, _fontBlack);
            }
            else if (unlocked)
            {
                pImg.color = AccentIndigo;
                CreateLabel(pill.transform, "Lbl", "EQUIP", 25, Color.white, _fontBlack);
            }
            else
            {
                pImg.color = canAfford ? AccentAmber : TabInactive;
                Color contentCol = canAfford ? new Color(0.06f, 0.08f, 0.14f, 1f) : TextMuted;

                GameObject priceRow = new GameObject("PriceRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                priceRow.transform.SetParent(pill.transform, false);
                StretchFull(priceRow.GetComponent<RectTransform>());
                HorizontalLayoutGroup hlg = priceRow.GetComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.spacing = 8f;
                hlg.childControlWidth = false;
                hlg.childControlHeight = false;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                if (_sprites != null && _sprites.iconCoin != null)
                {
                    GameObject ci = new GameObject("Coin", typeof(RectTransform), typeof(Image));
                    ci.transform.SetParent(priceRow.transform, false);
                    ci.GetComponent<RectTransform>().sizeDelta = new Vector2(26f, 26f);
                    Image ciImg = ci.GetComponent<Image>();
                    ciImg.sprite = _sprites.iconCoin;
                    ciImg.color = canAfford ? contentCol : AccentAmber;
                    ciImg.preserveAspect = true;
                    ciImg.raycastTarget = false;
                }

                GameObject pTxtGo = new GameObject("PriceTxt", typeof(RectTransform), typeof(Text), typeof(ContentSizeFitter));
                pTxtGo.transform.SetParent(priceRow.transform, false);
                Text pt = pTxtGo.GetComponent<Text>();
                pt.font = _fontBlack;
                pt.text = price.ToString("N0");
                pt.fontSize = 25;
                pt.alignment = TextAnchor.MiddleCenter;
                pt.color = contentCol;
                pt.raycastTarget = false;
                ContentSizeFitter csf = pTxtGo.GetComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            row.GetComponent<Button>().onClick.AddListener(() => onAction?.Invoke());
        }

        private void BuildCoinsStoreRows()
        {
            // 1. Featured FREE COINS Rewarded Video Card (Google AdMob)
            int freeReward = AdManager.Instance != null ? AdManager.Instance.Config.shopFreeCoinsReward : 150;
            BuildFreeAdCoinCard(freeReward);

            // 2. Google Play Billing Products (Remove Ads, Starter Pack, 4 Coin Packs)
            for (int i = 0; i < IapCatalog.Products.Length; i++)
            {
                BuildIapProductCard(IapCatalog.Products[i]);
            }

            // 3. Google Play Restore Purchases Button
            GameObject restRow = new GameObject("RestoreRow", typeof(RectTransform), typeof(LayoutElement));
            restRow.transform.SetParent(_contentRt, false);
            restRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 92f);
            restRow.GetComponent<LayoutElement>().preferredHeight = 92f;

            GameObject restBtn = new GameObject("RestoreBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            restBtn.transform.SetParent(restRow.transform, false);
            RectTransform rbRt = restBtn.GetComponent<RectTransform>();
            rbRt.anchorMin = new Vector2(0.5f, 0.5f);
            rbRt.anchorMax = new Vector2(0.5f, 0.5f);
            rbRt.sizeDelta = new Vector2(460f, 70f);
            SetSliced(restBtn.GetComponent<Image>(), _sprites != null ? _sprites.glassPillDark : null);
            _restoreStatusText = CreateLabel(restBtn.transform, "Lbl", "RESTORE PURCHASES", 23, TextMuted, _fontBlack);
            restBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                if (IapManager.Instance != null)
                {
                    IapManager.Instance.RestorePurchases((_, msg) =>
                    {
                        if (_restoreStatusText != null) _restoreStatusText.text = msg.ToUpperInvariant();
                        RefreshContent(resetScroll: false);
                    });
                }
            });
        }

        private void BuildFreeAdCoinCard(int rewardCoins)
        {
            GameObject row = new GameObject("FreeAdCoinsRow", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(_contentRt, false);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 154f);
            row.GetComponent<LayoutElement>().preferredHeight = 154f;
            Image rowImg = row.GetComponent<Image>();
            SetSliced(rowImg, _sprites != null ? _sprites.glassRowDark : null);
            rowImg.color = Color.Lerp(Color.white, AccentSky, 0.16f);

            // Glossy Sky Bubble Orb with Video Ad icon
            GameObject orb = new GameObject("VidOrb", typeof(RectTransform), typeof(Image));
            orb.transform.SetParent(row.transform, false);
            RectTransform oRt = orb.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0f, 0.5f);
            oRt.anchorMax = new Vector2(0f, 0.5f);
            oRt.pivot = new Vector2(0f, 0.5f);
            oRt.anchoredPosition = new Vector2(22f, 0f);
            oRt.sizeDelta = new Vector2(104f, 104f);
            Image oImg = orb.GetComponent<Image>();
            oImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            oImg.color = AccentSky;
            oImg.raycastTarget = false;

            Sprite vidSp = (_sprites != null && _sprites.iconVideoAd != null) ? _sprites.iconVideoAd : (_sprites != null ? _sprites.iconPlay : null);
            if (vidSp != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(orb.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(54f, 54f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = vidSp;
                ii.color = Color.white;
                ii.preserveAspect = true;
                ii.raycastTarget = false;
            }

            CreateStoreBadge(row.transform, "FREE AD", AccentSky);
            CreateStoreTitle(row.transform, $"+{rewardCoins} Free Coins", AccentAmber);
            CreateStoreSubtitle(row.transform, "Watch a quick rewarded video");

            // Right Action CTA Pill
            GameObject pill = new GameObject("WatchPill", typeof(RectTransform), typeof(Image));
            pill.transform.SetParent(row.transform, false);
            RectTransform pRt = pill.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-22f, 0f);
            pRt.sizeDelta = new Vector2(204f, 78f);
            _freeAdBtnBg = pill.GetComponent<Image>();
            SetSliced(_freeAdBtnBg, _sprites != null ? _sprites.uiPill3D : null);
            _freeAdBtnBg.color = AccentEmerald;
            _freeAdBtnBg.raycastTarget = false;
            _freeAdCooldownBtnText = CreateLabel(pill.transform, "Lbl", "WATCH", 27, Color.white, _fontBlack);
            _freeAdCooldownBtnText.rectTransform.offsetMin = new Vector2(0f, 5f);

            UpdateFreeAdButtonVisual();

            row.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (AdManager.Instance == null || AdManager.Instance.GetShopFreeCoinsCooldownRemaining() > 0.1f) return;
                _onClickSfx?.Invoke();
                AdManager.Instance.ShowRewardedAd(RewardedAdPlacement.ShopFreeCoins, onRewardEarned: () =>
                {
                    SaveManager.AddCoins(rewardCoins);
                    GameManager.Instance?.NotifyExternalEconomyChanged();
                    RefreshContent(resetScroll: false);
                    _onStoreReward?.Invoke(rewardCoins, Array.Empty<PowerUpType>(), null);
                });
            });
        }

        private void BuildIapProductCard(IapProductSpec spec)
        {
            bool owned = IapCatalog.IsAlreadyOwned(spec);
            string priceStr = IapManager.Instance != null ? IapManager.Instance.GetLocalizedPrice(spec.ProductId) : spec.FallbackPriceInr;

            GameObject row = new GameObject($"Iap_{spec.ProductId}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(_contentRt, false);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 152f);
            row.GetComponent<LayoutElement>().preferredHeight = 152f;
            Image rowBg = row.GetComponent<Image>();
            SetSliced(rowBg, _sprites != null ? _sprites.glassRowDark : null);
            rowBg.color = owned
                ? new Color(0.84f, 0.94f, 0.88f, 0.78f)
                : (spec.Kind != IapProductKind.CoinPack ? Color.Lerp(Color.white, spec.AccentColor, 0.12f) : Color.white);

            // Glossy Candy Bubble Emblem on Left
            GameObject orb = new GameObject("Orb", typeof(RectTransform), typeof(Image));
            orb.transform.SetParent(row.transform, false);
            RectTransform oRt = orb.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0f, 0.5f);
            oRt.anchorMax = new Vector2(0f, 0.5f);
            oRt.pivot = new Vector2(0f, 0.5f);
            oRt.anchoredPosition = new Vector2(22f, 0f);
            oRt.sizeDelta = new Vector2(102f, 102f);
            Image oImg = orb.GetComponent<Image>();
            oImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            oImg.color = spec.AccentColor;
            oImg.raycastTarget = false;

            Sprite icSp = spec.Kind == IapProductKind.RemoveAds
                ? (_sprites != null ? (_sprites.iconNoAds ?? _sprites.iconShield) : null)
                : (spec.Kind == IapProductKind.StarterPack
                    ? (_sprites != null ? (_sprites.iconTrophy ?? _sprites.iconCoin) : null)
                    : (_sprites != null ? _sprites.iconCoin : null));
            if (icSp != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(orb.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(54f, 54f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = icSp;
                ii.color = Color.white;
                ii.preserveAspect = true;
                ii.raycastTarget = false;
            }

            if (!string.IsNullOrEmpty(spec.BadgeTag))
                CreateStoreBadge(row.transform, spec.BadgeTag, spec.AccentColor);
            CreateStoreTitle(row.transform, spec.Title, TextPrimary);
            CreateStoreSubtitle(row.transform, spec.Subtitle);

            // Right Price / Owned Bubble Button
            GameObject pill = new GameObject("PricePill", typeof(RectTransform), typeof(Image));
            pill.transform.SetParent(row.transform, false);
            RectTransform pRt = pill.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-22f, 0f);
            pRt.sizeDelta = new Vector2(204f, 78f);
            Image pImg = pill.GetComponent<Image>();
            SetSliced(pImg, _sprites != null ? _sprites.uiPill3D : null);
            pImg.raycastTarget = false;

            if (owned)
            {
                pImg.color = AccentEmerald;
                Text ot = CreateLabel(pill.transform, "Lbl", "OWNED", 26, Color.white, _fontBlack);
                ot.rectTransform.offsetMin = new Vector2(0f, 5f);
            }
            else
            {
                pImg.color = spec.Kind == IapProductKind.CoinPack ? AccentAmber : spec.AccentColor;
                Color txtCol = spec.Kind == IapProductKind.CoinPack ? new Color(0.06f, 0.08f, 0.14f, 1f) : Color.white;
                Text pt = CreateLabel(pill.transform, "Lbl", priceStr, 29, txtCol, _fontBlack);
                pt.rectTransform.offsetMin = new Vector2(0f, 5f);
            }

            string capturedId = spec.ProductId;
            row.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (owned || IapManager.Instance == null) return;
                _onClickSfx?.Invoke();
                IapManager.Instance.PurchaseProduct(capturedId);
            });
        }

        private void CreateStoreBadge(Transform row, string text, Color col)
        {
            GameObject badge = new GameObject("Tag", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(row, false);
            RectTransform rt = badge.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(146f, -14f);
            rt.sizeDelta = new Vector2(Mathf.Max(118f, text.Length * 15f + 26f), 30f);
            Image img = badge.GetComponent<Image>();
            SetSliced(img, _sprites != null ? _sprites.uiPill : null);
            img.color = new Color(col.r, col.g, col.b, 0.34f);
            img.raycastTarget = false;
            CreateLabel(badge.transform, "Lbl", text, 17, Color.white, _fontBlack);
        }

        private void CreateStoreTitle(Transform row, string text, Color col)
        {
            GameObject go = new GameObject("Title", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(row, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.36f);
            rt.anchorMax = new Vector2(0.70f, 0.72f);
            rt.offsetMin = new Vector2(146f, 0f);
            rt.offsetMax = Vector2.zero;
            Text t = go.GetComponent<Text>();
            t.font = _fontBlack;
            t.text = text;
            t.fontSize = 31;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = col;
            t.raycastTarget = false;
        }

        private void CreateStoreSubtitle(Transform row, string text)
        {
            GameObject go = new GameObject("Sub", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(row, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.08f);
            rt.anchorMax = new Vector2(0.70f, 0.38f);
            rt.offsetMin = new Vector2(146f, 0f);
            rt.offsetMax = Vector2.zero;
            Text t = go.GetComponent<Text>();
            t.font = _fontMedium;
            t.text = text;
            t.fontSize = 21;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = TextMuted;
            t.raycastTarget = false;
        }

        private void UpdateFreeAdButtonVisual()
        {
            if (_freeAdCooldownBtnText == null || _freeAdBtnBg == null) return;
            float rem = AdManager.Instance != null ? AdManager.Instance.GetShopFreeCoinsCooldownRemaining() : 0f;
            if (rem > 0.1f)
            {
                _freeAdBtnBg.color = TabInactive;
                _freeAdCooldownBtnText.text = $"{Mathf.CeilToInt(rem)}s";
                _freeAdCooldownBtnText.color = TextMuted;
            }
            else
            {
                _freeAdBtnBg.color = AccentEmerald;
                _freeAdCooldownBtnText.text = "WATCH";
                _freeAdCooldownBtnText.color = Color.white;
            }
        }

        private void Update()
        {
            if (_cardRt != null && _popT < 1f)
            {
                _popT = Mathf.Min(1f, _popT + Time.unscaledDeltaTime * 6.5f);
                float t = _popT;
                float sc = Mathf.Lerp(0.88f, 1f, 1f - Mathf.Pow(1f - t, 3f)) + Mathf.Sin(t * Mathf.PI) * (1f - t) * 0.07f;
                _cardRt.localScale = Vector3.one * sc;
            }

            if (_overlayRoot != null && _overlayRoot.activeSelf && _activeTab == 3)
            {
                UpdateFreeAdButtonVisual();
            }
        }

        private static void SetSliced(Image img, Sprite sp)
        {
            if (img == null || sp == null) return;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Text CreateLabel(Transform parent, string name, string text, int size, Color col, Font font)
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
    }
}
