using System;
using System.Collections.Generic;

namespace StackPop
{
    public enum ShotImpactOutcome
    {
        PoppedLayer,
        CrackedArmor,
        CollapsedTower,
        WrongColorGrew,
        IgnoredEmpty
    }

    public readonly struct ShotImpactResult
    {
        public readonly ShotImpactOutcome Outcome;
        public readonly DiscColor AffectedColor;
        public readonly int RemainingHeight;
        public readonly float NewSpeedMultiplier;
        public readonly bool TriggeredChill;
        public readonly bool TriggeredBomb;

        public ShotImpactResult(
            ShotImpactOutcome outcome,
            DiscColor affectedColor,
            int remainingHeight,
            float newSpeedMultiplier,
            bool triggeredChill = false,
            bool triggeredBomb = false)
        {
            Outcome = outcome;
            AffectedColor = affectedColor;
            RemainingHeight = remainingHeight;
            NewSpeedMultiplier = newSpeedMultiplier;
            TriggeredChill = triggeredChill;
            TriggeredBomb = triggeredBomb;
        }
    }

    /// <summary>
    /// Pure C# model representing a vertical stack of colored discs on a tower.
    /// Supports Plain, Armored (2-hit), Chill (slow-mo), and Bomb (chain blast) disc layers.
    /// Bottom layer is index 0; top exposed layer is index Count - 1.
    /// </summary>
    public sealed class TowerStackModel
    {
        private readonly List<DiscLayerData> _layers = new List<DiscLayerData>(12);
        private readonly int _maxHeight;
        private readonly float _penaltySpeedFactor;
        private readonly float _maxSpeedMultiplier;

        public IReadOnlyList<DiscLayerData> LayerData => _layers;
        public int Height => _layers.Count;
        public int InitialHeight { get; private set; }
        public float SpeedMultiplier { get; private set; } = 1f;
        public bool IsEmpty => _layers.Count == 0;

        public TowerStackModel(int maxHeight = 12, float penaltySpeedFactor = 1.18f, float maxSpeedMultiplier = 2.2f)
        {
            _maxHeight = Math.Max(1, maxHeight);
            _penaltySpeedFactor = Math.Max(1f, penaltySpeedFactor);
            _maxSpeedMultiplier = Math.Max(1f, maxSpeedMultiplier);
        }

        public void Initialize(IReadOnlyList<DiscColor> initialColors)
        {
            _layers.Clear();
            if (initialColors != null)
            {
                int count = Math.Min(initialColors.Count, _maxHeight);
                for (int i = 0; i < count; i++)
                {
                    _layers.Add(DiscLayerData.Plain(initialColors[i]));
                }
            }

            InitialHeight = _layers.Count;
            SpeedMultiplier = 1f;
        }

        public void Initialize(IReadOnlyList<DiscLayerData> initialLayers)
        {
            _layers.Clear();
            if (initialLayers != null)
            {
                int count = Math.Min(initialLayers.Count, _maxHeight);
                for (int i = 0; i < count; i++)
                {
                    _layers.Add(initialLayers[i]);
                }
            }

            InitialHeight = _layers.Count;
            SpeedMultiplier = 1f;
        }

        public bool TryPeekTop(out DiscColor topColor)
        {
            if (_layers.Count == 0)
            {
                topColor = default;
                return false;
            }

            topColor = _layers[_layers.Count - 1].Color;
            return true;
        }

        public bool TryPeekTopData(out DiscLayerData topData)
        {
            if (_layers.Count == 0)
            {
                topData = default;
                return false;
            }

            topData = _layers[_layers.Count - 1];
            return true;
        }

        public ShotImpactResult ApplyShot(DiscColor shotColor, bool isRainbowWildcard = false)
        {
            if (_layers.Count == 0)
            {
                return new ShotImpactResult(ShotImpactOutcome.IgnoredEmpty, shotColor, 0, SpeedMultiplier);
            }

            int topIndex = _layers.Count - 1;
            DiscLayerData top = _layers[topIndex];

            if (isRainbowWildcard || top.Color == shotColor)
            {
                if (top.IsArmored)
                {
                    top.ArmorHitsRemaining--;
                    _layers[topIndex] = top;
                    return new ShotImpactResult(ShotImpactOutcome.CrackedArmor, top.Color, _layers.Count, SpeedMultiplier);
                }

                bool chill = top.IsChill;
                bool bomb = top.IsBomb;
                _layers.RemoveAt(topIndex);
                ShotImpactOutcome outcome = _layers.Count == 0
                    ? ShotImpactOutcome.CollapsedTower
                    : ShotImpactOutcome.PoppedLayer;

                return new ShotImpactResult(outcome, top.Color, _layers.Count, SpeedMultiplier, chill, bomb);
            }

            if (_layers.Count < _maxHeight)
            {
                _layers.Add(DiscLayerData.Plain(shotColor));
            }

            SpeedMultiplier = Math.Min(_maxSpeedMultiplier, SpeedMultiplier * _penaltySpeedFactor);
            return new ShotImpactResult(ShotImpactOutcome.WrongColorGrew, shotColor, _layers.Count, SpeedMultiplier);
        }

        public List<DiscLayerData> ForcePopTopLayers(int maxCount, out bool collapsed)
        {
            var popped = new List<DiscLayerData>(Math.Max(1, maxCount));
            int toPop = Math.Min(Math.Max(0, maxCount), _layers.Count);

            for (int i = 0; i < toPop; i++)
            {
                int topIdx = _layers.Count - 1;
                popped.Add(_layers[topIdx]);
                _layers.RemoveAt(topIdx);
            }

            collapsed = _layers.Count == 0 && popped.Count > 0;
            return popped;
        }
    }
}
