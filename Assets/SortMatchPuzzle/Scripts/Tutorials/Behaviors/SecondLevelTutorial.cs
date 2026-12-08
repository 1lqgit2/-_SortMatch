using UnityEngine;

namespace SortMatchPuzzle
{
    public class SecondLevelTutorial : BaseTutorial
    {
        private bool tutorialStarted = false;
        public override bool IsFinished => PrefManager.GetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 0) == 1;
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
            if (tutorialStarted) return; // Prevent duplicate calls

            tutorialStarted = true;
            LevelManager.LevelLoaded += OnLevelLoaded;
            EventManager.OpenLevelComplete += OnLevelComplete;
        }
        private void OnLevelLoaded()
        {
            foreach (var block in GameManager.BlockControllers)
            {
                block.Selected += () => OnBlockSelected(block);
                block.DeSelected += () => OnBlockDeSelected();
                block.OnBlockTransfer += OnBlockTransfer;
            }
        }
        private void OnLevelComplete()
        {
            LevelManager.LevelLoaded -= OnLevelLoaded;
            EventManager.OpenLevelComplete -= OnLevelComplete;

            foreach (var block in GameManager.BlockControllers)
            {
                block.Selected -= () => OnBlockSelected(block);
                block.DeSelected -= () => OnBlockDeSelected();
                block.OnBlockTransfer -= OnBlockTransfer;
            }

            FinishTutorial();
        }
        private void OnBlockSelected(BlockController selectedBlock)
        {
            foreach (var block in GameManager.BlockControllers)
            {
                if (block != selectedBlock) 
                {
                    bool isMatching = block.BlockData.TopColorIndex == -1 || block.BlockData.TopColorIndex == selectedBlock.BlockData.TopColorIndex;
                    block.ShowValidationIcon(isMatching);
                }
                else
                {
                    block.HideIcons(); // Hide icons on the selected block
                }
            }
        }
        private void OnBlockDeSelected()
        {
            HideAllIcons();
        }
        private void OnBlockTransfer()
        {
            HideAllIcons();
        }
        private void HideAllIcons()
        {
            foreach (var block in GameManager.BlockControllers)
            {
                block.HideIcons();
            }
        }
        public override void FinishTutorial()
        {
            if (IsFinished) return;

            PrefManager.SetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 1);
        }
    }
}
