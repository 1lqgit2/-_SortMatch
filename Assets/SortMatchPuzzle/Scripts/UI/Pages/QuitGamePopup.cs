using UnityEngine;
using UnityEngine.UI;
using System;
namespace SortMatchPuzzle
{
    public class QuitGamePopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Button appQuitBack;
        [SerializeField] private Button appQuitClose;
        [SerializeField] private Button appQuit;

        public override void Init()
        {
            appQuit.AddScaler(ButtonShape.Rectangle);
            appQuitClose.AddScaler(ButtonShape.Round);

            appQuitBack.onClick.AddListener(BackgroundClick);
            appQuitClose.onClick.AddListener(BackClick);
            appQuit.onClick.AddListener(QuitGame);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void QuitGame()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            Application.Quit();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}
