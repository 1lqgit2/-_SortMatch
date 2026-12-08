using UnityEngine.UI;
using UnityEngine;
using System;

namespace SortMatchPuzzle
{
    public class SkinUnlockedPopup : UIPage, IPageWithData<BackgroundSkinData>
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Image unlockedImage;
        [SerializeField] private Button onApply;
        [SerializeField] private Button onBack;
        [SerializeField] private Button onClose;

        private BackgroundSkinData unlockedSkinData;
        public Action OnPopupClosed;

        public override void Init()
        {
            onApply.onClick.AddListener(ApplySkin);
            onBack.onClick.AddListener(BackgroundClick);
            onClose.onClick.AddListener(BackClick);

            onApply.AddScaler(ButtonShape.Rectangle);
            onClose.AddScaler(ButtonShape.Round);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public void SetData(BackgroundSkinData data)
        {
            unlockedSkinData = data;
            unlockedImage.sprite = data.image;

        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
            OnPopupClosed?.Invoke();
        }
        private void ApplySkin() 
        {
            SkinController.Instance.SelectBackground(unlockedSkinData);
            BackHandler.RemoveRecentlyScreen();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}