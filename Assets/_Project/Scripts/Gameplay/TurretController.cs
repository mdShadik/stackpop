using System;
using UnityEngine;

namespace StackPop
{
    public class TurretController : MonoBehaviour
    {
        [Header("References")]
        public SpriteLibrary spriteLibrary;
        public TargetingSystem targetingSystem;

        private SpriteRenderer _shadowRenderer;
        private SpriteRenderer _baseRenderer;
        private SpriteRenderer _barrelRenderer;
        private SpriteRenderer _barrelGlowRenderer;
        private SpriteRenderer _muzzleFlashRenderer;
        private SpriteRenderer _shieldAuraRenderer;
        private SpriteRenderer _perimeterRingRenderer;
        private Transform _barrelPivot;
        private Transform _muzzlePoint;
        private LineRenderer _aimLine;

        private ComponentPool<Projectile> _projectilePool;
        private Transform _projectileRoot;

        private DiscColor _activeColor = DiscColor.Red;
        private float _cooldownTimer;
        private float _recoilOffset;
        private float _muzzleFlashTimer;
        private float _idleBreathTime;
        private float _currentAngleDeg = 45f;
        private float _dangerPulseTime;

        public DiscColor ActiveColor => _activeColor;

        public event Action<DiscColor> OnActiveColorChanged;
        public event Action<DiscColor, Vector3> OnShotFired;

        public void Initialize(SpriteLibrary sprites, TargetingSystem targeting, GameBalanceConfig balance)
        {
            spriteLibrary = sprites;
            targetingSystem = targeting;

            Vector2 turretPos = balance != null ? balance.turretPosition : new Vector2(0f, 0.55f);
            transform.position = new Vector3(turretPos.x, turretPos.y, 0f);

            BuildVisuals(balance);
            BuildProjectilePool();
            ApplySkin(SaveManager.SelectedTurretSkin);
            SetActiveColor(DiscColor.Red);
        }

        public void ApplySkin(TurretSkinId skinId)
        {
            TurretSkinSpec spec = ThemeCatalog.GetSkin(skinId);
            if (_baseRenderer != null) _baseRenderer.color = spec.BaseTint;
            if (_barrelRenderer != null) _barrelRenderer.color = spec.BarrelTint;
        }

