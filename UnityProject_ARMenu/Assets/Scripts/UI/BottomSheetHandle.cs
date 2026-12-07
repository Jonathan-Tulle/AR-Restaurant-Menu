using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ARMenu.UI
{
    /// <summary>
    /// Drag & tap handle untuk Bottom Sheet 3-state pada layout portrait Android.
    /// </summary>
    public class BottomSheetHandle : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action OnHandleTapped;
        public event Action<float> OnHandleDraggedNormalized;
        public event Action<float> OnHandleDragEnded;

        private bool didDrag;
        private float dragStartY;
        private float lastY;

        public void OnBeginDrag(PointerEventData eventData)
        {
            didDrag = true;
            dragStartY = eventData.position.y;
            lastY = dragStartY;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Screen.height <= 0) return;
            float deltaNormalized = (eventData.position.y - lastY) / Screen.height;
            lastY = eventData.position.y;
            OnHandleDraggedNormalized?.Invoke(deltaNormalized);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (Screen.height <= 0) return;
            float totalDeltaNormalized = (eventData.position.y - dragStartY) / Screen.height;
            OnHandleDragEnded?.Invoke(totalDeltaNormalized);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (didDrag)
            {
                didDrag = false;
                return;
            }
            OnHandleTapped?.Invoke();
        }
    }
}
