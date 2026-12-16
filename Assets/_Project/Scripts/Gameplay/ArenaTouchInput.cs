using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace StackPop
{
    /// <summary>
    /// Handles Android touch / pointer taps on enemy towers and keyboard shortcuts (1-4, Esc) for desktop QA.
    /// </summary>
    public class ArenaTouchInput : MonoBehaviour
    {
        public Camera mainCamera;
        public TargetingSystem targetingSystem;
        public TurretController turretController;

        private void Update()
        {
            if (GameManager.Instance == null) return;

            // Android Back button / Escape key
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                HandleBackNavigation();
            }

            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            HandleKeyboardShortcuts();
            HandleArenaPointerTap();
        }

        private void HandleBackNavigation()
        {
            GameState state = GameManager.Instance.CurrentState;
            if (state == GameState.Playing)
            {
                GameManager.Instance.PauseGame();
            }
            else if (state == GameState.Paused)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        private void HandleKeyboardShortcuts()
        {
            if (Keyboard.current == null || turretController == null) return;

            int activeColors = GameManager.Instance.ActiveColorCount;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) turretController.OnColorButtonPressed(DiscColor.Red);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) turretController.OnColorButtonPressed(DiscColor.Blue);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) turretController.OnColorButtonPressed(DiscColor.Yellow);
            if (activeColors >= 4 && Keyboard.current.digit4Key.wasPressedThisFrame) turretController.OnColorButtonPressed(DiscColor.Green);
            if (Keyboard.current.spaceKey.wasPressedThisFrame) GameManager.Instance.TryActivateFeverBurst();
        }

        private void HandleArenaPointerTap()
        {
            if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

            Vector2 screenPos = Pointer.current.position.ReadValue();

            // Ignore taps on UI buttons/overlays
            if (IsPointerOverUi(screenPos)) return;

            Camera cam = mainCamera != null ? mainCamera : Camera.main;
            if (cam == null || targetingSystem == null || turretController == null) return;

            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
            ColorTower tapped = targetingSystem.TrySelectTowerAtWorldPoint(world);
            if (tapped != null)
            {
                // In HybridFastFire mode, tapping a stack LOCKS target cleanly (without firing a wrong color!)
                // so the player can shoot it with the color buttons; auto-falls back to nearest once collapsed.
                if (SaveManager.ControlMode == FireControlMode.SelectThenTap)
                {
                    turretController.OnTowerTapped(tapped);
                }
                else
                {
                    HapticsManager.LightPop();
                }
            }
        }

        private static bool IsPointerOverUi(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            PointerEventData eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }
    }
}
