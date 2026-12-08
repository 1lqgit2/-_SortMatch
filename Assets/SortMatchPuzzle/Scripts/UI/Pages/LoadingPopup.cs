using System;

namespace SortMatchPuzzle
{
    public class LoadingPopup : UIPage
    {
        public override void Init()
        {

        }
        public override void PlayShowAnimation()
        {
           
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            onAnimationComplete?.Invoke();
        }
    }
}