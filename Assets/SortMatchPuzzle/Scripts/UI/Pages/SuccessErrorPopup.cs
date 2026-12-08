using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
namespace SortMatchPuzzle
{
    public class SuccessErrorPopup : UIPage, IPageWithData<ToasterData>
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private Image image;
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onContinueButton;
        [SerializeField] private SuccessErrorDatabase successErrorDatabase;

        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onCloseButton.onClick.AddListener(BackClick);
            onContinueButton.onClick.AddListener(BackClick);

            onCloseButton.AddScaler(ButtonShape.Round);
            onContinueButton.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void SetData(ToasterData data)
        {
            var result = successErrorDatabase.SuccessErrors.Find(item => item.type == data.type);
            if (result == null) return;

            title.text = result.title;
            description.text = data.errorMessage ?? result.message;
            image.sprite = result.sprite;
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}