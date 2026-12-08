using UnityEngine;
namespace SortMatchPuzzle
{
    public class BlockTransferController : MonoBehaviour
    {
        public BlockData BlockData { get; private set; }
        public BlockColorController BlockColorController { get; private set; }

        public int NumberOfColorsToTransfer = 0;

        private void Awake()
        {
            BlockData = GetComponent<BlockData>();
            BlockColorController = GetComponent<BlockColorController>();
        }
    }
}
