using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Game-first Sequential Visual Reward Popup Queue!
    /// Displays one focused, low-text visual celebration modal at a time (Coins -> Power-Up Bubbles -> Badge),
    /// each with a crisp top-right Close (×) button and tap-to-continue button.
    /// </summary>
    public class RewardPopupQueueController : MonoBehaviour
    {
        private enum PopupKind { Coins, PowerUps, Badge }

        private struct QueuedReward
        {
            public PopupKind Kind;
            public int CoinAmount;
            public PowerUpType[] PowerUps;
            public AchievementBadgeDefinition Badge;
        }

        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color AccentSky = new Color(0.22f, 0.74f, 0.97f, 1f);
        private static readonly Color AccentCoral = new Color(1.00f, 0.28f, 0.36f, 1f);
        private static readonly Color AccentOrange = new Color(0.98f, 0.45f, 0.09f, 1f);
        private static readonly Color AccentAmber = new Color(0.98f, 0.75f, 0.14f, 1f);
        private static readonly Color AccentEmerald = new Color(0.06f, 0.73f, 0.51f, 1f);
        private static readonly Color AccentViolet = new Color(0.66f, 0.45f, 0.98f, 1f);
        private static readonly Color ScrimDark = new Color(0.01f, 0.018f, 0.05f, 0.78f);

        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Action _onClickSfx;

        private GameObject _overlayRoot;
        private RectTransform _cardRt;
        private Transform _visualBodyRoot;
        private Text _titleText;
        private Text _ctaText;
        private Image _ctaBg;
        private Image _glowBg;

        private readonly Queue<QueuedReward> _queue = new Queue<QueuedReward>();
        private bool _isShowing;
        private float _popT = 1f;
        private float _glowSpin;

        public bool IsShowing => _isShowing;

        public void Build(RectTransform parent, SpriteLibrary sprites, Font fontBlack, Font fontBold, Action onClickSfx)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _onClickSfx = onClickSfx;

            _overlayRoot = new GameObject("RewardPopupOverlay", typeof(RectTransform), typeof(Image));
            _overlayRoot.transform.SetParent(parent, false);
            StretchFull(_overlayRoot.GetComponent<RectTransform>());
            _overlayRoot.GetComponent<Image>().color = ScrimDark;

            GameObject cardGo = new GameObject("RewardCard", typeof(RectTransform), typeof(Image));
            cardGo.transform.SetParent(_overlayRoot.transform, false);
            _cardRt = cardGo.GetComponent<RectTransform>();
            _cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            _cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            _cardRt.sizeDelta = new Vector2(740f, 680f);
            SetSliced(cardGo.GetComponent<Image>(), _sprites != null ? _sprites.glassCardDark : null);
            Shadow sh = cardGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.62f);
            sh.effectDistance = new Vector2(0f, -18f);

            // Soft radial celebration glow behind the main icon/bubble
            GameObject glowGo = new GameObject("CelebrationGlow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(_cardRt, false);
            RectTransform gRt = glowGo.GetComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0.5f, 0.54f);
            gRt.anchorMax = new Vector2(0.5f, 0.54f);
            gRt.sizeDelta = new Vector2(440f, 440f);
            _glowBg = glowGo.GetComponent<Image>();
            _glowBg.sprite = _sprites != null ? _sprites.softGlow : null;
            _glowBg.color = new Color(AccentAmber.r, AccentAmber.g, AccentAmber.b, 0.45f);
            _glowBg.raycastTarget = false;

            // Crisp top-right × close bubble button so user can cross out any popup instantly!
            GameObject closeGo = new GameObject("ClosePopupBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(_cardRt, false);
            RectTransform clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 1f);
            clRt.anchorMax = new Vector2(1f, 1f);
            clRt.pivot = new Vector2(1f, 1f);
            clRt.anchoredPosition = new Vector2(-34f, -34f);
            clRt.sizeDelta = new Vector2(68f, 68f);
            Image clImg = closeGo.GetComponent<Image>();
            clImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            clImg.color = new Color(0.26f, 0.32f, 0.46f, 0.95f);
            if (_sprites != null && _sprites.iconClose != null)
            {
                GameObject xi = new GameObject("X", typeof(RectTransform), typeof(Image));
                xi.transform.SetParent(closeGo.transform, false);
                xi.GetComponent<RectTransform>().sizeDelta = new Vector2(28f, 28f);
                Image xImg = xi.GetComponent<Image>();
                xImg.sprite = _sprites.iconClose;
                xImg.color = Color.white;
                xImg.preserveAspect = true;
            }
            closeGo.GetComponent<Button>().onClick.AddListener(DismissCurrent);

            // Short crisp title at top
            GameObject tGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            tGo.transform.SetParent(_cardRt, false);
            RectTransform tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 1f);
            tRt.anchorMax = new Vector2(0.5f, 1f);
            tRt.anchoredPosition = new Vector2(0f, -86f);
            tRt.sizeDelta = new Vector2(560f, 64f);
            _titleText = tGo.GetComponent<Text>();
            _titleText.font = _fontBlack;
            _titleText.fontSize = 42;
            _titleText.alignment = TextAnchor.MiddleCenter;
            _titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _titleText.verticalOverflow = VerticalWrapMode.Overflow;
            _titleText.color = TextPrimary;

            // Dynamic visual showcase container in the middle
            GameObject bodyGo = new GameObject("VisualBody", typeof(RectTransform));
            bodyGo.transform.SetParent(_cardRt, false);
            RectTransform bRt = bodyGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.offsetMin = new Vector2(36f, 178f);
            bRt.offsetMax = new Vector2(-36f, -138f);
            _visualBodyRoot = bodyGo.transform;

            // Bottom primary CTA pill
            GameObject ctaGo = new GameObject("CollectBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            ctaGo.transform.SetParent(_cardRt, false);
            RectTransform cRt = ctaGo.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0f);
            cRt.anchorMax = new Vector2(0.5f, 0f);
            cRt.pivot = new Vector2(0.5f, 0f);
            cRt.anchoredPosition = new Vector2(0f, 52f);
            cRt.sizeDelta = new Vector2(380f, 102f);
            _ctaBg = ctaGo.GetComponent<Image>();
            SetSliced(_ctaBg, _sprites != null ? _sprites.uiPill3D : null);
            _ctaBg.color = AccentEmerald;
            _ctaText = CreateLabel(ctaGo.transform, "Lbl", "COLLECT", 34, Color.white, _fontBlack);
            _ctaText.rectTransform.offsetMin = new Vector2(0f, 6f);
            ctaGo.GetComponent<Button>().onClick.AddListener(DismissCurrent);

            _overlayRoot.SetActive(false);
        }

        public void EnqueueCoins(int amount)
        {
            if (amount <= 0) return;
            _queue.Enqueue(new QueuedReward { Kind = PopupKind.Coins, CoinAmount = amount });
            TryShowNext();
        }

        public void EnqueuePowerUps(PowerUpType[] powerUps)
        {
            if (powerUps == null || powerUps.Length == 0) return;
            _queue.Enqueue(new QueuedReward { Kind = PopupKind.PowerUps, PowerUps = powerUps });
            TryShowNext();
        }

        public void EnqueueSinglePowerUp(PowerUpType type, int count)
        {
            if (count <= 0) return;
            var arr = new PowerUpType[Mathf.Min(count, 3)];
            for (int i = 0; i < arr.Length; i++) arr[i] = type;
            EnqueuePowerUps(arr);
        }

        public void EnqueueBadge(AchievementBadgeDefinition badge)
        {
            _queue.Enqueue(new QueuedReward { Kind = PopupKind.Badge, Badge = badge });
            TryShowNext();
        }

        public void ClearAll()
        {
            _queue.Clear();
            _isShowing = false;
            _overlayRoot?.SetActive(false);
        }

        private void DismissCurrent()
        {
            _onClickSfx?.Invoke();
            _isShowing = false;
            _overlayRoot?.SetActive(false);
            TryShowNext();
        }

        private void TryShowNext()
        {
            if (_isShowing || _queue.Count == 0 || _overlayRoot == null) return;

            QueuedReward next = _queue.Dequeue();
            _isShowing = true;

            for (int i = _visualBodyRoot.childCount - 1; i >= 0; i--)
                Destroy(_visualBodyRoot.GetChild(i).gameObject);

            switch (next.Kind)
            {
                case PopupKind.Coins:
                    RenderCoinsVisual(next.CoinAmount);
                    break;
                case PopupKind.PowerUps:
                    RenderPowerUpsVisual(next.PowerUps);
                    break;
                case PopupKind.Badge:
                    RenderBadgeVisual(next.Badge);
                    break;
            }

            // Always render on top of every other modal!
            _overlayRoot.transform.SetAsLastSibling();
            _overlayRoot.SetActive(true);
            _popT = 0f;
            _cardRt.localScale = Vector3.one * 0.82f;
        }

        private void RenderCoinsVisual(int coins)
        {
            _titleText.text = "COINS!";
            _titleText.color = AccentAmber;
            _glowBg.color = new Color(AccentAmber.r, AccentAmber.g, AccentAmber.b, 0.52f);
            _ctaBg.color = AccentEmerald;
            _ctaText.text = "COLLECT";

            // Giant glossy golden Coin Bubble
            GameObject orb = CreateBubble(_visualBodyRoot, "CoinOrb", 190f, AccentAmber, _sprites != null ? _sprites.iconCoin : null, 98f, new Vector2(0f, 44f));

            // Huge crisp numeric value right beneath
            GameObject numGo = new GameObject("CoinVal", typeof(RectTransform), typeof(Text));
            numGo.transform.SetParent(_visualBodyRoot, false);
            RectTransform rt = numGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -104f);
            rt.sizeDelta = new Vector2(540f, 128f);
            Text t = numGo.GetComponent<Text>();
            t.font = _fontBlack;
            t.text = $"+{coins:N0}";
            t.fontSize = 78;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = AccentAmber;
            Shadow sh = numGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(0f, -5f);
        }

        private void RenderPowerUpsVisual(PowerUpType[] powerUps)
        {
            _titleText.text = "POWER-UP!";
            _titleText.color = AccentSky;
            _glowBg.color = new Color(AccentSky.r, AccentSky.g, AccentSky.b, 0.45f);
            _ctaBg.color = AccentSky;
            _ctaText.text = "AWESOME!";

            // Aggregate duplicates cleanly (e.g. x2 FREEZE)
            var counts = new Dictionary<PowerUpType, int>();
            for (int i = 0; i < powerUps.Length; i++)
            {
                if (counts.ContainsKey(powerUps[i])) counts[powerUps[i]]++;
                else counts[powerUps[i]] = 1;
            }

            GameObject row = new GameObject("PuRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(_visualBodyRoot, false);
            RectTransform rRt = row.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.5f, 0.5f);
            rRt.anchorMax = new Vector2(0.5f, 0.5f);
            rRt.anchoredPosition = new Vector2(0f, 10f);
            rRt.sizeDelta = new Vector2(620f, 240f);
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 36f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            Color[] tints = { AccentSky, AccentCoral, AccentOrange, AccentViolet };
            float orbSize = counts.Count == 1 ? 182f : (counts.Count == 2 ? 156f : 134f);

            foreach (var kv in counts)
            {
                PowerUpType pu = kv.Key;
                int cnt = kv.Value;
                Color tint = tints[Mathf.Clamp((int)pu, 0, tints.Length - 1)];

                GameObject item = new GameObject($"Drop_{pu}", typeof(RectTransform));
                item.transform.SetParent(row.transform, false);
                item.GetComponent<RectTransform>().sizeDelta = new Vector2(orbSize + 18f, orbSize + 64f);

                GameObject orb = CreateBubble(item.transform, "Orb", orbSize, tint, _sprites != null ? _sprites.GetPowerUpIcon(pu) : null, orbSize * 0.48f, new Vector2(0f, 26f));

                // Emerald +N count badge bubble on bottom-right
                GameObject badge = new GameObject("Cnt", typeof(RectTransform), typeof(Image));
                badge.transform.SetParent(orb.transform, false);
                RectTransform bRt = badge.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(1f, 0f);
                bRt.anchorMax = new Vector2(1f, 0f);
                bRt.pivot = new Vector2(0.65f, 0.35f);
                bRt.sizeDelta = new Vector2(64f, 64f);
                Image bImg = badge.GetComponent<Image>();
                bImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
                bImg.color = AccentEmerald;
                CreateLabel(badge.transform, "N", $"+{cnt}", 26, Color.white, _fontBlack);

                // Clean 1-word label below
                GameObject lGo = new GameObject("Name", typeof(RectTransform), typeof(Text));
                lGo.transform.SetParent(item.transform, false);
                RectTransform lRt = lGo.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0f, 0f);
                lRt.anchorMax = new Vector2(1f, 0f);
                lRt.pivot = new Vector2(0.5f, 0f);
                lRt.anchoredPosition = Vector2.zero;
                lRt.sizeDelta = new Vector2(0f, 40f);
                Text lt = lGo.GetComponent<Text>();
                lt.font = _fontBlack;
                lt.text = EconomyCatalog.GetPowerUpShortName(pu);
                lt.fontSize = 26;
                lt.alignment = TextAnchor.MiddleCenter;
                lt.color = TextPrimary;
            }
        }

        private void RenderBadgeVisual(AchievementBadgeDefinition badge)
        {
            Color rCol = AchievementBadgeCatalog.GetRarityColor(badge.Rarity);
            _titleText.text = "BADGE!";
            _titleText.color = rCol;
            _glowBg.color = new Color(rCol.r, rCol.g, rCol.b, 0.52f);
            _ctaBg.color = AccentAmber;
            _ctaText.text = "NICE!";

            Sprite bIc = (_sprites != null && _sprites.iconBadge != null) ? _sprites.iconBadge : (_sprites != null ? _sprites.iconTrophy : null);
            CreateBubble(_visualBodyRoot, "BadgeOrb", 174f, rCol, bIc, 88f, new Vector2(0f, 52f));

            GameObject nameGo = new GameObject("BadgeName", typeof(RectTransform), typeof(Text));
            nameGo.transform.SetParent(_visualBodyRoot, false);
            RectTransform nRt = nameGo.GetComponent<RectTransform>();
            nRt.anchorMin = new Vector2(0.5f, 0.5f);
            nRt.anchorMax = new Vector2(0.5f, 0.5f);
            nRt.anchoredPosition = new Vector2(0f, -72f);
            nRt.sizeDelta = new Vector2(600f, 58f);
            Text nt = nameGo.GetComponent<Text>();
            nt.font = _fontBlack;
            nt.text = badge.Name.ToUpperInvariant();
            nt.fontSize = 36;
            nt.alignment = TextAnchor.MiddleCenter;
            nt.horizontalOverflow = HorizontalWrapMode.Overflow;
            nt.verticalOverflow = VerticalWrapMode.Overflow;
            nt.color = TextPrimary;

            // Compact +Coins pill underneath
            GameObject coinPill = new GameObject("CoinPill", typeof(RectTransform), typeof(Image));
            coinPill.transform.SetParent(_visualBodyRoot, false);
            RectTransform cpRt = coinPill.GetComponent<RectTransform>();
            cpRt.anchorMin = new Vector2(0.5f, 0.5f);
            cpRt.anchorMax = new Vector2(0.5f, 0.5f);
            cpRt.anchoredPosition = new Vector2(0f, -134f);
            cpRt.sizeDelta = new Vector2(180f, 48f);
            Image cpBg = coinPill.GetComponent<Image>();
            SetSliced(cpBg, _sprites != null ? _sprites.uiPill : null);
            cpBg.color = new Color(0.14f, 0.19f, 0.30f, 1f);
            CreateLabel(coinPill.transform, "C", $"+{badge.CoinReward} COINS", 22, AccentAmber, _fontBlack);
        }

        private GameObject CreateBubble(Transform parent, string name, float size, Color tint, Sprite icon, float iconSize, Vector2 pos)
        {
            GameObject orb = new GameObject(name, typeof(RectTransform), typeof(Image));
            orb.transform.SetParent(parent, false);
            RectTransform rt = orb.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            Image img = orb.GetComponent<Image>();
            img.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            img.color = tint;
            img.preserveAspect = true;

            if (icon != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(orb.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(iconSize, iconSize);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = icon;
                ii.color = Color.white;
                ii.preserveAspect = true;
            }

            return orb;
        }

        private void Update()
        {
            if (!_isShowing || _cardRt == null) return;
            float dt = Time.unscaledDeltaTime;

            if (_popT < 1f)
            {
                _popT = Mathf.Min(1f, _popT + dt * 6.5f);
                float overshoot = Mathf.Sin(_popT * Mathf.PI) * (1f - _popT) * 0.14f;
                float s = Mathf.Lerp(0.82f, 1f, 1f - Mathf.Pow(1f - _popT, 3f)) + overshoot;
                _cardRt.localScale = Vector3.one * s;
            }

            if (_glowBg != null)
            {
                _glowSpin += dt * 3.5f;
                float pulse = 1.0f + Mathf.Sin(_glowSpin) * 0.08f;
                _glowBg.transform.localScale = Vector3.one * pulse;
            }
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
    }
}
