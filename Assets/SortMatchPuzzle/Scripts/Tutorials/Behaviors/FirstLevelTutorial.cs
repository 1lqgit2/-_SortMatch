
using UnityEngine;

namespace SortMatchPuzzle
{
    public class FirstLevelTutorial : BaseTutorial
    {
        
        [SerializeField] Color textHighlightColor = Color.blue;

        [Space]
        [SerializeField] string firstMessage = "点击选中方块！";
        [SerializeField] string secondMessage = "点击移动方块！";
        [SerializeField] string thirdMessage = "清空所有方块即可过关！";
        public override bool IsFinished => PrefManager.GetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 0) == 1;
        private BlockController firstBlock;
        private BlockController secondBlock;
        private int count;
        public override void Init()
        {
            if (isInitialised) return;

            isInitialised = true;
            

        }
        public override void Unload()
        {
            isInitialised = false;
        }
        public override void StartTutorial()
        {
            count = 0;
            LevelManager.LevelLoaded += OnLevelLoaded;
            EventManager.OpenLevelComplete += OnLevelComplete;
        }

        private void OnLevelLoaded()
        {
            
            firstBlock = GameManager.BlockControllers[0];
            secondBlock = GameManager.BlockControllers[1];
            GameManager.Instance.MainCanvas.sortingOrder = -1;

            firstBlock.OnBlockTransfer += OnBlockTransfer;

            firstBlock.Selected += OnBlockSelected;
            HighlightFirstBox();

            LevelTopBar.Instance.HighlightCanvas();
            TutorialController.StartTutorial();
        }
        private void HighlightFirstBox()
        {
            EnableOnlyThisBlock(firstBlock);
            TutorialController.Instance.TutorialOverlay.ActiveFirstTutorial(
                firstBlock.transform,
                firstMessage,//string.Format(firstMessage, textHighlightColor.ToHex()),
                1
                );
            
        }
        private void OnBlockSelected()
        {
            HighlightSecondsBox();
        }
        private void OnBlockTransfer()
        {
            
            firstBlock.OnBlockTransfer -= OnBlockTransfer;
            firstBlock.Selected -= OnBlockSelected;
            count++;

            if (count == 2) {
                ShowThirdMessage();
                
                return;
            }

            firstBlock = GameManager.BlockControllers[2];
            secondBlock = GameManager.BlockControllers[1];

            firstBlock.OnBlockTransfer += OnBlockTransfer;
            firstBlock.Selected += OnBlockSelected;

            HighlightFirstBox();
        }
        private void HighlightSecondsBox()
        {
            EnableOnlyThisBlock(secondBlock);
            TutorialController.Instance.TutorialOverlay.ActiveFirstTutorial(
                secondBlock.transform,
                secondMessage,
                0
                );
        }
        private void ShowThirdMessage()
        {

            EnableAllBlock();
            TutorialController.Instance.TutorialOverlay.ActiveFirstTutorialMessage(
                GameManager.BlockControllers[1].transform,
                thirdMessage);
        }
        private void EnableOnlyThisBlock(BlockController activeBlock)
        {
            foreach (var block in GameManager.BlockControllers)
            {
                block.SetColliderState(block == activeBlock); // Enable only the active block
            }
        }
        private void EnableAllBlock()
        {
            foreach (var block in GameManager.BlockControllers)
            {
                block.SetColliderState(true); // Enable only the active block
            }
        }
        private void OnLevelComplete()
        {
            LevelManager.LevelLoaded -= OnLevelLoaded;
            EventManager.OpenLevelComplete -= OnLevelComplete;

            GameManager.Instance.MainCanvas.sortingOrder = 0;
            TutorialController.Instance.TutorialOverlay.ResetAllObjects();
            FinishTutorial();
        }
        public override void FinishTutorial()
        {
            TutorialController.FinishTutorial();
            if (IsFinished) return;

            PrefManager.SetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 1);
        }
    }
}