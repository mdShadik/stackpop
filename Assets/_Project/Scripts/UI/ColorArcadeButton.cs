using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Tactile 3D arcade push-button matching the StackPop concept mockup.
    /// Fires immediately on PointerDown for zero-latency mobile arcade responsiveness!
    /// </summary>
    public class ColorArcadeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public DiscColor discColor;
        public Image haloImage;
        public Image baseRimImage;
        public Image capImage;
        public Text symbolLabel;

        private RectTransform _capRect;
        private Vector2 _capRestPos;
        private bool _isPressed;
        private bool _isSelected;
        private bool _isHinted;
        private float _hintPulseTime;
        private float _punchScale;

        public event Action<DiscColor> OnPressed;

        public void Setup(DiscColor color, Color capColor, Color glowColor, SpriteLibrary sprites, Font font)
        {
            discColor = color;

            RectTransform rt = GetComponent<RectTransform>();
            if (rt == null) rt = gameObject.AddComponent<RectTransform>();

            // Compact active glow halo behind button
            GameObject haloGo = new GameObject("Halo", typeof(RectTransform), typeof(Image));
            haloGo.transform.SetParent(transform, false);
            RectTransform haloRt = haloGo.GetComponent<RectTransform>();
            haloRt.anchorMin = Vector2.zero;
            haloRt.anchorMax = Vector2.one;
            haloRt.offsetMin = new Vector2(-14f, -14f);
            haloRt.offsetMax = new Vector2(14f, 14f);
            haloImage = haloGo.GetComponent<Image>();
            haloImage.sprite = sprites != null ? sprites.softGlow : null;
            haloImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0.82f);
            haloImage.raycastTarget = false;
            haloImage.enabled = false;

            // Tight sleek dark-glass outer ring (no bloated socket!)
            GameObject baseGo = new GameObject("BaseRim", typeof(RectTransform), typeof(Image));
            baseGo.transform.SetParent(transform, false);
            RectTransform baseRt = baseGo.GetComponent<RectTransform>();
            baseRt.anchorMin = Vector2.zero;
            baseRt.anchorMax = Vector2.one;
            baseRt.offsetMin = Vector2.zero;
            baseRt.offsetMax = Vector2.zero;
            baseRimImage = baseGo.GetComponent<Image>();
            baseRimImage.sprite = sprites != null ? sprites.circle : null;
            baseRimImage.color = new Color(0.10f, 0.14f, 0.24f, 0.92f);
            baseRimImage.preserveAspect = true;
            baseRimImage.raycastTarget = true;

            // Glossy Candy-Crush 3D Bubble Cap filling the ring tightly
            GameObject capGo = new GameObject("Cap", typeof(RectTransform), typeof(Image));
            capGo.transform.SetParent(transform, false);
            _capRect = capGo.GetComponent<RectTransform>();
            _capRect.anchorMin = Vector2.zero;
            _capRect.anchorMax = Vector2.one;
            _capRect.offsetMin = new Vector2(5f, 7f);
            _capRect.offsetMax = new Vector2(-5f, -3f);
            _capRestPos = _capRect.anchoredPosition;
            capImage = capGo.GetComponent<Image>();
            capImage.sprite = (sprites != null && sprites.bubbleOrb != null) ? sprites.bubbleOrb : (sprites != null ? sprites.arcadeBtnCap : null);
            capImage.color = capColor;
            capImage.preserveAspect = true;
            capImage.raycastTarget = false;

            // Optional colorblind symbol label
            GameObject symGo = new GameObject("Symbol", typeof(RectTransform), typeof(Text));
            symGo.transform.SetParent(capGo.transform, false);
            RectTransform symRt = symGo.GetComponent<RectTransform>();
            symRt.anchorMin = Vector2.zero;
            symRt.anchorMax = Vector2.one;
            symRt.offsetMin = new Vector2(0f, 10f);
            symRt.offsetMax = Vector2.zero;
            symbolLabel = symGo.GetComponent<Text>();
            symbolLabel.font = font;
            symbolLabel.text = DiscColorUtility.GetSymbol(color);
            symbolLabel.fontSize = 44;
            symbolLabel.fontStyle = FontStyle.Bold;
            symbolLabel.alignment = TextAnchor.MiddleCenter;
            symbolLabel.color = new Color(1f, 1f, 1f, 0.92f);
            symbolLabel.raycastTarget = false;
            Outline outline = symGo.AddComponent<Outline>();
            outline.effectColor = new Color(0.12f, 0.14f, 0.2f, 0.85f);
            outline.effectDistance = new Vector2(2f, -2f);

            RefreshColorblindSymbol();
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            UpdateHaloVisibility();
        }

        public void SetOnboardingHint(bool hinted)
        {
            _isHinted = hinted;
            UpdateHaloVisibility();
        }

        private void UpdateHaloVisibility()
        {
            if (haloImage != null)
                haloImage.enabled = _isSelected || _isHinted;
        }

        public void RefreshColorblindSymbol()
        {
            if (symbolLabel != null)
                symbolLabel.enabled = SaveManager.ColorblindSymbols;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            _punchScale = 0.12f;
            OnPressed?.Invoke(discColor);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPressed = false;
        }

        private void Update()
        {
            if (_capRect == null) return;

            float dt = Time.unscaledDeltaTime;
            _punchScale = Mathf.MoveTowards(_punchScale, 0f, dt * 1.4f);

            Vector2 targetPos = _capRestPos + (_isPressed ? new Vector2(0f, -6f) : (_isSelected ? new Vector2(0f, 3f) : Vector2.zero));
            _capRect.anchoredPosition = Vector2.Lerp(_capRect.anchoredPosition, targetPos, 1f - Mathf.Exp(-24f * dt));

            float baseScale = _isSelected ? 1.06f : 0.96f;
            float hintBoost = 0f;
            if (_isHinted)
            {
                _hintPulseTime += dt * 7f;
                hintBoost = (0.5f + 0.5f * Mathf.Sin(_hintPulseTime)) * 0.09f;
            }
            float s = baseScale - (_isPressed ? 0.07f : 0f) + _punchScale + hintBoost;
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * s, 1f - Mathf.Exp(-22f * dt));
        }
    }
}
