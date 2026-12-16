using System;
using UnityEngine;

namespace StackPop
{
    public class Projectile : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private TrailRenderer _trail;
        private ColorTower _targetTower;
        private DiscColor _color;
        private float _speed;
        private Vector3 _lastTargetPos;
        private Action<Projectile> _onDespawn;
        private bool _active;
        private bool _isRainbow;

        public DiscColor Color => _color;

        public void EnsureComponents(Sprite orbSprite)
        {
            if (_renderer == null)
            {
                _renderer = GetComponent<SpriteRenderer>();
                if (_renderer == null)
                    _renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (orbSprite != null)
                _renderer.sprite = orbSprite;

            _renderer.sortingOrder = 5000;

            if (_trail == null)
            {
                _trail = GetComponent<TrailRenderer>();
                if (_trail == null)
                    _trail = gameObject.AddComponent<TrailRenderer>();

                _trail.time = 0.09f;
                _trail.startWidth = 0.24f;
                _trail.endWidth = 0.02f;
                _trail.sortingOrder = 4999;
                _trail.material = new Material(Shader.Find("Sprites/Default"));
                _trail.numCapVertices = 4;
            }
        }

        public void Launch(
            Vector3 startPos,
            ColorTower targetTower,
            DiscColor color,
            Color visualTint,
            float speed,
            Action<Projectile> onDespawn,
            bool isRainbow = false)
        {
            transform.position = startPos;
            transform.localScale = Vector3.one * (isRainbow ? 1.05f : 0.85f);
            _targetTower = targetTower;
            _color = color;
            _isRainbow = isRainbow;
            _speed = speed;
            _onDespawn = onDespawn;
            _lastTargetPos = targetTower != null ? targetTower.GetTopDiscWorldPosition() : startPos + Vector3.up * 5f;
            _active = true;

            if (_renderer != null)
                _renderer.color = visualTint;

            if (_trail != null)
            {
                _trail.Clear();
                Gradient g = new Gradient();
                g.SetKeys(
                    new[] { new GradientColorKey(visualTint, 0f), new GradientColorKey(UnityEngine.Color.white, 1f) },
                    new[] { new GradientAlphaKey(0.75f, 0f), new GradientAlphaKey(0f, 1f) });
                _trail.colorGradient = g;
            }
        }

        private void Update()
        {
            if (!_active) return;

            if (_targetTower != null && _targetTower.IsAlive)
            {
                _lastTargetPos = _targetTower.GetTopDiscWorldPosition();
            }

            Vector3 current = transform.position;
            Vector3 delta = _lastTargetPos - current;
            float dist = delta.magnitude;
            float step = _speed * Time.deltaTime;

            if (_isRainbow && _renderer != null)
            {
                _renderer.color = UnityEngine.Color.HSVToRGB((Time.time * 2.4f) % 1f, 0.85f, 1f);
            }

            if (dist <= step + 0.15f)
            {
                _active = false;
                if (_targetTower != null && _targetTower.IsAlive)
                {
                    Vector2 dir = dist > 0.001f ? (Vector2)(delta / dist) : Vector2.up;
                    _targetTower.ReceiveShot(_color, dir, _isRainbow);
                }
                _onDespawn?.Invoke(this);
                return;
            }

            transform.position = current + (delta / dist) * step;
        }
    }
}
