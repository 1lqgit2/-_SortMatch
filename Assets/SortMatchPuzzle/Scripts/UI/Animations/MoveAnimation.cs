using System;
using UnityEngine;
using DG.Tweening;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class MoveAnimation
    {
        [SerializeField] Transform transform;
        public Transform Transform => transform;

        private Tween moveTween;
        private Vector3 originalPosition;

        public MoveAnimation(Transform transform)
        {
            this.transform = transform;
            originalPosition = transform.localPosition;
        }

        public void Show(float duration = 0.25f,
            float yDirection = 0f,
            float delay = 0f,
            Ease easeType = Ease.OutBack,
            Action onCompleted = null)
        {
            if (transform == null)
            {
                Debug.LogError("Transform value cannot be null. Please ensure it is assigned in the Inspector or passed through the constructor.");
                onCompleted?.Invoke();
                return;
            }

            moveTween.Kill();

            originalPosition = transform.localPosition;

            RectTransform popupRect = transform.GetComponent<RectTransform>();
            if (popupRect != null)
            {
                float canvasHeight = popupRect.root.GetComponent<RectTransform>().rect.height;
                float aboveY = canvasHeight / 2f + popupRect.rect.height/2;
                transform.localPosition = new Vector3(originalPosition.x, aboveY, originalPosition.x);
            }

            moveTween = transform.DOLocalMoveY(originalPosition.y, duration)
                .SetEase(easeType)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onCompleted?.Invoke();
                });
        }

        public void Hide(float duration = 0.2f, float delay = 0f, Action onCompleted = null)
        {
            if (transform == null)
            {
                Debug.LogError("Transform value cannot be null. Please ensure it is assigned in the Inspector or passed through the constructor.");
                onCompleted?.Invoke();
                return;
            }

            moveTween.Kill();

            originalPosition = transform.localPosition;

            float belowY = 0f;
            RectTransform popupRect = transform.GetComponent<RectTransform>();
            if (popupRect != null)
            {
                float canvasHeight = popupRect.root.GetComponent<RectTransform>().rect.height;
                belowY = -canvasHeight / 2f - popupRect.rect.height / 2f;

            }

            moveTween = transform.DOLocalMoveY(belowY, duration)
                .SetEase(Ease.InBack)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    transform.localPosition = originalPosition;
                    onCompleted?.Invoke();
                });
        }
        public void KillAll()
        {
            moveTween.Kill();
        }
    }
}
