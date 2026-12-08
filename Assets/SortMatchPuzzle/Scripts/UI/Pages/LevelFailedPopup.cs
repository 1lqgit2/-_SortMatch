using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
namespace SortMatchPuzzle
{
    public class LevelFailedPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private TMP_Text headerFailedText;
        [SerializeField] private GameObject blockFailedObject;
        [SerializeField] private GameObject invisibleFailedObject;
        [SerializeField] private GameObject lockFailedObject;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onTryAgain;
        public override void Init()
        {
            onCloseButton.onClick.AddListener(BackClick);
            onTryAgain.onClick.AddListener(TryAgainLevel);

            onCloseButton.AddScaler(ButtonShape.Round);
            onTryAgain.AddScaler(ButtonShape.Rectangle);
        }
        public override void OnPageResume()
        {
            OpenLevelFailedPopup();
        }
        public override void PlayShowAnimation()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.levelFail);
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        private void OpenLevelFailedPopup()
        {
            headerFailedText.text = "第 " + (GameManager.LevelIndex).ToString() + " 关";
            blockFailedObject.SetActive(false);
            lockFailedObject.SetActive(false);
            invisibleFailedObject.SetActive(false);

            if (GameManager.BlockScore > 0)
            {
                blockFailedObject.SetActive(true);
            }
            if (GameManager.LockScore > 0)
            {
                lockFailedObject.SetActive(true);
            }
            if (GameManager.InvisibleScore > 0)
            {
                invisibleFailedObject.SetActive(true);
            }
        }
        public void TryAgainLevel()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);

            AnalyticsReporter.LogLevelReset(GameManager.LevelIndex);
            
            if (LivesSystem.Lives == 0)
            {
                UIController.HidePage<LevelFailedPopup>(() =>
                {
                    UIController.ShowPage<NoMoreLivesPopup>();
                });
            }
            else
            {
                BackHandler.RemoveRecentlyScreen();
                LivesSystem.TakeLife();
                EventManager.RestartLevel?.Invoke();
            }
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}
