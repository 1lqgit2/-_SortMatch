using DG.Tweening;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace SortMatchPuzzle
{
    public class NavigationBar : MonoBehaviour
    {
        public static NavigationBar Instance;
        [SerializeField] private List<NavigationItem> navigationItems;
        [SerializeField] private RectTransform selectedImage;

        private Tween navbarTween;
        private NavigationItem selectedItem;
        private float originalIconY;
        private RectTransform navbarRectTransform => GetComponent<RectTransform>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }
        private void OnEnable()
        {
            ScreenResizeManager.OnScreenSizeChanged += UpdateSizesAndSelection;
            ShowNavigationAnimation();
            UpdateSizesAndSelection();
        }

        private void OnDisable()
        {
            ScreenResizeManager.OnScreenSizeChanged -= UpdateSizesAndSelection;
            HideNavigation();
        }
       
        private void Start()
        {
            if (navigationItems.Count > 0)
            {
                selectedItem = navigationItems.Find(item => item.type == NavigationType.Home);
                if (selectedItem != null)
                {
                    originalIconY = selectedItem.icon.localPosition.y;

                    foreach (var item in navigationItems)
                    {
                        item.button.onClick.AddListener(() => OnButtonSelected(item));
                    }

                    UpdateLayout();
                }
            }
        }

        private void ShowNavigationAnimation()
        {
            navbarTween?.Kill();
            navbarRectTransform.anchoredPosition = new Vector2(0, -250f);
            navbarTween = navbarRectTransform.DOAnchorPosY(0f, 0.3f).SetEase(Ease.OutBack);
        }

        private void HideNavigation()
        {
            Vector3 navBarposition = navbarRectTransform.anchoredPosition;
            navBarposition.y = -250f;
            navbarRectTransform.anchoredPosition = navBarposition;
        
        }
        public void SelectTab(NavigationType type)
        {
            var item = navigationItems.Find(i => i.type == type);
            if (item != null)
            {
                OnButtonSelected(item);
            }
        }
        public void OnButtonSelected(NavigationItem item)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            if (selectedItem == item) return;
            selectedItem = item;
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            UpdatePanels();
            UpdateSizesAndSelection();
        }
        private void UpdatePanels()
        {
            NavigationBarUtils.HideAllPanels();
            NavigationBarUtils.ShowPanel(selectedItem.type);
        }
        private void UpdateSizesAndSelection()
        {
            if (selectedItem == null) return; 

            float screenWidth = Screen.width;
            float selectedWidth = screenWidth * 0.5f;
            float unselectedWidth = screenWidth * 0.3f;

            foreach (var item in navigationItems)
            {
                float width = item == selectedItem ? selectedWidth : unselectedWidth;
                NavigationBarUtils.SetPreferredWidth(item.button, width);
            }

            StartCoroutine(UpdateSelectedImageAfterLayout());
        }
        private IEnumerator UpdateSelectedImageAfterLayout()
        {
            yield return null;

            NavigationAnimator.AnimateSelectedImage(selectedImage, selectedItem.button.GetComponent<RectTransform>());
            UpdateVisualStates();
        }

        private void UpdateVisualStates()
        {
            foreach (var item in navigationItems)
            {
                bool isSelected = item == selectedItem;
                NavigationAnimator.AnimateItem(item, isSelected, originalIconY);
            }
        }
        private void OnDestroy()
        {
            navbarTween?.Kill();
            StopAllCoroutines();
        }
    }
}


