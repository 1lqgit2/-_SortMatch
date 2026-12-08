using UnityEngine;

using System.Collections;
using System;
using Unity.VisualScripting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SortMatchPuzzle
{
    public class BlockController : MonoBehaviour
    {
        public BlockData BlockData { get; private set; }
        public BlockColorController BlockColorController { get; private set; }
        public BlockTransferController BlockTransferController { get; private set; }
        public BlockAnimationController BlockAnimationController { get; private set; }
        public BlockAnimationSpeedUp BlockAnimationSpeedUp { get; private set; }

        [Header("Use In Level 2 Tutorial")]

        [SerializeField] private GameObject guideImage;
        [SerializeField] private Sprite checkSprite;
        [SerializeField] private Sprite crossSprite;

        [Header("Containers")]
        [SerializeField] private BlockLockController lockContainer;
        [SerializeField] private Transform destroyedContainer;
        [SerializeField] private GameObject stackObject;
        public GameObject StackObject => stackObject;
        public Transform DestroyedContainer => destroyedContainer;
        public BlockLockController LockContainer => lockContainer;

        public event Action Selected;
        public event Action DeSelected;
        public event Action OnBlockTransfer;
        
        public int totalStackChild
        {
            get { return stackObject.transform.childCount; }
        }
        public Transform getStack
        {
            get { return stackObject.transform; }
        }
        private GameManager _gm;
        private BoxCollider2D boxCollider;
        private void Awake()
        {
            BlockData = GetComponent<BlockData>();
            BlockColorController = GetComponent<BlockColorController>();
            BlockTransferController = GetComponent<BlockTransferController>();
            BlockAnimationController = GetComponent<BlockAnimationController>();
            BlockAnimationSpeedUp = GetComponent<BlockAnimationSpeedUp>();
            _gm = GameManager.Instance;
            boxCollider = GetComponent<BoxCollider2D>();
        }
        public void StartBlockTransfer(BlockController targetBlock)
        {
            GameManager.SetGameMode(GameMode.BlockAnimating);
            AddActionBlockToActionBlockList();

            var blockControllerRef = targetBlock;

            var blockRefData = blockControllerRef.BlockData;
            int totalBlocksBeforeTransfer = blockRefData.NumberOfTotalBlocks;

            // get how many block will transfer
            BlockTransferController.NumberOfColorsToTransfer = Mathf.Min(BlockData.NumberOfTopColorLayers,
                blockRefData.BlockLimit - blockRefData.NumberOfTotalBlocks);

            int transferBlocks = BlockTransferController.NumberOfColorsToTransfer;
            int remainingBlocks = BlockData.NumberOfTopColorLayers - transferBlocks;

            for (int i = totalStackChild - 1; i >= totalStackChild - transferBlocks; i--)
            {
                blockControllerRef.BlockData.AddActionBlock(
                   getStack.GetChild(i).GetComponent<BlockStackController>()
                   );
            }

            blockControllerRef.BlockColorController.UpdateColorValues(BlockData, transferBlocks);
            
            GameManager.MovesScore--;

            var firstBlock = this;
            var secondBlock = targetBlock; 

            UndoManager.AddMoveToList(first: firstBlock,
                second: secondBlock, 
                transferBlocks:transferBlocks, 
                colorIndex: blockControllerRef.BlockData.TopColorIndex);

            StartCoroutine(WaitForAnimation(transferBlocks, remainingBlocks, totalBlocksBeforeTransfer, 
                targetBlock, () => {

                    UpdateTopColorVisibility();
                    IsMatchThreeBlocks(targetBlock);
                }));
            
            OnBlockTransfer?.Invoke();
        }

        public void StartUndoBlock(BlockController targetBlock)
        {
            var blockControllerRef = targetBlock;// BlockTransferController.BlockControllerRef;
            var blockRefData = blockControllerRef.BlockData;

            // get how many block will transfer
            int totalBlocksBeforeTransfer = blockRefData.NumberOfTotalBlocks;
            int transferBlocks = BlockTransferController.NumberOfColorsToTransfer;
            int remainingBlocks = 0;

            for (int i = totalStackChild - 1; i >= totalStackChild - transferBlocks; i--)
            {
                blockControllerRef.BlockData.AddActionBlock(
                   getStack.GetChild(i).GetComponent<BlockStackController>()
                   );
            }

            blockControllerRef.BlockColorController.UpdateColorValues(BlockData, transferBlocks);
            
            GameManager.MovesScore++;

            StartCoroutine(WaitForAnimation(transferBlocks, remainingBlocks, totalBlocksBeforeTransfer, targetBlock, null));
        }
        public void UpdateTopColorVisibility()
        {
            var blockData = BlockData;
            int topColor = blockData.TopColorIndex;
            int count = blockData.NumberOfTopColorLayers;
            

            for (int i = totalStackChild - 1; i >= totalStackChild - count; i--)
            {
                BlockStackController b = getStack.GetChild(i).GetComponent<BlockStackController>();

                if (b.Index == topColor && b.IsInvisible)
                {
                    b.SetInvisible(false);
                    GameManager.InvisibleScore--;
                }
            }
        }
        public void UpdateColorVisibility(int count, int startIndex)
        {
            int stackCount = getStack.childCount;

            for (int i = startIndex; i > startIndex - count; i--)
            {
                if (i < 0 || i >= stackCount)
                    continue; 

                BlockStackController b = getStack.GetChild(i).GetComponent<BlockStackController>();

                if (b != null && b.IsInvisible)
                {
                    b.SetInvisible(false);
                    GameManager.InvisibleScore--;
                }
            }
        }
        public void CreateStack(int _colorIndex)
        {
            BlockStackController blockStackController;
            int totalLimit = BlockData.BlockLimit;

            Vector3 stackPosition = Vector3.zero;

            float yPos = ((getStack.childCount) * _gm.BlockYoffset) +
                 ((0 - (totalLimit - 1) / 2f) * _gm.BlockYoffset);

            float zPos = -(getStack.childCount + 1) * _gm.BlockZoffset;
            stackPosition = new Vector3(0, yPos, zPos);

            for (int j = 0; j < 3; j++)
            {
                
                GameObject blockInstance = Instantiate(GameManager.Instance.BlockPrefab, Vector3.zero, Quaternion.identity, StackObject.transform);
                blockInstance.transform.localPosition = stackPosition;
                blockInstance.name = _colorIndex + "_block";
                blockStackController = blockInstance.GetComponent<BlockStackController>();

                blockStackController.OriginalPosition = stackPosition;
                blockStackController.SetData(_colorIndex);

                BlockData.AddBlockColor(_colorIndex);
                stackPosition += new Vector3(0, _gm.BlockYoffset, -_gm.BlockZoffset);

            }
            BlockColorController.FindNumberOfTopLayers(BlockData);
        }
       
        public void IsMatchThreeBlocks(BlockController targetBlock)
        {
            targetBlock.BlockAnimationController.BlockIsLocked = true;
            StartCoroutine(RunMatchThreeBlocks(targetBlock));
            
        }
        private IEnumerator RunMatchThreeBlocks(BlockController targetBlock)
        {
            var task = IsMatchThreeBlocksTask(targetBlock);
            while (!task.IsCompleted)
            {
                yield return null; // Wait until the task completes
            }

            if (task.Exception != null)
            {
                Debug.LogError("Error in IsMatchThreeBlocks: " + task.Exception);
            }
            targetBlock.UpdateTopColorVisibility();
        }
        public async Task IsMatchThreeBlocksTask(BlockController targetBlock)
        {
            
            var blockRefData = targetBlock.BlockData;
            List<(int startIndex, int count)> matchGroups = targetBlock.BlockColorController.FindAllMatchThreeGroups(blockRefData);

            if (matchGroups.Count > 0)
            {
                Dictionary<int, int> originalColorIndexes = new Dictionary<int, int>();

                foreach (var match in matchGroups)
                {
                    if (!originalColorIndexes.ContainsKey(match.startIndex))
                    {
                        originalColorIndexes[match.startIndex] = blockRefData.BlockColorsIndex[match.startIndex];
                    }
                }

                targetBlock.BlockColorController.UpdateColorValuesOfMatchBlocks(matchGroups);

               

                // Store all animation tasks
                List<Task> animationTasks = new List<Task>();

                foreach (var match in matchGroups)
                {
                    int colorIndex = originalColorIndexes[match.startIndex];
                    
                    targetBlock.UpdateColorVisibility(match.count, match.startIndex); 

                    Task animTask = BlockAnimationController.MatchThreeBlocksAnimation(match.count, match.startIndex, targetBlock);
                    animationTasks.Add(animTask);

                    // Process other updates immediately
                    GameManager.BlockScore -= match.count;
                    LevelManager.UpdateColorIndexWithCount(colorIndex, -match.count);
                    UpdateLockContainer(colorIndex, match.count);
                }

                // Wait for all animations to finish before continuing
                await Task.WhenAll(animationTasks);

                

                // Now recalculate stack positions AFTER animations are done
                await BlockAnimationController.RecalculateAndAnimateStackPositions(targetBlock);

                // Check again for more matches
                await IsMatchThreeBlocksTask(targetBlock);
            }
            else
            {
                targetBlock.BlockAnimationController.BlockIsLocked = false;
                GameManager.SetGameMode(GameMode.Playing);
                CheckIsAnyBlockColorMatch();
            }
        }

        private void UpdateLockContainer(int colorIndex, int matchCount)
        {
            foreach (var block in GameManager.BlockControllers)
            {
                if (block.BlockData.IsLocked && block.BlockData.LockedObjectives != null)
                {
                    foreach (var obj in block.BlockData.LockedObjectives)
                    {
                        if (obj.objective == colorIndex && obj.count > 0)
                        {
                            block.LockContainer.OnColorMatched(block.BlockData, colorIndex, matchCount);
                            break; // Only update one matching objective per block
                        }
                    }
                }
            }
        }
       
        private void CheckIsAnyBlockColorMatch()
        {
            if (LevelManager.Instance.IsMatchAvailable()) return;
           
            UIController.ShowPage<OutOfMovesPopup, LevelFailedType>(LevelFailedType.NoColorMatch);
            
        }
        public IEnumerator WaitForAnimation(int transferBlocks, int remainingBlocks, int totalBlocksBeforeTransfer, BlockController targetBlock, Action onComplete)
        {
            // Wait for the async Task to complete without blocking the main thread
            var task = BlockAnimationController.StartAnimationChain(transferBlocks, remainingBlocks, totalBlocksBeforeTransfer, targetBlock);
            while (!task.IsCompleted)
            {
                yield return null; // Wait for one frame
            }

            // Call the callback function after animation completes
            onComplete?.Invoke();
        }
        private void AddActionBlockToActionBlockList()
        {
            GameManager.InActionBlockList.Add(this);
        }
        public void ApplyOnSuffle()
        {
            UndoManager.ResetUndoActions();
            BlockAnimationController.OnShuffleAnim(() => IsMatchThreeBlocks(this));
        }
        public void OnSelection()
        {
            BlockAnimationController.OnSelected();
            Selected?.Invoke();
        }
        public void OnSelectionCanceled()
        {
            BlockAnimationController.OnSelectionCanceled();
            DeSelected?.Invoke();
        }
        public void SetColliderState(bool isEnabled)
        {
            if (boxCollider != null)
            {
                boxCollider.enabled = isEnabled;
            }
        }
        public void ShowValidationIcon(bool isCorrect)
        {
            if (guideImage != null)
            {
                guideImage.SetActive(true);
                guideImage.GetComponent<SpriteRenderer>().sprite = isCorrect ? checkSprite : crossSprite;
            }
        }

        public void HideIcons()
        {
            if (guideImage != null) guideImage.SetActive(false);
        }

    }
}


