using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using System.Collections;

namespace SortMatchPuzzle
{
    public class LevelMakerCreateBlock : MonoBehaviour
    {
        [SerializeField] private float defaultOneBlockBoxSize;
        public GameObject LevelParent { get; set; }
        private GameObject _obj;
        private GameManager _gm;
        public void CreateLevelParent()
        {
            LevelParent = new GameObject("LevelParent");
            
        }
        public void CreateBlockAndAssignPositions(AllItems levelPrototype)
        {
            _gm = GameManager.Instance;
            GameManager.BlockControllers.Clear();
            foreach (Slot slot in levelPrototype.slots.slots)
            {

                BlockController blockController = InitializeBox(slot);
                AssignBlocksToStack(slot, blockController);
                FinalizeBlockSetup(blockController, slot);
                SetLockedObjectives(blockController, slot);

            }
            //CenterCamera();
            CreateMoves(levelPrototype.undoMoves);
            AnimateLevelParent();

        }

        /// <summary>
        /// Animates the LevelParent from off-screen to its position.
        /// </summary>
        /// 
        private void AnimateLevelParent()
        {
            if (LevelParent != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.levelStartGameBoardEnter);
                float screenWidth = Camera.main.orthographicSize * 2f * Screen.width / Screen.height;

                // Set initial position off-screen to the right
                Vector3 offScreenPosition = new Vector3(screenWidth, LevelParent.transform.position.y, LevelParent.transform.position.z);
                LevelParent.transform.position = offScreenPosition;

                // Animate to center position
                LevelParent.transform.DOMove(new Vector3(0, LevelParent.transform.position.y, LevelParent.transform.position.z), 0.35f)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() => LoadedLevel());
            }

