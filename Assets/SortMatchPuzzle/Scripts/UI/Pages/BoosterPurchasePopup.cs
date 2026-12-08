using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
namespace SortMatchPuzzle
{
    public class BoosterPurchasePopup : UIPage, IPageWithData<BoosterSettings>
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text coins;
        [SerializeField] private TMP_Text noOfBuy;
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onPurchaseButton;

        private BoosterSettings settings;
        
        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onCloseButton.onClick.AddListener(BackClick);
            onPurchaseButton.onClick.AddListener(PurchaseBoosterButton);

            onCloseButton.AddScaler(ButtonShape.Round);
            onPurchaseButton.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void SetData(BoosterSettings settings)
        {
            this.settings = settings;
            icon.sprite = settings.Icon;
            title.text = settings.Title;
            description.text = settings.Description;
            noOfBuy.text = settings.NoOfBuy.ToString() + "个";
            coins.text = settings.Coins.ToString();

        }
        public void PurchaseBoosterButton()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);

            bool purchaseSuccessful = BoosterController.Instance.PurchaseBooster(settings.Type);

            if (purchaseSuccessful)
                BackHandler.BackEvent();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}
