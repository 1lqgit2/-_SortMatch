using DG.Tweening;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockMoveAnimation : MonoBehaviour
    {
        private BlockValueHolder _blockValueHolder;

        private GameManager _gm;
        private Tween animTween;
        private void Awake()
        {
            _blockValueHolder = GetComponent<BlockValueHolder>();
            _gm = GameManager.Instance;
        }
        public async Task PlayMoveTween(int transferBlocks, int remainingBlocks, int totalBlocksBeforeTransfer, BlockController targetBlock)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.blockMove);
            int totalChild = _blockValueHolder.BlockController.totalStackChild;
            var blockRefData = targetBlock.BlockData;
            Transform blockBox = _blockValueHolder.BlockController.getStack;
            Transform refBlockBox = targetBlock.getStack;
            Vector3 refBoxLastChild = Vector3.zero;
            Vector3 refPosition = Vector3.zero;

            targetBlock.BlockAnimationController.BlockIsLocked = true;

            float yPos = ((totalBlocksBeforeTransfer) * _gm.BlockYoffset) +
                 ((0 - (blockRefData.BlockLimit - 1) / 2f) * _gm.BlockYoffset);

            float zPos = -(totalBlocksBeforeTransfer + 1) * _gm.BlockZoffset;
            refPosition = new Vector3(0, yPos, zPos);

            float delay = 0f; // Initial delay
            var animations = new List<Task>();
            for (int i = totalChild - 1; i >= totalChild - transferBlocks; i--)
            {

                Transform animObject = _blockValueHolder.BlockController.getStack.GetChild(i);
                animObject.parent = refBlockBox;
                animations.Add(AnimateObject(animObject, refPosition, delay, blockRefData));

                refPosition += new Vector3(0, _gm.BlockYoffset, -_gm.BlockZoffset);
                delay += 0.05f;
            }
            await Task.WhenAll(animations);
            if (remainingBlocks > 0)
            {
                float delay1 = 0.04f;
                float animTime = 0.3f;


                for (int i = blockBox.childCount - remainingBlocks; i <= blockBox.childCount - 1; i++)
                {
                    Transform animObject = blockBox.GetChild(i);
                    Vector3 originalPosition = animObject.GetComponent<BlockStackController>().OriginalPosition;
                    animObject.DOLocalMoveY(originalPosition.y, animTime).SetEase(Ease.OutBack)
                        .SetDelay((blockBox.childCount - remainingBlocks - i) * delay1);
                }
            }

            if (blockRefData.ActionBlocks.Count <= 0)
            {
                targetBlock.BlockAnimationController.BlockIsLocked = false;
            }
        }
       
        private async Task AnimateObject(Transform animObject, Vector3 refPosition, float delay, BlockData blockRefData)
        {
            await Task.Delay(Mathf.RoundToInt(delay * 1000));
            var tcs = new TaskCompletionSource<bool>();

            Vector3 pos1 = animObject.localPosition;

            float jumpHeight = 1.5f;

            float xOffset = 0.3f;

            // Calculate the midpoint x value
            float midX = (pos1.x + refPosition.x) / 2;

            // Ensure the xOffset doesn't exceed the range between pos1.x and refPosition.x
            xOffset = Mathf.Clamp(xOffset, 0f, Mathf.Abs(pos1.x - refPosition.x) / 2);

            // Define midPos1 and midPos2 with dynamic offsets
            Vector3 midPos1 = new Vector3(
                midX - xOffset * Mathf.Sign(refPosition.x - pos1.x), // Shift toward the left or right based on direction
                Mathf.Max(pos1.y, refPosition.y) + jumpHeight,       // Peak height
                -6f
            );

            Vector3 midPos2 = new Vector3(
                midX + xOffset * Mathf.Sign(refPosition.x - pos1.x), // Shift in the opposite direction
                Mathf.Max(pos1.y, refPosition.y) + jumpHeight,       // Peak height
                -6f
            );

           // float delay = 0.08f;
            List<Vector3> list = new();
            list.Add(pos1);
            list.Add(midPos1);
            list.Add(midPos2);
            list.Add(refPosition);

            BlockStackController blockStackController = animObject.GetComponent<BlockStackController>();
            animTween = animObject.DOLocalPath(list.ToArray(), 3f)
                .SetUpdate(UpdateType.Fixed, true)
                .OnUpdate(() =>
                {
                    blockStackController.BlockAnimationSpeedUp.CheckSpeedUp(animTween);
                })
                .SetEase(Ease.OutQuad).OnComplete(() =>
                {
                    blockStackController.OriginalPosition = animObject.localPosition;
                   // blockRefData.ActionBlocks.Remove(blockStackController);
                    blockRefData.RemoveActionBlock(blockStackController);
                    blockStackController.BlockAnimationSpeedUp.OnSpeedUp = false;
                    tcs.SetResult(true);

                });

            await tcs.Task;
        }
    }
}
