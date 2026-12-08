using UnityEngine;

namespace SortMatchPuzzle
{
    public static class BlockSortManager 
    {
        public static void ChangeBlockSortOrder()
        {
            foreach (var blockController in GameManager.BlockControllers)
            {
                // If the block has 0, 1, or 2 children (and top layers are 2), set sort order to -1, or block is locked
                if (blockController.totalStackChild == 0 || blockController.totalStackChild == 1 ||
                     blockController.BlockData.IsLocked == true || //this line added
                    (blockController.totalStackChild == 2 && blockController.BlockData.NumberOfTopColorLayers == 2))
                {
                    // Set block's main sprite order
                    SpriteRenderer blockSprite = blockController.GetComponent<SpriteRenderer>();
                    if (blockSprite != null)
                        blockSprite.sortingOrder = -1;

                    // Handle child blocks' sprite order
                    foreach (Transform child in blockController.getStack)
                    {
                        BlockStackController stackController = child.GetComponent<BlockStackController>();
                        if (stackController != null)
                            stackController.BlockSprite.sortingOrder = -1;
                    }

                    // Add blockController to the list if it's not already added
                    if (!GameManager.BlockSortOrderList.Contains(blockController))
                        GameManager.BlockSortOrderList.Add(blockController);
                }
            }
        }
        public static void ResetBlockSortOrder()
        {
            foreach (var blockController in GameManager.BlockSortOrderList)
            {
                // Reset the main block's sprite order to 0
                SpriteRenderer blockSprite = blockController.GetComponent<SpriteRenderer>();
                if (blockSprite != null)
                    blockSprite.sortingOrder = 0;

                // Reset all child blocks' sprite order to 0
                foreach (Transform child in blockController.getStack)
                {
                    BlockStackController stackController = child.GetComponent<BlockStackController>();
                    if (stackController != null)
                        stackController.BlockSprite.sortingOrder = 0;
                }
            }
            // Clear the list to avoid unnecessary resets
            GameManager.BlockSortOrderList.Clear();
        }
    }
}