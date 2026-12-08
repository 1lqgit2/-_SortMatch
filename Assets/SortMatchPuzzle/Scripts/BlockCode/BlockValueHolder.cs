
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockValueHolder : MonoBehaviour
    {

        public BlockData BlockData { get; private set; }
        public BlockController BlockController { get; private set; }
        public BlockAnimationSpeedUp BlockAnimationSpeedUp { get; private set; }
        public BlockColorController BlockColorController { get; private set; }
        public BlockTransferController BlockTransferController { get; private set; }
        private void Awake()
        {
            BlockData = GetComponent<BlockData>();
            BlockController = GetComponent<BlockController>();
            BlockTransferController = GetComponent<BlockTransferController>();
            BlockAnimationSpeedUp = GetComponent<BlockAnimationSpeedUp>();
            BlockColorController = GetComponent<BlockColorController>();
        }
       
    }
}