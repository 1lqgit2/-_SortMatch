using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using System;
namespace SortMatchPuzzle
{
    public class LevelCompletePanel : UIPage
    {
        [SerializeField] private float autoCloseInSeconds;
        [SerializeField] private GameObject continueButton;
        private Tween anim;
        public override void Init()
        {
            continueButton.GetComponent<Button>().onClick.AddListener(OnContinue);
        }
        public override void PlayShowAnimation()
        {
            OpenLevelComplete();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            anim.Kill();
            continueButton.transform.localScale = Vector3.one;
            AudioManager.Instance.StopSFX();
            onAnimationComplete?.Invoke();
        }

        private void OpenLevelComplete()
        {
            anim = continueButton.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 1f)
                 .SetEase(Ease.InOutSine) // Smooth in and out animation
                 .SetLoops(-1, LoopType.Yoyo);
            StartCoroutine(CloseLevelCompleteAfterDelay());
        }
        private IEnumerator CloseLevelCompleteAfterDelay()
        {
            // Wait for the specified delay
            yield return new WaitForSeconds(autoCloseInSeconds);

            // Close the Level Complete panel after the delay
            CloseLevelComplete();
            EventManager.CloseLevelComplete?.Invoke();
        }
     
        public void OnContinue()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            CloseLevelComplete();
            EventManager.CloseLevelComplete?.Invoke();
        }
        private void CloseLevelComplete()
        {
            UIController.HidePage<LevelCompletePanel>();
            UIController.HidePage<LevelPanel>();
            GameManager.IsLevelScreen = false;
        }
        public override void StopAnimations()
        {
            anim?.Kill();
        }
    }
}
