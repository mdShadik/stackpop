using System;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Sleek QA/Emulator overlay powering:
    /// 1) Google Play Billing Test Checkout Sheet (previewing UPI / GPay / Card 1-Tap flow)
    /// 2) AdMob Test Rewarded & Interstitial Ad Player (with countdown & skip-early protection)
    /// Automatically bypassed when live Unity IAP & Google Mobile Ads SDKs handle native UI.
    /// </summary>
    public class MonetizationOverlayController : MonoBehaviour
    {
        private SpriteLibrary _sprites;
        private Font _fontBlack;
        private Font _fontBold;
        private Action _onClickSfx;

        // Test Play Checkout Sheet
        private GameObject _checkoutRoot;
        private RectTransform _checkoutSheetRt;
        private Text _coTitle;
        private Text _coSub;
        private Text _coSku;
        private Text _coPrice;
        private Image _coOrbBg;
        private Image _coOrbIcon;
        private Action _onCheckoutConfirm;
        private Action _onCheckoutCancel;

        // Test AdMob Ad Player
        private GameObject _adRoot;
        private Text _adTypeBadge;
        private Text _adRewardTitle;
        private Text _adUnitText;
        private Text _adTimerText;
        private RectTransform _adProgFillRt;
        private Image _adProgFillImg;
        private Button _adActionBtn;
        private Image _adActionBg;
        private Text _adActionLabel;
        private bool _adActive;
        private bool _adIsRewarded;
        private float _adDuration;
        private float _adElapsed;
        private Action<bool> _onAdFinished;

        private static readonly Color TextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color TextMuted = new Color(0.62f, 0.68f, 0.80f, 1f);
        private static readonly Color AccentEmerald = new Color(0.06f, 0.76f, 0.54f, 1f);
        private static readonly Color AccentSky = new Color(0.22f, 0.74f, 0.97f, 1f);
        private static readonly Color AccentAmber = new Color(0.98f, 0.75f, 0.14f, 1f);
        private static readonly Color AccentCoral = new Color(1.00f, 0.28f, 0.42f, 1f);

        public void Build(Transform safeRoot, SpriteLibrary sprites, Font fontBlack, Font fontBold, Action onClickSfx)
        {
            _sprites = sprites;
            _fontBlack = fontBlack;
            _fontBold = fontBold;
            _onClickSfx = onClickSfx;

            BuildPlayCheckoutSheet(safeRoot);
            BuildTestAdPlayer(safeRoot);
        }

        private void BuildPlayCheckoutSheet(Transform safeRoot)
        {
            _checkoutRoot = new GameObject("PlayBillingTestCheckout", typeof(RectTransform), typeof(Image));
            _checkoutRoot.transform.SetParent(safeRoot, false);
            StretchFull(_checkoutRoot.GetComponent<RectTransform>());
            _checkoutRoot.GetComponent<Image>().color = new Color(0.01f, 0.02f, 0.05f, 0.84f);

            GameObject card = new GameObject("CheckoutCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_checkoutRoot.transform, false);
            _checkoutSheetRt = card.GetComponent<RectTransform>();
            _checkoutSheetRt.anchorMin = new Vector2(0.5f, 0.5f);
            _checkoutSheetRt.anchorMax = new Vector2(0.5f, 0.5f);
            _checkoutSheetRt.sizeDelta = new Vector2(820f, 760f);
            SetSliced(card.GetComponent<Image>(), _sprites != null ? _sprites.glassCardDark : null);

            // Top Google Play Badge Pill
            GameObject gBadge = new GameObject("PlayBadge", typeof(RectTransform), typeof(Image));
            gBadge.transform.SetParent(card.transform, false);
            RectTransform gbRt = gBadge.GetComponent<RectTransform>();
            gbRt.anchorMin = new Vector2(0.5f, 1f);
            gbRt.anchorMax = new Vector2(0.5f, 1f);
            gbRt.anchoredPosition = new Vector2(0f, -58f);
            gbRt.sizeDelta = new Vector2(460f, 52f);
            Image gbImg = gBadge.GetComponent<Image>();
            SetSliced(gbImg, _sprites != null ? _sprites.uiPill : null);
            gbImg.color = new Color(0.08f, 0.45f, 0.34f, 1f);
            CreateLabel(gBadge.transform, "Lbl", "GOOGLE PLAY  •  TEST BILLING", 22, Color.white, _fontBlack);

            // Glossy Product Orb
            GameObject orb = new GameObject("ProdOrb", typeof(RectTransform), typeof(Image));
            orb.transform.SetParent(card.transform, false);
            RectTransform oRt = orb.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0.5f, 1f);
            oRt.anchorMax = new Vector2(0.5f, 1f);
            oRt.anchoredPosition = new Vector2(0f, -172f);
            oRt.sizeDelta = new Vector2(138f, 138f);
            _coOrbBg = orb.GetComponent<Image>();
            _coOrbBg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            _coOrbBg.color = AccentAmber;

            GameObject oIc = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            oIc.transform.SetParent(orb.transform, false);
            oIc.GetComponent<RectTransform>().sizeDelta = new Vector2(68f, 68f);
            _coOrbIcon = oIc.GetComponent<Image>();
            _coOrbIcon.sprite = _sprites != null ? _sprites.iconCoin : null;
            _coOrbIcon.color = Color.white;
            _coOrbIcon.preserveAspect = true;

            _coTitle = CreateAnchoredText(card.transform, "Title", "4,000 Coins", 46, TextPrimary, new Vector2(0f, -284f), _fontBlack);
            _coSub = CreateAnchoredText(card.transform, "Sub", "Coin Chest  •  Most Popular", 26, AccentSky, new Vector2(0f, -340f), _fontBold);
            _coSku = CreateAnchoredText(card.transform, "Sku", "SKU: com.shaanoo.stackpop.coins_4000", 20, TextMuted, new Vector2(0f, -384f), _fontBold);

            // Payment method preview pill (UPI / GPay / Cards)
            GameObject payRow = new GameObject("PayMethodRow", typeof(RectTransform), typeof(Image));
            payRow.transform.SetParent(card.transform, false);
            RectTransform prRt = payRow.GetComponent<RectTransform>();
            prRt.anchorMin = new Vector2(0.5f, 1f);
            prRt.anchorMax = new Vector2(0.5f, 1f);
            prRt.anchoredPosition = new Vector2(0f, -458f);
            prRt.sizeDelta = new Vector2(680f, 76f);
            SetSliced(payRow.GetComponent<Image>(), _sprites != null ? _sprites.glassRowDark : null);
            CreateLabel(payRow.transform, "PayLbl", "UPI  •  GPay  •  Cards   (Test Card Approved)", 24, TextPrimary, _fontBold);

            // 1-Tap Buy Bubble CTA
            GameObject buyBtn = new GameObject("BuyBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            buyBtn.transform.SetParent(card.transform, false);
            RectTransform bRt = buyBtn.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 0f);
            bRt.anchorMax = new Vector2(0.5f, 0f);
            bRt.pivot = new Vector2(0.5f, 0f);
            bRt.anchoredPosition = new Vector2(0f, 134f);
            bRt.sizeDelta = new Vector2(620f, 114f);
            Image bImg = buyBtn.GetComponent<Image>();
            SetSliced(bImg, _sprites != null ? _sprites.uiPill3D : null);
            bImg.color = AccentEmerald;
            _coPrice = CreateLabel(buyBtn.transform, "BuyLbl", "1-TAP BUY  •  ₹299", 36, Color.white, _fontBlack);
            _coPrice.rectTransform.offsetMin = new Vector2(0f, 6f);
            buyBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                _checkoutRoot.SetActive(false);
                Action cb = _onCheckoutConfirm;
                _onCheckoutConfirm = null;
                _onCheckoutCancel = null;
                cb?.Invoke();
            });

            // Cancel button
            GameObject cancelBtn = new GameObject("CancelBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            cancelBtn.transform.SetParent(card.transform, false);
            RectTransform cRt = cancelBtn.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0f);
            cRt.anchorMax = new Vector2(0.5f, 0f);
            cRt.pivot = new Vector2(0.5f, 0f);
            cRt.anchoredPosition = new Vector2(0f, 36f);
            cRt.sizeDelta = new Vector2(300f, 74f);
            SetSliced(cancelBtn.GetComponent<Image>(), _sprites != null ? _sprites.glassPillDark : null);
            CreateLabel(cancelBtn.transform, "Lbl", "CANCEL", 26, TextMuted, _fontBlack);
            cancelBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                _onClickSfx?.Invoke();
                _checkoutRoot.SetActive(false);
                Action cb = _onCheckoutCancel;
                _onCheckoutConfirm = null;
                _onCheckoutCancel = null;
                cb?.Invoke();
            });

            _checkoutRoot.SetActive(false);
        }

        private void BuildTestAdPlayer(Transform safeRoot)
        {
            _adRoot = new GameObject("AdMobTestAdOverlay", typeof(RectTransform), typeof(Image));
            _adRoot.transform.SetParent(safeRoot, false);
            StretchFull(_adRoot.GetComponent<RectTransform>());
            _adRoot.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.11f, 0.98f);

            GameObject card = new GameObject("AdCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_adRoot.transform, false);
            RectTransform cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(840f, 820f);
            SetSliced(card.GetComponent<Image>(), _sprites != null ? _sprites.glassCardDark : null);

            // Top AdMob Test Badge
            GameObject badge = new GameObject("AdBadge", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(card.transform, false);
            RectTransform bRt = badge.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 1f);
            bRt.anchorMax = new Vector2(0.5f, 1f);
            bRt.anchoredPosition = new Vector2(0f, -64f);
            bRt.sizeDelta = new Vector2(460f, 54f);
            Image bImg = badge.GetComponent<Image>();
            SetSliced(bImg, _sprites != null ? _sprites.uiPill : null);
            bImg.color = AccentSky;
            _adTypeBadge = CreateLabel(badge.transform, "Lbl", "GOOGLE ADMOB  •  TEST AD", 23, Color.white, _fontBlack);

            // Video Orb
            GameObject orb = new GameObject("VideoOrb", typeof(RectTransform), typeof(Image));
            orb.transform.SetParent(card.transform, false);
            RectTransform oRt = orb.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0.5f, 1f);
            oRt.anchorMax = new Vector2(0.5f, 1f);
            oRt.anchoredPosition = new Vector2(0f, -206f);
            oRt.sizeDelta = new Vector2(168f, 168f);
            Image oImg = orb.GetComponent<Image>();
            oImg.sprite = (_sprites != null && _sprites.bubbleOrb != null) ? _sprites.bubbleOrb : (_sprites != null ? _sprites.circle : null);
            oImg.color = AccentSky;

            Sprite vidSp = (_sprites != null && _sprites.iconVideoAd != null) ? _sprites.iconVideoAd : (_sprites != null ? _sprites.iconPlay : null);
            if (vidSp != null)
            {
                GameObject ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(orb.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(84f, 84f);
                Image ii = ic.GetComponent<Image>();
                ii.sprite = vidSp;
                ii.color = Color.white;
                ii.preserveAspect = true;
            }

            _adRewardTitle = CreateAnchoredText(card.transform, "RewardTitle", "+150 FREE COINS", 48, AccentAmber, new Vector2(0f, -352f), _fontBlack);
            _adTimerText = CreateAnchoredText(card.transform, "Timer", "Reward unlocks in 3s...", 30, TextPrimary, new Vector2(0f, -424f), _fontBold);
            _adUnitText = CreateAnchoredText(card.transform, "UnitId", "Test Unit: ca-app-pub-3940256099942544/...", 19, TextMuted, new Vector2(0f, -474f), _fontBold);

            // Smooth Countdown Progress Bar
            GameObject barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(card.transform, false);
            RectTransform bbRt = barBg.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 1f);
            bbRt.anchorMax = new Vector2(0.5f, 1f);
            bbRt.anchoredPosition = new Vector2(0f, -540f);
            bbRt.sizeDelta = new Vector2(660f, 36f);
            Image bbImg = barBg.GetComponent<Image>();
            SetSliced(bbImg, _sprites != null ? _sprites.uiPill : null);
            bbImg.color = new Color(0.06f, 0.09f, 0.18f, 1f);

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(barBg.transform, false);
            _adProgFillRt = fill.GetComponent<RectTransform>();
            _adProgFillRt.anchorMin = Vector2.zero;
            _adProgFillRt.anchorMax = new Vector2(0f, 1f);
            _adProgFillRt.offsetMin = Vector2.zero;
            _adProgFillRt.offsetMax = Vector2.zero;
            _adProgFillImg = fill.GetComponent<Image>();
            SetSliced(_adProgFillImg, _sprites != null ? _sprites.uiPill : null);
            _adProgFillImg.color = AccentEmerald;

            // Claim / Skip Action Button
            GameObject actGo = new GameObject("AdActionBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            actGo.transform.SetParent(card.transform, false);
            RectTransform aRt = actGo.GetComponent<RectTransform>();
            aRt.anchorMin = new Vector2(0.5f, 0f);
            aRt.anchorMax = new Vector2(0.5f, 0f);
            aRt.pivot = new Vector2(0.5f, 0f);
            aRt.anchoredPosition = new Vector2(0f, 54f);
            aRt.sizeDelta = new Vector2(580f, 114f);
            _adActionBg = actGo.GetComponent<Image>();
            SetSliced(_adActionBg, _sprites != null ? _sprites.uiPill3D : null);
            _adActionBg.color = AccentCoral;
            _adActionLabel = CreateLabel(actGo.transform, "Lbl", "SKIP (NO REWARD)", 32, Color.white, _fontBlack);
            _adActionLabel.rectTransform.offsetMin = new Vector2(0f, 6f);
            _adActionBtn = actGo.GetComponent<Button>();
            _adActionBtn.onClick.AddListener(HandleAdActionClicked);

            _adRoot.SetActive(false);
        }

        public void ShowTestPlayCheckout(IapProductSpec spec, string displayPrice, Action onConfirm, Action onCancel)
        {
            _onCheckoutConfirm = onConfirm;
            _onCheckoutCancel = onCancel;
            if (_coTitle != null) _coTitle.text = spec.Title;
            if (_coSub != null) _coSub.text = spec.Subtitle;
            if (_coSku != null) _coSku.text = $"SKU: {spec.ProductId}";
            if (_coPrice != null) _coPrice.text = $"1-TAP BUY  •  {displayPrice}";
            if (_coOrbBg != null) _coOrbBg.color = spec.AccentColor;
            if (_coOrbIcon != null && _sprites != null)
            {
                _coOrbIcon.sprite = spec.Kind == IapProductKind.RemoveAds
                    ? (_sprites.iconNoAds ?? _sprites.iconShield)
                    : (spec.Kind == IapProductKind.StarterPack ? (_sprites.iconTrophy ?? _sprites.iconCoin) : _sprites.iconCoin);
            }

            _checkoutRoot.transform.SetAsLastSibling();
            _checkoutRoot.SetActive(true);
        }

        public void ShowTestAd(bool isRewarded, string rewardLabel, float durationSeconds, string adUnitId, Action<bool> onFinished)
        {
            _adIsRewarded = isRewarded;
            _adDuration = Mathf.Max(1.5f, durationSeconds);
            _adElapsed = 0f;
            _adActive = true;
            _onAdFinished = onFinished;

            if (_adTypeBadge != null)
                _adTypeBadge.text = isRewarded ? "ADMOB REWARDED  •  TEST AD" : "ADMOB INTERSTITIAL  •  TEST AD";
            if (_adRewardTitle != null)
                _adRewardTitle.text = rewardLabel;
            if (_adUnitText != null)
                _adUnitText.text = $"Unit: {adUnitId}";
            if (_adProgFillRt != null)
                _adProgFillRt.anchorMax = new Vector2(0f, 1f);
            if (_adProgFillImg != null)
                _adProgFillImg.enabled = false;

            RefreshAdProgressUi();
            _adRoot.transform.SetAsLastSibling();
            _adRoot.SetActive(true);
        }

        private void Update()
        {
            if (!_adActive) return;
            _adElapsed += Time.unscaledDeltaTime;
            RefreshAdProgressUi();
        }

        private void RefreshAdProgressUi()
        {
            float pct = Mathf.Clamp01(_adElapsed / Mathf.Max(0.1f, _adDuration));
            if (_adProgFillRt != null)
                _adProgFillRt.anchorMax = new Vector2(pct > 0.02f ? Mathf.Max(0.06f, pct) : 0f, 1f);
            if (_adProgFillImg != null)
                _adProgFillImg.enabled = pct > 0.02f;

            bool complete = _adElapsed >= _adDuration;
            int secsLeft = Mathf.CeilToInt(Mathf.Max(0f, _adDuration - _adElapsed));

            if (complete)
            {
                if (_adTimerText != null)
                    _adTimerText.text = _adIsRewarded ? "REWARD UNLOCKED!" : "AD COMPLETE";
                if (_adActionBg != null) _adActionBg.color = AccentEmerald;
                if (_adActionLabel != null) _adActionLabel.text = _adIsRewarded ? "CLAIM REWARD" : "CONTINUE";
            }
            else
            {
                if (_adTimerText != null)
                    _adTimerText.text = _adIsRewarded ? $"Reward unlocks in {secsLeft}s..." : $"Closes in {secsLeft}s...";
                if (_adActionBg != null) _adActionBg.color = new Color(0.24f, 0.29f, 0.42f, 1f);
                if (_adActionLabel != null) _adActionLabel.text = _adIsRewarded ? "SKIP (NO REWARD)" : $"WAIT ({secsLeft}s)";
            }
        }

        private void HandleAdActionClicked()
        {
            if (!_adActive) return;
            bool complete = _adElapsed >= _adDuration;
            if (!_adIsRewarded && !complete) return; // Brief interstitial wait

            _onClickSfx?.Invoke();
            _adActive = false;
            _adRoot.SetActive(false);

            Action<bool> cb = _onAdFinished;
            _onAdFinished = null;
            cb?.Invoke(complete || !_adIsRewarded);
        }

        private Text CreateAnchoredText(Transform parent, string name, string text, int size, Color color, Vector2 pos, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(760f, size + 24f);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private Text CreateLabel(Transform parent, string name, string text, int size, Color color, Font font)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private static void SetSliced(Image img, Sprite sp)
        {
            img.sprite = sp;
            img.type = sp != null && sp.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
