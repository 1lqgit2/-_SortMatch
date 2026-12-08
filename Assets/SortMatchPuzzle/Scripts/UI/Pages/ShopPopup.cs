using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
namespace SortMatchPuzzle
{
    public class ShopPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Transform shopContent;
        [SerializeField] private TMP_Text shopCoinText;
        [SerializeField] private Button onCloseButton;
        public override void Init()
        {
            onCloseButton.onClick.AddListener(BackClick);
            onCloseButton.AddScaler(ButtonShape.Round);

            InstantiateShopItems();
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
            CoinManager.UpdateCoin += UpdateCoin;
            UpdateCoin();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            CoinManager.UpdateCoin -= UpdateCoin;
            AudioManager.Instance.StopSFX();
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public override void OnPageResume()
        {
            if (shopContent.childCount == 0)
            {
                InstantiateShopItems();
            }
        }
        private void InstantiateShopItems()
        {
            foreach (Transform child in shopContent)
            {
                Destroy(child.gameObject); // clear old items
            }

            foreach (var iapItem in IAPManager.GetAllProducts())
            {
                if (iapItem.ShopItem == null)
                {
                    Debug.LogWarning($"Shop item prefab missing for {iapItem}");
                    continue;
                }

                // Create UI prefab
                var shopGO = Instantiate(iapItem.ShopItem, shopContent);
            }

        }
        private void UpdateCoin()
        {
            shopCoinText.text = CoinManager.GoldCoin.ToString();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}