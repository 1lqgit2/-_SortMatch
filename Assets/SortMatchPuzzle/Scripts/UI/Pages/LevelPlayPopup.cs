using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
namespace SortMatchPuzzle
{
    public class LevelPlayPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text blockScoreText;
        [SerializeField] private TMP_Text invisibleScoreText;
        [SerializeField] private TMP_Text lockScoreText;
        [SerializeField] private GameObject blockObject, invisibleObject, lockObject;
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button playLevel;
        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onCloseButton.onClick.AddListener(BackClick);
            playLevel.onClick.AddListener(PlayLevel);

            onCloseButton.AddScaler(ButtonShape.Round);
            playLevel.AddScaler(ButtonShape.Rectangle);
        }
        public override void OnPageResume()
        {
            OpenLevelPlayPopup();
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void PlayLevel()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            if (LivesSystem.Lives == 0)
            {
                UIController.HidePage<LevelPlayPopup>(() =>
                {
                    UIController.ShowPage<NoMoreLivesPopup>();
                });
            }
            else
            {
                LivesSystem.TakeLife();
                GameManager.IsLevelScreen = true;
            }
        }
        private void OpenLevelPlayPopup()
        {
            headerText.text = "第 " + (GameManager.LevelIndex).ToString() + " 关";

            blockObject.SetActive(false);
            lockObject.SetActive(false);
            invisibleObject.SetActive(false);

            // Subscribe to the event
            LevelManager.OnLevelGoalLoaded += UpdatePopupUI;

            // Load the level
            LevelManager.OpenLevelPlay();
        }

        private void UpdatePopupUI()
        {
            // Unsubscribe to prevent multiple calls
            LevelManager.OnLevelGoalLoaded -= UpdatePopupUI;

            if (GameManager.BlockScore > 0)
            {
                blockObject.SetActive(true);
                blockScoreText.text = GameManager.BlockScore.ToString();
            }
            if (GameManager.LockScore > 0)
            {
                lockObject.SetActive(true);
                lockScoreText.text = GameManager.LockScore.ToString();
            }
            if (GameManager.InvisibleScore > 0)
            {
                invisibleObject.SetActive(true);
                invisibleScoreText.text = GameManager.InvisibleScore.ToString();
            }
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}