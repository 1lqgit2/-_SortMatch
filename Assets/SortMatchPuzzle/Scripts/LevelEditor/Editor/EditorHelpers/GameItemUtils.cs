#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class GameItemUtils
    {
        public static void RemovePrefabFromStack(BlockBoxEditor box, int index)
        {
            Transform stack = StackUtils.FindStack(box.transform);

            if (stack == null || index >= stack.childCount)
                return;

            GameObject toRemove = stack.GetChild(index).gameObject;

            Undo.RegisterFullObjectHierarchyUndo(stack.gameObject, "Remove Game Item");
            Undo.RecordObject(box, "Remove Game Item");

            Undo.DestroyObjectImmediate(toRemove);
            EditorUtility.SetDirty(box);
        }
        public static void SetBlockData(BlockBoxEditor box, int index, GameBlockItem data)
        {
            Transform stack = StackUtils.FindStack(box.transform);
            if (stack == null) return;

            int itemIndex = box.gameItems.IndexOf(data);
            if (itemIndex < 0 || itemIndex >= stack.childCount) return;

            var blockItem = stack.GetChild(itemIndex).GetComponent<BlockEditorItem>();
            if (blockItem != null)
            {
                // Record both the component and the GameObject (so name change is undoable)
                Undo.RecordObjects(new Object[] { blockItem, blockItem.gameObject }, "Change Sprite and Index");

                blockItem.SetSpriteChangeData(data.sprite, index);
                blockItem.name = $"Block#{index}";

                EditorUtility.SetDirty(blockItem.gameObject);
            }
        }
        public static void SyncStackOrderWithList(BlockBoxEditor box)
        {
            Transform stack = StackUtils.FindStack(box.transform);
            if (stack == null) return;

            if (stack.childCount != box.gameItems.Count)
            {
                Debug.LogWarning("Stack children count does not match gameItems count.");
                return;
            }

            for (int i = 0; i < box.gameItems.Count; i++)
            {
                var item = box.gameItems[i];
                Transform child = stack.GetChild(i);
                int colorIndex = item.items[0];


                Undo.RecordObject(child.gameObject, "Rename Block"); //  Explicitly track name change


                var blockItem = child.GetComponent<BlockEditorItem>();
                if (blockItem != null)
                {
                    blockItem.SetData(item.sprite, colorIndex, item.inVisible);
                    child.name = $"Block#{colorIndex}";
                }

                child.SetSiblingIndex(i);
            }
        }

        public static void UpdateVisibility(BlockBoxEditor box, int index, bool visible)
        {
            Transform stack = StackUtils.FindStack(box.transform);
            if (stack == null || index >= stack.childCount)
                return;

            var blockItem = stack.GetChild(index).GetComponent<BlockEditorItem>();
            if (blockItem != null)
            {
                // Record this block’s state for Undo
               // Undo.RecordObject(blockItem.gameObject, "Toggle Block Visibility");
                blockItem.SetVisibility(visible);
                EditorUtility.SetDirty(blockItem);
            }
        }
    }
}
#endif
