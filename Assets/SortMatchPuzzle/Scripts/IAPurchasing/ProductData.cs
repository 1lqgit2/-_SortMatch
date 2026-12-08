using UnityEngine;

namespace SortMatchPuzzle
{
    /// <summary>
    /// 商品价格数据。原来带 Unity IAP 的 Product 重载，随 Unity IAP 一并移除，
    /// 现在只由 IAPSettings 的本地价格构造。
    /// </summary>
    public class ProductData
    {
        public ProductType ProductType { get; }

        public decimal Price { get; }
        public string ISOCurrencyCode { get; }

        public ProductData()
        {
            Price = 0.00m;
            ISOCurrencyCode = "USD";
        }

        public ProductData(string defaultPrice, string currency = "USD", ProductType productType = ProductType.Consumable)
        {
            decimal price = 0;
            decimal.TryParse(defaultPrice, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out price);

            Price = price;
            ISOCurrencyCode = currency;
            ProductType = productType;
        }

        public string GetLocalPrice()
        {
            // 抖音小游戏按人民币计价，且 DroidSansFallback 字体不含 ¥ 符号，直接用「元」
            return string.Format("{0}元", Price.ToString("0.##"));
        }
    }
}
