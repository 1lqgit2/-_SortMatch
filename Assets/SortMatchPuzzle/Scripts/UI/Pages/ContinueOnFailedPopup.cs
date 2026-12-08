using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System;
namespace SortMatchPuzzle
{
    public class ContinueOnFailedPopup : UIPage, IPageWithData<LevelFailedType>
    {
        [SerializeField] private MoveAnimation animPopup;
        [SerializeField] private ContinuePopupDatabase database;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text coins;
        [SerializeField] private TMP_Text coinBoxText;
       
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onCoinBox;
        [SerializeField] private Button onPurchase;
        [SerializeField] private RewardedAdUIController onShowAds;

        private ContinuePopupData currentPopupData;
        public override void Init()
        {
            onCloseButton.onClick.AddListener(OnClose);
            onCoinBox.onClick.AddListener(OnCoinBox);
            onPurchase.onClick.AddListener(OnPurchasePlayGame);

            onCloseButton.AddScaler(ButtonShape.Round);
            onPurchase.AddScaler(ButtonShape.Rectangle);

            onShowAds.Init();
            onShowAds.onAdRewarded = OnRewardedAdCompleted;
        }
        public override void PlayShowAnimation()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.levelFail);
            animPopup.Show();
            coinBoxText.text = CoinManager.GoldCoin.ToString();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void SetData(LevelFailedType type)
        {
            ContinuePopupData currentData = database.data.FirstOrDefault(b => b.type == type);

            if (currentData.type == LevelFailedType.NoColorMatch)
            {
                BoosterSettings settings = BoosterController.GetBoosterSettings(BoosterType.Recolor);
                if (settings != null)
                {
                    currentData.icon = settings.Icon;
                }
            }
            currentPopupData = currentData;
            icon.sprite = currentData.icon;
            title.text = currentData.title;
            description.text = currentData.description;
            coins.text = currentData.coins.ToString();
        }
        public void OnPurchasePlayGame()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            if (!CoinManager.IsEnoughCoin(currentPopupData.coins))
            {
                UIController.HidePage<ContinueOnFailedPopup>(() =>
                {
                    UIController.ShowPage<ShopPopup>();
                });
                return;
            }

            if (currentPopupData.type == LevelFailedType.NoMoves)
            {
                GetMoves();

            }
            else if (currentPopupData.type == LevelFailedType.NoColorMatch)
            {
                Recolor();
            }
            CoinManager.SubtractCoins(currentPopupData.coins);
            BackHandler.RemoveRecentlyScreen();
        }
        private void GetMoves()
        {
            GameManager.MovesScore += currentPopupData.rewardCount;
        }
        private void Recolor()
        {
            BoosterBehavior behavior = BoosterController.GetBoosterBehavior(BoosterType.Recolor);
            if (behavior == null)
            {
                // 换色道具没注册时，广告奖励会静默丢失，至少留条日志方便排查
                Debug.LogWarning("[广告] 换色道具未就绪，本次激励视频奖励无法发放");
                return;
            }

            behavior.ApplyToElement(null);
        }

        private void OnRewardedAdCompleted()
        {
            BackHandler.RemoveRecentlyScreen();
            if (currentPopupData.type == LevelFailedType.NoMoves)
            {
                GetMoves();

            }
            else if (currentPopupData.type == LevelFailedType.NoColorMatch)
            {
                Recolor();
            }
        }
       
        public void OnCoinBox()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            UIController.HidePage<ContinueOnFailedPopup>(() =>
            {
                UIController.ShowPage<ShopPopup>();
            });
        }
        private void OnClose()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            BackHandler.BackEvent();
            AdManager.Instance?.ShowInterstitialAd();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}