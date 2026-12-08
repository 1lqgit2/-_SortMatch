using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class GoalBoxPrefab : MonoBehaviour
    {
        [SerializeField]
        private int index;
        public int Index => index;

        [SerializeField]
        private SpriteRenderer goalSprite;

        [SerializeField]
        private TMP_Text goalText;

        [SerializeField]
        private GameObject checkImage;

        public void SetData(TotalObjective obj)
        {
            index = obj.objective;

            var colorData = GameManager.Instance.CurrentColorPalette.colorDataList[index];
            goalSprite.sprite = colorData.blockSprite;
            goalText.text = obj.count.ToString();
            goalText.gameObject.SetActive(true);
            checkImage.SetActive(false);
        }
        public void UpdateCount(int newCount, Action onCheckComplete = null)
        {

            string scoreText = goalText.text;
            float floatValue = float.Parse(scoreText);

            DOTween.To(() => floatValue, x => floatValue = x, newCount, 0.3f)
                   .OnUpdate(() =>
                   {
                       int t = (int)floatValue;
                       goalText.text = t.ToString();
                       if (floatValue == 0)
                       {
                           PlayCheckAnimation(onCheckComplete);
                       }
                   });
        }

        private void PlayCheckAnimation(Action onComplete = null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.checkAnim);
            goalText.gameObject.SetActive(false);
            checkImage.SetActive(true);
            Vector3 originalScale = checkImage.transform.localScale;
            checkImage.transform.localScale = new Vector3(2, 2, 2);
            checkImage.transform.DOScale(originalScale, 0.2f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }
        public void UpdateRecolorObjective(int newIndex)
        {
            index = newIndex;

            var colorData = GameManager.Instance.CurrentColorPalette.colorDataList[index];
            goalSprite.sprite = colorData.blockSprite;
        }
    }
}