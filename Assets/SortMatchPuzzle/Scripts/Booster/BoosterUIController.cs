using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public class BoosterUIController : MonoBehaviour
    {
        [SerializeField] RectTransform anim;
        [SerializeField] Transform containerTransform;
        [SerializeField] GameObject itemPrefab;
        [SerializeField] GameObject settingsObject;
        [SerializeField] Button settingsButton;

        private BoosterController boosterController;

        private BoosterUIBehavior[] uiBehaviors;
        public BoosterUIBehavior[] UIBehaviors => uiBehaviors;

        private RectTransform rectTransform;
        public void Init()
        {
            settingsButton.onClick.AddListener(OnSettingButton);
            settingsButton.AddScaler(ButtonShape.Round);
        }
        private void Update()
        {
            foreach (BoosterUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior.Behavior.IsDirty)
                {
                    uiBehavior.Redraw();
                }
            }
        }
        public void Show()
        {
            anim.anchoredPosition = new Vector2(0, -250f);
            anim.DOAnchorPosY(0f, 0.3f).SetDelay(0.2f).SetEase(Ease.OutBack);
        }
        public void Hide()
        {
            anim.DOAnchorPosY(-250f, 0.3f).SetEase(Ease.InBack);
        }
        public void RedrawPanels()
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                uiBehaviors[i].Redraw();
            }
        }
        public BoosterUIBehavior GetPanel(BoosterType boosterType)
        {
            foreach (var uiBehavior in uiBehaviors)
            {
                if (uiBehavior.Settings.Type == boosterType)
                {
                    return uiBehavior;
                }
            }

            return null;
        }
        public void Initialise(BoosterController boosterController)
        {
            this.boosterController = boosterController;

            rectTransform = (RectTransform)transform;

            // Create UI elements
            BoosterBehavior[] activeBoosters = BoosterController.ActiveBoosters;
            uiBehaviors = new BoosterUIBehavior[activeBoosters.Length];

            for (int i = 0; i < activeBoosters.Length; i++)
            {
                GameObject itemObject = Instantiate(itemPrefab, containerTransform);

                uiBehaviors[i] = itemObject.GetComponent<BoosterUIBehavior>();
                uiBehaviors[i].Initialise(activeBoosters[i]);
            }
            settingsObject.transform.SetAsLastSibling();

            
        }
        public void OnLevelStarted()
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                if (uiBehaviors[i].Behavior.IsActive())
                {
                    uiBehaviors[i].Activate();
                }
                else
                {
                    uiBehaviors[i].Disable();
                }
            }

            boosterController.ShowUnlockedTutorials();
        }
        public void UnlockBoosters()
        {
            List<BoosterSettings> unlockedBoosters = new List<BoosterSettings>();

            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                if (uiBehaviors[i].Behavior.IsActive())
                {
                    BoosterSettings settings = uiBehaviors[i].Settings;
                    if (settings.UnlockLevel != 0 && !settings.IsUnlocked && settings.UnlockLevel == GameManager.LevelIndex)//(GameManager.LevelIndex + 1))
                    {
                        unlockedBoosters.Add(settings);
                    }
                }

            }

            if (!unlockedBoosters.IsNullOrEmpty())
            {
                UIController.ShowPage<UnlockBoosterPopup, List<BoosterSettings>>(unlockedBoosters);
            }
        }
        public bool HasUnlockableBoosters()
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                var behavior = uiBehaviors[i];
                if (behavior.Behavior.IsActive())
                {
                    var settings = behavior.Settings;
                    if (settings.UnlockLevel != 0 &&
                        !settings.IsUnlocked &&
                        settings.UnlockLevel == GameManager.LevelIndex)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public void OnSettingButton()
        {

            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            if (UIController.IsPageDisplayed<LevelSettingPopup>())
            {
                BackHandler.BackEvent();
            }
            else
            {
                UIController.ShowPage<LevelSettingPopup>();
            }
        }
    }
}