#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class StackUtils
    {
        public static Transform FindStack(Transform box)
        {
            return box?.Find("Stack");
        }
        public static BlockLockEditor LockBoxContainer(Transform box)
        {
            if (box == null) return null;

            Transform lockContainer = box.Find("LockContainer");
            if (lockContainer == null) return null;

            return lockContainer.GetComponent<BlockLockEditor>();
        }

        public static Vector3 CalculateStackPosition(LevelEditorManager manager, int index, int totalItems)
        {
            if (manager == null) return Vector3.zero;

            float yPos = (index - (totalItems - 1) / 2f) * manager.BlockYoffset;
            float zPos = -(index + 1) * manager.BlockZoffset;
            return new Vector3(0, yPos, zPos);
        }

        public static void RearrangeBlocks(BlockBoxEditor box, LevelEditorManager manager)
        {
            Transform stack = FindStack(box.transform);
            if (stack == null) return;

            int total = stack.childCount;
            for (int i = 0; i < total; i++)
            {
                Vector3 newPos = CalculateStackPosition(manager, i, box.size);
                stack.GetChild(i).localPosition = newPos;
            }
        }
        public static void RearrangeLockedBlocks(BlockBoxEditor box, LevelEditorManager manager)
        {
            BlockLockEditor lockContainer = LockBoxContainer(box.transform);
            if (lockContainer == null) return;
            lockContainer.RearrangeLockedBlocks();
        }
    }
}
#endif
