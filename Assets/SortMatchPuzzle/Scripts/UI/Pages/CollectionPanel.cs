using UnityEngine;
using System;
using TMPro;

namespace SortMatchPuzzle
{
    public class CollectionPanel : UIPage
    {
        [SerializeField] private SkinItemsGrid skinItemsGrid;
        [SerializeField] private TMP_Text coinText;
        public override void Init()
        {
           
        }
        public override void PlayShowAnimation()
        {
            SkinController.Instance.UpdateAutoUnlocks();
            skinItemsGrid.Init();
            CoinManager.UpdateCoin += UpdateCoin;
            UpdateCoin();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            CoinManager.UpdateCoin -= UpdateCoin;
            onAnimationComplete?.Invoke();
        }
        private void UpdateCoin()
        {
            coinText.text = CoinManager.GoldCoin.ToString();
        }
    }
}