            // Set _currentLevel in LevelManager
            LevelManager.Instance.SetCurrentLevel(LevelParent);
        }
        /// <summary>
        /// Instantiates and positions blocks within the stack.
        /// </summary>
        private void AssignBlocksToStack(Slot slot, BlockController blockController)
        {
            for (int j = 0; j < slot.gameItems.Count; j++)
            {
                var itemList = slot.gameItems[j].items;

                if (itemList == null || itemList.Count == 0) continue;

                int colorIndex = itemList[0];
                bool isInvisible = itemList.Count > 1 && itemList[1] == -2;

                if (colorIndex != -1)
                {
                    
                    Vector3 stackPosition = CalculateStackPosition(j, slot.gameItems.Count);
                    GameObject blockInstance = InstantiateBlock(blockController, stackPosition, colorIndex, isInvisible);
                    //blockController.BlockData.BlockColorsIndex.Add(colorIndex);
                    blockController.BlockData.AddBlockColor(colorIndex);
                }
            }
        }

        /// <summary>
        /// Finalizes block data and adds it to the game manager.
        /// </summary>
        private void FinalizeBlockSetup(BlockController blockController, Slot slot)
        {
            blockController.BlockData.SetIndex(GameManager.BlockControllers.Count);
            blockController.BlockData.SetBlockLimit(slot.gameItems.Count);
            blockController.BlockColorController.FindNumberOfTopLayers(blockController.BlockData);
            GameManager.BlockControllers.Add(blockController);
            
        }
        private void SetLockedObjectives(BlockController blockController, Slot slot)
        {
            if (slot.slotObjectives != null && slot.slotObjectives.Count > 0)
            {
                blockController.BlockData.SetLocked(true);
                blockController.BlockData.SetLockedObjectives(slot.slotObjectives);

                if (blockController.LockContainer != null)
                {
                    blockController.LockContainer.gameObject.SetActive(true);
                    blockController.LockContainer.SetLockedObjectives(slot.slotObjectives);
                }
                else
                {
                    blockController.LockContainer.gameObject.SetActive(false);
                }
               // GameManager.LockGoalScore++;
            }
        }
        /// <summary>
        /// Instantiates a new block and sets its position.
        /// </summary>
        private GameObject InstantiateBlock(BlockController blockController, Vector3 position, int colorIndex, bool isInvisible)
        {
            GameObject blockInstance = Instantiate(GameManager.Instance.BlockPrefab,
                                                   Vector3.zero,
                                                   Quaternion.identity,
                                                   blockController.StackObject.transform);
            blockInstance.transform.localPosition = position;
            blockInstance.name = $"{colorIndex}_block";

            BlockStackController blockStackController = blockInstance.GetComponent<BlockStackController>();
            blockStackController.OriginalPosition = position;
            blockStackController.SetData(colorIndex);
            blockStackController.SetInvisible(isInvisible);

            return blockInstance;
        }
        public Vector3 CalculateStackPosition(int index, int totalItems)
        {
            float yPos = (index - (totalItems - 1) / 2f) * _gm.BlockYoffset;
            float zPos = -(index + 1) * _gm.BlockZoffset;
            return new Vector3(0, yPos, zPos);
        }
        private BlockController InitializeBox(Slot slot)
        {
            Vector3 position = new(slot.position.x, slot.position.y, slot.position.z);

            _obj = Instantiate(GameManager.Instance.BlockBoxPrefab, position, Quaternion.identity, LevelParent.transform);
            var objBlockController = _obj.GetComponent<BlockController>();

            SetBoxSize(objBlockController, slot);

            return objBlockController;
        }
        private void SetBoxSize(BlockController blockController, Slot _item)
        {
            SpriteRenderer spriteRenderer = blockController.GetComponent<SpriteRenderer>();
            BoxCollider2D boxCollider = blockController.GetComponent<BoxCollider2D>();

            if (spriteRenderer != null)
            {
                float newHeight = defaultOneBlockBoxSize + ((_item.size - 1) * _gm.BlockYoffset);//1.63f); Replace with your desired height
                Vector2 currentSize = spriteRenderer.size;
                spriteRenderer.size = new Vector2(currentSize.x, newHeight);

                //float newYPosition = _item.position.y + (newHeight / 2);
                //spriteRenderer.transform.position = new Vector3(spriteRenderer.transform.position.x, newYPosition, spriteRenderer.transform.position.z);

                if (boxCollider != null)
                {
                    Vector2 colliderSize = boxCollider.size;
                    boxCollider.size = new Vector2(colliderSize.x, newHeight);

                    if (blockController.LockContainer != null)
                    {
                        blockController.LockContainer.SetLockBoxSize(spriteRenderer.size);
                    }
                }

                
            }
        }
        void CenterCamera()
        {
            if (GameManager.BlockControllers.Count == 0) return;

            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;

            // Get min & max X and Y positions
            foreach (var slot in GameManager.BlockControllers)
            {
                Vector3 pos = slot.transform.position;
                minX = Mathf.Min(minX, pos.x);
                maxX = Mathf.Max(maxX, pos.x);
                minY = Mathf.Min(minY, pos.y);
                maxY = Mathf.Max(maxY, pos.y);
            }

            // Calculate center position
            float centerX = (minX + maxX) / 2f;
            float centerY = (minY + maxY) / 2f + 1.6f; //0.8f

            Camera uiCamera = GameManager.Instance.MainCanvas.worldCamera;
            // Adjust Camera Position
            uiCamera.transform.position = new Vector3(uiCamera.transform.position.x, centerY, uiCamera.transform.position.z);
        }
        private static void CreateMoves(List<Move> moves)
        {
            if (moves.Count > 0)
            {
                UndoManager.UpdateMoves(moves);
            }
            
        }
        private void LoadedLevel()
        {

            BoosterController.BoosterUIController.OnLevelStarted();
            StartCoroutine(DelayedStartLoad());
        }

        public static IEnumerator DelayedStartLoad()
        {
            yield return null; // Wait 1 frame
            LevelManager.LevelLoaded?.Invoke();
        }
    }
}