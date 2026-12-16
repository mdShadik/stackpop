using System.Collections.Generic;
using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Displays pulsing neon directional edge chevrons pointing toward approaching
    /// Bosses, Speedsters, or any high-threat tower near the perimeter!
    /// </summary>
    public class EdgeWarningIndicator : MonoBehaviour
    {
        private TargetingSystem _targeting;
        private Camera _cam;
        private Sprite _chevronSprite;
        private readonly List<SpriteRenderer> _pool = new List<SpriteRenderer>(6);
        private float _pulseTime;

        public void Initialize(TargetingSystem targeting, Camera cam, Sprite chevronSprite)
        {
            _targeting = targeting;
            _cam = cam;
            _chevronSprite = chevronSprite;
        }

        private void LateUpdate()
        {
            if (_targeting == null || _chevronSprite == null) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            {
                HideAll();
                return;
            }

            if (_cam == null) _cam = Camera.main;
            if (_cam == null) return;

            _pulseTime += Time.deltaTime * 8.5f;
            float pulse = 0.65f + 0.35f * Mathf.Sin(_pulseTime);

            float halfH = _cam.orthographicSize - 0.85f;
            float halfW = (_cam.orthographicSize * _cam.aspect) - 0.55f;
            Vector2 camCenter = _cam.transform.position;

            int used = 0;
            var towers = _targeting.ActiveTowers;
            for (int i = 0; i < towers.Count; i++)
            {
                ColorTower t = towers[i];
                if (t == null || !t.IsAlive) continue;

                Vector2 pos = t.transform.position;
                bool isSpecial = t.Archetype == TowerArchetype.Boss || t.Archetype == TowerArchetype.Speedster;
                bool isNearEdge = Mathf.Abs(pos.x - camCenter.x) > halfW - 0.45f ||
                                  pos.y - camCenter.y > halfH - 0.55f ||
                                  pos.y - camCenter.y < -halfH + 1.8f;

                if (!isSpecial && !isNearEdge) continue;
                if (!isNearEdge && t.DistanceToCenter() < 3.4f) continue;

                SpriteRenderer sr = GetIndicator(used++);
                Vector2 dir = (pos - camCenter).normalized;
                float clampedX = Mathf.Clamp(pos.x, camCenter.x - halfW, camCenter.x + halfW);
                float clampedY = Mathf.Clamp(pos.y, camCenter.y - halfH + 1.9f, camCenter.y + halfH - 0.3f);

                sr.gameObject.SetActive(true);
                sr.transform.position = new Vector3(clampedX, clampedY, 0f);
                float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                sr.transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
                sr.transform.localScale = Vector3.one * (t.Archetype == TowerArchetype.Boss ? 0.88f : 0.68f) * (0.9f + 0.18f * pulse);

                Color col = t.Archetype == TowerArchetype.Boss
                    ? new Color(1.0f, 0.78f, 0.16f, 0.92f * pulse)
                    : (t.Archetype == TowerArchetype.Speedster
                        ? new Color(1.0f, 0.28f, 0.36f, 0.90f * pulse)
                        : new Color(0.38f, 0.76f, 1.0f, 0.72f * pulse));
                sr.color = col;
            }

            for (int i = used; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(false);
        }

        private SpriteRenderer GetIndicator(int index)
        {
            while (_pool.Count <= index)
            {
                GameObject go = new GameObject($"EdgeChevron_{_pool.Count}");
                go.transform.SetParent(transform, false);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = _chevronSprite;
                sr.sortingOrder = 5800;
                _pool.Add(sr);
            }
            return _pool[index];
        }

        private void HideAll()
        {
            for (int i = 0; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(false);
        }
    }
}
