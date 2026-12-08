#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SortMatchPuzzle
{
    public partial class BlockBoxEditorInspector
    {
        private void DrawGameBlocksTab()
        {
            SetupReorderableList();
            DrawGameItemSection();
        }
        
        private void SetupReorderableList()
        {
            if (reorderableList == null)
            {
                reorderableList = new ReorderableList(box.gameItems, typeof(GameBlockItem), true, true, false, false);
                reorderableList.elementHeight = 24f;
                reorderableList.drawHeaderCallback = (Rect rect) =>
                {
                    DrawGameItemHeader(rect);
                };

                reorderableList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
                {
                    if (box.gameItems == null || index < 0 || index >= box.gameItems.Count)
                        return;

                    DrawGameItemRowGUI(rect, index);
                };
                reorderableList.onReorderCallback = _ =>
                {
                    Undo.RecordObject(box, "Reorder Game Items");
                    Undo.RegisterFullObjectHierarchyUndo(StackUtils.FindStack(box.transform), "Reorder Stack");

                    GameItemUtils.SyncStackOrderWithList(box);
                    StackUtils.RearrangeBlocks(box, manager);
                    box.CaptureStackChildNames();
                    EditorUtility.SetDirty(box);
                };
            }
        }
        private void DrawGameItemHeader(Rect rect)
        {
            float x = rect.x + 10;
            float y = rect.y + 2;

            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), "Color Index", EditorStyles.boldLabel);
            x += 80;
            EditorGUI.LabelField(new Rect(x, y, 60, EditorGUIUtility.singleLineHeight), "Sprite", EditorStyles.boldLabel);
            x += 60;
            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), "InVisible", EditorStyles.boldLabel);
            x += 80;
            EditorGUI.LabelField(new Rect(x, y, 60, EditorGUIUtility.singleLineHeight), "Remove", EditorStyles.boldLabel);
        }
        private void DrawGameItemSection()
        {

            EditorGUILayout.LabelField("Game Items", EditorStyles.boldLabel);

            reorderableList.DoLayoutList();
        }
        private void DrawGameItemRowGUI(Rect rect, int index)
        {
            var item = box.gameItems[index];
            float x = rect.x + 10;
            float y = rect.y + 2;

            // --- Color Index ---
            EditorGUI.LabelField(new Rect(x, y, 80, EditorGUIUtility.singleLineHeight), item.items[0].ToString());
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

            // --- InVisible Toggle ---
            bool newVisible = GUI.Toggle(new Rect(x + 25, y + 5, 20, 20), item.inVisible, GUIContent.none);
            if (newVisible != item.inVisible)
            {
                Undo.RecordObject(box, "Toggle Item Visibility");
                item.inVisible = newVisible;
                EditorUtility.SetDirty(box);
                GameItemUtils.UpdateVisibility(box, index, newVisible);
            }
            x += 80;

            // --- Remove Button ---
            if (GUI.Button(new Rect(x + 12, y, 24, 24), "✕"))
            {
                Undo.RecordObject(box, "Remove Game Item");
                box.SafeHierarchyChange(() =>
                {
                    GameItemUtils.RemovePrefabFromStack(box, index);
                    RemoveGameItem(index);
                    StackUtils.RearrangeBlocks(box, manager);
                    box.CaptureStackChildNames();
                });
               
                EditorUtility.SetDirty(box);
            }
        }
        private void AdjustStackSize(BlockBoxEditor box, int newSize)
        {
            Transform stack = StackUtils.FindStack(box.transform);
            if (stack == null)
            {
                Debug.LogWarning("Stack not found inside BlockBoxEditor.");
                return;
            }

            int currentCount = stack.childCount;
            if (currentCount > newSize)
            {
                for (int i = currentCount - 1; i >= newSize; i--)
                {
                    GameObject toRemove = stack.GetChild(i).gameObject;
                    Undo.DestroyObjectImmediate(toRemove);
                    Debug.Log($"Removed extra GameItem {i} from Stack.");
                    RemoveGameItem(i);
                }
            }
        }
        
        //  Remove GameItem
        public void RemoveGameItem(int i)
        {
            if (box.gameItems != null && i < box.gameItems.Count)
            {
                Undo.RecordObject(box, "Remove Game Item");
                box.gameItems.RemoveAt(i);
                RefreshReorderableList();
                EditorUtility.SetDirty(box);
            }
        }
        private void RefreshReorderableList()
        {
            if (reorderableList != null)
            {
                reorderableList.list = box.gameItems; // rebind data source
            }
            Repaint(); // force redraw of inspector
        }
    }
}
#endif