        private void BuildVisuals(GameBalanceConfig balance)
        {
            int turretSort = 1000 + Mathf.RoundToInt(-transform.position.y * 10f) * 30;

            if (_perimeterRingRenderer == null)
            {
                GameObject ringGo = new GameObject("PerimeterDashedRing");
                ringGo.transform.SetParent(transform, false);
                _perimeterRingRenderer = ringGo.AddComponent<SpriteRenderer>();
                _perimeterRingRenderer.sprite = spriteLibrary != null ? spriteLibrary.dashedRing : null;
                _perimeterRingRenderer.sortingOrder = -5000;
                float dangerR = balance != null ? balance.dangerRadius : 1.65f;
                // DashedRing radius is 0.45 * 512 / 145 ~= 1.59 units at scale 1
                float scale = dangerR / 1.59f;
                ringGo.transform.localScale = new Vector3(scale, scale, 1f);
            }

            if (_shadowRenderer == null)
            {
                GameObject shadowGo = new GameObject("TurretShadow");
                shadowGo.transform.SetParent(transform, false);
                shadowGo.transform.localPosition = new Vector3(0.11f, -0.22f, 0f);
                shadowGo.transform.localScale = new Vector3(1.58f, 1.44f, 1f);
                _shadowRenderer = shadowGo.AddComponent<SpriteRenderer>();
                _shadowRenderer.sprite = spriteLibrary != null ? spriteLibrary.shadow : null;
                _shadowRenderer.sortingOrder = turretSort - 2;
            }

            if (_shieldAuraRenderer == null && spriteLibrary != null && spriteLibrary.softGlow != null)
            {
                GameObject auraGo = new GameObject("TurretShieldAura");
                auraGo.transform.SetParent(transform, false);
                auraGo.transform.localPosition = new Vector3(0f, -0.02f, 0f);
                auraGo.transform.localScale = Vector3.one * 1.15f;
                _shieldAuraRenderer = auraGo.AddComponent<SpriteRenderer>();
                _shieldAuraRenderer.sprite = spriteLibrary.softGlow;
                _shieldAuraRenderer.color = new Color(0.28f, 0.78f, 1.0f, 0.25f);
                _shieldAuraRenderer.sortingOrder = turretSort - 1;
            }

            if (_baseRenderer == null)
            {
                GameObject baseGo = new GameObject("TurretBase");
                baseGo.transform.SetParent(transform, false);
                _baseRenderer = baseGo.AddComponent<SpriteRenderer>();
                _baseRenderer.sprite = spriteLibrary != null ? spriteLibrary.turretBase : null;
                _baseRenderer.sortingOrder = turretSort;
            }

            if (_barrelPivot == null)
            {
                GameObject pivotGo = new GameObject("BarrelPivot");
                pivotGo.transform.SetParent(transform, false);
                pivotGo.transform.localPosition = new Vector3(0f, 0.08f, 0f);
                _barrelPivot = pivotGo.transform;

                GameObject barrelGo = new GameObject("TurretBarrel");
                barrelGo.transform.SetParent(_barrelPivot, false);
                _barrelRenderer = barrelGo.AddComponent<SpriteRenderer>();
                _barrelRenderer.sprite = spriteLibrary != null ? spriteLibrary.turretBarrel : null;
                _barrelRenderer.sortingOrder = turretSort + 10;

                GameObject glowGo = new GameObject("TurretBarrelGlow");
                glowGo.transform.SetParent(barrelGo.transform, false);
                _barrelGlowRenderer = glowGo.AddComponent<SpriteRenderer>();
                _barrelGlowRenderer.sprite = spriteLibrary != null ? spriteLibrary.turretBarrelGlow : null;
                _barrelGlowRenderer.sortingOrder = turretSort + 11;

                GameObject muzzleGo = new GameObject("MuzzlePoint");
                muzzleGo.transform.SetParent(barrelGo.transform, false);
                muzzleGo.transform.localPosition = new Vector3(0.98f, 0f, 0f);
                _muzzlePoint = muzzleGo.transform;

                if (spriteLibrary != null && spriteLibrary.muzzleFlash != null)
                {
                    GameObject flashGo = new GameObject("MuzzleFlash");
                    flashGo.transform.SetParent(_muzzlePoint, false);
                    _muzzleFlashRenderer = flashGo.AddComponent<SpriteRenderer>();
                    _muzzleFlashRenderer.sprite = spriteLibrary.muzzleFlash;
                    _muzzleFlashRenderer.sortingOrder = turretSort + 14;
                    _muzzleFlashRenderer.enabled = false;
                }
            }

            if (_aimLine == null)
            {
                GameObject lineGo = new GameObject("DashedAimLine");
                lineGo.transform.SetParent(transform, false);
                _aimLine = lineGo.AddComponent<LineRenderer>();
                _aimLine.positionCount = 2;
                _aimLine.startWidth = 0.065f;
                _aimLine.endWidth = 0.055f;
                _aimLine.sortingOrder = turretSort + 5;
                _aimLine.textureMode = LineTextureMode.Tile;
                _aimLine.material = CreateDashedLineMaterial();
                _aimLine.enabled = false;
            }
        }

