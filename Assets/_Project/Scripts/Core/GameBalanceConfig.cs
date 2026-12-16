using UnityEngine;

namespace StackPop
{
    [CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "StackPop/Game Balance Config")]
    public class GameBalanceConfig : ScriptableObject
    {
        [Header("Arena Layout (Portrait)")]
        public Vector2 turretPosition = new Vector2(0f, 0.55f);
        public float dangerRadius = 1.65f;
        public float spawnRadiusX = 3.65f;
        public float spawnRadiusTop = 5.65f;
        public float spawnRadiusBottom = 3.85f;

        [Header("Turret & Projectiles")]
        public float fireCooldown = 0.085f;
        public float projectileSpeed = 23f;
        public float turretTurnSpeed = 30f;
        public float recoilDistance = 0.14f;
        public float recoilRecoverySpeed = 16f;

        [Header("Tower Stacking & Physics")]
        public float discVerticalStep = 0.23f;
        public int maxTowerHeight = 12;
        public float penaltySpeedMultiplier = 1.18f;
        public float maxTowerSpeedMultiplier = 2.2f;
        public float towerHitRadius = 0.74f;

        [Header("Shields & EMP Knockback")]
        public int maxShields = 3;
        public float empKnockbackDistance = 2.65f;

        [Header("Fever Burst, Bomb & Chill Slow-Mo")]
        public int feverPopsRequired = 14;
        public int feverPopLayersPerTower = 2;
        public int feverWrongColorDrain = 3;
        public float chillSlowFactor = 0.38f;
        public float chillDurationSeconds = 3.6f;
        public float bombBlastRadius = 3.25f;

        [Header("Pop Coins Rewards (Tightened Economy)")]
        public int coinsPerTowerCollapse = 1;
        public int coinsPerBossDefeat = 12;
        public int coinsPerFeverBurst = 4;

        [Header("Special Archetypes")]
        public float bossScale = 1.18f;
        public float bossSpeedFactor = 0.62f;
        public float speedsterSpeedFactor = 1.36f;

        [Header("Scoring & Combo")]
        public int baseLayerPopScore = 100;
        public int towerCollapseBonusPerLayer = 150;
        public int bossBonusScore = 1200;
        public float comboWindowSeconds = 2.6f;
        public int maxComboMultiplier = 25;

        [Header("Juice")]
        public float popShakeIntensity = 0.055f;
        public float collapseShakeIntensity = 0.14f;
        public float penaltyShakeIntensity = 0.11f;
        public float empShakeIntensity = 0.26f;
        public float feverShakeIntensity = 0.22f;
        public float collapseHitStopDuration = 0.028f;
    }
}
