using UnityEngine;
using System;
namespace SortMatchPuzzle
{
    public class LevelPanel : UIPage
    {
        [SerializeField] private LevelTopBar topbar;
        [SerializeField] private BoosterUIController boosterUIController;
        public BoosterUIController BoosterUIController => boosterUIController;
        public LevelTopBar LevelTopBar => topbar;
        public override void Init()
        {
            topbar.Init();
            boosterUIController.Init();
        }
        public override void PlayShowAnimation()
        {
            boosterUIController.Show();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            boosterUIController.Hide();
            onAnimationComplete?.Invoke();
        }
    }
}