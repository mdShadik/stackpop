using System;
using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Visual popped disc launched in a spinning parabolic arc off the top of a tower.
    /// </summary>
    public class PoppedDisc : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Vector2 _velocity;
        private float _angularVelocity;
        private float _gravity;
        private float _lifetime;
        private float _elapsed;
        private Action<PoppedDisc> _onComplete;
        private bool _active;

        public void EnsureComponents()
        {
            if (_renderer == null)
            {
                _renderer = GetComponent<SpriteRenderer>();
                if (_renderer == null)
                    _renderer = gameObject.AddComponent<SpriteRenderer>();
            }
            _renderer.sortingOrder = 5500;
        }

        public void Launch(Vector3 startPos, Sprite sprite, Vector2 impulseDir, Action<PoppedDisc> onComplete)
        {
            EnsureComponents();
            transform.position = startPos;
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one * 1.15f;

            _renderer.sprite = sprite;
            _renderer.color = Color.white;

            float sideSign = Mathf.Abs(impulseDir.x) > 0.1f
                ? Mathf.Sign(impulseDir.x)
                : (UnityEngine.Random.value > 0.5f ? 1f : -1f);

            _velocity = new Vector2(
                sideSign * UnityEngine.Random.Range(2.4f, 4.6f),
                UnityEngine.Random.Range(4.8f, 6.8f));
            _angularVelocity = -sideSign * UnityEngine.Random.Range(260f, 480f);
            _gravity = 19.5f;
            _lifetime = 0.58f;
            _elapsed = 0f;
            _onComplete = onComplete;
            _active = true;
        }

        private void Update()
        {
            if (!_active) return;

            float dt = Time.deltaTime;
            _elapsed += dt;
            if (_elapsed >= _lifetime)
            {
                _active = false;
                _onComplete?.Invoke(this);
                return;
            }

            _velocity.y -= _gravity * dt;
            transform.position += new Vector3(_velocity.x * dt, _velocity.y * dt, 0f);
            transform.Rotate(0f, 0f, _angularVelocity * dt);

            float t = _elapsed / _lifetime;
            // Brief juicy pop scale then shrink/fade near end of arc
            float scale = t < 0.15f
                ? Mathf.Lerp(1.15f, 1.0f, t / 0.15f)
                : Mathf.Lerp(1.0f, 0.72f, (t - 0.15f) / 0.85f);
            transform.localScale = Vector3.one * scale;

            if (t > 0.55f)
            {
                float alpha = Mathf.Clamp01(1f - (t - 0.55f) / 0.45f);
                _renderer.color = new Color(1f, 1f, 1f, alpha);
            }
        }
    }
}
