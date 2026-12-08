using System.Threading.Tasks;
using UnityEngine;
using System;

namespace SortMatchPuzzle
{
    public class BlockAnimationController : MonoBehaviour
    {
        [Header("Locker Values")] public bool BlockIsLocked;

        private SelectionAnimation _selectionAnimations;
        private BlockMoveAnimation _moveAnimation;
        private BlockScaleAnimation _scaleAnimation;

        private void Awake()
        {
            _selectionAnimations = GetComponent<SelectionAnimation>();
            _moveAnimation = GetComponent<BlockMoveAnimation>();
            _scaleAnimation = GetComponent<BlockScaleAnimation>();
        }

        public void OnSelected()
        {
            _selectionAnimations.OnSelected();
        }

        public void OnSelectionCanceled()
        {
            _selectionAnimations.OnSelectionCanceled();
        }
        public void OnShuffleAnim(Action onComplete = null)
        {
            _selectionAnimations.OnShuffleAnim(onComplete);
        }
        public async Task RecalculateAndAnimateStackPositions(BlockController targetBlock)
        {
            await _selectionAnimations.RecalculateAndAnimateStackPositions(targetBlock);
        }
        public async Task StartAnimationChain(int transferBlocks, int remainingBlocks, int totalBlocksBeforeTransfer, BlockController targetBlock)
        {
            await _moveAnimation.PlayMoveTween(transferBlocks, remainingBlocks, totalBlocksBeforeTransfer, targetBlock);
        }
        public async Task MatchThreeBlocksAnimation(int count, int startIndex, BlockController targetBlock)
        {
            await _scaleAnimation.MatchThreeBlocksAnimation(count, startIndex, targetBlock);
        }
    }
}
