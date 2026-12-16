using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StackPop
{
    /// <summary>
    /// Fake-3D sprite-stacked color tower enemy marching toward the central turret.
    /// Uses a per-tower SortingGroup so discs inside a stack NEVER interleave or glitch out of order.
    /// </summary>
    public class ColorTower : MonoBehaviour
    {
        private static int _nextOrderTiebreaker;
        private readonly List<DiscLayerView> _layerViews = new List<DiscLayerView>(12);
        private readonly Stack<DiscLayerView> _pooledLayerViews = new Stack<DiscLayerView>(12);

        private TowerStackModel _model;
        private SpriteLibrary _sprites;
        private GameBalanceConfig _balance;

        private SortingGroup _sortingGroup;
        private int _orderTiebreaker;
        private SpriteRenderer _shadowRenderer;
        private SpriteRenderer _crownRenderer;
        private Transform _stackRoot;
        private Vector2 _targetCenter;
        private float _baseMoveSpeed;
        private float _archetypeScale = 1f;

        // Wobble & knockback physics
        private float _wobbleAngle;
        private float _wobbleVelocity;
        private float _marchPhase;
        private float _squashTimer;
        private float _flashTimer;
        private Color _flashColor = Color.white;
        private Vector2 _knockbackVelocity;
        private float _spawnDropProgress = 1f;
        private float _spawnDropHeight;

        public bool IsAlive { get; private set; }
        public TowerArchetype Archetype { get; private set; } = TowerArchetype.Standard;
        public int Height => _model != null ? _model.Height : 0;
        public int InitialHeight => _model != null ? _model.InitialHeight : 0;
        public float SpeedMultiplier => _model != null ? _model.SpeedMultiplier : 1f;
        public float CurrentMoveSpeed => _baseMoveSpeed * SpeedMultiplier;
        public TowerStackModel Model => _model;

        public event Action<ColorTower, ShotImpactResult, Vector3> OnTowerHit;
        public event Action<ColorTower> OnTowerReachedDangerZone;

        public void Setup(SpriteLibrary sprites, GameBalanceConfig balance)
        {
            _sprites = sprites;
            _balance = balance;

            if (_sortingGroup == null)
            {
                _sortingGroup = GetComponent<SortingGroup>();
                if (_sortingGroup == null)
                    _sortingGroup = gameObject.AddComponent<SortingGroup>();
            }
            _orderTiebreaker = (_nextOrderTiebreaker++ % 10);

            if (_shadowRenderer == null)
            {
                GameObject shadowGo = new GameObject("Shadow");
                shadowGo.transform.SetParent(transform, false);
                shadowGo.transform.localPosition = new Vector3(0.09f, -0.11f, 0f);
                shadowGo.transform.localScale = new Vector3(1.16f, 1.02f, 1f);
                _shadowRenderer = shadowGo.AddComponent<SpriteRenderer>();
                _shadowRenderer.sprite = _sprites != null ? _sprites.shadow : null;
            }

            if (_stackRoot == null)
            {
                GameObject rootGo = new GameObject("StackRoot");
                rootGo.transform.SetParent(transform, false);
                _stackRoot = rootGo.transform;
            }

            if (_crownRenderer == null)
            {
                GameObject crownGo = new GameObject("BossCrown");
                crownGo.transform.SetParent(_stackRoot, false);
                _crownRenderer = crownGo.AddComponent<SpriteRenderer>();
                _crownRenderer.sprite = _sprites != null ? _sprites.bossCrown : null;
                _crownRenderer.enabled = false;
            }

            _model = new TowerStackModel(
                _balance != null ? _balance.maxTowerHeight : 12,
                _balance != null ? _balance.penaltySpeedMultiplier : 1.18f,
                _balance != null ? _balance.maxTowerSpeedMultiplier : 2.2f);
        }

        public void Spawn(Vector3 worldPos, Vector2 targetCenter, IReadOnlyList<DiscColor> layers, float baseMoveSpeed)
        {
            var dataList = new List<DiscLayerData>(layers != null ? layers.Count : 0);
            if (layers != null)
            {
                for (int i = 0; i < layers.Count; i++)
                    dataList.Add(DiscLayerData.Plain(layers[i]));
            }
            Spawn(worldPos, targetCenter, dataList, baseMoveSpeed, TowerArchetype.Standard);
        }

        public void Spawn(
            Vector3 worldPos,
            Vector2 targetCenter,
            IReadOnlyList<DiscLayerData> layers,
            float baseMoveSpeed,
            TowerArchetype archetype)
        {
            transform.position = worldPos;
            _targetCenter = targetCenter;
            _baseMoveSpeed = baseMoveSpeed;
            Archetype = archetype;

            _archetypeScale = archetype switch
            {
                TowerArchetype.Boss => _balance != null ? _balance.bossScale : 1.18f,
                TowerArchetype.Speedster => 0.90f,
                _ => 1f
            };
            transform.localScale = Vector3.one * _archetypeScale;

            if (_crownRenderer != null)
            {
                _crownRenderer.sprite = _sprites != null ? _sprites.bossCrown : null;
                _crownRenderer.enabled = archetype == TowerArchetype.Boss && _crownRenderer.sprite != null;
            }

            _wobbleAngle = 0f;
            _wobbleVelocity = UnityEngine.Random.Range(-1.8f, 1.8f);
            _marchPhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            _squashTimer = 0f;
            _flashTimer = 0f;
            _knockbackVelocity = Vector2.zero;
            // Smooth springy drop-in spawn entrance (skip drop on stationary title showcase towers)
            _spawnDropProgress = baseMoveSpeed > 0.01f ? 0f : 1f;
            _spawnDropHeight = baseMoveSpeed > 0.01f ? 1.35f : 0f;
            IsAlive = true;

            _model.Initialize(layers);
            RebuildVisualLayers(false);
            UpdateSortingAndStackPositions();
        }

        public bool TryPeekTopColor(out DiscColor color)
        {
            if (_model == null)
            {
                color = default;
                return false;
            }
            return _model.TryPeekTop(out color);
        }

        public Vector3 GetTopDiscWorldPosition()
        {
            if (_layerViews.Count > 0)
            {
                return _layerViews[_layerViews.Count - 1].transform.position;
            }
            return transform.position;
        }

        public float DistanceToCenter()
        {
            return Vector2.Distance(transform.position, _targetCenter);
        }

        public bool ContainsScreenTouchPoint(Vector2 worldPoint, float extraRadius = 0.28f)
        {
            if (!IsAlive) return false;
            float hitR = ((_balance != null ? _balance.towerHitRadius : 0.74f) * _archetypeScale) + extraRadius;
            Vector2 basePos = transform.position;
            float step = (_balance != null ? _balance.discVerticalStep : 0.23f) * _archetypeScale;
            float stackHeight = Mathf.Max(0.4f, Height * step);

            float clampedY = Mathf.Clamp(worldPoint.y, basePos.y - 0.15f, basePos.y + stackHeight + 0.4f);
            Vector2 closestPoint = new Vector2(basePos.x, clampedY);
            return Vector2.Distance(worldPoint, closestPoint) <= hitR;
        }

        public void ApplyEmpKnockback(float pushDistance)
        {
            if (!IsAlive) return;
            Vector2 away = ((Vector2)transform.position - _targetCenter);
            if (away.sqrMagnitude < 0.001f) away = Vector2.up;
            away.Normalize();

            _knockbackVelocity = away * (pushDistance * 4.5f);
            _wobbleVelocity += (away.x >= 0f ? 1f : -1f) * 14f;
            _flashColor = new Color(0.55f, 0.88f, 1f, 1f);
            _flashTimer = 0.25f;
        }

        public List<(DiscLayerData data, Vector3 worldPos)> ApplyFeverPop(int maxLayers, out bool collapsed)
        {
            var results = new List<(DiscLayerData, Vector3)>();
            collapsed = false;
            if (!IsAlive || _model == null) return results;

            int count = Mathf.Min(maxLayers, _layerViews.Count);
            var topPositions = new List<Vector3>(count);
            for (int i = 0; i < count; i++)
            {
                topPositions.Add(_layerViews[_layerViews.Count - 1 - i].transform.position);
            }

            List<DiscLayerData> popped = _model.ForcePopTopLayers(maxLayers, out collapsed);
            for (int i = 0; i < popped.Count; i++)
            {
                PopTopVisualLayer();
                Vector3 pos = i < topPositions.Count ? topPositions[i] : transform.position;
                results.Add((popped[i], pos));
            }

            if (collapsed)
            {
                IsAlive = false;
            }
            else
            {
                _wobbleVelocity += UnityEngine.Random.Range(-10f, 10f);
                _squashTimer = 1f;
                _flashColor = new Color(1f, 0.92f, 0.55f, 1f);
                _flashTimer = 0.18f;
                UpdateSortingAndStackPositions();
            }

            return results;
        }

        public ShotImpactResult ReceiveShot(DiscColor shotColor, Vector2 incomingDirection, bool isRainbowWildcard = false)
        {
            if (!IsAlive || _model == null)
            {
                return new ShotImpactResult(ShotImpactOutcome.IgnoredEmpty, shotColor, 0, 1f);
            }

            Vector3 topWorldPos = GetTopDiscWorldPosition();
            ShotImpactResult result = _model.ApplyShot(shotColor, isRainbowWildcard);
            float kickDir = incomingDirection.x >= 0f ? 1f : -1f;

            switch (result.Outcome)
            {
                case ShotImpactOutcome.CrackedArmor:
                    if (_layerViews.Count > 0 && _model.TryPeekTopData(out DiscLayerData topData))
                    {
                        int idx = _layerViews.Count - 1;
                        _layerViews[idx].RefreshModifierVisual(topData, _sprites, idx * 2 + 1);
                    }
                    _wobbleVelocity += kickDir * 5.5f;
                    _squashTimer = 0.85f;
                    _flashColor = new Color(0.85f, 0.94f, 1f, 1f);
                    _flashTimer = 0.12f;
                    break;

                case ShotImpactOutcome.PoppedLayer:
                    PopTopVisualLayer();
                    _wobbleVelocity += kickDir * 7.5f;
                    _squashTimer = 1f;
                    _flashColor = Color.white;
                    _flashTimer = 0.08f;
                    UpdateSortingAndStackPositions();
                    break;

                case ShotImpactOutcome.CollapsedTower:
                    PopTopVisualLayer();
                    IsAlive = false;
                    break;

                case ShotImpactOutcome.WrongColorGrew:
                    RebuildVisualLayers(true);
                    _wobbleVelocity += -kickDir * 11f;
                    _squashTimer = 1f;
                    _flashColor = new Color(1f, 0.38f, 0.38f, 1f);
                    _flashTimer = 0.22f;
                    UpdateSortingAndStackPositions();
                    break;
            }

            OnTowerHit?.Invoke(this, result, topWorldPos);
            return result;
        }

        public void TickMovement(float dt)
        {
            if (!IsAlive) return;

            float globalSlow = GameManager.Instance != null ? GameManager.Instance.GlobalTowerSpeedScale : 1f;
            bool isChilled = GameManager.Instance != null && GameManager.Instance.IsChillActive;

            Vector2 pos = transform.position;

            // Smooth EMP knockback impulse (takes priority over marching inward)
            if (_knockbackVelocity.sqrMagnitude > 0.04f)
            {
                pos += _knockbackVelocity * dt;
                _knockbackVelocity *= Mathf.Exp(-6.5f * dt);
                // Keep within outer screen bounds
                pos.x = Mathf.Clamp(pos.x, -3.55f, 3.55f);
                pos.y = Mathf.Clamp(pos.y, _targetCenter.y - 3.8f, _targetCenter.y + 5.5f);
                transform.position = new Vector3(pos.x, pos.y, 0f);
            }
            else
            {
                Vector2 toCenter = _targetCenter - pos;
                float dist = toCenter.magnitude;

                float dangerRadius = _balance != null ? _balance.dangerRadius : 1.65f;
                if (dist <= dangerRadius)
                {
                    OnTowerReachedDangerZone?.Invoke(this);
                    return;
                }

                Vector2 dir = toCenter / Mathf.Max(0.0001f, dist);
                pos += dir * (CurrentMoveSpeed * globalSlow * dt);
                transform.position = new Vector3(pos.x, pos.y, 0f);
            }

            // Spring-damped top-heavy wobble + organic marching bounce
            float marchFreq = (Archetype == TowerArchetype.Speedster ? 6.8f : 4.2f) * SpeedMultiplier * globalSlow;
            _marchPhase += dt * marchFreq;
            float springK = Archetype == TowerArchetype.Boss ? 36f : 52f;
            float damping = Archetype == TowerArchetype.Boss ? 5.0f : 6.5f;
            float marchDrive = Mathf.Sin(_marchPhase) * (0.28f + Height * 0.048f);
            float accel = -springK * _wobbleAngle - damping * _wobbleVelocity + marchDrive * 12f;
            _wobbleVelocity += accel * dt;
            _wobbleAngle += _wobbleVelocity * dt;
            _wobbleAngle = Mathf.Clamp(_wobbleAngle, -1.75f, 1.75f);

            // Smooth springy drop-in landing animation
            if (_spawnDropProgress < 1f)
            {
                _spawnDropProgress = Mathf.Min(1f, _spawnDropProgress + dt * 3.4f);
                float ease = 1f - Mathf.Pow(1f - _spawnDropProgress, 3f);
                _spawnDropHeight = Mathf.Lerp(1.35f, 0f, ease);
                if (_spawnDropProgress >= 1f)
                {
                    _squashTimer = 0.85f; // Crisp bouncy settle on touchdown!
                }
            }

            if (_squashTimer > 0f)
            {
                _squashTimer = Mathf.Max(0f, _squashTimer - dt * 7f);
                float s = Mathf.Sin(_squashTimer * Mathf.PI) * 0.14f;
                _stackRoot.localScale = new Vector3(1f + s, 1f - s * 0.8f, 1f);
            }
            else
            {
                _stackRoot.localScale = Vector3.one;
            }

            Color baseTint = isChilled ? new Color(0.84f, 0.96f, 1f, 1f) : Color.white;
            Color tint = baseTint;
            if (_flashTimer > 0f)
            {
                _flashTimer = Mathf.Max(0f, _flashTimer - dt);
                tint = Color.Lerp(baseTint, _flashColor, Mathf.Clamp01(_flashTimer * 5f));
            }

            for (int i = 0; i < _layerViews.Count; i++)
            {
                _layerViews[i].TickAnimation(dt);
                _layerViews[i].SetTint(tint);
            }

            UpdateSortingAndStackPositions();
        }

        private void PopTopVisualLayer()
        {
            if (_layerViews.Count == 0) return;
            int last = _layerViews.Count - 1;
            DiscLayerView top = _layerViews[last];
            _layerViews.RemoveAt(last);
            top.gameObject.SetActive(false);
            _pooledLayerViews.Push(top);
        }

        private void RebuildVisualLayers(bool animateNewestTop)
        {
            int targetCount = _model.Height;

            while (_layerViews.Count > targetCount)
            {
                int idx = _layerViews.Count - 1;
                DiscLayerView view = _layerViews[idx];
                _layerViews.RemoveAt(idx);
                view.gameObject.SetActive(false);
                _pooledLayerViews.Push(view);
            }

            while (_layerViews.Count < targetCount)
            {
                DiscLayerView view;
                if (_pooledLayerViews.Count > 0)
                {
                    view = _pooledLayerViews.Pop();
                    view.gameObject.SetActive(true);
                }
                else
                {
                    GameObject discGo = new GameObject($"Disc_{_layerViews.Count}");
                    discGo.transform.SetParent(_stackRoot, false);
                    view = discGo.AddComponent<DiscLayerView>();
                    view.EnsureComponents();
                }
                _layerViews.Add(view);
            }

            for (int i = 0; i < targetCount; i++)
            {
                DiscLayerData data = _model.LayerData[i];
                Sprite sp = _sprites != null ? _sprites.GetDiscSprite(data.Color) : null;
                bool isNewTop = animateNewestTop && i == targetCount - 1;
                _layerViews[i].Configure(data, sp, _sprites, i * 2 + 1, isNewTop);
            }
        }

        public int GetBaseSortingOrder()
        {
            // Safe range (~ -2000 to +4000 for y in [-10, +10]), unique tiebreaker prevents same-Y Z-fighting!
            return 1000 + Mathf.RoundToInt(-transform.position.y * 10f) * 30 + _orderTiebreaker;
        }

        private void UpdateSortingAndStackPositions()
        {
            float step = _balance != null ? _balance.discVerticalStep : 0.23f;
            int baseOrder = GetBaseSortingOrder();

            // Per-tower SortingGroup guarantees lower discs NEVER glitch above upper discs or interleave!
            if (_sortingGroup != null)
                _sortingGroup.sortingOrder = baseOrder;

            if (_shadowRenderer != null)
            {
                _shadowRenderer.sortingOrder = 0;
                float dropShadowFactor = Mathf.Lerp(0.55f, 1f, _spawnDropProgress);
                float shadowScale = (1.08f + Mathf.Min(Height, 10) * 0.028f) * dropShadowFactor;
                _shadowRenderer.transform.localScale = new Vector3(shadowScale, shadowScale * 0.88f, 1f);
                _shadowRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.4f, 1f, _spawnDropProgress));
            }

            int count = _layerViews.Count;
            float topSwayX = 0f;
            float topY = 0f;
            for (int i = 0; i < count; i++)
            {
                float heightFactor = count > 1 ? (float)i / (count - 1) : 0f;
                float swayX = _wobbleAngle * 0.11f * Mathf.Pow(heightFactor, 1.35f) * Mathf.Min(count, 9) * 0.28f;
                float hopY = Mathf.Abs(Mathf.Sin(_marchPhase)) * (Archetype == TowerArchetype.Speedster ? 0.055f : 0.03f);
                float yPos = i * step + hopY + _spawnDropHeight;

                Transform lt = _layerViews[i].transform;
                lt.localPosition = new Vector3(swayX, yPos, 0f);
                lt.localRotation = Quaternion.Euler(0f, 0f, -swayX * 14f);
                // Strictly local ascending order inside SortingGroup: bottom = 1, top = (count-1)*2 + 1
                _layerViews[i].SetSortingOrder(i * 2 + 1);

                topSwayX = swayX;
                topY = yPos;
            }

            if (_crownRenderer != null && _crownRenderer.enabled && count > 0)
            {
                float bob = Mathf.Sin(_marchPhase * 1.6f) * 0.05f;
                _crownRenderer.transform.localPosition = new Vector3(topSwayX, topY + 0.56f + bob, 0f);
                _crownRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, -topSwayX * 18f);
                _crownRenderer.sortingOrder = count * 2 + 3;
            }
        }

        public void ClearAllVisuals()
        {
            IsAlive = false;
            if (_crownRenderer != null) _crownRenderer.enabled = false;

            for (int i = 0; i < _layerViews.Count; i++)
            {
                if (_layerViews[i] != null)
                {
                    _layerViews[i].gameObject.SetActive(false);
                    _pooledLayerViews.Push(_layerViews[i]);
                }
            }
            _layerViews.Clear();
        }
    }
}
