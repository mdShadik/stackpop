using UnityEngine;

namespace StackPop
{
    [CreateAssetMenu(fileName = "DifficultyConfig", menuName = "StackPop/Difficulty Config")]
    public class DifficultyConfig : ScriptableObject
    {
        [Header("Wave Progression")]
        public int towersPerWaveBase = 4;
        public int towersPerWaveIncrement = 2;
        public int greenUnlockWave = 3;
        public int bossWaveInterval = 3;

        [Header("Gentle Start & Capped Spawn Cadence")]
        public float baseSpawnInterval = 3.40f;
        public float minSpawnInterval = 1.25f;
        public float spawnIntervalDecayPerWave = 0.22f;
        public int maxSimultaneousTowersBase = 2;
        public int maxSimultaneousTowersCap = 6;

        [Header("Smoothly Capped Tower Speed (Plateaus around Wave 10)")]
        public float baseMoveSpeed = 0.34f;
        public float speedIncreasePerWave = 0.055f;
        public float maxBaseMoveSpeed = 0.86f;

        [Header("Tower Height Progression")]
        public int baseMinHeight = 2;
        public int baseMaxHeight = 3;
        public int bossMinHeight = 8;
        public int bossMaxHeight = 10;

        [Header("Special Archetype & Modifier Unlocks")]
        public int chillUnlockWave = 2;
        public int bombUnlockWave = 3;
        public int armorUnlockWave = 4;
        public int speedsterUnlockWave = 5;

        [Range(0f, 1f)]
        public float adjacentSameColorChance = 0.20f;

        public int GetActiveColorCount(int wave)
        {
            return wave >= greenUnlockWave ? 4 : 3;
        }

        public bool IsBossWave(int wave)
        {
            return wave >= bossWaveInterval && bossWaveInterval > 0 && wave % bossWaveInterval == 0;
        }

        public int GetTowersRequiredForWave(int wave)
        {
            int w = Mathf.Max(1, wave);
            return Mathf.Min(18, towersPerWaveBase + (w - 1) * towersPerWaveIncrement);
        }

        public float GetSpawnInterval(int wave)
        {
            int w = Mathf.Max(1, wave);
            return Mathf.Max(minSpawnInterval, baseSpawnInterval - (w - 1) * spawnIntervalDecayPerWave);
        }

        public int GetMaxSimultaneousTowers(int wave)
        {
            int w = Mathf.Max(1, wave);
            // Wave 1: 2 | Wave 2: 3 | Wave 3-4: 4 | Wave 5-6: 5 | Wave 7+: capped at 6
            int count = w == 1 ? maxSimultaneousTowersBase : maxSimultaneousTowersBase + 1 + (w - 2) / 2;
            return Mathf.Min(maxSimultaneousTowersCap, count);
        }

        public float GetTowerMoveSpeed(int wave)
        {
            int w = Mathf.Max(1, wave);
            // Smooth linear ramp that hard-caps at maxBaseMoveSpeed (~Wave 10+)
            return Mathf.Min(maxBaseMoveSpeed, baseMoveSpeed + (w - 1) * speedIncreasePerWave);
        }

        public void GetTowerHeightRange(int wave, out int minHeight, out int maxHeight)
        {
            int w = Mathf.Max(1, wave);
            minHeight = Mathf.Min(4, baseMinHeight + (w - 1) / 3);
            maxHeight = Mathf.Min(7, baseMaxHeight + (w - 1) / 2);
            if (maxHeight < minHeight) maxHeight = minHeight;
        }

        public float GetArmoredLayerChance(int wave)
        {
            if (wave < armorUnlockWave) return 0f;
            return Mathf.Min(0.32f, 0.14f + (wave - armorUnlockWave) * 0.03f);
        }

        public float GetChillLayerChance(int wave)
        {
            if (wave < chillUnlockWave) return 0f;
            return 0.10f;
        }

        public float GetBombLayerChance(int wave)
        {
            if (wave < bombUnlockWave) return 0f;
            return 0.11f;
        }

        public float GetSpeedsterChance(int wave)
        {
            if (wave < speedsterUnlockWave) return 0f;
            return Mathf.Min(0.28f, 0.16f + (wave - speedsterUnlockWave) * 0.025f);
        }
    }
}
