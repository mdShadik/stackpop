using System.Collections.Generic;
using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Tracks active enemy towers, maintains auto-lock on the closest threat,
    /// and supports instant manual lock override when tapping any tower on screen.
    /// </summary>
    public class TargetingSystem : MonoBehaviour
    {
        private readonly List<ColorTower> _activeTowers = new List<ColorTower>(16);
        private ColorTower _manualLockedTower;
        private ColorTower _currentTarget;
        private SpriteRenderer _reticleRenderer;
        private float _reticlePulse;
        private float _lockPunchTimer;

        public IReadOnlyList<ColorTower> ActiveTowers => _activeTowers;
        public ColorTower CurrentTarget => _currentTarget;
        public bool HasManualLock => _manualLockedTower != null && _manualLockedTower.IsAlive;

        public void Setup(Sprite reticleSprite)
        {
            if (_reticleRenderer == null)
            {
                GameObject go = new GameObject("TargetReticle");
                go.transform.SetParent(transform, false);
                _reticleRenderer = go.AddComponent<SpriteRenderer>();
                _reticleRenderer.sprite = reticleSprite;
                _reticleRenderer.sortingOrder = -500;
                _reticleRenderer.gameObject.SetActive(false);
            }
        }

        public void RegisterTower(ColorTower tower)
        {
            if (tower != null && !_activeTowers.Contains(tower))
                _activeTowers.Add(tower);
        }

        public void UnregisterTower(ColorTower tower)
        {
            _activeTowers.Remove(tower);
            if (_manualLockedTower == tower) _manualLockedTower = null;
            if (_currentTarget == tower) _currentTarget = null;
        }

        public void ClearAll()
        {
            _activeTowers.Clear();
            _manualLockedTower = null;
            _currentTarget = null;
            if (_reticleRenderer != null)
                _reticleRenderer.gameObject.SetActive(false);
        }

        public ColorTower TrySelectTowerAtWorldPoint(Vector2 worldPoint)
        {
            ColorTower best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < _activeTowers.Count; i++)
            {
                ColorTower t = _activeTowers[i];
                if (t == null || !t.IsAlive) continue;

                if (t.ContainsScreenTouchPoint(worldPoint, extraRadius: 0.44f))
                {
                    float d = Vector2.Distance(worldPoint, t.transform.position);
                    if (d < bestDist)
                    {
                        bestDist = d;
                        best = t;
                    }
                }
            }

            if (best != null)
            {
                _manualLockedTower = best;
                _currentTarget = best;
                _lockPunchTimer = 1f;
            }

            return best;
        }

        public ColorTower ResolveCurrentTarget()
        {
            if (_manualLockedTower != null && _manualLockedTower.IsAlive)
            {
                _currentTarget = _manualLockedTower;
                return _currentTarget;
            }

            _manualLockedTower = null;
            ColorTower closest = null;
            float minDistance = float.MaxValue;

            for (int i = 0; i < _activeTowers.Count; i++)
            {
                ColorTower t = _activeTowers[i];
                if (t == null || !t.IsAlive) continue;

                float d = t.DistanceToCenter();
                if (d < minDistance)
                {
                    minDistance = d;
                    closest = t;
                }
            }

            _currentTarget = closest;
            return _currentTarget;
        }

        public float GetClosestTowerDistance()
        {
            float minDist = float.MaxValue;
            for (int i = 0; i < _activeTowers.Count; i++)
            {
                ColorTower t = _activeTowers[i];
                if (t == null || !t.IsAlive) continue;
                float d = t.DistanceToCenter();
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        public void TickVisual(Color activeTint, float dt)
        {
            ResolveCurrentTarget();

            if (_reticleRenderer == null) return;

            if (_currentTarget == null || !_currentTarget.IsAlive)
            {
                _reticleRenderer.gameObject.SetActive(false);
                return;
            }

            _reticleRenderer.gameObject.SetActive(true);
            _reticlePulse += dt * (HasManualLock ? 8.5f : 5.5f);
            if (_lockPunchTimer > 0f)
                _lockPunchTimer = Mathf.Max(0f, _lockPunchTimer - dt * 6.5f);

            float lockBoost = _lockPunchTimer * 0.34f;
            float baseScale = HasManualLock ? 1.18f : 1.10f;
            float scale = baseScale + Mathf.Sin(_reticlePulse) * 0.06f + lockBoost;

            _reticleRenderer.transform.position = _currentTarget.transform.position + new Vector3(0f, -0.04f, 0f);
            _reticleRenderer.transform.localScale = new Vector3(scale, scale, 1f);
            // Bright crisp golden-white flash right on manual target lock, then vivid reticle ring
            Color col = HasManualLock
                ? Color.Lerp(activeTint, Color.white, 0.35f + _lockPunchTimer * 0.55f)
                : activeTint;
            _reticleRenderer.color = new Color(col.r, col.g, col.b, HasManualLock ? 0.96f : 0.82f);
            _reticleRenderer.sortingOrder = _currentTarget.GetBaseSortingOrder() - 3;
        }
    }
}
