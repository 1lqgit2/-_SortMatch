using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
namespace SortMatchPuzzle
{
    public class FreeCoinPanel : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private int freeCoins;
        [SerializeField] private TMP_Text freeCoinMessage;
        [SerializeField] private Button freeCoinBack;
        [SerializeField] private Button freeCoinClose;
        [SerializeField] private RewardedAdUIController getFreeCoins;
        public override void Init()
        {
            freeCoinBack.onClick.AddListener(BackgroundClick);
            freeCoinClose.onClick.AddListener(BackClick);

            freeCoinClose.AddScaler(ButtonShape.Round);
            getFreeCoins.Init();
            getFreeCoins.onAdRewarded = OnRewardedAdCompleted;

            SetFreeCoinsData();
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        private void OnRewardedAdCompleted()
        {
            CoinManager.AddCoins(freeCoins);
            BackHandler.BackEvent();
        }
        private void SetFreeCoinsData()
        {
            freeCoinMessage.text = $"领 {freeCoins} 金币";
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}
