using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ARMenu.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace ARMenu.Interaction
{
    public class ARTouchGestureController : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private float rotationSpeed = 0.45f;
        [SerializeField] private float rotationDamping = 10f;

        [Header("Scale Limits")]
        [SerializeField] private float minScaleFactor = 0.7f;
        [SerializeField] private float maxScaleFactor = 2.2f;
        [SerializeField] private float pinchSpeed = 0.005f;

        [Header("Stage Camera Zoom (Optional)")]
        [SerializeField] private MenuPreviewStageController stageController;

        private Transform currentTarget;
        private Vector3 defaultScale = Vector3.one;
        private Quaternion defaultRotation = Quaternion.identity;
        private float currentYAngle = 0f;
        private float targetYAngle = 0f;
        private float currentXAngle = 0f;
        private float targetXAngle = 0f;
        private float currentScaleMultiplier = 1f;
        private float targetScaleMultiplier = 1f;

        private Vector2 previousTouchPos;
        private bool isDragging = false;
        private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();

        public void SetTarget(Transform targetTransform, Vector3 originalScale, Quaternion originalRot)
        {
            currentTarget = targetTransform;
            defaultScale = originalScale;
            defaultRotation = originalRot;
            currentXAngle = NormalizeAngle(targetTransform != null ? targetTransform.localEulerAngles.x : 0f);
            targetXAngle = currentXAngle;
            currentYAngle = targetTransform != null ? targetTransform.localEulerAngles.y : 0f;
            targetYAngle = currentYAngle;
            currentScaleMultiplier = 1f;
            targetScaleMultiplier = 1f;
            isDragging = false;
        }

        public void ClearTarget()
        {
            currentTarget = null;
            isDragging = false;
        }

        public void ResetTransform()
        {
            if (currentTarget == null) return;
            targetXAngle = defaultRotation.eulerAngles.x;
            targetYAngle = defaultRotation.eulerAngles.y;
            targetScaleMultiplier = 1f;
            currentTarget.localRotation = defaultRotation;
            currentTarget.localScale = defaultScale;
            if (stageController != null)
            {
                stageController.ResetZoomAndCamera();
            }
        }

        private void ApplyZoomDelta(float delta)
        {
            if (stageController != null && stageController.ActiveModelRoot != null)
            {
                stageController.AdjustZoomByDelta(delta);
            }
            else
            {
                targetScaleMultiplier = Mathf.Clamp(
                    targetScaleMultiplier + delta,
                    minScaleFactor,
                    maxScaleFactor);
            }
        }

        private void Update()
        {
            if (currentTarget == null) return;

#if ENABLE_INPUT_SYSTEM
            if (!HandleInputSystemTouch())
            {
                HandleInputSystemMouse();
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            {
                HandleTouchInput();
            }
            else
            {
                HandleMouseInputForTesting();
            }
#endif

            ApplyTransformSmooth();
        }

        private bool IsPointerOverUI(Vector2 screenPosition, int pointerId = -1)
        {
            // Jika Stage aktif, abaikan sentuhan/klik yang dimulai di luar batas Stage
            if (stageController != null && stageController.StageRect != null && stageController.StageRect.gameObject.activeInHierarchy)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(stageController.StageRect, screenPosition))
                {
                    return true;
                }
            }

            if (EventSystem.current == null) return false;

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = screenPosition,
                pointerId = pointerId
            };
            uiRaycastResults.Clear();
            EventSystem.current.RaycastAll(pointerData, uiRaycastResults);

            foreach (RaycastResult result in uiRaycastResults)
            {
                if (result.gameObject.GetComponentInParent<Selectable>() != null ||
                    result.gameObject.GetComponentInParent<ScrollRect>() != null ||
                    result.gameObject.GetComponentInParent<ARMenu.UI.BottomSheetHandle>() != null)
                {
                    return true;
                }
            }

            return false;
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 1)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                {
                    if (IsPointerOverUI(t.position, t.fingerId))
                    {
                        isDragging = false;
                        return;
                    }
                    previousTouchPos = t.position;
                    isDragging = true;
                }
                else if (t.phase == TouchPhase.Moved && isDragging)
                {
                    float deltaX = t.position.x - previousTouchPos.x;
                    float deltaY = t.position.y - previousTouchPos.y;
                    targetYAngle -= deltaX * rotationSpeed;
                    targetXAngle = Mathf.Clamp(targetXAngle + deltaY * rotationSpeed, -80f, 80f);
                    previousTouchPos = t.position;
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    isDragging = false;
                }
            }
            else if (Input.touchCount >= 2)
            {
                isDragging = false;
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);
                if (IsPointerOverUI(t0.position, t0.fingerId) ||
                    IsPointerOverUI(t1.position, t1.fingerId)) return;

                Vector2 t0Prev = t0.position - t0.deltaPosition;
                Vector2 t1Prev = t1.position - t1.deltaPosition;

                float prevDistance = (t0Prev - t1Prev).magnitude;
                float currentDistance = (t0.position - t1.position).magnitude;

                float deltaDistance = currentDistance - prevDistance;
                ApplyZoomDelta(deltaDistance * pinchSpeed);
            }
        }

        private void HandleMouseInputForTesting()
        {
            Vector2 mousePosition = Input.mousePosition;
            if (Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverUI(mousePosition))
                {
                    isDragging = false;
                    return;
                }
                previousTouchPos = mousePosition;
                isDragging = true;
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                float deltaX = mousePosition.x - previousTouchPos.x;
                float deltaY = mousePosition.y - previousTouchPos.y;
                targetYAngle -= deltaX * rotationSpeed;
                targetXAngle = Mathf.Clamp(targetXAngle + deltaY * rotationSpeed, -80f, 80f);
                previousTouchPos = mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }

            if (!IsPointerOverUI(mousePosition))
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    ApplyZoomDelta(scroll * 1.5f);
                }
            }
        }

