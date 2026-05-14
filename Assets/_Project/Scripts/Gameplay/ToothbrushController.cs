using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lingo.Gameplay
{
    public class ToothbrushController : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        public event Action OnBrushMoved;
        public event Action OnBrushReleased;

        private bool _isDragging;

        public void OnBeginDrag(PointerEventData eventData)
        {
            _isDragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_isDragging) OnBrushMoved?.Invoke();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
            OnBrushReleased?.Invoke();
        }
    }
}