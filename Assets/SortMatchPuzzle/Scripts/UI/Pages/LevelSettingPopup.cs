using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public class LevelSettingPopup : UIPage
    {
        [Header("Setting Button")]
        [SerializeField] private RectTransform settingButton;
        [SerializeField] private RectTransform icon;

        [Header("UI Elements")]
        [SerializeField] private List<RectTransform> buttons;
        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onExitButton;
        private float offScreenX;
        private int originalSortingOrder;
        private Canvas canvas;
       
        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onExitButton.onClick.AddListener(OnExitButton);
            onExitButton.AddScaler(ButtonShape.Round);
            canvas = settingButton.GetComponent<Canvas>();
            if (canvas != null)
            {
                originalSortingOrder = canvas.sortingOrder; // Store original order

            }
        }
        public override void PlayShowAnimation()
        {
            ShowButtonsAnimation();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            onAnimationComplete?.Invoke();
            HideButtonsAnimation();
        }
        private void ShowButtonsAnimation()
        {
            canvas.sortingOrder = 1; // Set new order
            float delay = 0.04f;
            float animTime = 0.3f;

            icon.DORotate(new Vector3(0, 0, 180), 0.3f, RotateMode.FastBeyond360)
               .SetEase(Ease.OutQuad);

            offScreenX = settingButton.sizeDelta.x;

            for (int i = 0; i < buttons.Count; i++)
            {
                Vector2 startPos = buttons[i].anchoredPosition;
                startPos.x = offScreenX;
                buttons[i].anchoredPosition = startPos;

                buttons[i].DOMoveX(settingButton.position.x, animTime).SetEase(Ease.OutBack).SetDelay(delay * i);
            }
        }
        private void HideButtonsAnimation()
        {
            KillAnimations();
            icon.DORotate(new Vector3(0, 0, 0), 0.3f, RotateMode.FastBeyond360).SetEase(Ease.OutQuad);

            foreach (var button in buttons)
            {
                button.DOAnchorPosX(offScreenX, 0.1f);
            }
            canvas.sortingOrder = originalSortingOrder;
        }
        private void KillAnimations()
        {
            foreach (var button in buttons)
            {
                button.DOKill();
            }
        }
        public void OnExitButton()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            BackHandler.RemoveRecentlyScreen(() =>
            {
                UIController.ShowPage<QuitLevelPopup>();
            });
        }
        public override void StopAnimations()
        {
            KillAnimations();
        }
    }
}

