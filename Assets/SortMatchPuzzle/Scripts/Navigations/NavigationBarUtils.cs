using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public static class NavigationBarUtils
    {
        public static void SetPreferredWidth(Button button, float width)
        {
            LayoutElement layout = button.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.preferredWidth = width;
            }
        }

        public static void HideAllPanels()
        {
            
            UIController.HidePage<HomePanel>();
            UIController.HidePage<ShopPanel>();
            UIController.HidePage<CollectionPanel>();
        }

        public static void ShowPanel(NavigationType type)
        {
            switch (type)
            {
                case NavigationType.Home:
                    UIController.ShowPage<HomePanel>();
                    break;
                case NavigationType.Collection:
                    UIController.ShowPage<CollectionPanel>();
                    break;
                case NavigationType.Shop:
                    UIController.ShowPage<ShopPanel>();
                    break;
                default:
                    break;
            }
        }
    }
}