using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
namespace SortMatchPuzzle
{
    [ExecuteInEditMode]
    public class BlockLockEditor : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer lockBox;

        [SerializeField]
        private SpriteRenderer lockSprite;

        [Header("Goal Box")]
        [SerializeField]
        private Transform goalBoxContainer;

        public Transform GoalBoxContainer => goalBoxContainer;

        [SerializeField]
        private GoalBlockEditor goalBoxPrefab;

        private float verticalSpacing = 1f;

#if UNITY_EDITOR
        private List<string> lastGoalChildNames = new List<string>();
        private bool _ignoreHierarchyChange = false;
        private BlockBoxEditor blockBoxEditor;
#endif

        public void AddLockedObjective(LockSlotObjective newObjective)
        {
#if UNITY_EDITOR
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }

            if (goalBoxPrefab == null || goalBoxContainer == null)
            {
                Debug.LogWarning("Missing goalBoxPrefab or goalBoxContainer in BlockLockEditor.");
                return;
            }

            int index = goalBoxContainer.childCount;
            GoalBlockEditor goalBox = PrefabUtility.InstantiatePrefab(goalBoxPrefab, goalBoxContainer) as GoalBlockEditor;
            goalBox.name = $"LockBlock#{newObjective.colorIndex}";
            
            goalBox.transform.localPosition = new Vector3(0f, index * verticalSpacing, 0f);

            goalBox.SetData(newObjective);
            CaptureGoalChildNames();
#endif
        }
       
        public void RemoveGoal(int index)
        {
            if (goalBoxContainer == null)
            {
                Debug.LogWarning("goalBoxContainer is missing!");
                return;
            }

            int total = goalBoxContainer.childCount;
            if (index < 0 || index >= total)
            {
                Debug.LogWarning($"Invalid index {index}. Total goals: {total}");
                return;
            }

            // 1 Get the target child and destroy it
            Transform toRemove = goalBoxContainer.GetChild(index);
#if UNITY_EDITOR
            Undo.RegisterFullObjectHierarchyUndo(goalBoxContainer.gameObject, "Remove Lock Goal");
            Undo.DestroyObjectImmediate(toRemove.gameObject);
            EditorUtility.SetDirty(goalBoxContainer);
            CaptureGoalChildNames();
#endif


            if (goalBoxContainer.childCount == 0)
            {
                gameObject.SetActive(false);
            }
        }
        public void RearrangeLockedBlocks()
        {
            if (goalBoxContainer == null)
            {
                Debug.LogWarning("goalBoxContainer is missing!");
                return;
            }

            int total = goalBoxContainer.childCount;

            for (int i = 0; i < total; i++)
            {
                Transform objective = goalBoxContainer.GetChild(i);
                objective.localPosition = new Vector3(0f, i * verticalSpacing, 0f);
            }
        }
        public void SetLockBoxSize(Vector2 newSize)
        {
            float newHeight = newSize.y;

            lockBox.size = new Vector2(newSize.x, newHeight);
        }

#if UNITY_EDITOR
        // ====================== EDITOR-ONLY ======================
        private void OnEnable()
        {
            if(blockBoxEditor == null)
        blockBoxEditor = GetComponent<BlockBoxEditor>() ?? GetComponentInParent<BlockBoxEditor>();

            CaptureGoalChildNames();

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

        private void OnUndoRedo() => CaptureGoalChildNames();

        public void CaptureGoalChildNames()
        {
            lastGoalChildNames.Clear();
            if (goalBoxContainer == null) return;

            for (int i = 0; i < goalBoxContainer.childCount; i++)
            {
                var child = goalBoxContainer.GetChild(i);
                lastGoalChildNames.Add(child ? child.name : string.Empty);
            }
        }

        private void OnHierarchyChanged()
        {
            if (Application.isPlaying || _ignoreHierarchyChange) return;

            if (goalBoxContainer == null) return;

            if (!WasGoalContainerModified()) return;

            List<string> newNames = new List<string>();
            for (int i = 0; i < goalBoxContainer.childCount; i++)
                newNames.Add(goalBoxContainer.GetChild(i)?.name ?? string.Empty);

            // Detect removal
            if (newNames.Count < lastGoalChildNames.Count)
            {
                int removedIndex = FindChangedIndex(lastGoalChildNames, newNames);
                if (blockBoxEditor != null && blockBoxEditor.lockedItems != null && removedIndex >= 0 && removedIndex < blockBoxEditor.lockedItems.Count)
                {
                    Debug.LogWarning("Manual deletion is not allowed in GoalBoxContainer.");
                    string removedName = lastGoalChildNames[removedIndex];
                    LockSlotObjective item = blockBoxEditor.lockedItems[removedIndex];

                    LevelEditorManager manager = FindFirstObjectByType<LevelEditorManager>();
                    if (manager != null && goalBoxPrefab != null)
                    {
                        _ignoreHierarchyChange = true;

                        GoalBlockEditor newObj = PrefabUtility.InstantiatePrefab(goalBoxPrefab, goalBoxContainer) as GoalBlockEditor;
                        newObj.name = removedName;
                        newObj.transform.SetSiblingIndex(removedIndex);
                        Undo.RegisterCreatedObjectUndo(newObj, newObj.name);

                        var newItem = new LockSlotObjective
                        {
                            sprite = item.sprite,
                            count = item.count,
                            colorIndex = item.colorIndex
                        };

                        newObj.SetData(newItem);

                        // Delay unignore until Unity finishes processing
                        EditorApplication.delayCall += () => _ignoreHierarchyChange = false;
                        
                    }
                }
            }
            // Detect manual addition
            else if (newNames.Count > lastGoalChildNames.Count)
            {
                int addedIndex = FindChangedIndex(newNames, lastGoalChildNames);
                if (addedIndex != -1)
                {
                    Transform added = goalBoxContainer.GetChild(addedIndex);
                    if (added != null)
                    {
                        Debug.LogWarning("Manual addition is not allowed in GoalBoxContainer.");
                        SafeHierarchyChange(() => Undo.DestroyObjectImmediate(added.gameObject));
                    }
                }
            }

            RearrangeLockedBlocks();
            CaptureGoalChildNames();
        }

        private bool WasGoalContainerModified()
        {
            int currentCount = goalBoxContainer.childCount;
            return currentCount != lastGoalChildNames.Count;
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

        public void SafeHierarchyChange(Action changeAction)
        {
            _ignoreHierarchyChange = true;
            changeAction?.Invoke();
            EditorApplication.delayCall += () => _ignoreHierarchyChange = false;
        }
#endif
    }
}