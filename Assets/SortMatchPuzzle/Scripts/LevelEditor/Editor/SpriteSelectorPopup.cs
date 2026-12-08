using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SortMatchPuzzle
{
    public enum SpritePopupMode
    {
        GameBlock,
        LockedBlock
    }

    public class SpriteSelectorPopup : EditorWindow
    {
        private static SpriteSelectorPopup currentWindow;

        private static GameBlockItem targetGameItem;
        private static LockSlotObjective targetLockItem;
        private static BlockBoxEditor targetBox;
        private static SpritePopupMode popupMode;
        private LevelEditorManager manager;
        private Vector2 scrollPos;
        public static void Open(GameBlockItem item, BlockBoxEditor box)
        {
            popupMode = SpritePopupMode.GameBlock;
            targetGameItem = item;
            targetBox = box;
            ShowWindow();
        }

        public static void Open(LockSlotObjective item, BlockBoxEditor box)
        {
            popupMode = SpritePopupMode.LockedBlock;
            targetLockItem = item;
            targetBox = box;
            ShowWindow();
        }

        private static void ShowWindow()
        {
            if (currentWindow != null)
            {
                currentWindow.Close();
                currentWindow = null;
            }

            var window = CreateInstance<SpriteSelectorPopup>();
            window.titleContent = new GUIContent("Sprite Selector");

            if (Event.current != null)
            {
                Vector2 mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                window.position = new Rect(mousePos.x, mousePos.y, 360, 360);
            }
            else
            {
                window.position = new Rect(200, 200, 360, 360);
            }
            currentWindow = window;
            window.ShowUtility();
        }

        private void OnGUI()
        {
            manager = Object.FindFirstObjectByType<LevelEditorManager>();
            if (manager == null || manager.colorPalette == null)
            {
                EditorGUILayout.HelpBox("No valid LevelEditorManager or ColorPalette found in scene.", MessageType.Warning);
                return;
            }

            var palette = manager.colorPalette;
            GUILayout.Space(10);
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            GUILayout.Space(6);

            int columns = 5;
            int index = 0;

            while (index < palette.colorDataList.Count)
            {
                EditorGUILayout.BeginHorizontal();
                for (int i = 0; i < columns && index < palette.colorDataList.Count; i++, index++)
                {
                    var data = palette.colorDataList[index];
                    Sprite s = data.blockSprite;
                    if (s == null)
                        continue;

                    GUILayout.BeginVertical(GUILayout.Width(60));
                    {
                        Texture2D preview = AssetPreview.GetAssetPreview(s);
                        if (preview != null)
                        {
                            Rect buttonRect = GUILayoutUtility.GetRect(55, 55, GUILayout.Width(55), GUILayout.Height(55));
                            Rect borderRect = new Rect(buttonRect.x - 1, buttonRect.y - 1, buttonRect.width + 2, buttonRect.height + 2);

                            // Draw red border if selected
                            bool isSelected = popupMode == SpritePopupMode.GameBlock
                                ? (targetGameItem != null && targetGameItem.sprite == s)
                                : (targetLockItem != null && targetLockItem.sprite == s);

                            if (isSelected)
                                Handles.DrawSolidRectangleWithOutline(borderRect, Color.clear, Color.red);

                            // Sprite selection button
                            if (GUI.Button(buttonRect, preview))
                            {
                                HandleSpriteSelection(s, index);
                                Close();
                            }

                            GUILayout.Space(6);
                        }
                    }
                    GUILayout.EndVertical();
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }
        private void OnDestroy()
        {
            if (currentWindow == this)
                currentWindow = null;
        }
        private void HandleSpriteSelection(Sprite s, int index)
        {
            if (targetBox == null || s == null) return;

            switch (popupMode)
            {
                case SpritePopupMode.GameBlock:
                    Undo.RecordObject(targetBox, "Change Block Sprite");

                    targetGameItem.sprite = s;
                    if (targetGameItem.items == null || targetGameItem.items.Count == 0)
                        targetGameItem.items = new List<int> { index };
                    else
                        targetGameItem.items[0] = index;

                    GameItemUtils.SetBlockData(targetBox, index, targetGameItem);
                    
                    break;

                case SpritePopupMode.LockedBlock:
                    Undo.RecordObject(targetBox, "Change Block Sprite");

                    targetLockItem.sprite = s;
                    targetLockItem.colorIndex = index;
                    int itemIndex = targetBox.lockedItems.IndexOf(targetLockItem);
                    if (itemIndex >= 0)
                    {
                        LockItemUtils.UpdateGoalData(targetBox, itemIndex);
                    }
                    else
                    {
                        Debug.LogWarning("Selected LockSlotObjective not found in lockedItems list.");
                    }
                    
                    break;
            }

            EditorUtility.SetDirty(targetBox);
        }
    }
}