        private Material CreateDashedLineMaterial()
        {
            Texture2D dashTex = new Texture2D(32, 4, TextureFormat.RGBA32, false);
            dashTex.wrapMode = TextureWrapMode.Repeat;
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    bool solid = x < 18;
                    dashTex.SetPixel(x, y, solid ? Color.white : Color.clear);
                }
            }
            dashTex.Apply();

            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.mainTexture = dashTex;
            return mat;
        }

        private void BuildProjectilePool()
        {
            if (_projectileRoot == null)
            {
                GameObject poolGo = new GameObject("ProjectilePool");
                _projectileRoot = poolGo.transform;
            }

            _projectilePool = new ComponentPool<Projectile>(() =>
            {
                GameObject go = new GameObject("Projectile");
                Projectile p = go.AddComponent<Projectile>();
                p.EnsureComponents(spriteLibrary != null ? spriteLibrary.projectileOrb : null);
                return p;
            }, _projectileRoot, 16);
        }

        public void SetActiveColor(DiscColor color)
        {
            _activeColor = color;
            UpdateColorVisuals();
            OnActiveColorChanged?.Invoke(_activeColor);
        }

        /// <summary>
        /// Called when the player taps a bottom color arcade button.
        /// In HybridFastFire mode, immediately switches color AND fires at the locked target!
        /// </summary>
        public bool OnColorButtonPressed(DiscColor color)
        {
            SetActiveColor(color);
            if (SaveManager.ControlMode == FireControlMode.HybridFastFire)
            {
                return TryFireAtCurrentTarget();
            }
            return false;
        }

        /// <summary>
        /// Called when the player taps a tower directly in the arena.
        /// Locks onto that tower and fires the active color immediately.
        /// </summary>
        public bool OnTowerTapped(ColorTower tappedTower)
        {
            if (tappedTower == null || !tappedTower.IsAlive) return false;
            return TryFireAtTower(tappedTower);
        }

        public bool TryFireAtCurrentTarget()
        {
            if (targetingSystem == null) return false;
            ColorTower target = targetingSystem.ResolveCurrentTarget();
            if (target == null || !target.IsAlive) return false;
            return TryFireAtTower(target);
        }

        public bool TryFireAtTower(ColorTower target)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return false;

            if (target == null || !target.IsAlive) return false;
            if (_cooldownTimer > 0f) return false;

            GameBalanceConfig balance = GameManager.Instance != null ? GameManager.Instance.balanceConfig : null;
            _cooldownTimer = balance != null ? balance.fireCooldown : 0.09f;

            // Snap barrel immediately toward the fired target so rapid chains look super crisp
            Vector3 targetTop = target.GetTopDiscWorldPosition();
            Vector2 dir = (Vector2)(targetTop - _barrelPivot.position);
            _currentAngleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            _barrelPivot.rotation = Quaternion.Euler(0f, 0f, _currentAngleDeg);

            // Apply recoil kickback & vibrant muzzle flash burst
            _recoilOffset = balance != null ? balance.recoilDistance : 0.14f;
            if (_barrelRenderer != null)
                _barrelRenderer.transform.localPosition = new Vector3(-_recoilOffset, 0f, 0f);

            bool isPrism = GameManager.Instance != null && GameManager.Instance.IsPrismActive;
            Color visualColor = isPrism
                ? Color.HSVToRGB((Time.time * 1.8f) % 1f, 0.85f, 1f)
                : GetColorTint(_activeColor);
            if (_muzzleFlashRenderer != null)
            {
                _muzzleFlashTimer = 0.085f;
                _muzzleFlashRenderer.enabled = true;
                _muzzleFlashRenderer.color = Color.Lerp(visualColor, Color.white, 0.35f);
                _muzzleFlashRenderer.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.75f, 1.05f);
                _muzzleFlashRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-18f, 18f));
            }
            float projSpeed = balance != null ? balance.projectileSpeed : 22f;

            Projectile proj = _projectilePool.Get();
            Vector3 spawnPos = _muzzlePoint != null ? _muzzlePoint.position : _barrelPivot.position;
            proj.Launch(spawnPos, target, _activeColor, visualColor, projSpeed, ReleaseProjectile, isPrism);

            OnShotFired?.Invoke(_activeColor, spawnPos);
            return true;
        }

        private void ReleaseProjectile(Projectile proj)
        {
            _projectilePool?.Release(proj);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_cooldownTimer > 0f)
                _cooldownTimer = Mathf.Max(0f, _cooldownTimer - dt);

            GameBalanceConfig balance = GameManager.Instance != null ? GameManager.Instance.balanceConfig : null;

            // Gentle idle hydraulic breathing on turret dome
            _idleBreathTime += dt;
            if (_barrelPivot != null)
            {
                float breathY = 0.10f + Mathf.Sin(_idleBreathTime * 2.6f) * 0.022f;
                _barrelPivot.localPosition = new Vector3(0f, breathY, 0f);
            }

            // Muzzle flash fade-out
            if (_muzzleFlashTimer > 0f && _muzzleFlashRenderer != null)
            {
                _muzzleFlashTimer = Mathf.Max(0f, _muzzleFlashTimer - dt);
                if (_muzzleFlashTimer <= 0f)
                {
                    _muzzleFlashRenderer.enabled = false;
                }
                else
                {
                    float t = _muzzleFlashTimer / 0.085f;
                    Color fc = _muzzleFlashRenderer.color;
                    fc.a = t;
                    _muzzleFlashRenderer.color = fc;
                }
            }

            // Subtle energy shield aura reflecting remaining shields
            if (_shieldAuraRenderer != null && GameManager.Instance != null)
            {
                int shields = GameManager.Instance.CurrentShields;
                float auraPulse = 0.85f + 0.15f * Mathf.Sin(_idleBreathTime * 3.4f);
                Color auraCol = shields == 1
                    ? new Color(1.0f, 0.32f, 0.32f, 0.34f * auraPulse)
                    : new Color(0.28f, 0.78f, 1.0f, (0.08f + shields * 0.07f) * auraPulse);
                _shieldAuraRenderer.color = auraCol;
            }

            // Recover barrel recoil smoothly
            if (_recoilOffset > 0f && _barrelRenderer != null)
            {
                float recSpeed = balance != null ? balance.recoilRecoverySpeed : 16f;
                _recoilOffset = Mathf.MoveTowards(_recoilOffset, 0f, recSpeed * dt);
                _barrelRenderer.transform.localPosition = new Vector3(-_recoilOffset, 0f, 0f);
            }

            // Aim smoothly at current target
            bool prismOn = GameManager.Instance != null && GameManager.Instance.IsPrismActive;
            Color activeTint = prismOn
                ? Color.HSVToRGB((Time.time * 1.6f) % 1f, 0.82f, 1f)
                : GetColorTint(_activeColor);
            if (prismOn && _barrelGlowRenderer != null)
                _barrelGlowRenderer.color = activeTint;
            if (targetingSystem != null)
            {
                targetingSystem.TickVisual(activeTint, dt);
                ColorTower target = targetingSystem.CurrentTarget;

                if (target != null && target.IsAlive && _barrelPivot != null)
                {
                    Vector3 targetTop = target.GetTopDiscWorldPosition();
                    Vector2 dir = (Vector2)(targetTop - _barrelPivot.position);
                    float desiredAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    float turnSpeed = balance != null ? balance.turretTurnSpeed : 28f;
                    _currentAngleDeg = Mathf.LerpAngle(_currentAngleDeg, desiredAngle, 1f - Mathf.Exp(-turnSpeed * dt));
                    _barrelPivot.rotation = Quaternion.Euler(0f, 0f, _currentAngleDeg);

                    if (_aimLine != null)
                    {
                        _aimLine.enabled = true;
                        Vector3 start = _muzzlePoint != null ? _muzzlePoint.position : _barrelPivot.position;
                        _aimLine.SetPosition(0, start);
                        _aimLine.SetPosition(1, targetTop);
                        Color lineCol = new Color(activeTint.r, activeTint.g, activeTint.b, 0.58f);
                        _aimLine.startColor = lineCol;
                        _aimLine.endColor = lineCol;

                        float dist = Vector3.Distance(start, targetTop);
                        if (_aimLine.material != null)
                            _aimLine.material.mainTextureScale = new Vector2(dist * 2.5f, 1f);
                    }
                }
                else if (_aimLine != null)
                {
                    _aimLine.enabled = false;
                }

                UpdatePerimeterRingWarning(balance, activeTint, dt);
            }
        }

        private void UpdatePerimeterRingWarning(GameBalanceConfig balance, Color activeTint, float dt)
        {
            if (_perimeterRingRenderer == null || targetingSystem == null) return;

            float dangerR = balance != null ? balance.dangerRadius : 1.65f;
            float closestDist = targetingSystem.GetClosestTowerDistance();

            // Gentle idle spin on dashed perimeter ring
            _perimeterRingRenderer.transform.Rotate(0f, 0f, -8f * dt);

            if (closestDist < dangerR + 1.1f)
            {
                _dangerPulseTime += dt * 10f;
                float pulse = 0.5f + 0.5f * Mathf.Sin(_dangerPulseTime);
                Color warnCol = Color.Lerp(activeTint, new Color(1f, 0.16f, 0.16f, 1f), 0.7f);
                warnCol.a = Mathf.Lerp(0.45f, 0.95f, pulse);
                _perimeterRingRenderer.color = warnCol;
            }
            else if (GameManager.Instance != null && GameManager.Instance.IsChillActive)
            {
                _perimeterRingRenderer.color = new Color(0.28f, 0.86f, 1.0f, 0.78f);
            }
            else
            {
                _perimeterRingRenderer.color = new Color(activeTint.r, activeTint.g, activeTint.b, 0.48f);
            }
        }

        private void UpdateColorVisuals()
        {
            Color tint = GetColorTint(_activeColor);
            if (_barrelGlowRenderer != null)
                _barrelGlowRenderer.color = tint;
            if (_perimeterRingRenderer != null)
                _perimeterRingRenderer.color = new Color(tint.r, tint.g, tint.b, 0.48f);
        }

        private Color GetColorTint(DiscColor color)
        {
            if (GameManager.Instance != null && GameManager.Instance.paletteConfig != null)
                return GameManager.Instance.paletteConfig.GetPrimaryColor(color);

            return color switch
            {
                DiscColor.Red => new Color(1f, 0.34f, 0.32f),
                DiscColor.Blue => new Color(0.22f, 0.58f, 1f),
                DiscColor.Yellow => new Color(1f, 0.82f, 0.22f),
                DiscColor.Green => new Color(0.26f, 0.78f, 0.42f),
                _ => Color.white
            };
        }
    }
}
