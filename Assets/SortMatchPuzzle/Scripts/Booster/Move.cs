using System.Collections.Generic;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class Move
    {
        public MovesBlock _firstBlock;
        public MovesBlock _secondBlock;
        public int _transferBlocks;
        public int _colorIndex;
        private BlockController _firstBlockController;
        private BlockController _secondBlockController;

        public Move(BlockController first, BlockController second, int transferBlocks, int colorIndex)
        {
            MovesBlock firstMove = new MovesBlock();
            firstMove.Index = first.BlockData.Index;
            firstMove.NumberOfTopLayers = first.BlockData.NumberOfTopColorLayers;
            firstMove.BlockColorsIndex = new List<int>(first.BlockData.BlockColorsIndex); // clone list
            _firstBlock = firstMove;

            // Second block
            MovesBlock secondMove = new MovesBlock();
            secondMove.Index = second.BlockData.Index;
            secondMove.NumberOfTopLayers = second.BlockData.NumberOfTopColorLayers;
            secondMove.BlockColorsIndex = new List<int>(second.BlockData.BlockColorsIndex); // clone list
            _secondBlock = secondMove;

            _transferBlocks = transferBlocks;
            _colorIndex = colorIndex;

        }

        public void UndoNewMove()
        {
            foreach (var blockController in GameManager.BlockControllers)
            {
                if (blockController.BlockData.Index == _firstBlock.Index)
                {
                    _firstBlockController = blockController;

                }
                else if (blockController.BlockData.Index == _secondBlock.Index)
                {
                    _secondBlockController = blockController;
                }
            }
            int topColorLayers = _secondBlock.NumberOfTopLayers;
            if (topColorLayers >= 3) {
                _secondBlockController.CreateStack(_colorIndex);
                GameManager.BlockScore += 3;

                LevelManager.UpdateColorIndexWithCount(_colorIndex, 3);
            }

            _secondBlockController.BlockTransferController.NumberOfColorsToTransfer = _transferBlocks;
            
            _secondBlockController.StartUndoBlock(_firstBlockController);

        }
    }

    [System.Serializable]
    public class MovesBlock
    {
        public int NumberOfTopLayers = 0;
        public List<int> BlockColorsIndex = new();
        public int Index = 0;
    }
}