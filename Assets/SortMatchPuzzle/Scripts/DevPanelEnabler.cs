using UnityEngine;
using TMPro;
namespace SortMatchPuzzle
{
    public static class DevPanelEnabler
    {
        private static GameObject panel;
        private static TMP_Text devLevelText;

        public static bool IsDevPanelDisplayed()
        {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }
        public static void RegisterPanel(GameObject panel, TMP_Text devLevelText)
        {
            DevPanelEnabler.panel = panel;
            DevPanelEnabler.devLevelText = devLevelText;
            panel.SetActive(IsDevPanelDisplayed());
        }
        public static void SetDevLevelText()
        {
            devLevelText.text = "关卡 " + GameManager.LevelIndex.ToString();
        }
    }
}
