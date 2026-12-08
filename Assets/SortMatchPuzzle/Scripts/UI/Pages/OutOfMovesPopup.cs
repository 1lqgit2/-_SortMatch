using System;
using System.Collections;
using UnityEngine;
namespace SortMatchPuzzle
{
    public class OutOfMovesPopup : UIPage, IPageWithData<LevelFailedType>
    {
        [SerializeField] private MoveAnimation animPopup;
        private LevelFailedType levelFailedType;
        public override void Init()
        {
        }
        public override void PlayShowAnimation()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.outOfMoveEnter);
            animPopup.Show(onCompleted :() =>
            {
                StartCoroutine(DelayedPopupSequence());
            });
        }
        private IEnumerator DelayedPopupSequence()
        {
            yield return new WaitForSeconds(1f);
            BackHandler.RemoveRecentlyScreen(() =>
            {
                UIController.ShowPage<ContinueOnFailedPopup, LevelFailedType>(levelFailedType);
            });

        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.outOfMoveExit);
            animPopup.Hide(onCompleted: onAnimationComplete);
        }
        public void SetData(LevelFailedType type)
        {
            levelFailedType = type;
        }
        public override void StopAnimations()
        {
            animPopup?.KillAll();
        }
    }
}
