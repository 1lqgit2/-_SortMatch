#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SortMatchPuzzle
{
    public partial class BlockBoxEditorInspector
    {
        private void DrawLockedBlocksTab()
        {
            SetupLockObjectiveList();
            DrawLockObjectiveSection();
        }
        private void DrawLockObjectiveSection()
        {
            EditorGUILayout.LabelField("Lock Slot Objectives", EditorStyles.boldLabel);
            lockObjectiveList.DoLayoutList();
        }
        private void SetupLockObjectiveList()
        {
            if (lockObjectiveList == null)
            {
                lockObjectiveList = new ReorderableList(box.lockedItems, typeof(LockSlotObjective), true, true, false, false);
                lockObjectiveList.elementHeight = 24f;
                lockObjectiveList.drawHeaderCallback = (Rect rect) =>
                {
                    DrawLockedItemHeader(rect);
                };

                lockObjectiveList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
                {
                    if (box.lockedItems == null || index < 0 || index >= box.lockedItems.Count)
                        return;

                    DrawLockedRowGUI(rect, index);
                };
                lockObjectiveList.onReorderCallback = _ =>
                {
                    var lockContainer = StackUtils.LockBoxContainer(box.transform);
                    if (lockContainer == null)
                        return;

                    // Record undo for both hierarchy (for reordering) and data
                    Undo.RegisterFullObjectHierarchyUndo(lockContainer.gameObject, "Reorder Locked Objectives");
                    Undo.RecordObject(box, "Reorder Locked Items");

                    LockItemUtils.SyncLockedStackOrderWithList(box);
                    StackUtils.RearrangeLockedBlocks(box, manager);
                    lockContainer.CaptureGoalChildNames();

                    EditorUtility.SetDirty(lockContainer.gameObject);
                    EditorUtility.SetDirty(box);
                };
            }
        }

        private void DrawLockedItemHeader(Rect rect)
        {
            float x = rect.x + 10;
            float y = rect.y + 2;

            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), "Color Index", EditorStyles.boldLabel);
            x += 80;
            EditorGUI.LabelField(new Rect(x, y, 60, EditorGUIUtility.singleLineHeight), "Sprite", EditorStyles.boldLabel);
            x += 60;
            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), "Count", EditorStyles.boldLabel);
            x += 80;
            EditorGUI.LabelField(new Rect(x, y, 60, EditorGUIUtility.singleLineHeight), "Remove", EditorStyles.boldLabel);
        }
        private void DrawLockedRowGUI(Rect rect, int index)
        {
            var item = box.lockedItems[index];
            float x = rect.x + 10;
            float y = rect.y + 2;

            // --- Color Index ---
            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), item.colorIndex.ToString());
            x += 80;

            // --- Sprite ---
            Texture2D preview = item.sprite ? AssetPreview.GetAssetPreview(item.sprite) : Texture2D.grayTexture;

            // Draw only the sprite texture (no button style)
            GUI.DrawTexture(new Rect(x, y, 24, 24), preview, ScaleMode.ScaleToFit);

            // Make it clickable manually
            Rect spriteRect = new Rect(x, y, 24, 24);
            if (Event.current.type == EventType.MouseDown && spriteRect.Contains(Event.current.mousePosition))
            {
                SpriteSelectorPopup.Open(item, box);
                Event.current.Use();
            }
            x += 60;

            // --- Count Field ---
            int newCount = EditorGUI.IntField(new Rect(x + 10, y + 2, 50, 18), item.count);
            if (newCount != item.count)
            {
                if (newCount < 1)
                    newCount = 1; // prevent 0 or negative values

                Undo.RecordObject(box, "Change Item Count");
                item.count = Mathf.Max(0, newCount); // avoid negative values
                LockItemUtils.UpdateGoalData(box, index);
                EditorUtility.SetDirty(box);
            }
            x += 80;


            // --- Remove Button ---
            if (GUI.Button(new Rect(x + 12, y, 24, 24), "✕"))
            {
                Undo.RecordObject(box, "Remove Lock Item");

                BlockLockEditor lockContainer = StackUtils.LockBoxContainer(box.transform);
                if (lockContainer != null)
                {
                    lockContainer.SafeHierarchyChange(() =>
                    {
                        LockItemUtils.RemovePrefabFromStack(box, index);
                        RemoveLockedItem(index);
                        StackUtils.RearrangeLockedBlocks(box, manager);
                    });
                }
                EditorUtility.SetDirty(box);
            }
        }

        // Remove GameItem
        private void RemoveLockedItem(int i)
        {
            if (box.lockedItems != null && i < box.lockedItems.Count)
            {
                Undo.RecordObject(box, "Remove Game Item");
                box.lockedItems.RemoveAt(i);
                RefreshLockedList();
                EditorUtility.SetDirty(box);
            }
        }
        private void RefreshLockedList()
        {
            if (lockObjectiveList != null)
            {
                lockObjectiveList.list = box.lockedItems; // rebind data source
            }
            Repaint(); // force redraw of inspector
        }
    }
}
#endif