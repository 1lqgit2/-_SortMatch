using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SortMatchPuzzle
{
    public class SkinItem : MonoBehaviour
    {
        [SerializeField] private ScaleAnimation anim;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image lockIcon;
        [SerializeField] private TMP_Text coinText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Image selectionIcon;
        [SerializeField] private Image overlay;
        [SerializeField] private GameObject coinBox;

        [Header("Button")]
        [SerializeField] private Button itemClick;

        private BackgroundSkinData skinData;

        private void OnEnable()
        {
            SkinController.OnSelectionChanged += HandleSelectionChanged;
        }

        private void OnDisable()
        {
            SkinController.OnSelectionChanged -= HandleSelectionChanged;
        }

        private void HandleSelectionChanged(string oldId, string newId)
        {
            if (skinData.id == oldId || skinData.id == newId)
            {
                UpdateVisuals(SkinController.Instance.SelectedSkinBackgroundId == skinData.id);
            }
        }
        public void Init(BackgroundSkinData data, bool isSelected)
        {
            skinData = data;

            itemClick.onClick.AddListener(ButtonClick);

            backgroundImage.sprite = skinData.image;

            UpdateVisuals(isSelected);
        }
        private void UpdateVisuals(bool isSelected)
        {
            bool unlocked = SkinController.Instance.IsUnlocked(skinData);
           
            lockIcon.gameObject.SetActive(!unlocked);
            overlay.gameObject.SetActive(!unlocked);

            if (skinData.unlockType == UnlockType.CoinBased)
            {
                coinText.text = skinData.unlockValue.ToString();
                coinBox.SetActive(true);
                levelText.gameObject.SetActive(false);
            }
            else if (skinData.unlockType == UnlockType.LevelBased)
            {
                levelText.text = $"第 {skinData.unlockValue} 关";
                levelText.gameObject.SetActive(true);
                coinBox.SetActive(false);
            }

            selectionIcon.gameObject.SetActive(isSelected);
        }

        public void ButtonClick()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            anim.Show();

            if (SkinController.Instance.SelectedSkinBackgroundId == skinData.id)
            {
                // Already selected  optionally bounce or feedback
                return;
            }

            bool success = SkinController.Instance.TryUnlockAndSelect(skinData);

            if (success)
            {
                // Selection visuals will update via event
            }
            else
            {
                // You may show locked message / prompt if needed
            }
        }
    }
}