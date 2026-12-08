using UnityEngine;
namespace SortMatchPuzzle
{
    public class IAPInitModule : MonoBehaviour
    {
        [SerializeField] IAPSettings settings;

        public void Awake()
        {
            if (settings == null)
            {
                Debug.LogError("IAP Settings is not assigned in Init Settings", this);

                return;
            }

            IAPManager.Init(settings);

            // 把「是否已购去广告」接到抖音广告层：买了就不再弹插屏。
            // 用委托注入而不是让 AdSDK 反向引用本项目，保持广告目录可移植。
            AdManager.ShouldSuppressAds = () => IAPManager.IsNoAdsPurchased;
        }
    }
}