#if ENABLE_INPUT_SYSTEM
        private bool HandleInputSystemTouch()
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null) return false;

            TouchControl firstTouch = null;
            TouchControl secondTouch = null;
            int activeTouchCount = 0;
            foreach (TouchControl touch in touchscreen.touches)
            {
                if (!touch.press.isPressed) continue;
                if (activeTouchCount == 0) firstTouch = touch;
                else if (activeTouchCount == 1) secondTouch = touch;
                activeTouchCount++;
            }

            if (activeTouchCount >= 2)
            {
                isDragging = false;
                Vector2 firstPosition = firstTouch.position.ReadValue();
                Vector2 secondPosition = secondTouch.position.ReadValue();
                if (IsPointerOverUI(firstPosition, firstTouch.touchId.ReadValue()) ||
                    IsPointerOverUI(secondPosition, secondTouch.touchId.ReadValue()))
                {
                    return true;
                }

                Vector2 firstPrevious = firstPosition - firstTouch.delta.ReadValue();
                Vector2 secondPrevious = secondPosition - secondTouch.delta.ReadValue();
                float previousDistance = (firstPrevious - secondPrevious).magnitude;
                float currentDistance = (firstPosition - secondPosition).magnitude;
                ApplyZoomDelta((currentDistance - previousDistance) * pinchSpeed);
                return true;
            }

            if (activeTouchCount == 1)
            {
                Vector2 position = firstTouch.position.ReadValue();
                if (firstTouch.press.wasPressedThisFrame)
                {
                    if (IsPointerOverUI(position, firstTouch.touchId.ReadValue()))
                    {
                        isDragging = false;
                        return true;
                    }

                    previousTouchPos = position;
                    isDragging = true;
                }
                else if (firstTouch.press.isPressed && isDragging)
                {
                    targetYAngle -= (position.x - previousTouchPos.x) * rotationSpeed;
                    targetXAngle = Mathf.Clamp(
                        targetXAngle + (position.y - previousTouchPos.y) * rotationSpeed,
                        -80f,
                        80f);
                    previousTouchPos = position;
                }
                else if (firstTouch.press.wasReleasedThisFrame)
                {
                    isDragging = false;
                }

                return true;
            }

            isDragging = false;
            return false;
        }

        private void HandleInputSystemMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 mousePosition = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (IsPointerOverUI(mousePosition))
                {
                    isDragging = false;
                    return;
                }

                previousTouchPos = mousePosition;
                isDragging = true;
            }
            else if (mouse.leftButton.isPressed && isDragging)
            {
                targetYAngle -= (mousePosition.x - previousTouchPos.x) * rotationSpeed;
                targetXAngle = Mathf.Clamp(
                    targetXAngle + (mousePosition.y - previousTouchPos.y) * rotationSpeed,
                    -80f,
                    80f);
                previousTouchPos = mousePosition;
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                isDragging = false;
            }

            if (!IsPointerOverUI(mousePosition))
            {
                float scroll = mouse.scroll.ReadValue().y / 120f;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    ApplyZoomDelta(scroll * 0.35f);
                }
            }
        }
#endif

        private void ApplyTransformSmooth()
        {
            currentXAngle = Mathf.Lerp(currentXAngle, targetXAngle, Time.deltaTime * rotationDamping);
            currentYAngle = Mathf.Lerp(currentYAngle, targetYAngle, Time.deltaTime * rotationDamping);
            currentScaleMultiplier = Mathf.Lerp(currentScaleMultiplier, targetScaleMultiplier, Time.deltaTime * rotationDamping);

            currentTarget.localRotation = Quaternion.Euler(currentXAngle, currentYAngle, defaultRotation.eulerAngles.z);
            currentTarget.localScale = defaultScale * currentScaleMultiplier;
        }

        private float NormalizeAngle(float angle)
        {
            return Mathf.DeltaAngle(0f, angle);
        }
    }
}
