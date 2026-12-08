using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;

namespace SortMatchPuzzle
{
    public class UnlockBoosterPopup : UIPage, IPageWithData<List<BoosterSettings>>
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Image unlockedIcon;
        [SerializeField] private TMP_Text unlockedTitle;
        [SerializeField] private TMP_Text unlockedDescription;
        [SerializeField] private TMP_Text noOfClaim;
        [SerializeField] private Button onClaim;

        private List<BoosterSettings> unlockBoosters;
        private int pageIndex = 0;
        private BoosterSettings settings;
        
        public override void Init()
        {
            onClaim.onClick.AddListener(ClaimBooster);
            onClaim.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }

        public void SetData(List<BoosterSettings> unlockedBoosters)
        {
            unlockBoosters = unlockedBoosters;
            pageIndex = 0;

            PreparePage(pageIndex);
        }

        private void PreparePage(int index)
        {
            if (!unlockBoosters.IsInRange(index)) return;

            settings = unlockBoosters[index];

            unlockedIcon.sprite = settings.Icon;
            unlockedTitle.text = settings.Title;
            unlockedDescription.text = settings.Description;
            noOfClaim.text = settings.NoOfClaim.ToString() + "个";
        }
        public void ClaimBooster()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            BoosterController.UnlockBooster(settings.Type);
            pageIndex++;

            if (pageIndex >= unlockBoosters.Count)
            {
                BackHandler.RemoveRecentlyScreen();

                foreach (BoosterSettings unlockerBooster in unlockBoosters)
                {
                    BoosterController.Instance.ShowBoosterClaimAnimation(unlockerBooster.Type);
                }
            }
            else
            {
                PreparePage(pageIndex);
            }
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}