using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace SortMatchPuzzle
{
    public class ButtonScaler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float scaleDownValue = 0.9f;
        [SerializeField] private float tweenDuration = 0.1f;
        public Transform targetTransform;

        private void Awake()
        {
            if (targetTransform == null)
            {
                // Default to scaling the button's immediate child
                targetTransform = transform;
            }
        }

        public void SetScaleValue(float value)
        {
            scaleDownValue = value;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Scale the target child on press
            if (targetTransform != null)
            {
                targetTransform.DOScale(scaleDownValue, tweenDuration).SetEase(Ease.OutQuad);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // Restore original scale on release
            if (targetTransform != null)
            {
                targetTransform.DOScale(1f, tweenDuration).SetEase(Ease.OutBack);
            }
        }
    }

}