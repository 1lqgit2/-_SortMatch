using TMPro;
using UnityEngine;
namespace SortMatchPuzzle
{
    [System.Serializable]
    public class CurrencyReward : Reward
    {
        [SerializeField] int amount;
        public int Amount => amount;

        [SerializeField] TextMeshProUGUI amountText;
        public TextMeshProUGUI AmountText => amountText;

        [SerializeField] string textFormating = "{0}个";
        public string TextFormating => textFormating;


        [SerializeField] bool spawnCurrencyCloud;

        
       // [SerializeField] int elementsAmount = 10;
       
      //  [SerializeField] RectTransform currencySpawnPoint;
        
      //  [SerializeField] RectTransform currencyTargetPoint;

        public override void Init()
        {
            if (amountText != null)
            {
                string numberText = amount.ToString();
                amountText.text = string.Format(textFormating == "" ? "{0}" : textFormating, numberText);
            }
        }

        public override void ApplyReward(int quantity)
        {
            int totalAmount = amount * quantity;
            if (spawnCurrencyCloud)
            {
                CoinManager.AddCoins(totalAmount);
            }
            else
            {
                CoinManager.AddCoins(totalAmount);
                
            }
        }

       

    }
}