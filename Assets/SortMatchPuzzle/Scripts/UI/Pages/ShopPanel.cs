using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
namespace SortMatchPuzzle
{
    public class ShopPanel : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Transform shopContent;
        [SerializeField] private TMP_Text shopCoinText;
        public override void Init()
        {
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
            GameManager.SetGameMode(GameMode.Pause);
            CoinManager.UpdateCoin -= UpdateCoin;
            AudioManager.Instance.StopSFX();
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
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
    }
}