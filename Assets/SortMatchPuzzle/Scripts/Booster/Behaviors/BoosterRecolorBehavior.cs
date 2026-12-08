using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BoosterRecolorBehavior : BoosterBehavior
    {
        public override void Init()
        {
           
        }

        public override bool Activate()
        {
            return true;
        }
        public override bool ApplyToElement(BlockController clickableObject)
        {
            (int oldColor, int newColor) = LevelManager.RecolorIndexes();
            UpdateLockedObjectives(oldColor, newColor);
            StartRecolorBooster(oldColor, newColor);
            //StartRecolorBooster(1, 0);
            UndoManager.ResetUndoActions();
            return true;
        }
        public override void OnSelected()
        {
            base.OnSelected();
           // BlockSortManager.ChangeBlockSortOrder();
        }

        public override void OnDeselected(bool skipStackRemoval = false)
        {
            base.OnDeselected(skipStackRemoval);
        }


        private static async void StartRecolorBooster(int oldColorIndex, int newColorIndex)
        {
            HashSet<BlockController> modifiedBlocks = new HashSet<BlockController>();
            List<Task> animationTasks = new List<Task>(); // Store animation tasks

            foreach (var blockController in GameManager.BlockControllers)
            {
                BlockData blockData = blockController.BlockData;

                if (blockData.BlockColorsIndex.Contains(oldColorIndex))
                {
                    foreach (Transform child in blockController.getStack)
                    {
                        BlockStackController blockStack = child.GetComponent<BlockStackController>();
                        if (blockStack != null && blockStack.Index == oldColorIndex)
                        {
                            modifiedBlocks.Add(blockController);
                            animationTasks.Add(PlayShakeAnimation(blockStack, newColorIndex)); // Store animation task
                        }
                    }

                    // Update BlockColorsIndex
                    blockData.ReplaceColor(oldColorIndex, newColorIndex);

                    // Recalculate top layers
                    blockController.BlockColorController.FindNumberOfTopLayers(blockController.BlockData);
                    
                }
            }

            // Wait for all animations to complete
            await Task.WhenAll(animationTasks);

            // Step 5: Check for match after all animations finish
            foreach (var blockController in modifiedBlocks)
            {
                blockController.UpdateTopColorVisibility();
                blockController.IsMatchThreeBlocks(blockController);
            }
        }

        private static Task PlayShakeAnimation(BlockStackController blockStack, int newColorIndex)
        {
            var taskCompletionSource = new TaskCompletionSource<bool>();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.blockShake);
            blockStack.transform
                .DOShakePosition(0.4f, new Vector3(0.1f, 0.1f, 0), 10, 90, false, true)
                .OnComplete(() =>
                {
                    blockStack.SetData(newColorIndex);
                    blockStack.PlayRecolorPartical();
                    taskCompletionSource.SetResult(true);
                });

            return taskCompletionSource.Task;
        }
        
        private void UpdateLockedObjectives(int oldColor, int newColor)
        {
            foreach (var block in GameManager.BlockControllers)
            {
                if (block.BlockData.IsLocked)
                {
                    block.BlockData.UpdateLockedObjectivesColor(oldColor, newColor);

                    // Also refresh visuals if needed
                    block.LockContainer.UpdateLockedObjectives(block.BlockData.LockedObjectives.ToList());
                }
            }
        }
    }
}