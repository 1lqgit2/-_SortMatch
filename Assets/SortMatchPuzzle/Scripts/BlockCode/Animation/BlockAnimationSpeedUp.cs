using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockAnimationSpeedUp : MonoBehaviour
    {
        public bool OnSpeedUp;

        [Header("Speed Up Values")]
        [SerializeField]
        private float speedMultiplier = 10f;

        public void CheckSpeedUp(Tween comingTween)
        {
            if (OnSpeedUp) { }
                comingTween.timeScale = speedMultiplier;
        }

        public async Task SpeedUpActions(BlockData blockData)
        {
            var actionBlocks = blockData.ActionBlocks;

            var tasks = new Task[actionBlocks.Count];

            for (var i = 0; i < actionBlocks.Count; i++)
            {
                tasks[i] = actionBlocks[i].BlockAnimationSpeedUp.SpeedUp();
            }

            await Task.WhenAll(tasks);

            // Wait a short time to check again if new blocks got added
            await Task.Yield();

            SetOnSpeedUpToFalse();
        }
        private async Task SpeedUp()
        {
            OnSpeedUp = true;

            while (OnSpeedUp)
            {
                await Task.Yield();
            }
        }
        private void SetOnSpeedUpToFalse()
        {
            OnSpeedUp = false;
        }
    }
}
