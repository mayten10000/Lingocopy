using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lingo.Gameplay
{
    [RequireComponent(typeof(RectTransform))]
    public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform target;
        [SerializeField, Min(10f)] private float snapDistance = 250f;
        [SerializeField] private bool hideOnSuccess = true;

        public event Action OnDroppedOnTarget;
        public event Action OnDragging;
        public event Action OnReleased;

        private RectTransform _rt;
        private Canvas _canvas;
        private Vector2 _startAnchoredPos;
        private bool _consumed;
        private bool _initialized;

        private void Init()
        {
            if (_initialized) return;
            _rt = (RectTransform)transform;
            _canvas = GetComponentInParent<Canvas>();
            _startAnchoredPos = _rt.anchoredPosition;
            _initialized = true;
        }

        private void Awake() => Init();

        public void OnBeginDrag(PointerEventData e)
        {
            if (_consumed) return;
        }

        public void OnDrag(PointerEventData e)
        {
            if (_consumed || _canvas == null) return;
            _rt.anchoredPosition += e.delta / _canvas.scaleFactor;
            OnDragging?.Invoke();
        }

        public void OnEndDrag(PointerEventData e)
        {
            OnReleased?.Invoke(); // всегда вызываем

            if (_consumed) return;

            if (target != null && Vector3.Distance(_rt.position, target.position) <= snapDistance)
            {
                _consumed = true;
                if (hideOnSuccess) gameObject.SetActive(false);
                OnDroppedOnTarget?.Invoke();
            }
            else
            {
                _rt.anchoredPosition = _startAnchoredPos; // возврат на место
            }
        }

        public void ResetItem()
        {
            Init();
            _consumed = false;
            _rt.anchoredPosition = _startAnchoredPos;
            gameObject.SetActive(true);
        }

        // Вызови это чтобы сохранить текущую позицию как стартовую
        public void SaveStartPosition()
        {
            Init();
            _startAnchoredPos = _rt.anchoredPosition;
        }
    }
}