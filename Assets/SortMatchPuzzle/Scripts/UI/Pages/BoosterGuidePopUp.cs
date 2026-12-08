using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace SortMatchPuzzle
{
    public class BoosterGuidePopUp : UIPage, IPageWithData<BoosterSettings>
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private GameObject undoButton;
        [SerializeField] private GameObject recolorButton;
        [SerializeField] private GameObject addBoxButton;

        [Header("Buttons")]
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onUndoButton;
        [SerializeField] private Button onRecolorButton;
        [SerializeField] private Button onAddBoxButton;

        private BoosterSettings settings;
        public override void Init()
        {
            onBackButton.onClick.AddListener(OnBackground);
            onUndoButton.onClick.AddListener(OnUndoClick);
            onRecolorButton.onClick.AddListener(OnRecolorClick);
            onAddBoxButton.onClick.AddListener(OnAddBoxClick);

            onUndoButton.AddScaler(ButtonShape.Rectangle);
            onRecolorButton.AddScaler(ButtonShape.Rectangle);
            onAddBoxButton.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted:onAnimationComplete);
        }
        public void SetData(BoosterSettings settings)
        {
            
            undoButton.SetActive(false);
            recolorButton.SetActive(false);
            addBoxButton.SetActive(false);
            if (settings != null)
            {
                this.settings = settings;
                icon.sprite = settings.Icon;
                title.text = settings.Title; 
                description.text = settings.Description;

                if(settings.Type == BoosterType.Shuffle)
                {
                    GameManager.SetGameMode(GameMode.Shuffle);
                }
                else if(settings.Type == BoosterType.Recolor)
                {
                    GameManager.SetGameMode(GameMode.Recolor);
                    recolorButton.SetActive(true);
                }
                else if (settings.Type == BoosterType.Undo)
                {
                    GameManager.SetGameMode(GameMode.Undo);
                    undoButton.SetActive(true);
                }
                else if (settings.Type == BoosterType.AddBox)
                {
                    GameManager.SetGameMode(GameMode.AddBox);
                    addBoxButton.SetActive(true);
                }
            }
        }
        public void OnBackground()
        {
            if (TutorialController.TutorialActive) return;

            BoosterController.SelectBooster(settings.Type);
        }
        public void OnUndoClick()
        {
            BoosterController.UseElement();
        }
        public void OnRecolorClick()
        {

            BoosterController.ApplyToElement(null);
        }
        public void OnAddBoxClick()
        {
            BoosterController.ApplyToElement(null);
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}