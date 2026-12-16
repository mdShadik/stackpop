using System;
using UnityEngine;
using UnityEngine.UI;

namespace StackPop
{
    /// <summary>
    /// Modern React + Tailwind styled dark glass Settings toggle row:
    /// tinted squircle icon badge + bold title + slate-400 subtitle + true circular sliding switch!
    /// </summary>
    public class SettingsToggleSwitch : MonoBehaviour
    {
        private Image _trackImage;
        private RectTransform _knobRt;
        private bool _isOn;
        private float _animT;
        private Action<bool> _onChanged;

        // Tailwind emerald-500 (ON) & slate-600 (OFF)
        private static readonly Color TrackOnColor = new Color(0.063f, 0.725f, 0.506f, 1f);
        private static readonly Color TrackOffColor = new Color(0.278f, 0.333f, 0.412f, 1f);

        public void Build(
            string title,
            string subtitle,
            Sprite iconSprite,
            Color accentColor,
            bool initialValue,
            SpriteLibrary sprites,
            Font boldFont,
            Font mediumFont,
            Action<bool> onChanged)
        {
            _isOn = initialValue;
            _animT = initialValue ? 1f : 0f;
            _onChanged = onChanged;

            // Tailwind bg-slate-800/85 border-white/10 rounded-2xl
            Image rowBg = gameObject.AddComponent<Image>();
            if (sprites != null && sprites.glassRowDark != null)
            {
                rowBg.sprite = sprites.glassRowDark;
                rowBg.type = Image.Type.Sliced;
                rowBg.color = Color.white;
            }
            else
            {
                rowBg.color = new Color(0.12f, 0.16f, 0.27f, 0.92f);
            }

            Button rowBtn = gameObject.AddComponent<Button>();
            rowBtn.onClick.AddListener(Toggle);

            // Left tinted icon squircle badge (bg-<accent>-500/20)
            GameObject badgeGo = new GameObject("IconBadge", typeof(RectTransform), typeof(Image));
            badgeGo.transform.SetParent(transform, false);
            RectTransform bRt = badgeGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0.5f);
            bRt.anchorMax = new Vector2(0f, 0.5f);
            bRt.pivot = new Vector2(0f, 0.5f);
            bRt.anchoredPosition = new Vector2(24f, 0f);
            bRt.sizeDelta = new Vector2(68f, 68f);
            Image bImg = badgeGo.GetComponent<Image>();
            bImg.sprite = sprites != null ? sprites.glassIconBox : null;
            bImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.22f);
            bImg.raycastTarget = false;

            if (iconSprite != null)
            {
                GameObject icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(badgeGo.transform, false);
                RectTransform iRt = icGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.sizeDelta = new Vector2(38f, 38f);
                Image iImg = icGo.GetComponent<Image>();
                iImg.sprite = iconSprite;
                iImg.color = accentColor;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }

            // Title text (text-slate-100 font-bold)
            GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(transform, false);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0.5f);
            tRt.anchorMax = new Vector2(0.72f, 1f);
            tRt.offsetMin = new Vector2(110f, -2f);
            tRt.offsetMax = new Vector2(0f, -12f);
            Text tTxt = titleGo.GetComponent<Text>();
            tTxt.font = boldFont;
            tTxt.text = title;
            tTxt.fontSize = 31;
            tTxt.alignment = TextAnchor.LowerLeft;
            tTxt.color = new Color(0.95f, 0.97f, 1.0f, 1f);
            tTxt.raycastTarget = false;

            // Subtitle text (text-slate-400 font-medium)
            GameObject subGo = new GameObject("Subtitle", typeof(RectTransform), typeof(Text));
            subGo.transform.SetParent(transform, false);
            RectTransform sRt = subGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0f);
            sRt.anchorMax = new Vector2(0.72f, 0.5f);
            sRt.offsetMin = new Vector2(110f, 12f);
            sRt.offsetMax = new Vector2(0f, 2f);
            Text sTxt = subGo.GetComponent<Text>();
            sTxt.font = mediumFont;
            sTxt.text = subtitle;
            sTxt.fontSize = 22;
            sTxt.alignment = TextAnchor.UpperLeft;
            sTxt.color = new Color(0.58f, 0.64f, 0.75f, 1f);
            sTxt.raycastTarget = false;

            // Track pill on right (118 x 62)
            GameObject trackGo = new GameObject("Track", typeof(RectTransform), typeof(Image));
            trackGo.transform.SetParent(transform, false);
            RectTransform trackRt = trackGo.GetComponent<RectTransform>();
            trackRt.anchorMin = new Vector2(1f, 0.5f);
            trackRt.anchorMax = new Vector2(1f, 0.5f);
            trackRt.pivot = new Vector2(1f, 0.5f);
            trackRt.anchoredPosition = new Vector2(-24f, 0f);
            trackRt.sizeDelta = new Vector2(116f, 62f);
            _trackImage = trackGo.GetComponent<Image>();
            if (sprites != null && sprites.uiPill != null)
            {
                _trackImage.sprite = sprites.uiPill;
                _trackImage.type = Image.Type.Sliced;
            }
            _trackImage.color = _isOn ? TrackOnColor : TrackOffColor;
            _trackImage.raycastTarget = false;

            // TRUE PERFECT CIRCULAR white sliding thumb knob (50 x 50 Circle.png!)
            GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
            knobGo.transform.SetParent(trackGo.transform, false);
            _knobRt = knobGo.GetComponent<RectTransform>();
            _knobRt.anchorMin = new Vector2(0.5f, 0.5f);
            _knobRt.anchorMax = new Vector2(0.5f, 0.5f);
            _knobRt.sizeDelta = new Vector2(50f, 50f);
            Image knobImg = knobGo.GetComponent<Image>();
            knobImg.sprite = sprites != null ? sprites.circle : null;
            knobImg.preserveAspect = true;
            knobImg.color = Color.white;
            knobImg.raycastTarget = false;
            Shadow sh = knobGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0.02f, 0.04f, 0.10f, 0.42f);
            sh.effectDistance = new Vector2(0f, -3f);

            ApplyVisualImmediate();
        }

        public void SetValueSilently(bool value)
        {
            _isOn = value;
            _animT = value ? 1f : 0f;
            ApplyVisualImmediate();
        }

        private void Toggle()
        {
            _isOn = !_isOn;
            _onChanged?.Invoke(_isOn);
        }

        private void ApplyVisualImmediate()
        {
            if (_trackImage != null)
                _trackImage.color = Color.Lerp(TrackOffColor, TrackOnColor, _animT);
            if (_knobRt != null)
                _knobRt.anchoredPosition = new Vector2(Mathf.Lerp(-27f, 27f, _animT), 0f);
        }

        private void Update()
        {
            float target = _isOn ? 1f : 0f;
            if (Mathf.Abs(_animT - target) > 0.002f)
            {
                _animT = Mathf.Lerp(_animT, target, 1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
                ApplyVisualImmediate();
            }
        }
    }
}
