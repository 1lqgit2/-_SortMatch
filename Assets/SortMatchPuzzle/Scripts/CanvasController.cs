using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace SortMatchPuzzle
{
    public class CanvasController : MonoBehaviour
    {
       
        [SerializeField]
        private GameObject navigationPanel;
        private CanvasScaler CanvasScaler;
        private bool isTablet;
        private void OnEnable()
        {
            EventManager.ChangeScreen += ChangeScreen;
            ScreenResizeManager.OnScreenSizeChanged += UpdateCanvasMatch;
        }
        private void OnDisable()
        {
            EventManager.ChangeScreen -= ChangeScreen;
            ScreenResizeManager.OnScreenSizeChanged -= UpdateCanvasMatch;
        }
        private void Awake()
        {
            if (UIController.IsPageDisplayed<LevelPanel>()) UIController.HidePage<LevelPanel>();
        }
        void UpdateCanvasMatch()
        {
            Canvas canvas = GetComponent<Canvas>();
            Camera uiCamera = canvas.worldCamera;

            isTablet = UIUtils.IsWideScreen(uiCamera);
            CanvasScaler = GetComponent<CanvasScaler>();

            CanvasScaler.matchWidthOrHeight = isTablet ? 1 : 0;
        }
        

        private void ChangeScreen()
        {
            if (GameManager.IsLevelScreen)
            {
                navigationPanel.SetActive(false);
            }
            else
            {
                navigationPanel.SetActive(true);
            }
        }
    }
}
