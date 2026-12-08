using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif


namespace SortMatchPuzzle
{
    [Serializable]
    [ExecuteInEditMode]
    public class BlockBoxEditor : MonoBehaviour
    {
        public int size = 5;
        public bool isLocked = false;


        public List<SlotObjective> slotObjectives = new List<SlotObjective>();
        public List<GameBlockItem> gameItems = new List<GameBlockItem>();
        public List<LockSlotObjective> lockedItems = new List<LockSlotObjective>();

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Transform stack = StackUtils.FindStack(transform);

                if (stack == null)
                    return;

                stack.gameObject.hideFlags = HideFlags.NotEditable;
                //// Lock Transform and Object itself
                //gameObject.hideFlags = HideFlags.NotEditable;

                //// Lock block sprite
                //if (blockSprite != null)
                //{
                //    blockSprite.gameObject.hideFlags = HideFlags.NotEditable;
                //}

                //// Lock invisible sprite
                //if (invisibleImage != null)
                //{
                //    invisibleImage.gameObject.hideFlags = HideFlags.NotEditable;
                //}

                EditorUtility.SetDirty(this);
            }
        }
#endif
        public void SetData(int size)
        {
            this.size = size;
        }
        public void UpdateBoxHeight(float blockYoffset, float defaultHeight)
        {

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr)
            {
                float previousHeight = sr.size.y;

                float newHeight = defaultHeight + ((size - 1) * blockYoffset);
                sr.size = new Vector2(sr.size.x, newHeight);

                // move the object up by half of the height difference
                float heightDiff = newHeight - previousHeight;
                transform.localPosition += new Vector3(0, heightDiff / 2f, 0);

                BoxCollider2D box = GetComponent<BoxCollider2D>();
                if (box)
                {
                    var newSize = new Vector2(sr.size.x - 0.25f, sr.size.y - 0.25f);
                    box.size = newSize; // match the new sprite size
                    box.offset = Vector2.zero; // reset to center (optional)
                }
                Transform lockContainer = transform.Find("LockContainer");
                if (lockContainer && lockContainer.TryGetComponent(out BlockLockEditor lockObject))
                {
                    lockObject.SetLockBoxSize(sr.size);
                }
            }
        }

