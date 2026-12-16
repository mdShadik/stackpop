using UnityEngine;

namespace StackPop
{
    public class DiscLayerView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private SpriteRenderer modifierOverlayRenderer;

        private Vector3 _baseScale = Vector3.one;
        private float _popInTimer;
        private bool _animatingPopIn;

        public DiscColor Color { get; private set; }
        public DiscLayerData LayerData { get; private set; }

        public void EnsureComponents()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (modifierOverlayRenderer == null)
            {
                Transform existing = transform.Find("ModifierOverlay");
                if (existing != null)
                {
                    modifierOverlayRenderer = existing.GetComponent<SpriteRenderer>();
                }
                else
                {
                    GameObject ov = new GameObject("ModifierOverlay");
                    ov.transform.SetParent(transform, false);
                    modifierOverlayRenderer = ov.AddComponent<SpriteRenderer>();
                }
            }
        }

        public void Configure(
            DiscLayerData data,
            Sprite baseSprite,
            SpriteLibrary sprites,
            int sortingOrder,
            bool animateGrow = false)
        {
            EnsureComponents();
            LayerData = data;
            Color = data.Color;
            spriteRenderer.sprite = baseSprite;
            spriteRenderer.color = UnityEngine.Color.white;
            spriteRenderer.sortingOrder = sortingOrder;
            _baseScale = Vector3.one;

            ApplyModifierVisual(data, sprites, sortingOrder + 1);

            if (animateGrow)
            {
                _animatingPopIn = true;
                _popInTimer = 0f;
                transform.localScale = new Vector3(1.38f, 0.55f, 1f);
            }
            else
            {
                _animatingPopIn = false;
                transform.localScale = _baseScale;
            }
        }

        public void RefreshModifierVisual(DiscLayerData data, SpriteLibrary sprites, int sortingOrder)
        {
            LayerData = data;
            ApplyModifierVisual(data, sprites, sortingOrder + 1);
            // Quick hit punch when cracking armor
            _animatingPopIn = true;
            _popInTimer = 0.25f;
        }

        private void ApplyModifierVisual(DiscLayerData data, SpriteLibrary sprites, int overlayOrder)
        {
            if (modifierOverlayRenderer == null) return;

            Sprite overlaySprite = null;
            if (sprites != null)
            {
                if (data.IsArmored)
                    overlaySprite = sprites.armorOverlay;
                else if (data.IsCrackedArmor)
                    overlaySprite = sprites.armorCrackOverlay;
                else if (data.IsChill)
                    overlaySprite = sprites.iceOverlay;
                else if (data.IsBomb)
                    overlaySprite = sprites.bombOverlay;
            }

            if (overlaySprite != null)
            {
                modifierOverlayRenderer.enabled = true;
                modifierOverlayRenderer.sprite = overlaySprite;
                modifierOverlayRenderer.color = UnityEngine.Color.white;
                modifierOverlayRenderer.sortingOrder = overlayOrder;
            }
            else
            {
                modifierOverlayRenderer.enabled = false;
            }
        }

        public void SetSortingOrder(int order)
        {
            if (spriteRenderer != null)
                spriteRenderer.sortingOrder = order;
            if (modifierOverlayRenderer != null)
                modifierOverlayRenderer.sortingOrder = order + 1;
        }

        public void SetTint(Color tint)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = tint;
        }

        public void TickAnimation(float dt)
        {
            if (!_animatingPopIn) return;

            _popInTimer += dt * 9f;
            if (_popInTimer >= 1f)
            {
                _animatingPopIn = false;
                transform.localScale = _baseScale;
                return;
            }

            float t = _popInTimer;
            float overshoot = Mathf.Sin(t * Mathf.PI) * (1f - t) * 0.25f;
            float sx = Mathf.Lerp(1.38f, 1f, t) - overshoot;
            float sy = Mathf.Lerp(0.55f, 1f, t) + overshoot;
            transform.localScale = new Vector3(sx, sy, 1f);
        }
    }
}
