using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Creates a flowing, 3D-lit studio tabletop background:
    /// dual-scale blueprint grid, radial vignette lighting, subtle etched radar floor ring,
    /// and gently drifting ambient light motes that react to Chill Slow-Mo and high combos.
    /// </summary>
    public class ArenaAtmosphere : MonoBehaviour
    {
        private SpriteRenderer _gridRenderer;
        private SpriteRenderer _vignetteRenderer;
        private SpriteRenderer _outerRadarRing;

        private struct Mote
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Velocity;
            public float BaseAlpha;
            public float BaseScale;
            public float Phase;
        }

        private Mote[] _motes;
        private float _driftTime;
        private Vector3 _gridBasePos;
        private Color _themeMoteBase = new Color(0.38f, 0.65f, 1.00f, 1f);
        private Color _themeVignetteBase = Color.white;
        private Color _currentMoteTint = new Color(0.38f, 0.65f, 1.00f, 1f);

        public void ApplyTheme(ArenaThemeId themeId, Camera cam)
        {
            ArenaThemeSpec spec = ThemeCatalog.GetTheme(themeId);
            if (cam != null) cam.backgroundColor = spec.CameraBg;
            if (_gridRenderer != null) _gridRenderer.color = spec.GridTint;
            if (_outerRadarRing != null) _outerRadarRing.color = spec.RadarTint;
            _themeMoteBase = spec.MoteTint;
            _themeVignetteBase = spec.VignetteTint;
            if (_vignetteRenderer != null) _vignetteRenderer.color = _themeVignetteBase;
        }

        public void Initialize(SpriteLibrary sprites, Vector2 turretCenter)
        {
            if (sprites == null) return;

            // 1. Dual-scale studio blueprint grid (far back at -30000)
            if (_gridRenderer == null)
            {
                GameObject bgGo = new GameObject("ArenaGridBackground");
                bgGo.transform.SetParent(transform, false);
                _gridBasePos = new Vector3(0f, 0f, 2f);
                bgGo.transform.position = _gridBasePos;
                _gridRenderer = bgGo.AddComponent<SpriteRenderer>();
                _gridRenderer.sprite = sprites.arenaGridTile;
                _gridRenderer.drawMode = SpriteDrawMode.Tiled;
                _gridRenderer.size = new Vector2(28f, 40f);
                _gridRenderer.sortingOrder = -30000;
            }

            // 2. Soft radial studio lighting vignette (-29500)
            if (_vignetteRenderer == null && sprites.studioVignette != null)
            {
                GameObject vigGo = new GameObject("StudioVignette");
                vigGo.transform.SetParent(transform, false);
                vigGo.transform.position = new Vector3(0f, 0f, 1.8f);
                vigGo.transform.localScale = new Vector3(3.1f, 4.4f, 1f);
                _vignetteRenderer = vigGo.AddComponent<SpriteRenderer>();
                _vignetteRenderer.sprite = sprites.studioVignette;
                _vignetteRenderer.sortingOrder = -29500;
            }

            // 3. Subtle glowing outer tabletop radar ring (-29000)
            if (_outerRadarRing == null && sprites.dashedRing != null)
            {
                GameObject radarGo = new GameObject("OuterRadarRing");
                radarGo.transform.SetParent(transform, false);
                radarGo.transform.position = new Vector3(turretCenter.x, turretCenter.y, 1.6f);
                radarGo.transform.localScale = Vector3.one * 2.18f;
                _outerRadarRing = radarGo.AddComponent<SpriteRenderer>();
                _outerRadarRing.sprite = sprites.dashedRing;
                _outerRadarRing.color = new Color(0.32f, 0.50f, 0.85f, 0.28f);
                _outerRadarRing.sortingOrder = -29000;
            }

            // 4. Gently drifting neon starlight motes (-28000)
            if (_motes == null && sprites.ambientMote != null)
            {
                const int moteCount = 24;
                _motes = new Mote[moteCount];
                for (int i = 0; i < moteCount; i++)
                {
                    GameObject mGo = new GameObject($"AmbientMote_{i}");
                    mGo.transform.SetParent(transform, false);
                    float x = Random.Range(-4.5f, 4.5f);
                    float y = Random.Range(-7.5f, 7.5f);
                    mGo.transform.position = new Vector3(x, y, 1.4f);

                    SpriteRenderer sr = mGo.AddComponent<SpriteRenderer>();
                    sr.sprite = sprites.ambientMote;
                    sr.sortingOrder = -28000;

                    float sc = Random.Range(0.22f, 0.66f);
                    mGo.transform.localScale = Vector3.one * sc;

                    _motes[i] = new Mote
                    {
                        Transform = mGo.transform,
                        Renderer = sr,
                        Velocity = new Vector2(Random.Range(-0.14f, 0.14f), Random.Range(0.16f, 0.42f)),
                        BaseAlpha = Random.Range(0.22f, 0.55f),
                        BaseScale = sc,
                        Phase = Random.Range(0f, Mathf.PI * 2f)
                    };
                }
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _driftTime += dt;

            // Gentle organic tabletop breathing parallax
            if (_gridRenderer != null)
            {
                float gx = Mathf.Sin(_driftTime * 0.22f) * 0.14f;
                float gy = Mathf.Cos(_driftTime * 0.18f) * 0.14f;
                _gridRenderer.transform.position = _gridBasePos + new Vector3(gx, gy, 0f);
            }

            if (_outerRadarRing != null)
            {
                _outerRadarRing.transform.Rotate(0f, 0f, 3.2f * dt);
            }

            // Shift ambient starlight tint dynamically for Chill Slow-Mo or High Combo!
            Color targetTint = _themeMoteBase;
            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.IsChillActive)
                    targetTint = new Color(0.22f, 0.92f, 1.00f, 1f);
                else if (GameManager.Instance.ScoreSystem != null && GameManager.Instance.ScoreSystem.Combo >= 5)
                    targetTint = new Color(1.00f, 0.78f, 0.22f, 1f);
            }
            _currentMoteTint = Color.Lerp(_currentMoteTint, targetTint, 1f - Mathf.Exp(-3.5f * dt));

            if (_vignetteRenderer != null)
            {
                Color vigTint = (GameManager.Instance != null && GameManager.Instance.IsChillActive)
                    ? new Color(0.65f, 0.95f, 1.0f, 1f)
                    : _themeVignetteBase;
                _vignetteRenderer.color = Color.Lerp(_vignetteRenderer.color, vigTint, 1f - Mathf.Exp(-4f * dt));
            }

            if (_motes == null) return;
            for (int i = 0; i < _motes.Length; i++)
            {
                ref Mote m = ref _motes[i];
                Vector3 pos = m.Transform.position;
                pos.x += (m.Velocity.x + Mathf.Sin(_driftTime * 0.7f + m.Phase) * 0.06f) * dt;
                pos.y += m.Velocity.y * dt;

                if (pos.y > 8.2f) { pos.y = -8.2f; pos.x = Random.Range(-4.5f, 4.5f); }
                if (pos.x > 5.0f) pos.x = -5.0f;
                if (pos.x < -5.0f) pos.x = 5.0f;

                m.Transform.position = pos;
                float pulse = 0.75f + 0.25f * Mathf.Sin(_driftTime * 1.8f + m.Phase);
                m.Transform.localScale = Vector3.one * (m.BaseScale * (0.92f + 0.16f * pulse));
                m.Renderer.color = new Color(_currentMoteTint.r, _currentMoteTint.g, _currentMoteTint.b, m.BaseAlpha * pulse);
            }
        }
    }
}
