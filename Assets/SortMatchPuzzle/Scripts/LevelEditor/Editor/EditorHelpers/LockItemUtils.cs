#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class LockItemUtils
    {
        public static void RemovePrefabFromStack(BlockBoxEditor box, int index)
        {
            BlockLockEditor stack = StackUtils.LockBoxContainer(box.transform);

            if (stack == null)
                return;

            stack.RemoveGoal(index);
        }

        public static void SyncLockedStackOrderWithList(BlockBoxEditor box)
        {
            BlockLockEditor stack = StackUtils.LockBoxContainer(box.transform);
            if (stack == null) return;

            if (stack.GoalBoxContainer == null)
            {
                Debug.LogWarning("goalBoxContainer is missing!");
                return;
            }
            var lockSlotObjective = box.lockedItems;
            for (int i = 0; i < lockSlotObjective.Count; i++)
            {
                if (i >= stack.GoalBoxContainer.childCount)
                {
                    Debug.LogWarning($"GoalBoxContainer has fewer children than expected. Missing index {i}.");
                    break;
                }

                var item = lockSlotObjective[i];
                Transform child = stack.GoalBoxContainer.GetChild(i);
                var goalBlock = child.GetComponent<GoalBlockEditor>();

                Undo.RecordObject(child, "Reorder Locked Block Name");

                if (goalBlock != null)
                {
                    goalBlock.SetData(item);
                    child.name = $"LockBlock#{item.colorIndex}";
                }
                else
                {
                    Debug.LogWarning($"GoalBlockEditor missing on child {i} of GoalBoxContainer.");
                }

                // Ensure correct visual order
                child.SetSiblingIndex(i);
            }

        }
        public static void UpdateGoalData(BlockBoxEditor box, int index)
        {
            BlockLockEditor stack = StackUtils.LockBoxContainer(box.transform);
           
            if (stack == null)
                return;

            if (stack.GoalBoxContainer == null)
            {
                Debug.LogWarning("GoalBoxContainer is missing inside LockBoxContainer.");
                return;
            }

            var lockSlotObjective = box.lockedItems;
            if (lockSlotObjective == null || index < 0 || index >= lockSlotObjective.Count)
            {
                Debug.LogWarning($"Invalid index {index} for lockedItems list.");
                return;
            }

            if (index >= stack.GoalBoxContainer.childCount)
            {
                Debug.LogWarning($"GoalBoxContainer has fewer children than expected for index {index}.");
                return;
            }

            // Get the target item and corresponding GameObject child
            var item = lockSlotObjective[index];
            Transform child = stack.GoalBoxContainer.GetChild(index);

            // Update that single child’s data
            var goalBlock = child.GetComponent<GoalBlockEditor>();
            if (goalBlock != null)
            {
                // --- Record all relevant objects for Undo ---
                Undo.RegisterCompleteObjectUndo(goalBlock, "Update Lock Item");
                Undo.RegisterCompleteObjectUndo(goalBlock.gameObject, "Rename Goal Block");

                // --- Apply changes ---
                goalBlock.SetData(item);

                // Rename (Undo-safe)
                child.name = $"LockBlock#{item.colorIndex}";

                EditorUtility.SetDirty(goalBlock);
                EditorUtility.SetDirty(child.gameObject);
            }
            else
            {
                Debug.LogWarning($"GoalBlockEditor missing on child {index} of GoalBoxContainer.");
            }
        }

    }
}
#endif
