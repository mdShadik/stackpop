using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Redesigned 3-Tab Progress Hub (Fixed Left-Edge Alignment, 3D Bubbly Stars, Bigger Game Typography!):
    /// 1) MISSIONS (60★): Clash-of-Clans 20 Missions x 3 filling 3D Bubbly Stars + Bubble CLAIM buttons
    /// 2) BADGES (100): Collectible Trophy Wall with glossy Badge Bubbles & category filters
    /// 3) STATS: Clean visual Career Stats grid
    /// </summary>
    public class MissionsStatsModalController : MonoBehaviour
    {
        private enum HubTab { Missions = 0, Badges = 1, Stats = 2 }

        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Font _fontMedium;

        private GameObject _overlayRoot;
        private RectTransform _cardRt;
        private Text _coinsHeaderText;
        private Text _summaryPillText;

        private Image _tabMissionsBg, _tabBadgesBg, _tabStatsBg;
        private Text _tabMissionsTxt, _tabBadgesTxt, _tabStatsTxt;

        private GameObject _categoryBarObj;
        private readonly List<(Image bg, Text txt, int catFilter)> _catChips = new List<(Image, Text, int)>();
        private int _selectedBadgeCategory = -1;

        private ScrollRect _scrollRect;
        private RectTransform _scrollViewportRt;
        private RectTransform _scrollContentRt;

        private HubTab _activeTab = HubTab.Missions;
        private float _popT = 1f;
        private Action _onClose;
        private Action _onClickSfx;
        private Action<int, PowerUpType, int> _onRewardClaimed;

        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color TextMuted = new Color(0.64f, 0.70f, 0.82f, 1f);
        private static readonly Color AccentSky = new Color(0.22f, 0.76f, 0.98f, 1f);
        private static readonly Color AccentAmber = new Color(0.99f, 0.77f, 0.14f, 1f);
        private static readonly Color AccentEmerald = new Color(0.06f, 0.76f, 0.52f, 1f);
        private static readonly Color AccentViolet = new Color(0.66f, 0.50f, 0.98f, 1f);
        private static readonly Color AccentCoral = new Color(1.00f, 0.28f, 0.38f, 1f);
        private static readonly Color AccentIndigo = new Color(0.39f, 0.42f, 0.96f, 1f);

        public void Build(
            Transform safeRoot,
            SpriteLibrary sprites,
            Font fontBlack,
            Font fontBold,
            Font fontMedium,
            Action onClose,
            Action onClickSfx,
            Action<int, PowerUpType, int> onRewardClaimed = null)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _fontMedium = fontMedium;
            _onClose = onClose;
            _onClickSfx = onClickSfx;
            _onRewardClaimed = onRewardClaimed;

            _overlayRoot = new GameObject("MissionsBadgesOverlay", typeof(RectTransform), typeof(Image));
            _overlayRoot.transform.SetParent(safeRoot, false);
            StretchFull(_overlayRoot.GetComponent<RectTransform>());
            _overlayRoot.GetComponent<Image>().color = new Color(0.015f, 0.024f, 0.065f, 0.82f);

            // Responsive full-height safe-area card (never overflows screen edges!)
            GameObject cardGo = new GameObject("MissionsBadgesCard", typeof(RectTransform), typeof(Image));
            cardGo.transform.SetParent(_overlayRoot.transform, false);
            _cardRt = cardGo.GetComponent<RectTransform>();
            _cardRt.anchorMin = new Vector2(0f, 0f);
            _cardRt.anchorMax = new Vector2(1f, 1f);
            _cardRt.offsetMin = new Vector2(36f, 44f);
            _cardRt.offsetMax = new Vector2(-36f, -44f);
            Image cardImg = cardGo.GetComponent<Image>();
            SetSliced(cardImg, _sprites != null ? _sprites.glassCardDark : null);
            cardImg.color = Color.white;
            Shadow sh = cardGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(0f, -18f);

            BuildHeader(_cardRt);
            BuildTabBar(_cardRt);
            BuildBadgeCategoryBar(_cardRt);
            BuildScrollList(_cardRt);

            GameObject doneGo = new GameObject("HubDoneBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            doneGo.transform.SetParent(_cardRt, false);
            RectTransform dRt = doneGo.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0.5f, 0f);
            dRt.anchorMax = new Vector2(0.5f, 0f);
            dRt.pivot = new Vector2(0.5f, 0f);
            dRt.anchoredPosition = new Vector2(0f, 34f);
            dRt.sizeDelta = new Vector2(420f, 98f);
            Image dImg = doneGo.GetComponent<Image>();
            SetSliced(dImg, _sprites != null ? _sprites.uiPill3D : null);
            dImg.color = AccentIndigo;
            Text dTxt = CreateLabel(doneGo.transform, "Lbl", "DONE", 36, Color.white, _fontBlack);
            dTxt.rectTransform.offsetMin = new Vector2(0f, 6f);
            doneGo.GetComponent<Button>().onClick.AddListener(Close);

            _overlayRoot.SetActive(false);
        }

        private void BuildHeader(Transform card)
        {
            // Glossy Golden Medallion Bubble Badge
            GameObject badge = new GameObject("HubIconBubble", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(card, false);
            RectTransform bRt = badge.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(0f, 1f);
            bRt.pivot = new Vector2(0f, 1f);
            bRt.anchoredPosition = new Vector2(36f, -34f);
            bRt.sizeDelta = new Vector2(76f, 76f);
            Image bImg = badge.GetComponent<Image>();
            bImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            bImg.color = AccentAmber;

            Sprite hdrIc = (_sprites != null && _sprites.iconBadge != null) ? _sprites.iconBadge : (_sprites != null ? _sprites.iconTrophy : null);
            if (hdrIc != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(badge.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(40f, 40f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = hdrIc;
                iImg.color = Color.white;
                iImg.preserveAspect = true;
            }

            GameObject titleGo = new GameObject("HeaderTitle", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(card, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(0.56f, 1f);
            tRt.pivot = new Vector2(0f, 1f);
            tRt.anchoredPosition = new Vector2(126f, -38f);
            tRt.sizeDelta = new Vector2(0f, 68f);
            Text txt = titleGo.GetComponent<Text>();
            txt.font = _fontBlack;
            txt.text = "PROGRESS";
            txt.fontSize = 44;
            txt.alignment = TextAnchor.MiddleLeft;
            txt.color = TextPrimary;

            // Coin balance badge
            GameObject coinPill = new GameObject("HubCoins", typeof(RectTransform), typeof(Image));
            coinPill.transform.SetParent(card, false);
            RectTransform cRt = coinPill.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(1f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-124f, -40f);
            cRt.sizeDelta = new Vector2(210f, 66f);
            SetSliced(coinPill.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);
            if (_sprites != null && _sprites.iconCoin != null)
            {
                GameObject ci = new GameObject("CoinIc", typeof(RectTransform), typeof(Image));
                ci.transform.SetParent(coinPill.transform, false);
                RectTransform ciRt = ci.GetComponent<RectTransform>();
                ciRt.anchorMin = new Vector2(0f, 0.5f);
                ciRt.anchorMax = new Vector2(0f, 0.5f);
                ciRt.anchoredPosition = new Vector2(32f, 0f);
                ciRt.sizeDelta = new Vector2(32f, 32f);
                Image ciImg = ci.GetComponent<Image>();
                ciImg.sprite = _sprites.iconCoin;
                ciImg.color = AccentAmber;
                ciImg.preserveAspect = true;
            }
            _coinsHeaderText = CreateLabel(coinPill.transform, "Val", "0", 30, AccentAmber, _fontBlack);
            _coinsHeaderText.rectTransform.offsetMin = new Vector2(34f, 0f);

            // Glossy Coral Close Bubble Button
            GameObject closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(card, false);
            RectTransform clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 1f);
            clRt.anchorMax = new Vector2(1f, 1f);
            clRt.pivot = new Vector2(1f, 1f);
            clRt.anchoredPosition = new Vector2(-34f, -36f);
            clRt.sizeDelta = new Vector2(72f, 72f);
            Image clImg = closeGo.GetComponent<Image>();
            clImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            clImg.color = AccentCoral;
            if (_sprites != null && _sprites.iconClose != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(closeGo.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(30f, 30f);
                Image iImg = ic.GetComponent<Image>();
                iImg.sprite = _sprites.iconClose;
                iImg.color = Color.white;
                iImg.preserveAspect = true;
            }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);
        }

        private void BuildTabBar(Transform card)
        {
            GameObject tabBg = new GameObject("HubTabBar", typeof(RectTransform), typeof(Image));
            tabBg.transform.SetParent(card, false);
            RectTransform tRt = tabBg.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(1f, 1f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.offsetMin = new Vector2(34f, -214f);
            tRt.offsetMax = new Vector2(-34f, -130f);
            SetSliced(tabBg.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);

            (_tabMissionsBg, _tabMissionsTxt) = CreateTabBtn(tabBg.transform, "TabMissions", "MISSIONS",
                new Vector2(0f, 0f), new Vector2(0.36f, 1f), () => SwitchTab(HubTab.Missions));
            (_tabBadgesBg, _tabBadgesTxt) = CreateTabBtn(tabBg.transform, "TabBadges", "BADGES",
                new Vector2(0.36f, 0f), new Vector2(0.70f, 1f), () => SwitchTab(HubTab.Badges));
            (_tabStatsBg, _tabStatsTxt) = CreateTabBtn(tabBg.transform, "TabStats", "STATS",
                new Vector2(0.70f, 0f), new Vector2(1f, 1f), () => SwitchTab(HubTab.Stats));

            // Compact summary counter strip
            GameObject sumGo = new GameObject("SummaryStrip", typeof(RectTransform), typeof(Text));
            sumGo.transform.SetParent(card, false);
            RectTransform sRt = sumGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.offsetMin = new Vector2(34f, -264f);
            sRt.offsetMax = new Vector2(-34f, -220f);
            _summaryPillText = sumGo.GetComponent<Text>();
            _summaryPillText.font = _fontBlack;
            _summaryPillText.fontSize = 26;
            _summaryPillText.alignment = TextAnchor.MiddleCenter;
            _summaryPillText.color = AccentAmber;
        }

        private void BuildBadgeCategoryBar(Transform card)
        {
            _categoryBarObj = new GameObject("BadgeCategoryScroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D), typeof(Image));
            _categoryBarObj.transform.SetParent(card, false);
            RectTransform cbRt = _categoryBarObj.GetComponent<RectTransform>();
            cbRt.anchorMin = new Vector2(0f, 1f);
            cbRt.anchorMax = new Vector2(1f, 1f);
            cbRt.pivot = new Vector2(0.5f, 1f);
            cbRt.offsetMin = new Vector2(34f, -330f);
            cbRt.offsetMax = new Vector2(-34f, -268f);
            _categoryBarObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            GameObject row = new GameObject("CatRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            row.transform.SetParent(_categoryBarObj.transform, false);
            RectTransform rRt = row.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0f, 0f);
            rRt.anchorMax = new Vector2(0f, 1f);
            rRt.pivot = new Vector2(0f, 0.5f);
            rRt.offsetMin = Vector2.zero;
            rRt.offsetMax = Vector2.zero;

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.padding = new RectOffset(4, 4, 4, 4);
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            row.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = _categoryBarObj.GetComponent<ScrollRect>();
            sr.content = rRt;
            sr.viewport = cbRt;
            sr.horizontal = true;
            sr.vertical = false;

            _catChips.Clear();
            AddCategoryChip(row.transform, "ALL", -1, 114f);
            for (int c = 0; c < 10; c++)
            {
                BadgeCategory cat = (BadgeCategory)c;
                AddCategoryChip(row.transform, AchievementBadgeCatalog.GetCategoryName(cat), c, 144f);
            }

            _categoryBarObj.SetActive(false);
        }

        private void AddCategoryChip(Transform parent, string label, int catId, float width)
        {
            GameObject go = new GameObject($"Cat_{label}", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(width, 52f);
            Image bg = go.GetComponent<Image>();
            SetSliced(bg, _sprites != null ? _sprites.uiPill : null);
            Text txt = CreateLabel(go.transform, "Lbl", label, 23, Color.white, _fontBlack);
            _catChips.Add((bg, txt, catId));
            go.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                _selectedBadgeCategory = catId;
                RefreshContent(resetScroll: true);
            });
        }

        private void BuildScrollList(Transform card)
        {
            // Stretched full-width inside the card with exact symmetric 34px margins (NO LEFT CLIPPING!)
            GameObject scrollGo = new GameObject("HubScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D), typeof(Image));
            scrollGo.transform.SetParent(card, false);
            _scrollViewportRt = scrollGo.GetComponent<RectTransform>();
            _scrollViewportRt.anchorMin = new Vector2(0f, 0f);
            _scrollViewportRt.anchorMax = new Vector2(1f, 1f);
            _scrollViewportRt.offsetMin = new Vector2(34f, 154f);
            _scrollViewportRt.offsetMax = new Vector2(-34f, -274f);
            scrollGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            _scrollContentRt = contentGo.GetComponent<RectTransform>();
            _scrollContentRt.anchorMin = new Vector2(0f, 1f);
            _scrollContentRt.anchorMax = new Vector2(1f, 1f);
            _scrollContentRt.pivot = new Vector2(0.5f, 1f);
            // CRITICAL: Explicitly zero offsetMin/offsetMax so content matches viewport width 100% exactly!
            _scrollContentRt.offsetMin = Vector2.zero;
            _scrollContentRt.offsetMax = Vector2.zero;
            _scrollContentRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.padding = new RectOffset(4, 4, 8, 22);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scrollRect = scrollGo.GetComponent<ScrollRect>();
            _scrollRect.content = _scrollContentRt;
            _scrollRect.viewport = _scrollViewportRt;
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Elastic;
            _scrollRect.scrollSensitivity = 38f;
            _scrollRect.decelerationRate = 0.12f;
        }

        private (Image, Text) CreateTabBtn(Transform parent, string name, string label, Vector2 aMin, Vector2 aMax, Action onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = new Vector2(6f, 6f);
            rt.offsetMax = new Vector2(-6f, -6f);
            Image bg = go.GetComponent<Image>();
            SetSliced(bg, _sprites != null ? _sprites.uiPill : null);
            Text txt = CreateLabel(go.transform, "Lbl", label, 26, Color.white, _fontBlack);
            go.GetComponent<Button>().onClick.AddListener(() => { _onClickSfx?.Invoke(); onClick?.Invoke(); });
            return (bg, txt);
        }

        private void SwitchTab(HubTab tab)
        {
            _activeTab = tab;
            RefreshContent(resetScroll: true);
        }

        public void Open(int defaultTab = 0)
        {
            _activeTab = (HubTab)Mathf.Clamp(defaultTab, 0, 2);
            GameManager.Instance?.EvaluateBadgesAndNotify();
            _overlayRoot.SetActive(true);
            _popT = 0f;
            _cardRt.localScale = Vector3.one * 0.92f;
            RefreshContent(resetScroll: true);
        }

        public void Close()
        {
            _onClickSfx?.Invoke();
            _overlayRoot.SetActive(false);
            _onClose?.Invoke();
        }

        private void RefreshContent(bool resetScroll)
        {
            if (_coinsHeaderText != null) _coinsHeaderText.text = SaveManager.Coins.ToString("N0");

            _tabMissionsBg.color = _activeTab == HubTab.Missions ? AccentIndigo : Color.clear;
            _tabBadgesBg.color = _activeTab == HubTab.Badges ? AccentIndigo : Color.clear;
            _tabStatsBg.color = _activeTab == HubTab.Stats ? AccentIndigo : Color.clear;
            _tabMissionsTxt.color = _activeTab == HubTab.Missions ? Color.white : TextMuted;
            _tabBadgesTxt.color = _activeTab == HubTab.Badges ? Color.white : TextMuted;
            _tabStatsTxt.color = _activeTab == HubTab.Stats ? Color.white : TextMuted;

            bool showCats = _activeTab == HubTab.Badges;
            _categoryBarObj.SetActive(showCats);
            _scrollViewportRt.offsetMin = new Vector2(34f, 154f);
            _scrollViewportRt.offsetMax = new Vector2(-34f, showCats ? -340f : -274f);

            for (int i = _scrollContentRt.childCount - 1; i >= 0; i--)
                Destroy(_scrollContentRt.GetChild(i).gameObject);

            if (_activeTab == HubTab.Missions)
                BuildClashMissionsList();
            else if (_activeTab == HubTab.Badges)
                BuildBadgesWall();
            else
                BuildLifetimeStatsRows();

            if (resetScroll && _scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void BuildClashMissionsList()
        {
            int claimedTotal = ClashMissionCatalog.CountTotalClaimedStars();
            int unclaimed = ClashMissionCatalog.CountAllUnclaimedStars();
            if (_summaryPillText != null)
            {
                _summaryPillText.text = unclaimed > 0
                    ? $"★ {claimedTotal} / 60   •   {unclaimed} TO CLAIM!"
                    : $"★ {claimedTotal} / 60 STARS";
                _summaryPillText.color = unclaimed > 0 ? AccentEmerald : AccentAmber;
            }

            var sorted = new List<ClashMissionDefinition>(ClashMissionCatalog.Missions);
            sorted.Sort((a, b) => GetMissionSortBucket(a).CompareTo(GetMissionSortBucket(b)));

            for (int i = 0; i < sorted.Count; i++)
                BuildClashMissionCard(sorted[i]);
        }

        private static int GetMissionSortBucket(ClashMissionDefinition m)
        {
            if (ClashMissionCatalog.CanClaimNextStar(m)) return 0;
            if (SaveManager.GetMissionClaimedStars(m.Id) < 3) return 1;
            return 2;
        }

        private void BuildClashMissionCard(ClashMissionDefinition mission)
        {
            int claimed = SaveManager.GetMissionClaimedStars(mission.Id);
            int curVal = SaveManager.GetStatValue(mission.Metric);
            bool allDone = claimed >= 3;
            int activeTier = Mathf.Min(claimed, 2);
            int target = mission.GetTargetForTier(activeTier);
            bool canClaim = !allDone && curVal >= target;

            GameObject row = new GameObject($"Mission_{mission.Id}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            row.transform.SetParent(_scrollContentRt, false);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 186f);
            row.GetComponent<LayoutElement>().preferredHeight = 186f;
            Image rowBg = row.GetComponent<Image>();
            SetSliced(rowBg, _sprites != null ? _sprites.glassRowDark : null);
            rowBg.color = canClaim
                ? Color.Lerp(Color.white, AccentEmerald, 0.24f)
                : (allDone ? new Color(0.84f, 0.92f, 0.87f, 0.76f) : Color.white);

            // Top-Left: 3 Plump 3D Puffed Bubbly Stars!
            GameObject starsBox = new GameObject("StarsCol", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            starsBox.transform.SetParent(row.transform, false);
            RectTransform stRt = starsBox.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0f, 1f);
            stRt.anchorMax = new Vector2(0f, 1f);
            stRt.pivot = new Vector2(0f, 1f);
            stRt.anchoredPosition = new Vector2(24f, -18f);
            stRt.sizeDelta = new Vector2(162f, 48f);
            HorizontalLayoutGroup stHlg = starsBox.GetComponent<HorizontalLayoutGroup>();
            stHlg.spacing = 6f;
            stHlg.childControlWidth = false;
            stHlg.childControlHeight = false;

            for (int s = 0; s < 3; s++)
            {
                bool earned = s < claimed;
                GameObject sg = new GameObject($"Star3D_{s}", typeof(RectTransform), typeof(Image));
                sg.transform.SetParent(starsBox.transform, false);
                sg.GetComponent<RectTransform>().sizeDelta = new Vector2(48f, 48f);
                Image si = sg.GetComponent<Image>();
                si.sprite = _sprites != null
                    ? (earned ? (_sprites.star3D ?? _sprites.iconStar) : (_sprites.star3DEmpty ?? _sprites.iconStar))
                    : null;
                si.color = Color.white;
                si.preserveAspect = true;
            }

            // Bold Title beside 3D stars
            CreateTopLeftText(row.transform, "Title", mission.Title, 33, TextPrimary, _fontBlack, new Vector2(198f, -20f), 430f);

            // Short crisp Objective
            string objStr = allDone ? "COMPLETED!" : mission.GetObjectiveText(activeTier);
            CreateTopLeftText(row.transform, "Desc", objStr, 24, allDone ? AccentEmerald : TextMuted, _fontBold, new Vector2(26f, -76f), 580f);

            // Tall crisp Progress Bar anchored cleanly inside left 66% of card
            GameObject barBg = new GameObject("ProgBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(row.transform, false);
            RectTransform bRt = barBg.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0f);
            bRt.anchorMax = new Vector2(0.68f, 0f);
            bRt.pivot = new Vector2(0f, 0f);
            bRt.offsetMin = new Vector2(26f, 24f);
            bRt.offsetMax = new Vector2(-12f, 64f);
            Image bImg = barBg.GetComponent<Image>();
            SetSliced(bImg, _sprites != null ? _sprites.uiPill : null);
            bImg.color = new Color(0.05f, 0.08f, 0.16f, 1f);

            float fillRatio = allDone ? 1f : Mathf.Clamp01((float)curVal / Mathf.Max(1, target));
            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(barBg.transform, false);
            RectTransform fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = new Vector2(fillRatio > 0.001f ? Mathf.Max(0.07f, fillRatio) : 0f, 1f);
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            Image fImg = fill.GetComponent<Image>();
            SetSliced(fImg, _sprites != null ? _sprites.uiPill : null);
            fImg.color = (canClaim || allDone) ? AccentEmerald : AccentSky;
            fImg.enabled = fillRatio > 0.001f;

            string progText = allDone ? "3 / 3" : $"{Mathf.Min(curVal, target):N0} / {target:N0}";
            CreateLabel(barBg.transform, "ProgLbl", progText, 23, Color.white, _fontBlack);

            // Right Action / Reward Bubble Pill
            int coinsRew = mission.GetCoinsForTier(activeTier);
            int puCount = mission.GetPowerUpCountForTier(activeTier);
            string puShort = EconomyCatalog.GetPowerUpShortName(mission.RewardPowerUp);

            GameObject actGo = new GameObject("ActionBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            actGo.transform.SetParent(row.transform, false);
            RectTransform aRt = actGo.GetComponent<RectTransform>();
            aRt.anchorMin = new Vector2(1f, 0.5f);
            aRt.anchorMax = new Vector2(1f, 0.5f);
            aRt.pivot = new Vector2(1f, 0.5f);
            aRt.anchoredPosition = new Vector2(-22f, 0f);
            aRt.sizeDelta = new Vector2(236f, 118f);
            Image aBg = actGo.GetComponent<Image>();

            if (canClaim)
            {
                SetSliced(aBg, _sprites != null ? _sprites.uiPill3D : null);
                aBg.color = AccentEmerald;
                CreateAnchoredTopLabel(actGo.transform, "Top", "CLAIM", 32, Color.white, _fontBlack, -14f);
                CreateAnchoredTopLabel(actGo.transform, "Bot", $"+{coinsRew}c  +{puCount} {puShort}", 21, new Color(0.95f, 1f, 0.96f, 1f), _fontBold, -62f);
                ClashMissionDefinition captured = mission;
                actGo.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (ClashMissionCatalog.TryClaimNextStar(captured, out int awardedCoins, out PowerUpType puType, out int awardedPu))
                    {
                        _onClickSfx?.Invoke();
                        _onRewardClaimed?.Invoke(awardedCoins, puType, awardedPu);
                        GameManager.Instance?.EvaluateBadgesAndNotify();
                        RefreshContent(resetScroll: false);
                    }
                });
            }
            else if (allDone)
            {
                SetSliced(aBg, _sprites != null ? _sprites.uiPill : null);
                aBg.color = new Color(0.14f, 0.24f, 0.22f, 0.90f);
                CreateLabel(actGo.transform, "Done", "DONE", 28, AccentEmerald, _fontBlack);
                actGo.GetComponent<Button>().interactable = false;
            }
            else
            {
                SetSliced(aBg, _sprites != null ? _sprites.uiPill : null);
                aBg.color = new Color(0.12f, 0.17f, 0.28f, 0.96f);
                CreateAnchoredTopLabel(actGo.transform, "Top", $"+{coinsRew}c", 28, AccentAmber, _fontBlack, -16f);
                CreateAnchoredTopLabel(actGo.transform, "Bot", $"+{puCount} {puShort}", 22, AccentSky, _fontBold, -62f);
                actGo.GetComponent<Button>().interactable = false;
            }
        }

        private void BuildBadgesWall()
        {
            int unlockedCount = AchievementBadgeCatalog.CountUnlockedBadges();
            if (_summaryPillText != null)
            {
                _summaryPillText.text = $"BADGES:  {unlockedCount} / {AchievementBadgeCatalog.Badges.Length}";
                _summaryPillText.color = AccentAmber;
            }

            for (int i = 0; i < _catChips.Count; i++)
            {
                bool active = _catChips[i].catFilter == _selectedBadgeCategory;
                _catChips[i].bg.color = active ? AccentIndigo : new Color(0.13f, 0.18f, 0.30f, 1f);
                _catChips[i].txt.color = active ? Color.white : TextMuted;
            }

            var filtered = new List<AchievementBadgeDefinition>();
            for (int i = 0; i < AchievementBadgeCatalog.Badges.Length; i++)
            {
                var b = AchievementBadgeCatalog.Badges[i];
                if (_selectedBadgeCategory >= 0 && (int)b.Category != _selectedBadgeCategory) continue;
                filtered.Add(b);
            }

            if (_selectedBadgeCategory < 0)
            {
                filtered.Sort((a, b) =>
                {
                    bool ua = SaveManager.IsBadgeUnlocked(a.Id);
                    bool ub = SaveManager.IsBadgeUnlocked(b.Id);
                    if (ua != ub) return ua ? -1 : 1;
                    return 0;
                });
            }

            for (int i = 0; i < filtered.Count; i += 2)
            {
                GameObject pairRow = new GameObject($"BadgeRow_{i}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                pairRow.transform.SetParent(_scrollContentRt, false);
                pairRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 158f);
                pairRow.GetComponent<LayoutElement>().preferredHeight = 158f;
                HorizontalLayoutGroup hlg = pairRow.GetComponent<HorizontalLayoutGroup>();
                hlg.spacing = 16f;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = true;
                hlg.childForceExpandHeight = true;

                BuildBadgeTile(pairRow.transform, filtered[i]);
                if (i + 1 < filtered.Count)
                    BuildBadgeTile(pairRow.transform, filtered[i + 1]);
                else
                {
                    GameObject spacer = new GameObject("Spacer", typeof(RectTransform));
                    spacer.transform.SetParent(pairRow.transform, false);
                }
            }
        }

        private void BuildBadgeTile(Transform parent, AchievementBadgeDefinition badge)
        {
            bool unlocked = SaveManager.IsBadgeUnlocked(badge.Id);
            int curVal = SaveManager.GetStatValue(badge.Metric);
            Color rarityCol = AchievementBadgeCatalog.GetRarityColor(badge.Rarity);

            GameObject tile = new GameObject($"Badge_{badge.Id}", typeof(RectTransform), typeof(Image));
            tile.transform.SetParent(parent, false);
            Image bg = tile.GetComponent<Image>();
            SetSliced(bg, _sprites != null ? _sprites.glassRowDark : null);
            bg.color = unlocked
                ? Color.Lerp(Color.white, rarityCol, 0.24f)
                : new Color(0.72f, 0.76f, 0.86f, 0.72f);

            // Glossy Circular Candy Bubble Emblem!
            GameObject emBox = new GameObject("EmblemOrb", typeof(RectTransform), typeof(Image));
            emBox.transform.SetParent(tile.transform, false);
            RectTransform eRt = emBox.GetComponent<RectTransform>();
            eRt.anchorMin = new Vector2(0f, 0.5f);
            eRt.anchorMax = new Vector2(0f, 0.5f);
            eRt.pivot = new Vector2(0f, 0.5f);
            eRt.anchoredPosition = new Vector2(18f, 0f);
            eRt.sizeDelta = new Vector2(86f, 86f);
            Image eImg = emBox.GetComponent<Image>();
            eImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            eImg.color = unlocked ? rarityCol : new Color(0.28f, 0.34f, 0.46f, 0.90f);

            Sprite bIc = (_sprites != null && _sprites.iconBadge != null) ? _sprites.iconBadge : (_sprites != null ? _sprites.iconTrophy : null);
            if (bIc != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(emBox.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(44f, 44f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = bIc;
                ii.color = unlocked ? Color.white : new Color(0.68f, 0.74f, 0.86f, 0.8f);
                ii.preserveAspect = true;
            }

            CreateTopLeftText(tile.transform, "Rarity", $"{badge.Rarity.ToString().ToUpperInvariant()}  +{badge.CoinReward}c", 19, unlocked ? rarityCol : TextMuted, _fontBlack, new Vector2(116f, -16f), 285f);
            CreateTopLeftText(tile.transform, "Name", badge.Name, 26, unlocked ? TextPrimary : TextMuted, _fontBlack, new Vector2(116f, -44f), 285f);
            CreateTopLeftText(tile.transform, "Req", badge.Requirement, 20, TextMuted, _fontMedium, new Vector2(116f, -80f), 285f);

            string prog = unlocked ? "UNLOCKED" : $"{Mathf.Min(curVal, badge.TargetValue):N0} / {badge.TargetValue:N0}";
            CreateTopLeftText(tile.transform, "Prog", prog, 21, unlocked ? AccentEmerald : AccentSky, _fontBlack, new Vector2(116f, -114f), 285f);
        }

        private void BuildLifetimeStatsRows()
        {
            if (_summaryPillText != null)
            {
                _summaryPillText.text = "CAREER STATS";
                _summaryPillText.color = AccentSky;
            }

            (string label, string val, Color accent)[] items =
            {
                ("LEVEL", SaveManager.CurrentLevel.ToString(), AccentSky),
                ("STARS", SaveManager.TotalStars.ToString("N0"), AccentAmber),
                ("BEST", SaveManager.BestScore.ToString("N0"), AccentAmber),
                ("WAVE", SaveManager.HighestWave.ToString(), AccentSky),
                ("ACCURACY", $"{SaveManager.LifetimeAccuracyPercent}%", AccentEmerald),
                ("COMBO", $"x{Mathf.Max(1, SaveManager.BestCombo)}", AccentCoral),
                ("TOWERS", SaveManager.TotalTowersCollapsed.ToString("N0"), AccentViolet),
                ("LAYERS", SaveManager.TotalLayersPopped.ToString("N0"), AccentIndigo),
                ("BOSSES", SaveManager.TotalBossesDefeated.ToString("N0"), AccentCoral),
                ("HARD", (SaveManager.TotalHardLevelsCleared + SaveManager.TotalSuperHardLevelsCleared).ToString("N0"), AccentAmber),
                ("POWERS", SaveManager.TotalPowerUpsUsed.ToString("N0"), AccentSky),
                ("REVIVES", SaveManager.TotalRevivesUsed.ToString("N0"), AccentEmerald)
            };

            for (int i = 0; i < items.Length; i += 3)
            {
                GameObject row = new GameObject($"StatsRow_{i}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                row.transform.SetParent(_scrollContentRt, false);
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 174f);
                row.GetComponent<LayoutElement>().preferredHeight = 174f;
                HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
                hlg.spacing = 16f;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = true;
                hlg.childForceExpandHeight = true;

                for (int j = 0; j < 3 && i + j < items.Length; j++)
                    CreateStatTile(row.transform, items[i + j].label, items[i + j].val, items[i + j].accent);
            }
        }

        private void CreateStatTile(Transform parent, string label, string value, Color accent)
        {
            GameObject tile = new GameObject($"Tile_{label}", typeof(RectTransform), typeof(Image));
            tile.transform.SetParent(parent, false);
            SetSliced(tile.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);

            GameObject vGo = new GameObject("Val", typeof(RectTransform), typeof(Text));
            vGo.transform.SetParent(tile.transform, false);
            RectTransform vRt = vGo.GetComponent<RectTransform>();
            vRt.anchorMin = new Vector2(0f, 0.36f);
            vRt.anchorMax = new Vector2(1f, 0.90f);
            vRt.offsetMin = Vector2.zero;
            vRt.offsetMax = Vector2.zero;
            Text vTxt = vGo.GetComponent<Text>();
            vTxt.font = _fontBlack;
            vTxt.text = value;
            vTxt.fontSize = 44;
            vTxt.alignment = TextAnchor.MiddleCenter;
            vTxt.color = accent;

            GameObject lGo = new GameObject("Lbl", typeof(RectTransform), typeof(Text));
            lGo.transform.SetParent(tile.transform, false);
            RectTransform lRt = lGo.GetComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0f, 0.08f);
            lRt.anchorMax = new Vector2(1f, 0.38f);
            lRt.offsetMin = Vector2.zero;
            lRt.offsetMax = Vector2.zero;
            Text lTxt = lGo.GetComponent<Text>();
            lTxt.font = _fontBlack;
            lTxt.text = label;
            lTxt.fontSize = 22;
            lTxt.alignment = TextAnchor.MiddleCenter;
            lTxt.color = TextMuted;
        }

        private void Update()
        {
            if (_overlayRoot == null || !_overlayRoot.activeSelf || _popT >= 1f) return;
            _popT = Mathf.Min(1f, _popT + Time.unscaledDeltaTime * 6.8f);
            float t = _popT;
            float sc = Mathf.Lerp(0.92f, 1.0f, 1f - Mathf.Pow(1f - t, 3f));
            _cardRt.localScale = Vector3.one * sc;
        }

        private static void SetSliced(Image img, Sprite sprite)
        {
            if (img == null || sprite == null) return;
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private Text CreateLabel(Transform parent, string name, string text, int fontSize, Color color, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private Text CreateAnchoredTopLabel(Transform parent, string name, string text, int fontSize, Color color, Font font, float topOffset)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, topOffset);
            rt.sizeDelta = new Vector2(0f, fontSize * 1.4f);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private Text CreateTopLeftText(Transform parent, string name, string text, int fontSize, Color color, Font font, Vector2 pos, float width)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(width, fontSize * 1.38f);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }
    }
}