#if UNITY_EDITOR
        private const string STACK_NAME = "Stack";
        private Transform stack;
        private List<string> lastStackChildNames = new List<string>();
        private bool _ignoreHierarchyChange = false;
        private void OnEnable()
        {
            stack = transform.Find(STACK_NAME);
            CaptureStackChildNames();

            EditorApplication.hierarchyChanged -= OnHierarchyChanged;
            EditorApplication.hierarchyChanged += OnHierarchyChanged;

            Undo.undoRedoPerformed -= OnUndoRedo;
            Undo.undoRedoPerformed += OnUndoRedo;
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= OnHierarchyChanged;
            Undo.undoRedoPerformed -= OnUndoRedo;
        }

        private void OnUndoRedo()
        {
            CaptureStackChildNames();
        }

        public void CaptureStackChildNames()
        {
            lastStackChildNames.Clear();
            if (stack == null)
                stack = transform.Find(STACK_NAME);
            if (stack == null) return;

            for (int i = 0; i < stack.childCount; i++)
            {
                var child = stack.GetChild(i);
                lastStackChildNames.Add(child ? child.name : string.Empty);
            }
        }

        private void OnHierarchyChanged()
        {
            if (Application.isPlaying) return;

            if (_ignoreHierarchyChange) return;

            if (stack == null)
                stack = transform.Find(STACK_NAME);
            if (stack == null) return;

            // Filter: check if the change happened inside *this* stack only
            if (!WasStackModified(stack))
                return;

            LevelEditorManager manager = FindFirstObjectByType<LevelEditorManager>();
            List<string> newNames = new List<string>();
            for (int i = 0; i < stack.childCount; i++)
                newNames.Add(stack.GetChild(i)?.name ?? string.Empty);

            // Detect remove
            if (newNames.Count < lastStackChildNames.Count)
            {
                int removedIndex = FindChangedIndex(lastStackChildNames, newNames);
                if (removedIndex != -1)
                {
                    string removedName = lastStackChildNames[removedIndex];
                    Debug.LogWarning("Manual deletion is not allowed.");

                    // Recreate deleted child
                    if (gameItems != null && removedIndex >= 0 && removedIndex < gameItems.Count)
                    {
                        GameBlockItem item = gameItems[removedIndex];

                        
                        if (manager != null && manager.BlockEditorPrefab != null)
                        {
                            _ignoreHierarchyChange = true;

                            GameObject newObj = (GameObject)PrefabUtility.InstantiatePrefab(manager.BlockEditorPrefab, stack);
                            newObj.name = removedName;
                            newObj.transform.SetSiblingIndex(removedIndex);
                            Undo.RegisterCreatedObjectUndo(newObj, newObj.name);

                            var blockItem = newObj.GetComponent<BlockEditorItem>();
                            if (blockItem != null)
                                blockItem.SetData(item.sprite, item.items[0], item.inVisible);

                            // Delay unignore until Unity finishes processing
                            EditorApplication.delayCall += () => _ignoreHierarchyChange = false;
                        }
                    }
                }
            }
            else if (newNames.Count > lastStackChildNames.Count)
            {
                int addedIndex = FindChangedIndex(newNames, lastStackChildNames);
                if (addedIndex != -1)
                {
                    Transform addedChild = stack.GetChild(addedIndex);
                    if (addedChild != null)
                    {
                        Debug.LogWarning("Manual addition is not allowed.");
                        SafeHierarchyChange(() => Undo.DestroyObjectImmediate(addedChild.gameObject));
                       // Undo.DestroyObjectImmediate(addedChild.gameObject);
                    }
                }
            }

            if (manager != null)
            {
                StackUtils.RearrangeBlocks(this, manager);
            }
            CaptureStackChildNames();
        }
        private bool WasStackModified(Transform stack)
        {
            // Get last known hierarchy count
            int currentCount = stack.childCount;

            // If count didn’t change, ignore
            if (currentCount == lastStackChildNames.Count)
                return false;

            return true;
        }
        private int FindChangedIndex(List<string> oldList, List<string> newList)
        {
            int min = Mathf.Min(oldList.Count, newList.Count);
            for (int i = 0; i < min; i++)
            {
                if (oldList[i] != newList[i])
                    return i;
            }
            return oldList.Count != newList.Count ? min : -1;
        }

        public void SafeHierarchyChange(System.Action changeAction)
        {
            _ignoreHierarchyChange = true;
            changeAction?.Invoke();
            // Delay resetting until Unity finishes hierarchy update
            EditorApplication.delayCall += () =>
            {
                _ignoreHierarchyChange = false;
            };
        }

        public void AddGameItemWithSprite(Sprite selectedSprite, int colorIndex, bool inVisible, LevelEditorManager manager)
        {
            if (gameItems != null && gameItems.Count >= size)
            {
                Debug.LogWarning($"Box '{name}' is full. Increase its size to add more blocks.");
                return;
            }
            Undo.RegisterFullObjectHierarchyUndo(gameObject, "Add Game Item");
            // 1️ Create data
            var newItem = new GameBlockItem
            {
                sprite = selectedSprite,
                inVisible = inVisible,
                items = new List<int> { colorIndex }
            };
            gameItems.Add(newItem);
            EditorUtility.SetDirty(this);

            // 2️⃣ Create prefab inside "Stack"
            Transform stackTransform = transform.Find("Stack");
            if (stackTransform != null && manager.BlockEditorPrefab != null)
            {
                GameObject newObj = (GameObject)PrefabUtility.InstantiatePrefab(manager.BlockEditorPrefab, stackTransform);
                
                newObj.name = $"Block#{colorIndex}";
                Undo.RegisterCreatedObjectUndo(newObj, newObj.name);
                int totalItems = size;
                int currentIndex = gameItems.Count - 1;
                newObj.transform.localPosition = StackUtils.CalculateStackPosition(manager, currentIndex, totalItems);

                var blockItem = newObj.GetComponent<BlockEditorItem>();
                if (blockItem != null)
                    blockItem.SetData(newItem.sprite, newItem.items[0], newItem.inVisible);
            }
            else
            {
                Debug.LogWarning("Stack object or BlockEditorPrefab not found.");
            }

            StackUtils.RearrangeBlocks(this, manager);
            CaptureStackChildNames();
            EditorUtility.SetDirty(this);
        }

        public void AddLockedItemWithSprite(Sprite selectedSprite, int colorIndex, int count, LevelEditorManager manager)
        {
            Undo.RegisterFullObjectHierarchyUndo(gameObject, "Add Locked Item");
            // create new data
            var newItem = new LockSlotObjective
            {
                sprite = selectedSprite,
                count = count,
                colorIndex = colorIndex
            };
            lockedItems.Add(newItem);
            EditorUtility.SetDirty(this);

            BlockLockEditor stackTransform = StackUtils.LockBoxContainer(transform); //box.transform.Find("LockContainer");
            if (stackTransform != null)
            {
                stackTransform.AddLockedObjective(newItem);
            }
            else
            {
                Debug.LogWarning("LockContainer object or BlockEditorPrefab not found.");
            }

            StackUtils.RearrangeBlocks(this, manager);
            EditorUtility.SetDirty(this);
        }
#endif
       
    }

    [Serializable]
    public class SlotObjective
    {
        public int objective;
        public int count;
    }
    [System.Serializable]
    public class LockSlotObjective
    {
        public int colorIndex;
        public Sprite sprite;
        public int count;
    }


    [System.Serializable]
    public class GameBlockItem
    {
        public Sprite sprite;
        public bool inVisible = false;
        public List<int> items = new List<int>();
    }
}