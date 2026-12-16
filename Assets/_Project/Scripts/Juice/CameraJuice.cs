using System.Collections;
using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Handles responsive Portrait orthographic framing (all Android aspect ratios),
    /// micro camera shake, and brief hit-stop punch on full tower collapses.
    /// </summary>
    public class CameraJuice : MonoBehaviour
    {
        public float targetVisibleHalfWidth = 3.85f;
        public float minimumOrthoSize = 6.4f;

        private Camera _cam;
        private Vector3 _basePosition = new Vector3(0f, 0f, -10f);
        private float _shakeTrauma;
        private Coroutine _hitStopRoutine;
        private int _lastScreenW;
        private int _lastScreenH;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            _basePosition = transform.position;
            ApplyResponsiveFraming();
        }

        private void LateUpdate()
        {
            if (Screen.width != _lastScreenW || Screen.height != _lastScreenH)
            {
                ApplyResponsiveFraming();
            }

            if (_shakeTrauma > 0f)
            {
                _shakeTrauma = Mathf.Max(0f, _shakeTrauma - Time.unscaledDeltaTime * 3.8f);
                float mag = _shakeTrauma * _shakeTrauma * 0.45f;
                Vector3 offset = new Vector3(
                    UnityEngine.Random.Range(-1f, 1f) * mag,
                    UnityEngine.Random.Range(-1f, 1f) * mag,
                    0f);
                transform.position = _basePosition + offset;
            }
            else
            {
                transform.position = _basePosition;
            }
        }

        public void ApplyResponsiveFraming()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            if (_cam == null) return;

            _lastScreenW = Screen.width;
            _lastScreenH = Screen.height;

            float aspect = Screen.height > 0 ? (float)Screen.width / Screen.height : 9f / 16f;
            float requiredOrtho = targetVisibleHalfWidth / Mathf.Max(0.35f, aspect);
            _cam.orthographicSize = Mathf.Max(minimumOrthoSize, requiredOrtho);
        }

        public void AddShake(float amount)
        {
            _shakeTrauma = Mathf.Clamp01(_shakeTrauma + amount * 3.2f);
        }

        public void TriggerHitStop(float durationSeconds)
        {
            if (durationSeconds <= 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            if (_hitStopRoutine != null)
                StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopCoroutine(durationSeconds));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = 0.08f;
            yield return new WaitForSecondsRealtime(duration);
            if (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing)
            {
                Time.timeScale = 1f;
            }
            _hitStopRoutine = null;
        }
    }
}
