using UnityEngine;
using UnityEngine.EventSystems;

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

        private Transform currentTarget;
        private Vector3 defaultScale = Vector3.one;
        private Quaternion defaultRotation = Quaternion.identity;
        private float currentYAngle = 0f;
        private float targetYAngle = 0f;
        private float currentScaleMultiplier = 1f;
        private float targetScaleMultiplier = 1f;

        private Vector2 previousTouchPos;
        private bool isDragging = false;

        public void SetTarget(Transform targetTransform, Vector3 originalScale, Quaternion originalRot)
        {
            currentTarget = targetTransform;
            defaultScale = originalScale;
            defaultRotation = originalRot;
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
            targetYAngle = defaultRotation.eulerAngles.y;
            targetScaleMultiplier = 1f;
            currentTarget.localRotation = defaultRotation;
            currentTarget.localScale = defaultScale;
        }

        private void Update()
        {
            if (currentTarget == null) return;

            if (Input.touchCount > 0)
            {
                HandleTouchInput();
            }
            else
            {
                HandleMouseInputForTesting();
            }

            ApplyTransformSmooth();
        }

        private bool IsPointerOverUI(int fingerId = -1)
        {
            if (EventSystem.current == null) return false;
            return fingerId >= 0
                ? EventSystem.current.IsPointerOverGameObject(fingerId)
                : EventSystem.current.IsPointerOverGameObject();
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 1)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                {
                    if (IsPointerOverUI(t.fingerId)) return;
                    previousTouchPos = t.position;
                    isDragging = true;
                }
                else if (t.phase == TouchPhase.Moved && isDragging)
                {
                    float deltaX = t.position.x - previousTouchPos.x;
                    targetYAngle -= deltaX * rotationSpeed;
                    previousTouchPos = t.position;
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    isDragging = false;
                }
            }
            else if (Input.touchCount >= 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);
                if (IsPointerOverUI(t0.fingerId) || IsPointerOverUI(t1.fingerId)) return;

                Vector2 t0Prev = t0.position - t0.deltaPosition;
                Vector2 t1Prev = t1.position - t1.deltaPosition;

                float prevDistance = (t0Prev - t1Prev).magnitude;
                float currentDistance = (t0.position - t1.position).magnitude;

                float deltaDistance = currentDistance - prevDistance;
                targetScaleMultiplier += deltaDistance * pinchSpeed;
                targetScaleMultiplier = Mathf.Clamp(targetScaleMultiplier, minScaleFactor, maxScaleFactor);
            }
        }

        private void HandleMouseInputForTesting()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverUI()) return;
                previousTouchPos = Input.mousePosition;
                isDragging = true;
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                float deltaX = Input.mousePosition.x - previousTouchPos.x;
                targetYAngle -= deltaX * rotationSpeed;
                previousTouchPos = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }

            if (!IsPointerOverUI())
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    targetScaleMultiplier += scroll * 1.5f;
                    targetScaleMultiplier = Mathf.Clamp(targetScaleMultiplier, minScaleFactor, maxScaleFactor);
                }
            }
        }

        private void ApplyTransformSmooth()
        {
            currentYAngle = Mathf.Lerp(currentYAngle, targetYAngle, Time.deltaTime * rotationDamping);
            currentScaleMultiplier = Mathf.Lerp(currentScaleMultiplier, targetScaleMultiplier, Time.deltaTime * rotationDamping);

            currentTarget.localRotation = Quaternion.Euler(defaultRotation.eulerAngles.x, currentYAngle, defaultRotation.eulerAngles.z);
            currentTarget.localScale = defaultScale * currentScaleMultiplier;
        }
    }
}
