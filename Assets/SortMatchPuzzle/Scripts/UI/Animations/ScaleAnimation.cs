using System;
using DG.Tweening;
using UnityEngine;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class ScaleAnimation
    {
        [SerializeField] Transform transform;
        public Transform Transform => transform;

        private Tween scaleTween;

        public ScaleAnimation(Transform transform)
        {
            this.transform = transform;
        }

        public void Show(float duration = 0.4f,
            float scaleMultiplier = 1.02f,
            float delay = 0f,
            Ease easeType = Ease.OutBack,//InOutSine
            Action onCompleted = null)
        {

            if (transform == null)
            {
                Debug.LogError("Transform value cannot be null. Please ensure it is assigned in the Inspector or passed through the constructor.");
                onCompleted?.Invoke();
                return;
            }

            // Cancel previous tween if valid
            scaleTween.Kill();


            transform.localScale = scaleMultiplier * Vector3.one;

            scaleTween = transform.DOScale(Vector3.one, duration)
                .SetEase(easeType)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onCompleted?.Invoke();
                });
        }

        public void Hide(float duration = 0.01f, float delay = 0f, Action onCompleted = null)
        {
            if (transform == null)
            {
                Debug.LogError("Transform value cannot be null. Please ensure it is assigned in the Inspector or passed through the constructor.");
                onCompleted?.Invoke();
                return;
            }

            scaleTween.Kill();
            scaleTween = transform.DOScale(Vector3.one, duration)
                .SetEase(Ease.OutBack)
                .SetDelay(delay)
                .OnComplete(() =>
                {
                    onCompleted?.Invoke();
                });
        }
        public void KillAll()
        {
            scaleTween.Kill();
        }
    }
}
