using System;

namespace StackPop
{
    /// <summary>
    /// Pure C# score & combo calculator for deterministic logic and unit testing.
    /// </summary>
    public sealed class ScoreComboSystem
    {
        private readonly int _baseLayerPopScore;
        private readonly int _collapseBonusPerLayer;
        private readonly float _comboWindowSeconds;
        private readonly int _maxCombo;

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public int LayersPopped { get; private set; }
        public int TowersCollapsed { get; private set; }
        public float ComboTimeRemaining { get; private set; }

        public float ComboTimeNormalized => _comboWindowSeconds > 0f
            ? Math.Clamp(ComboTimeRemaining / _comboWindowSeconds, 0f, 1f)
            : 0f;

        public event Action<int, int> OnScoreChanged;
        public event Action<int> OnComboChanged;

        public ScoreComboSystem(
            int baseLayerPopScore = 100,
            int collapseBonusPerLayer = 150,
            float comboWindowSeconds = 2.4f,
            int maxCombo = 20)
        {
            _baseLayerPopScore = Math.Max(1, baseLayerPopScore);
            _collapseBonusPerLayer = Math.Max(0, collapseBonusPerLayer);
            _comboWindowSeconds = Math.Max(0.1f, comboWindowSeconds);
            _maxCombo = Math.Max(1, maxCombo);
        }

        public void Reset()
        {
            Score = 0;
            Combo = 0;
            MaxCombo = 0;
            LayersPopped = 0;
            TowersCollapsed = 0;
            ComboTimeRemaining = 0f;
            OnScoreChanged?.Invoke(Score, 0);
            OnComboChanged?.Invoke(Combo);
        }

        public void Tick(float deltaTime)
        {
            if (Combo <= 0 || deltaTime <= 0f) return;

            ComboTimeRemaining -= deltaTime;
            if (ComboTimeRemaining <= 0f)
            {
                ComboTimeRemaining = 0f;
                Combo = 0;
                OnComboChanged?.Invoke(Combo);
            }
        }

        public int RegisterLayerPop()
        {
            Combo = Math.Min(_maxCombo, Combo + 1);
            if (Combo > MaxCombo) MaxCombo = Combo;
            ComboTimeRemaining = _comboWindowSeconds;
            LayersPopped++;

            int earned = _baseLayerPopScore * Combo;
            Score += earned;

            OnComboChanged?.Invoke(Combo);
            OnScoreChanged?.Invoke(Score, earned);
            return earned;
        }

        public int RegisterTowerCollapse(int initialHeight)
        {
            TowersCollapsed++;
            int multiplier = Math.Max(1, Combo);
            int earned = _collapseBonusPerLayer * Math.Max(1, initialHeight) * multiplier;
            Score += earned;
            ComboTimeRemaining = _comboWindowSeconds;

            OnScoreChanged?.Invoke(Score, earned);
            return earned;
        }

        public void RegisterWrongColorPenalty()
        {
            if (Combo != 0)
            {
                Combo = 0;
                ComboTimeRemaining = 0f;
                OnComboChanged?.Invoke(Combo);
            }
        }
    }
}
