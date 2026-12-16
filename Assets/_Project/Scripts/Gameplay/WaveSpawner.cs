using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackPop
{
    public class WaveSpawner : MonoBehaviour
    {
        public SpriteLibrary spriteLibrary;
        public TargetingSystem targetingSystem;

        private ComponentPool<ColorTower> _towerPool;
        private Transform _towerRoot;
        private readonly List<ColorTower> _spawnedTowers = new List<ColorTower>(16);

        private float _spawnTimer;
        private int _lastSectorIndex = -1;
        private int _lastBossSpawnedWave = -1;

        // Deterministic Levels Mode Queue
        private LevelBlueprint _activeLevelBlueprint;
        private int _levelQueueIndex;

        public event Action<ColorTower, ShotImpactResult, Vector3> OnAnyTowerHit;
        public event Action<ColorTower> OnTowerBreachedTurret;
        public event Action<ColorTower> OnBossSpawned;

        public void Initialize(SpriteLibrary sprites, TargetingSystem targeting)
        {
            spriteLibrary = sprites;
            targetingSystem = targeting;

            if (_towerRoot == null)
            {
                GameObject root = new GameObject("ActiveTowers");
                _towerRoot = root.transform;
            }

            _towerPool = new ComponentPool<ColorTower>(() =>
            {
                GameObject go = new GameObject("ColorTower");
                ColorTower tower = go.AddComponent<ColorTower>();
                tower.Setup(spriteLibrary, GameManager.Instance != null ? GameManager.Instance.balanceConfig : null);
                tower.OnTowerHit += HandleTowerHit;
                tower.OnTowerReachedDangerZone += HandleTowerBreached;
                return tower;
            }, _towerRoot, 10);
        }

        public void StartRunSpawning()
        {
            ClearAllTowers();
            _activeLevelBlueprint = null;
            _levelQueueIndex = 0;
            _lastBossSpawnedWave = -1;

            // Gentle, welcoming Wave 1 start: 1 clean tower at full outer distance!
            SpawnOneTower(distanceScale: 1.0f, forcedArchetype: TowerArchetype.Standard);
            _spawnTimer = 2.6f;
        }

        public void StartLevelSpawning(LevelBlueprint blueprint)
        {
            ClearAllTowers();
            _activeLevelBlueprint = blueprint;
            _levelQueueIndex = 0;
            _lastBossSpawnedWave = -1;

            if (blueprint != null && blueprint.SpawnQueue != null && blueprint.SpawnQueue.Count > 0)
            {
                SpawnNextPlannedLevelTower();
                _spawnTimer = Mathf.Min(2.4f, blueprint.SpawnInterval);
            }
        }

        public void SpawnTitleShowcaseTowers()
        {
            ClearAllTowers();
            GameBalanceConfig balance = GameManager.Instance != null ? GameManager.Instance.balanceConfig : null;
            Vector2 center = balance != null ? balance.turretPosition : new Vector2(0f, 0.55f);

            Vector2[] offsets =
            {
                new Vector2(-2.05f, 2.35f),
                new Vector2(2.05f, 2.15f),
                new Vector2(-1.95f, -1.65f),
                new Vector2(1.95f, -1.45f)
            };

            DiscColor[][] presets =
            {
                new[] { DiscColor.Green, DiscColor.Yellow, DiscColor.Red, DiscColor.Blue },
                new[] { DiscColor.Green, DiscColor.Yellow, DiscColor.Blue, DiscColor.Red },
                new[] { DiscColor.Blue, DiscColor.Yellow, DiscColor.Green },
                new[] { DiscColor.Green, DiscColor.Red, DiscColor.Yellow, DiscColor.Blue }
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                ColorTower tower = _towerPool.Get();
                tower.Spawn(center + offsets[i], center, presets[i], 0f);
                _spawnedTowers.Add(tower);
                targetingSystem?.RegisterTower(tower);
            }
        }

        public void ClearAllTowers()
        {
            for (int i = _spawnedTowers.Count - 1; i >= 0; i--)
            {
                ColorTower t = _spawnedTowers[i];
                if (t != null)
                {
                    t.ClearAllVisuals();
                    targetingSystem?.UnregisterTower(t);
                    _towerPool?.Release(t);
                }
            }
            _spawnedTowers.Clear();
            targetingSystem?.ClearAll();
        }

        public void DestroyTowerAndPushOthersBack(ColorTower breachingTower, float pushDistance)
        {
            if (breachingTower != null)
            {
                ReleaseTower(breachingTower);
            }

            for (int i = 0; i < _spawnedTowers.Count; i++)
            {
                ColorTower t = _spawnedTowers[i];
                if (t != null && t.IsAlive)
                {
                    t.ApplyEmpKnockback(pushDistance);
                }
            }

            // Brief breathing room after a shield EMP save
            _spawnTimer = Mathf.Max(_spawnTimer, 1.4f);
        }

        /// <summary>
        /// Triggers FEVER BURST across all active towers, popping up to layersPerTower off each!
        /// </summary>
        public List<(ColorTower tower, DiscLayerData layer, Vector3 pos, bool collapsed)> ExecuteFeverBurst(int layersPerTower)
        {
            var allPopped = new List<(ColorTower, DiscLayerData, Vector3, bool)>();

            // Snapshot list since towers may collapse and be removed
            var snapshot = new List<ColorTower>(_spawnedTowers);
            for (int i = 0; i < snapshot.Count; i++)
            {
                ColorTower tower = snapshot[i];
                if (tower == null || !tower.IsAlive) continue;

                var popped = tower.ApplyFeverPop(layersPerTower, out bool collapsed);
                for (int j = 0; j < popped.Count; j++)
                {
                    bool isCollapseHit = collapsed && j == popped.Count - 1;
                    allPopped.Add((tower, popped[j].data, popped[j].worldPos, isCollapseHit));
                }

                if (collapsed)
                {
                    ReleaseTower(tower);
                }
            }

            return allPopped;
        }

        /// <summary>
        /// Detonates a Bomb layer's chain blast, popping 1 top layer off every nearby active tower within radius!
        /// </summary>
        public List<(ColorTower tower, DiscLayerData layer, Vector3 pos, bool collapsed)> ExecuteBombChainBlast(
            Vector3 origin, float blastRadius, ColorTower sourceTower)
        {
            var allPopped = new List<(ColorTower, DiscLayerData, Vector3, bool)>();
            var snapshot = new List<ColorTower>(_spawnedTowers);

            for (int i = 0; i < snapshot.Count; i++)
            {
                ColorTower tower = snapshot[i];
                if (tower == null || !tower.IsAlive || tower == sourceTower) continue;
                if (Vector2.Distance(origin, tower.transform.position) > blastRadius) continue;

                var popped = tower.ApplyFeverPop(1, out bool collapsed);
                for (int j = 0; j < popped.Count; j++)
                {
                    bool isCollapseHit = collapsed && j == popped.Count - 1;
                    allPopped.Add((tower, popped[j].data, popped[j].worldPos, isCollapseHit));
                }

                if (collapsed)
                {
                    ReleaseTower(tower);
                }
            }

            return allPopped;
        }

        /// <summary>
        /// Candy-Crush Power-Up #2 (Color Nuke): Instantly pops every top disc matching targetColor across ALL active towers!
        /// </summary>
        public List<(ColorTower tower, DiscLayerData layer, Vector3 pos, bool collapsed)> ExecuteColorNuke(DiscColor targetColor)
        {
            var allPopped = new List<(ColorTower, DiscLayerData, Vector3, bool)>();
            var snapshot = new List<ColorTower>(_spawnedTowers);

            for (int i = 0; i < snapshot.Count; i++)
            {
                ColorTower tower = snapshot[i];
                if (tower == null || !tower.IsAlive) continue;
                if (!tower.TryPeekTopColor(out DiscColor topCol) || topCol != targetColor) continue;

                var popped = tower.ApplyFeverPop(1, out bool collapsed);
                for (int j = 0; j < popped.Count; j++)
                {
                    bool isCollapseHit = collapsed && j == popped.Count - 1;
                    allPopped.Add((tower, popped[j].data, popped[j].worldPos, isCollapseHit));
                }

                if (collapsed) ReleaseTower(tower);
            }

            return allPopped;
        }

        /// <summary>
        /// Candy-Crush Power-Up #3 (Shockwave Blast): Pushes ALL active towers back AND strips 1 top layer off each!
        /// </summary>
        public List<(ColorTower tower, DiscLayerData layer, Vector3 pos, bool collapsed)> ExecuteShockwaveBlast(float pushDistance)
        {
            var allPopped = new List<(ColorTower, DiscLayerData, Vector3, bool)>();
            var snapshot = new List<ColorTower>(_spawnedTowers);

            for (int i = 0; i < snapshot.Count; i++)
            {
                ColorTower tower = snapshot[i];
                if (tower == null || !tower.IsAlive) continue;

                tower.ApplyEmpKnockback(pushDistance);
                var popped = tower.ApplyFeverPop(1, out bool collapsed);
                for (int j = 0; j < popped.Count; j++)
                {
                    bool isCollapseHit = collapsed && j == popped.Count - 1;
                    allPopped.Add((tower, popped[j].data, popped[j].worldPos, isCollapseHit));
                }

                if (collapsed) ReleaseTower(tower);
            }

            return allPopped;
        }

        private void ReleaseTower(ColorTower tower)
        {
            if (tower == null) return;
            _spawnedTowers.Remove(tower);
            targetingSystem?.UnregisterTower(tower);
            tower.ClearAllVisuals();
            _towerPool?.Release(tower);
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;

            GameState state = GameManager.Instance.CurrentState;
            if (state == GameState.Title)
            {
                for (int i = 0; i < _spawnedTowers.Count; i++)
                {
                    if (_spawnedTowers[i] != null && _spawnedTowers[i].IsAlive)
                        _spawnedTowers[i].TickMovement(Time.deltaTime);
                }
                return;
            }

            if (state != GameState.Playing) return;

            float dt = Time.deltaTime;
            for (int i = _spawnedTowers.Count - 1; i >= 0; i--)
            {
                ColorTower tower = _spawnedTowers[i];
                if (tower == null || !tower.IsAlive) continue;
                tower.TickMovement(dt);
            }

            // LEVELS MODE: Pull deterministically from the Auto-Level Builder spawn queue!
            if (GameManager.Instance.ActiveMode == GameMode.Levels && _activeLevelBlueprint != null)
            {
                TickLevelSpawning(dt);
                return;
            }

            // ENDLESS MODE: Infinite escalating wave spawning
            DifficultyConfig diff = GameManager.Instance.difficultyConfig;
            int wave = GameManager.Instance.CurrentWave;
            int maxSim = diff != null ? diff.GetMaxSimultaneousTowers(wave) : 2;

            // Spawn a Giant Wobbler Boss once per boss wave (Wave 3, 6, 9...)
            if (diff != null && diff.IsBossWave(wave) && _lastBossSpawnedWave != wave && _spawnedTowers.Count < maxSim)
            {
                _lastBossSpawnedWave = wave;
                ColorTower boss = SpawnOneTower(1.04f, TowerArchetype.Boss);
                OnBossSpawned?.Invoke(boss);
                _spawnTimer = Mathf.Max(2.2f, diff.GetSpawnInterval(wave));
                return;
            }

            _spawnTimer -= dt;
            if (_spawnTimer <= 0f && _spawnedTowers.Count < maxSim)
            {
                SpawnOneTower(1.0f);
                _spawnTimer = diff != null ? diff.GetSpawnInterval(wave) : 3.2f;
            }
            else if (_spawnedTowers.Count == 0)
            {
                SpawnOneTower(0.96f);
                _spawnTimer = diff != null ? Mathf.Min(1.8f, diff.GetSpawnInterval(wave)) : 1.5f;
            }
        }

        private void TickLevelSpawning(float dt)
        {
            if (_activeLevelBlueprint == null || _activeLevelBlueprint.SpawnQueue == null) return;
            if (_levelQueueIndex >= _activeLevelBlueprint.SpawnQueue.Count) return;

            _spawnTimer -= dt;
            if (_spawnTimer <= 0f && _spawnedTowers.Count < _activeLevelBlueprint.MaxSimultaneousTowers)
            {
                SpawnNextPlannedLevelTower();
                _spawnTimer = _activeLevelBlueprint.SpawnInterval;
            }
            else if (_spawnedTowers.Count == 0)
            {
                SpawnNextPlannedLevelTower();
                _spawnTimer = Mathf.Min(1.25f, _activeLevelBlueprint.SpawnInterval * 0.7f);
            }
        }

        private void SpawnNextPlannedLevelTower()
        {
            if (_activeLevelBlueprint == null || _levelQueueIndex >= _activeLevelBlueprint.SpawnQueue.Count)
                return;

            PlannedTowerSpawn planned = _activeLevelBlueprint.SpawnQueue[_levelQueueIndex++];
            GameBalanceConfig balance = GameManager.Instance != null ? GameManager.Instance.balanceConfig : null;
            Vector2 center = balance != null ? balance.turretPosition : new Vector2(0f, 0.55f);
            float rx = balance != null ? balance.spawnRadiusX : 3.65f;
            float rTop = balance != null ? balance.spawnRadiusTop : 5.65f;
            float rBot = balance != null ? balance.spawnRadiusBottom : 3.85f;

            float angleDeg = planned.SectorIndex * 45f + ((planned.SectorIndex % 2 == 0 ? 1 : -1) * 8f);
            float rad = angleDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float ry = sin >= 0f ? rTop : rBot;

            Vector3 spawnPos = new Vector3(center.x + cos * rx, center.y + sin * ry, 0f);
            float moveSpeed = _activeLevelBlueprint.BaseMoveSpeed * planned.SpeedMultiplier;

            ColorTower tower = _towerPool.Get();
            tower.Spawn(spawnPos, center, planned.Layers, moveSpeed, planned.Archetype);
            _spawnedTowers.Add(tower);
            targetingSystem?.RegisterTower(tower);

            if (planned.Archetype == TowerArchetype.Boss)
            {
                OnBossSpawned?.Invoke(tower);
            }
        }

        public ColorTower SpawnOneTower(float distanceScale = 1f, TowerArchetype? forcedArchetype = null)
        {
            GameBalanceConfig balance = GameManager.Instance != null ? GameManager.Instance.balanceConfig : null;
            DifficultyConfig diff = GameManager.Instance != null ? GameManager.Instance.difficultyConfig : null;
            int wave = GameManager.Instance != null ? GameManager.Instance.CurrentWave : 1;

            Vector2 center = balance != null ? balance.turretPosition : new Vector2(0f, 0.55f);
            float rx = (balance != null ? balance.spawnRadiusX : 3.65f) * distanceScale;
            float rTop = (balance != null ? balance.spawnRadiusTop : 5.65f) * distanceScale;
            float rBot = (balance != null ? balance.spawnRadiusBottom : 3.85f) * distanceScale;

            // Pick a sector around the turret avoiding the previous sector; Boss spawns from upper half for grand entrance
            int sectorCount = 8;
            int sector;
            if (forcedArchetype == TowerArchetype.Boss)
            {
                sector = UnityEngine.Random.Range(1, 4); // Upper arc (45° to 135°)
            }
            else
            {
                sector = UnityEngine.Random.Range(0, sectorCount);
                if (sector == _lastSectorIndex)
                    sector = (sector + UnityEngine.Random.Range(2, sectorCount - 1)) % sectorCount;
            }
            _lastSectorIndex = sector;

            float angleDeg = sector * (360f / sectorCount) + UnityEngine.Random.Range(-15f, 15f);
            float rad = angleDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float ry = sin >= 0f ? rTop : rBot;

            Vector3 spawnPos = new Vector3(center.x + cos * rx, center.y + sin * ry, 0f);

            TowerArchetype archetype = forcedArchetype ?? DetermineArchetype(diff, wave);
            int colorCount = diff != null ? diff.GetActiveColorCount(wave) : 3;
            float moveSpeed = diff != null ? diff.GetTowerMoveSpeed(wave) : 0.34f;
            float adjacentSameChance = diff != null ? diff.adjacentSameColorChance : 0.20f;

            int height;
            if (archetype == TowerArchetype.Boss)
            {
                int bMin = diff != null ? diff.bossMinHeight : 8;
                int bMax = diff != null ? diff.bossMaxHeight : 10;
                height = UnityEngine.Random.Range(bMin, bMax + 1);
                moveSpeed *= balance != null ? balance.bossSpeedFactor : 0.62f;
            }
            else if (archetype == TowerArchetype.Speedster)
            {
                height = UnityEngine.Random.Range(2, 4);
                moveSpeed *= balance != null ? balance.speedsterSpeedFactor : 1.36f;
            }
            else
            {
                int minH = 2, maxH = 3;
                if (diff != null) diff.GetTowerHeightRange(wave, out minH, out maxH);
                height = UnityEngine.Random.Range(minH, maxH + 1);
                moveSpeed *= UnityEngine.Random.Range(0.94f, 1.06f);
            }

            float armorChance = diff != null ? diff.GetArmoredLayerChance(wave) : 0f;
            float chillChance = diff != null ? diff.GetChillLayerChance(wave) : 0f;
            float bombChance = diff != null ? diff.GetBombLayerChance(wave) : 0f;
            if (archetype == TowerArchetype.Speedster) armorChance = 0f;

            List<DiscLayerData> layers = GenerateStackLayers(height, colorCount, adjacentSameChance, armorChance, chillChance, bombChance, archetype == TowerArchetype.Boss);

            ColorTower tower = _towerPool.Get();
            tower.Spawn(spawnPos, center, layers, moveSpeed, archetype);
            _spawnedTowers.Add(tower);
            targetingSystem?.RegisterTower(tower);
            return tower;
        }

        private static TowerArchetype DetermineArchetype(DifficultyConfig diff, int wave)
        {
            if (diff == null) return TowerArchetype.Standard;
            float speedsterChance = diff.GetSpeedsterChance(wave);
            if (speedsterChance > 0f && UnityEngine.Random.value < speedsterChance)
                return TowerArchetype.Speedster;
            return TowerArchetype.Standard;
        }

        public static List<DiscColor> GenerateStackColors(int height, int activeColorCount, float adjacentSameChance = 0.20f)
        {
            int clampedColors = Mathf.Clamp(activeColorCount, 1, DiscColorUtility.TotalColorCount);
            List<DiscColor> result = new List<DiscColor>(height);

            for (int i = 0; i < height; i++)
            {
                DiscColor next = (DiscColor)UnityEngine.Random.Range(0, clampedColors);
                if (i > 0 && clampedColors > 1 && next == result[i - 1] && UnityEngine.Random.value > adjacentSameChance)
                {
                    next = (DiscColor)(((int)next + UnityEngine.Random.Range(1, clampedColors)) % clampedColors);
                }
                result.Add(next);
            }

            return result;
        }

        public static List<DiscLayerData> GenerateStackLayers(
            int height,
            int activeColorCount,
            float adjacentSameChance,
            float armorChance,
            float chillChance,
            float bombChance,
            bool isBoss)
        {
            List<DiscColor> colors = GenerateStackColors(height, activeColorCount, adjacentSameChance);
            var layers = new List<DiscLayerData>(height);
            bool chillPlaced = false;
            bool bombPlaced = false;
            int armorPlaced = 0;
            int maxArmorInTower = isBoss ? 2 : 1;

            for (int i = 0; i < colors.Count; i++)
            {
                DiscColor c = colors[i];
                if (!bombPlaced && bombChance > 0f && i > 0 && UnityEngine.Random.value < bombChance)
                {
                    layers.Add(DiscLayerData.Bomb(c));
                    bombPlaced = true;
                }
                else if (!chillPlaced && chillChance > 0f && i > 0 && UnityEngine.Random.value < chillChance)
                {
                    layers.Add(DiscLayerData.Chill(c));
                    chillPlaced = true;
                }
                else if (armorPlaced < maxArmorInTower && armorChance > 0f && i >= colors.Count / 2 && UnityEngine.Random.value < armorChance)
                {
                    layers.Add(DiscLayerData.Armored(c));
                    armorPlaced++;
                }
                else
                {
                    layers.Add(DiscLayerData.Plain(c));
                }
            }

            // Guarantee boss has at least 1 armored disc on Wave 4+
            if (isBoss && armorChance > 0f && armorPlaced == 0 && layers.Count > 1)
            {
                int topIdx = layers.Count - 1;
                layers[topIdx] = DiscLayerData.Armored(layers[topIdx].Color);
            }

            return layers;
        }

        private void HandleTowerHit(ColorTower tower, ShotImpactResult result, Vector3 topPos)
        {
            OnAnyTowerHit?.Invoke(tower, result, topPos);

            if (result.Outcome == ShotImpactOutcome.CollapsedTower)
            {
                ReleaseTower(tower);
            }
        }

        private void HandleTowerBreached(ColorTower tower)
        {
            OnTowerBreachedTurret?.Invoke(tower);
        }
    }
}
