using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class NavigationItem
    {
        public NavigationType type;
        public Button button;         // Button reference
        public RectTransform icon;    // Icon reference
        public RectTransform text;    // Text reference
    }

    public enum NavigationType
    {
        Home,
        Collection,
        Shop
    }
}