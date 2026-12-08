using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class SelectionAnimation : MonoBehaviour
    {
        private BlockValueHolder _blockValueHolder;
        private LevelMakerCreateBlock _createBlock;
        private GameManager _gm;
        private float delay = 0.03f;
        private float animTime = 0.15f;
        private Tween animTween;
        private void Awake()
        {
            _blockValueHolder = GetComponent<BlockValueHolder>();
            _createBlock = LevelMaker.Instance.LevelMakerCreateBlock;
            _gm = GameManager.Instance;
        }
        
        public void OnSelected()
        {
            int transferBlock = _blockValueHolder.BlockData.NumberOfTopColorLayers;
            int childCount = _blockValueHolder.BlockData.NumberOfTotalBlocks;
            
            for (int i = childCount - 1; i >= childCount - transferBlock; i--)
            {
                Transform animObject = _blockValueHolder.BlockController.getStack.GetChild(i);
                Vector3 originalPosition = animObject.GetComponent<BlockStackController>().OriginalPosition;
                animObject.DOLocalMoveY(originalPosition.y + _gm.BlockYoffset, animTime).SetEase(Ease.OutCubic)
                    .SetDelay((childCount - 1 - i) * delay);
            }
        }

        public void OnSelectionCanceled()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.blockSet);
            int transferBlock = _blockValueHolder.BlockData.NumberOfTopColorLayers;
            int childCount = _blockValueHolder.BlockData.NumberOfTotalBlocks;
            for (int i = childCount - transferBlock; i <= childCount - 1; i++)
            {
                Transform animObject = _blockValueHolder.BlockController.getStack.GetChild(i);
                Vector3 originalPosition = animObject.GetComponent<BlockStackController>().OriginalPosition;
                animObject.DOLocalMoveY(originalPosition.y, animTime).SetEase(Ease.OutCubic).SetDelay(delay * i);
            }
        }
        public async Task RecalculateAndAnimateStackPositions(BlockController targetBlock)
        {
            BlockTransferController blockTransferController = _blockValueHolder.BlockTransferController;
            BlockController blockController = targetBlock;

            int totalItems = blockController.BlockData.BlockLimit;

            Sequence moveSequence = DOTween.Sequence();
            bool hasAnimation = false;

            for (int i = 0; i < blockController.getStack.childCount; i++)
            {
                Transform child = blockController.getStack.GetChild(i);
                Vector3 newPosition = _createBlock.CalculateStackPosition(i, totalItems);

                if (child.localPosition != newPosition)
                {
                    hasAnimation = true;

                    // Update original position if applicable
                    BlockStackController blockStack = child.GetComponent<BlockStackController>();
                    blockController.BlockData.AddActionBlock(blockStack);
                    if (blockStack != null)
                    {
                        blockStack.OriginalPosition = newPosition;
                    }

                    // Animate movement smoothly
                    animTween = child.DOLocalMoveY(newPosition.y, animTime)
                                    .SetEase(Ease.OutBack)
                                    .SetDelay(delay * i)
                                    .SetUpdate(UpdateType.Fixed, true)
                                    .OnUpdate(() =>
                                    {
                                        blockStack.BlockAnimationSpeedUp?.CheckSpeedUp(animTween);
                                    })
                                    .OnComplete(() =>
                                    {
                                        blockStack.BlockAnimationSpeedUp.OnSpeedUp = false;
                                        blockController.BlockData.RemoveActionBlock(blockStack);
                                    });

                    moveSequence.Join(animTween);
                }
                else
                {
                    // Snap to the correct position instantly
                    child.localPosition = newPosition;
                }
            }

            // Wait only if at least one animation was added
            if (hasAnimation)
            {
                await moveSequence.AsyncWaitForCompletion();
            }
        }

        public void OnShuffleAnim(System.Action onComplete = null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.shuffle);
            BlockController currentBlockController = _blockValueHolder.BlockController;

            if (currentBlockController == null) return;

            List<Transform> childBlocks = GetChildBlocks(currentBlockController);

            // Step 1: Store original positions before shuffle
            List<Vector3> collectedPositions = CollectPositionsInOrder(childBlocks);

            // Step 2: Move Blocks 
            AnimateMoveUpBlocks(childBlocks);


            // Step 3: Shuffle Blocks After Animation
            DOVirtual.DelayedCall(0.25f, () =>
            {
                // Get new shuffled order based on game logic
                List<Transform> shuffledBlocks = GetShuffledBlockObjects(childBlocks, currentBlockController);
                UpdateBlockPositionsAndData(shuffledBlocks, collectedPositions, currentBlockController);
               // BoosterController.SelectedBooster1.OnAnimComplete();
                // Call onComplete callback after all animations are done
                onComplete?.Invoke();
            });
        }
        // Collect positions in order before shuffle
        private List<Vector3> CollectPositionsInOrder(List<Transform> childBlocks)
        {
            List<Vector3> positions = new List<Vector3>();
            foreach (var block in childBlocks)
            {
                positions.Add(block.localPosition); // Store positions in the same order
            }
            return positions;
        }
        private void AnimateMoveUpBlocks(List<Transform> childBlocks)
        {
            int middleIndex = childBlocks.Count / 2;
            float blockYoffset = 0.3f;

            for (int i = 0; i < childBlocks.Count; i++)
            {
                Transform animObject = childBlocks[i];
                float targetY = animObject.localPosition.y;

                if (childBlocks.Count == 2)
                {
                    targetY += (i == 0) ? -blockYoffset : blockYoffset;
                }
                else
                {
                    int distanceFromMiddle = Mathf.Abs(i - middleIndex);
                    float direction = (i < middleIndex) ? -1 : (i > middleIndex) ? 1 : 0;
                    targetY += direction * blockYoffset * distanceFromMiddle;
                }

                animObject.DOLocalMoveY(targetY, 0.2f).SetEase(Ease.OutQuad);
            }
        }
        private List<Transform> GetChildBlocks(BlockController blockController)
        {
            List<Transform> childBlocks = new List<Transform>();
            for (int i = 0; i < blockController.getStack.childCount; i++)
            {
                childBlocks.Add(blockController.getStack.GetChild(i));
            }
            return childBlocks;
        }
        private void UpdateBlockPositionsAndData(List<Transform> shuffledBlocks, List<Vector3> collectedPositions, BlockController blockController)
        {
            blockController.BlockData.ClearBlockColorsIndex();

            for (int i = 0; i < shuffledBlocks.Count; i++)
            {
                Transform block = shuffledBlocks[i];
                block.SetSiblingIndex(i);

                BlockStackController stackController = block.GetComponent<BlockStackController>();
                if (stackController != null)
                {
                    Vector3 newPosition = collectedPositions[i];// new Vector3(0, yPos, zPos);
                    stackController.OriginalPosition = newPosition;
                    stackController.transform.DOLocalMove(newPosition, 0.3f).SetEase(Ease.OutBack);

                    blockController.BlockData.AddBlockColor(stackController.Index);
                }
            }

            blockController.BlockColorController.FindNumberOfTopLayers(blockController.BlockData);
        }
        private List<Transform> GetShuffledBlockObjects(List<Transform> childBlocks, BlockController currentBlock)
        {
            List<BlockController> allBlocks = GameManager.BlockControllers;
            Dictionary<int, int> colorFrequency = new();

            // Count occurrences of each top color from other blocks
            foreach (var block in allBlocks)
            {
                if (block == currentBlock) continue;

                int topColor = block.BlockData.TopColorIndex;
                if (topColor == -1) continue;

                if (!colorFrequency.ContainsKey(topColor))
                    colorFrequency[topColor] = 0;

                colorFrequency[topColor] += block.BlockData.NumberOfTopColorLayers;
            }

            // Group blocks of the same color together
            Dictionary<int, List<Transform>> colorGroups = new();
            foreach (var child in childBlocks)
            {
                BlockStackController stack = child.GetComponent<BlockStackController>();
                int colorIndex = stack.Index;

                if (!colorGroups.ContainsKey(colorIndex))
                    colorGroups[colorIndex] = new List<Transform>();

                colorGroups[colorIndex].Add(child);
            }

            // Find the most frequent color that exists in the current block
            int selectedTopColor = -1;
            foreach (var color in colorFrequency.OrderByDescending(x => x.Value).Select(x => x.Key))
            {
                if (colorGroups.ContainsKey(color))
                {
                    selectedTopColor = color;
                    break;
                }
            }

           

            // Create the final shuffled order
            List<Transform> sortedBlocks = new List<Transform>();

            // 1. Place blocks of the selected top color at the top
            if (colorGroups.ContainsKey(selectedTopColor))
            {
                sortedBlocks.AddRange(colorGroups[selectedTopColor]);
                colorGroups.Remove(selectedTopColor);
            }

            // 2. Randomly place the remaining blocks, keeping same-color stacks together
            List<List<Transform>> remainingGroups = colorGroups.Values.ToList();
            remainingGroups = remainingGroups.OrderBy(_ => Random.value).ToList();

            foreach (var group in remainingGroups)
            {
                sortedBlocks.AddRange(group);
            }

            // **Reverse the order so the top color ends up at the top**
            sortedBlocks.Reverse();

            if (IsSameOrder(sortedBlocks, childBlocks))
            {
                int maxRetries = 3;
                for (int attempt = 0; attempt < maxRetries; attempt++)
                {
                    sortedBlocks = sortedBlocks
                        .GroupBy(x => x.GetComponent<BlockStackController>().Index) // Group by color
                        .OrderBy(_ => Random.value) // Shuffle group order
                        .SelectMany(group => group.OrderBy(_ => Random.value)) // Shuffle within each group
                        .ToList();

                    // Check using the new function
                    if (!IsSameOrder(sortedBlocks, childBlocks))
                        break;
                }
            }

            return sortedBlocks;
        }

        bool IsSameOrder(List<Transform> list1, List<Transform> list2)
        {
            return list1.Select(x => x.GetComponent<BlockStackController>().Index)
                        .SequenceEqual(list2.Select(x => x.GetComponent<BlockStackController>().Index));
        }
    }
}
