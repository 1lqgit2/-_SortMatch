using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace SortMatchPuzzle
{
    public class ChallengeIntroPopup : UIPage, IPageWithData<ChallengeTutorialData>
    {
        [SerializeField] private ScaleAnimation animPopup;

        [SerializeField] private GameObject invisibleObject;
        [SerializeField] private GameObject lockObject;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;

        [Header("Buttons")]
        [SerializeField] private Button onBackButton;

        public override void Init()
        {
            onBackButton.onClick.AddListener(OnBackground);
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void SetData(ChallengeTutorialData data)
        {
            invisibleObject.SetActive(false);
            lockObject.SetActive(false);

            if (data != null)
            {
                title.text = data.title;
                description.text = data.description;
            }
            if(data.challengeType == ChallengeType.InvisibleBlock)
            {
                invisibleObject.SetActive(true);
            }
            else if(data.challengeType == ChallengeType.LockedBlock)
            {
                lockObject.SetActive(true);
            }
        }
        public void OnBackground()
        {
            GameManager.onChallangeShown?.Invoke();
            BackgroundClick();
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}