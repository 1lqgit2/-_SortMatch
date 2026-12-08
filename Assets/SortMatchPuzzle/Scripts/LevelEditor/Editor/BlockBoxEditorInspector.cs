#if UNITY_EDITOR
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CustomEditor(typeof(BlockBoxEditor))]
    public partial class BlockBoxEditorInspector : Editor
    {
        private const string MAIN_BOX_SETTINGS = "Main Box Settings";
        private const string BOX_SIZE = "Box Size";
        private const string ADD_NEW_BLOCK = "Add New Block";
        private const string GAME_BLOCKS = "Game Blocks";
        private const string LOCKED_BLOCKS = "Locked Blocks";

        private const string NO_MANAGER_FOUND = "No LevelEditorManager found in scene.";
        private const string NO_COLOR_PALETTE_FOUND = "No Color Palette found in LevelEditorManager.";

        private BlockBoxEditor box;
        private LevelEditorManager manager;
        private ReorderableList reorderableList;
        private ReorderableList lockObjectiveList;
        private int selectedTab = 0;
        public override void OnInspectorGUI()
        {
            box = (BlockBoxEditor)target;
            manager = Object.FindFirstObjectByType<LevelEditorManager>();

            if (manager == null)
            {
                EditorGUILayout.HelpBox(NO_MANAGER_FOUND, MessageType.Warning);
                return;
            }

            DrawMainSettings();

            EditorGUILayout.Space(10);

            DrawSpritePaletteGrid();

            EditorGUILayout.Space(10);

            DrawTabs(); // Tab header

            EditorGUILayout.Space(5);

            switch (selectedTab)
            {
                case 0:
                    DrawGameBlocksTab();
                    break;
                case 1:
                    DrawLockedBlocksTab();
                    break;
            }
        }
        private void DrawTabs()
        {
            GUIStyle tabStyle = new GUIStyle(EditorStyles.toolbarButton);
            GUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Toggle(selectedTab == 0, GAME_BLOCKS, tabStyle))
                selectedTab = 0;
            if (GUILayout.Toggle(selectedTab == 1, LOCKED_BLOCKS, tabStyle))
                selectedTab = 1;

            GUILayout.EndHorizontal();
        }

        private void DrawMainSettings()
        {
            EditorGUILayout.LabelField(MAIN_BOX_SETTINGS, EditorStyles.boldLabel);
            int newSize = EditorGUILayout.IntSlider(BOX_SIZE, box.size, 1, manager.MaxBoxSize);
            if (newSize != box.size)
            {
                Undo.RegisterFullObjectHierarchyUndo(box.gameObject, "Change Box Size");
                box.size = newSize;
                AdjustStackSize(box, newSize);

                box.UpdateBoxHeight(manager.BlockYoffset, manager.defaultOneBlockBoxSize);
                StackUtils.RearrangeBlocks(box, manager);
                EditorUtility.SetDirty(box);
            }
        }
        
        private void DrawSpritePaletteGrid()
        {
            if (manager == null || manager.colorPalette == null)
            {
                EditorGUILayout.HelpBox(NO_COLOR_PALETTE_FOUND, MessageType.Warning);
                return;
            }

            var palette = manager.colorPalette;
            int columns = 5;
            int index = 0;

            EditorGUILayout.LabelField(ADD_NEW_BLOCK, EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            while (index < palette.colorDataList.Count)
            {
                EditorGUILayout.BeginHorizontal();

                for (int i = 0; i < columns && index < palette.colorDataList.Count; i++, index++)
                {
                    var data = palette.colorDataList[index];
                    Sprite s = data.blockSprite;
                    if (s == null) return;

                    Texture2D preview = AssetPreview.GetAssetPreview(s);
                    if (preview == null)
                        preview = Texture2D.grayTexture;

                    // Just draw the sprite — no button, no box
                    GUILayout.Label(preview, GUILayout.Width(48), GUILayout.Height(48));

                    // If you still want it clickable:
                    Rect lastRect = GUILayoutUtility.GetLastRect();
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
                    {
                        BlockBoxEditor boxEditor = (BlockBoxEditor)target;

                        if (selectedTab == 0)
                        {
                            
                            boxEditor.SafeHierarchyChange(() =>
                            {
                                boxEditor.AddGameItemWithSprite(s, index, false, manager);
                            });
                        }
                        else
                        {
                            BlockLockEditor lockContainer = StackUtils.LockBoxContainer(boxEditor.transform);
                            if(lockContainer != null)
                            {
                                lockContainer.SafeHierarchyChange(() =>
                                {
                                    boxEditor.AddLockedItemWithSprite(s, index, 3, manager);
                                });
                            }
                        }

                        
                        Event.current.Use();
                    }
                }

                EditorGUILayout.EndHorizontal();
                GUILayout.Space(4);
            }
        }
    }
}
#endif

