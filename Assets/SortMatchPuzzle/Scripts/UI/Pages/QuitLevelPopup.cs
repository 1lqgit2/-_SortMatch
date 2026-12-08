using UnityEngine;
using UnityEngine.UI;
using System;
namespace SortMatchPuzzle
{
    public class QuitLevelPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onQuitLevel;
        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onCloseButton.onClick.AddListener(BackClick);
            onQuitLevel.onClick.AddListener(QuitLevel);

            onCloseButton.AddScaler(ButtonShape.Round);
            onQuitLevel.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void QuitLevel()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            BackHandler.RemoveRecentlyScreen(() =>
            {
                UIController.ShowPage<LevelFailedPopup>();
            });
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}