using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockScaleAnimation : MonoBehaviour
    {
        private BlockValueHolder _blockValueHolder;
        private Tween animTween;
        private void Awake()
        {
            _blockValueHolder = GetComponent<BlockValueHolder>();
        }
      
        public Task MatchThreeBlocksAnimation(int count, int startIndex, BlockController targetBlock)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.blockMatch);
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
            Sequence sequence = DOTween.Sequence();

            var blockTransferController = _blockValueHolder.BlockTransferController;
            var blockRefData = targetBlock.BlockData;

            // Iterate from startIndex down to (startIndex - count + 1)
            for (int i = startIndex; i > startIndex - count; i--)
            {
                if (i < 0) break; // Prevent negative index access

                Transform animObject = targetBlock.getStack.GetChild(i);
                BlockStackController blockStackController = animObject.GetComponent<BlockStackController>();

                blockRefData.AddActionBlock(blockStackController);

                if (blockStackController != null)
                {
                    blockStackController.SetDestroyedContainer(targetBlock.DestroyedContainer);

                    animTween = blockStackController.BlockSprite.transform.DOScale(Vector3.zero, 0.3f)
                        .SetUpdate(UpdateType.Fixed, true)
                        .OnUpdate(() =>
                        {
                            blockStackController.BlockAnimationSpeedUp.CheckSpeedUp(animTween);
                        })
                        .SetEase(Ease.OutQuad)
                        .OnComplete(() =>
                        {
                            blockStackController.BlockAnimationSpeedUp.OnSpeedUp = false;
                            blockRefData.RemoveActionBlock(blockStackController);
                        });

                    sequence.Join(animTween);

                    blockStackController.PlayMatchPartical();
                }
            }

            sequence.OnComplete(() =>
            {
                tcs.SetResult(true); // Complete task when sequence ends
            }).Play();

            return tcs.Task;
        }
    }
}
