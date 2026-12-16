using System;
using UnityEngine;

namespace StackPop
{
    public class SimpleTimedSpriteEffect : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Vector2 _velocity;
        private float _drag;
        private float _startScale;
        private float _endScale;
        private float _duration;
        private float _elapsed;
        private Color _baseColor;
        private Action<SimpleTimedSpriteEffect> _onDone;
        private bool _active;

        public void EnsureComponents()
        {
            if (_renderer == null)
            {
                _renderer = GetComponent<SpriteRenderer>();
                if (_renderer == null)
                    _renderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        public void Play(
            Vector3 pos,
            Sprite sprite,
            Color tint,
            Vector2 velocity,
            float drag,
            float startScale,
            float endScale,
            float duration,
            int sortingOrder,
            float angleDeg,
            Action<SimpleTimedSpriteEffect> onDone)
        {
            EnsureComponents();
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
            transform.localScale = Vector3.one * startScale;

            _renderer.sprite = sprite;
            _renderer.color = tint;
            _renderer.sortingOrder = sortingOrder;

            _velocity = velocity;
            _drag = drag;
            _startScale = startScale;
            _endScale = endScale;
            _duration = Mathf.Max(0.05f, duration);
            _elapsed = 0f;
            _baseColor = tint;
            _onDone = onDone;
            _active = true;
        }

        private void Update()
        {
            if (!_active) return;

            float dt = Time.deltaTime;
            _elapsed += dt;
            if (_elapsed >= _duration)
            {
                _active = false;
                _onDone?.Invoke(this);
                return;
            }

            float t = _elapsed / _duration;
            float easeOut = 1f - (1f - t) * (1f - t);

            if (_drag > 0f)
                _velocity *= Mathf.Exp(-_drag * dt);

            transform.position += new Vector3(_velocity.x * dt, _velocity.y * dt, 0f);
            transform.localScale = Vector3.one * Mathf.Lerp(_startScale, _endScale, easeOut);

            Color c = _baseColor;
            c.a = _baseColor.a * (1f - t);
            _renderer.color = c;
        }
    }

    public class FloatingPopupText : MonoBehaviour
    {
        private TextMesh _textMesh;
        private float _elapsed;
        private float _duration;
        private float _riseSpeed;
        private Color _baseColor;
        private Action<FloatingPopupText> _onDone;
        private bool _active;

        public void EnsureComponents()
        {
            if (_textMesh == null)
            {
                _textMesh = GetComponent<TextMesh>();
                if (_textMesh == null)
                    _textMesh = gameObject.AddComponent<TextMesh>();

                _textMesh.alignment = TextAlignment.Center;
                _textMesh.anchor = TextAnchor.MiddleCenter;
                _textMesh.fontSize = 48;
                _textMesh.characterSize = 0.085f;
                _textMesh.fontStyle = FontStyle.Bold;

                MeshRenderer mr = GetComponent<MeshRenderer>();
                if (mr != null) mr.sortingOrder = 6000;
            }
        }

        public void Play(Vector3 pos, string text, Color color, float scale, Action<FloatingPopupText> onDone)
        {
            EnsureComponents();
            transform.position = pos;
            transform.localScale = Vector3.one * scale;
            _textMesh.text = text;
            _textMesh.color = color;
            _baseColor = color;
            _elapsed = 0f;
            _duration = 0.65f;
            _riseSpeed = 1.45f;
            _onDone = onDone;
            _active = true;
        }

        private void Update()
        {
            if (!_active) return;

            float dt = Time.deltaTime;
            _elapsed += dt;
            if (_elapsed >= _duration)
            {
                _active = false;
                _onDone?.Invoke(this);
                return;
            }

            float t = _elapsed / _duration;
            transform.position += Vector3.up * (_riseSpeed * (1f - t * 0.5f) * dt);

            Color c = _baseColor;
            c.a = t < 0.4f ? 1f : Mathf.Clamp01(1f - (t - 0.4f) / 0.6f);
            _textMesh.color = c;
        }
    }

    public class VFXManager : MonoBehaviour
    {
        private SpriteLibrary _sprites;
        private ComponentPool<PoppedDisc> _poppedDiscPool;
        private ComponentPool<SimpleTimedSpriteEffect> _spriteFxPool;
        private ComponentPool<FloatingPopupText> _popupPool;

        public void Initialize(SpriteLibrary sprites)
        {
            _sprites = sprites;

            Transform root = transform;
            _poppedDiscPool = new ComponentPool<PoppedDisc>(() =>
            {
                GameObject go = new GameObject("PoppedDisc");
                PoppedDisc d = go.AddComponent<PoppedDisc>();
                d.EnsureComponents();
                return d;
            }, root, 16);

            _spriteFxPool = new ComponentPool<SimpleTimedSpriteEffect>(() =>
            {
                GameObject go = new GameObject("SpriteVfx");
                SimpleTimedSpriteEffect fx = go.AddComponent<SimpleTimedSpriteEffect>();
                fx.EnsureComponents();
                return fx;
            }, root, 48);

            _popupPool = new ComponentPool<FloatingPopupText>(() =>
            {
                GameObject go = new GameObject("FloatingPopup");
                FloatingPopupText p = go.AddComponent<FloatingPopupText>();
                p.EnsureComponents();
                return p;
            }, root, 16);
        }

        public void PlayLayerPop(Vector3 worldPos, DiscColor color, Color visualTint, Vector2 impactDir, int scoreAwarded)
        {
            if (_sprites == null) return;

            // 1. Launch popped disc spinning in a parabolic arc
            PoppedDisc disc = _poppedDiscPool.Get();
            disc.Launch(worldPos, _sprites.GetDiscSprite(color), impactDir, d => _poppedDiscPool.Release(d));

            // 2. Crisp expanding shockwave ring
            SpawnRing(worldPos, visualTint, 0.35f, 1.55f, 0.24f);

            // 3. Radial paint splash droplets
            SpawnDroplets(worldPos, visualTint, 8, 3.2f, 5.8f, 0.30f);

            // 4. Score popup
            if (scoreAwarded > 0)
            {
                SpawnPopup(worldPos + new Vector3(0f, 0.35f, 0f), $"+{scoreAwarded}", visualTint, 0.92f);
            }
        }

        public void PlayTowerCollapse(Vector3 worldPos, DiscColor lastColor, Color visualTint, Vector2 impactDir, int totalAwarded)
        {
            if (_sprites == null) return;

            PoppedDisc disc = _poppedDiscPool.Get();
            disc.Launch(worldPos, _sprites.GetDiscSprite(lastColor), impactDir, d => _poppedDiscPool.Release(d));

            // Double celebratory shockwave + generous splash burst
            SpawnRing(worldPos, visualTint, 0.45f, 2.35f, 0.32f);
            SpawnRing(worldPos, Color.white, 0.30f, 1.75f, 0.22f);
            SpawnDroplets(worldPos, visualTint, 14, 3.8f, 7.2f, 0.38f);

            SpawnPopup(worldPos + new Vector3(0f, 0.5f, 0f), $"POP! +{totalAwarded}", Color.white, 1.15f);
        }

        public void PlayWrongColorPenalty(Vector3 worldPos)
        {
            Color warn = new Color(1f, 0.22f, 0.22f, 1f);
            SpawnRing(worldPos, warn, 0.3f, 1.4f, 0.22f);
            SpawnPopup(worldPos + new Vector3(0f, 0.45f, 0f), "GROW! +SPD", warn, 1.0f);
        }

        public void PlayArmorCrack(Vector3 worldPos)
        {
            Color steel = new Color(0.75f, 0.85f, 0.96f, 1f);
            SpawnRing(worldPos, steel, 0.3f, 1.35f, 0.20f);
            SpawnDroplets(worldPos, Color.white, 7, 3.0f, 6.0f, 0.26f);
            SpawnPopup(worldPos + new Vector3(0f, 0.42f, 0f), "CRACK!", new Color(0.82f, 0.91f, 1.00f, 1f), 0.95f);
        }

        public void PlayChillTriggered(Vector3 worldPos)
        {
            Color ice = new Color(0.26f, 0.86f, 1.0f, 1f);
            SpawnRing(worldPos, ice, 0.45f, 3.4f, 0.38f);
            SpawnDroplets(worldPos, ice, 12, 3.5f, 7.0f, 0.38f);
            SpawnPopup(worldPos + new Vector3(0f, 0.55f, 0f), "CHILL SLOW!", ice, 1.15f);
        }

        public void PlayEmpShockwave(Vector3 centerPos)
        {
            Color emp = new Color(0.30f, 0.82f, 1.0f, 1f);
            SpawnRing(centerPos, emp, 0.6f, 7.5f, 0.42f);
            SpawnRing(centerPos, Color.white, 0.4f, 5.5f, 0.32f);
            SpawnPopup(centerPos + new Vector3(0f, 1.0f, 0f), "SHIELD BLAST!", emp, 1.25f);
        }

        public void PlayFeverShockwave(Vector3 centerPos)
        {
            Color gold = new Color(1.0f, 0.78f, 0.16f, 1f);
            Color coral = new Color(1.0f, 0.36f, 0.42f, 1f);
            SpawnRing(centerPos, gold, 0.5f, 8.2f, 0.45f);
            SpawnRing(centerPos, coral, 0.35f, 6.2f, 0.36f);
            SpawnDroplets(centerPos, gold, 16, 4.5f, 9.0f, 0.45f);
            SpawnPopup(centerPos + new Vector3(0f, 1.1f, 0f), "FEVER BURST!", gold, 1.32f);
        }

        public void PlayBombChainExplosion(Vector3 centerPos)
        {
            Color fire = new Color(1.0f, 0.46f, 0.10f, 1f);
            Color ember = new Color(1.0f, 0.84f, 0.24f, 1f);
            SpawnRing(centerPos, fire, 0.4f, 5.2f, 0.36f);
            SpawnRing(centerPos, ember, 0.25f, 3.6f, 0.28f);
            SpawnDroplets(centerPos, fire, 14, 4.2f, 8.5f, 0.40f);
            SpawnPopup(centerPos + new Vector3(0f, 0.65f, 0f), "BOOM CHAIN!", ember, 1.24f);
        }

        private void SpawnRing(Vector3 pos, Color tint, float startScale, float endScale, float duration)
        {
            if (_sprites == null || _sprites.popRing == null) return;
            SimpleTimedSpriteEffect ring = _spriteFxPool.Get();
            ring.Play(
                pos,
                _sprites.popRing,
                new Color(tint.r, tint.g, tint.b, 0.92f),
                Vector2.zero,
                0f,
                startScale,
                endScale,
                duration,
                5100,
                0f,
                fx => _spriteFxPool.Release(fx));
        }

        private void SpawnDroplets(Vector3 pos, Color tint, int count, float minSpeed, float maxSpeed, float duration)
        {
            if (_sprites == null || _sprites.splashDroplet == null) return;
            for (int i = 0; i < count; i++)
            {
                float angleDeg = (360f / count) * i + UnityEngine.Random.Range(-15f, 15f);
                float rad = angleDeg * Mathf.Deg2Rad;
                float speed = UnityEngine.Random.Range(minSpeed, maxSpeed);
                Vector2 vel = new Vector2(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed);

                SimpleTimedSpriteEffect drop = _spriteFxPool.Get();
                drop.Play(
                    pos,
                    _sprites.splashDroplet,
                    tint,
                    vel,
                    5.5f,
                    UnityEngine.Random.Range(0.45f, 0.72f),
                    0.12f,
                    duration,
                    5200,
                    angleDeg,
                    fx => _spriteFxPool.Release(fx));
            }
        }

        private void SpawnPopup(Vector3 pos, string text, Color tint, float scale)
        {
            FloatingPopupText popup = _popupPool.Get();
            popup.Play(pos, text, tint, scale, p => _popupPool.Release(p));
        }
    }
}
