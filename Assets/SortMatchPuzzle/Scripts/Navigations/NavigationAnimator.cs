using DG.Tweening;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class NavigationAnimator
    {
        public static void AnimateSelectedImage(RectTransform selectedImage, RectTransform targetButton)
        {
            selectedImage.sizeDelta = new Vector2(targetButton.rect.width, selectedImage.sizeDelta.y);
            selectedImage.transform.DOLocalMoveX(targetButton.localPosition.x, 0.3f).SetEase(Ease.InOutQuad);
        }

        public static void AnimateItem(NavigationItem item, bool isSelected, float originalIconY)
        {
            float iconY = isSelected ? originalIconY + 85f : originalIconY;
            float iconScale = isSelected ? 1.3f : 1f;
            float textScale = isSelected ? 1f : 0f;

            item.icon.DOScale(iconScale, 0.3f).SetEase(Ease.OutBack);
            item.icon.DOLocalMoveY(iconY, 0.3f).SetEase(Ease.OutBack);
            item.text.DOScale(textScale, 0.3f).SetEase(Ease.OutBack);
        }
    }
}
