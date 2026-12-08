using DG.DOTweenEditor;
using log4net.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SortMatchPuzzle
{
    public class LevelEditorWindow : EditorWindow
    {
        private const string WINDOW_TITLE = "Level Editor";
        private const string LEVEL_EDITOR_HEADER = "Level Editor";
        private const string ALL_LEVELS_HEADER = "All Levels";
        private const string LEVEL_EDITOR_SCENE_NAME = "LevelEditorScene";
        private const string MAIN_SCENE_PATH = "Assets/SortMatchPuzzle/Scenes/MainScene.unity";
        private const string LEVEL_EDITOR_SCENE_PATH = "Assets/SortMatchPuzzle/Scenes/LevelEditorScene.unity";

        private const string HELP_SCENE_REQUIRED = "LevelEditorScene scene required for level editor.";
        private const string HELP_NO_MANAGER = "No LevelEditorManager found in the scene.";
        private const string HELP_PLAYMODE_DISABLED = "The Level Editor is disabled while the game is running.\nPlease stop Play Mode to continue editing levels.";

        private const string BTN_OPEN_SCENE = "Open \"LevelEditorScene\" scene";
        private const string BTN_ADD_BOXES = "Add Block Boxes";
        private const string BTN_VALIDATE_LEVEL = "Validate Level";
        private const string BTN_SAVE_LEVEL = "Save Level";
        private const string BTN_PLAY_LEVEL = "Play Level";
        private const string BTN_CREATE_NEW = "Create New Level";
        private const string BTN_DELETE_LEVEL = "Delete Selected Level";

        private const string LABEL_LEVEL_INDEX = "Level Index";
        private const string LABEL_TOTAL_MOVES = "Total Moves";
        private const string LABEL_BLOCK_BOX_COUNT = "Block Box Count";
        private const string LABEL_BOX_SIZE = "Box Size";
        private const string LABEL_NO_LEVELS_FOUND = "No levels found";
        private const string LABEL_LEVEL_ITEM = "Level {0}";

        private const string ERROR_INVALID_LEVEL = "Invalid Level Index";
        private const string ERROR_INVALID_MOVES = "Invalid Total Moves";
        private const string MSG_ENTER_VALID_INDEX = "Please enter a valid Level Index greater than 0.";
        private const string MSG_ENTER_VALID_MOVES = "Please enter a valid Total Moves value greater than 0.";

        private const string DIALOG_TITLE_SAVE = "Unsaved Changes";
        private const string DIALOG_MSG_SAVE = "You have unsaved changes. Do you want to save before continuing?";
        private const string DIALOG_BTN_SAVE = "Save";
        private const string DIALOG_BTN_DONT_SAVE = "Don't Save";

        private const string DIALOG_TITLE_DELETE = "Confirm Delete";
        private const string DIALOG_MSG_DELETE = "Are you sure you want to delete Level {0}?";
        private const string DIALOG_BTN_DELETE = "Delete";
        private const string DIALOG_BTN_CANCEL = "Cancel";

        private const string DIALOG_TITLE_INVALID_DATA = "Invalid Data";
        private const string DIALOG_MSG_INVALID_DATA = "Cannot save: missing Level Index or Total Moves.";
        private const string DIALOG_BTN_OK = "OK";

        private const string DIALOG_TITLE_EDITOR_DISABLED = "Level Editor Disabled";
        private const string DIALOG_MSG_EDITOR_DISABLED = "Stop Play Mode before opening the Level Editor.";

        private LevelEditorManager manager;
        private int? levelIndex = null;
        private int? totalMoves = null;
        private int blockBoxCount = 1;
        private int blockBoxSize = 3;

        private bool initialized = false;
        private Vector2 scrollPos;
        private int currentPage = 0;
        private int levelsPerPage = 50;
        private float buttonHeight = 25f;
        private int selectedLevelIndex = -1;
        private int lastLevelsPerPage = -1;

        private List<AllItems> allLevels = new List<AllItems>();
        private AllItems pendingLevelSelect = null;
        private AllItems savedLevelState = null;

        private GUIStyle normalButtonStyle;
        private GUIStyle selectedButtonStyle;
        private Texture2D blueTex;

        [MenuItem("Tools/Level Editor")]
        public static void ShowWindow()
        {
            if (Application.isPlaying)
            {
                EditorUtility.DisplayDialog(DIALOG_TITLE_EDITOR_DISABLED,DIALOG_MSG_EDITOR_DISABLED,DIALOG_BTN_OK);
                return;
            }

            GetWindow<LevelEditorWindow>(WINDOW_TITLE);
        }
        private void OnEnable() => LoadAllLevels();
        private void OnDisable()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (!ConfirmSaveChanges())
                return;

            if (EditorSceneManager.GetActiveScene().path == LEVEL_EDITOR_SCENE_PATH)
                OpenScene(MAIN_SCENE_PATH);
        }
        private void OnGUI()
        {
            InitStyles();

            if (Application.isPlaying)
            {
                EditorGUILayout.HelpBox(HELP_PLAYMODE_DISABLED, MessageType.Warning);
                return;
            }

            manager = (LevelEditorManager)FindFirstObjectByType(typeof(LevelEditorManager));

            if (EditorSceneManager.GetActiveScene().name != LEVEL_EDITOR_SCENE_NAME)
            {
                DrawOpenEditorScene();
                return;
            }

            DrawLevelEditorUI();
        }
        private void DrawOpenEditorScene()
        {
            selectedLevelIndex = -1;
            savedLevelState = null;
            ClearAllData();
            EditorGUILayout.HelpBox(HELP_SCENE_REQUIRED, MessageType.Error);
            if (GUILayout.Button(BTN_OPEN_SCENE))
            {
                LoadAllLevels();
                OpenScene(LEVEL_EDITOR_SCENE_PATH);
            }
        }
        public static void OpenScene(string path) => EditorSceneManager.OpenScene(path);
        private void LoadAllLevels()
        {
            allLevels.Clear();
            TextAsset textAsset = Resources.Load<TextAsset>(Paths.GetAllLevels);
            if (textAsset != null)
            {
                try
                {
                    allLevels = JsonHelper.FromJson<AllItems>(textAsset.text).ToList();
                }
                catch
                {
                    Debug.LogError("Failed to parse AllLevels.json");
                }
            }
        }
        private bool ValidateLevelData()
        {
            if (levelIndex == null || levelIndex <= 0)
            {
                EditorUtility.DisplayDialog(ERROR_INVALID_LEVEL, MSG_ENTER_VALID_INDEX, "OK");
                return false;
            }

            if (totalMoves == null || totalMoves <= 0)
            {
                EditorUtility.DisplayDialog(ERROR_INVALID_MOVES, MSG_ENTER_VALID_MOVES, "OK");
                return false;
            }

            return true;
        }
        private bool ConfirmSaveChanges()
        {
            //var activeScene = EditorSceneManager.GetActiveScene();

            if (levelIndex.HasValue && totalMoves.HasValue)
                manager.PrepareCurrentLevelData(levelIndex.Value, totalMoves.Value);

            bool hasUnsaved = HasLevelChanged();// || activeScene.isDirty;
            if (!hasUnsaved) return true;

            bool shouldSave = EditorUtility.DisplayDialog(DIALOG_TITLE_SAVE, DIALOG_MSG_SAVE, DIALOG_BTN_SAVE, DIALOG_BTN_DONT_SAVE);

            if (shouldSave)
            {
                if (levelIndex.HasValue && totalMoves.HasValue)
                {
                    if (!ValidateLevelData()) return false;

                    if (manager.SaveLevel(levelIndex.Value, totalMoves.Value))
                    {
                        LoadAllLevels();
                        savedLevelState = JsonUtility.FromJson<AllItems>(JsonUtility.ToJson(manager.currentLevel));
                        return true;
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog(DIALOG_TITLE_INVALID_DATA,DIALOG_MSG_INVALID_DATA,DIALOG_BTN_OK);
                    return false;
                }
            }
            else
            {
                savedLevelState = JsonUtility.FromJson<AllItems>(JsonUtility.ToJson(manager.currentLevel));
                return true;
            }

            return false;
        }
        private bool HasLevelChanged()
        {
            if (savedLevelState == null || manager.currentLevel == null) return false;

            var savedLevel = JsonUtility.FromJson<AllItems>(JsonUtility.ToJson(savedLevelState));
            var currentLevel = JsonUtility.FromJson<AllItems>(JsonUtility.ToJson(manager.currentLevel));

            savedLevel.undoMoves = null;
            currentLevel.undoMoves = null;

            return JsonUtility.ToJson(savedLevel) != JsonUtility.ToJson(currentLevel);
        }
        private void DrawLevelEditorUI()
        {
            EditorGUILayout.BeginHorizontal();
            DrawLevelListPanel();
            DrawLevelEditorPanel();
            EditorGUILayout.EndHorizontal();
        }
        private void DrawLevelEditorPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            GUILayout.Label(LEVEL_EDITOR_HEADER, EditorStyles.boldLabel);
            GUILayout.Space(10);

            if (manager == null)
            {
                EditorGUILayout.HelpBox(HELP_NO_MANAGER, MessageType.Warning);
                EditorGUILayout.EndVertical();
                return;
            }

            if (!initialized)
            {
                initialized = true;
                ClearAllData();
                manager.SetTopBarData(0, 0);
            }

            // Level Index 
            EditorGUI.BeginChangeCheck();
            string levelIndexStr = EditorGUILayout.TextField(LABEL_LEVEL_INDEX, levelIndex?.ToString() ?? "");
            if (EditorGUI.EndChangeCheck())
            {
                if (string.IsNullOrEmpty(levelIndexStr))
                {
                    levelIndex = null;
                }
                else if (int.TryParse(levelIndexStr, out int newLevelIndex))
                {
                    levelIndex = Mathf.Max(1, newLevelIndex);
                    manager.SetTopBarData(levelIndex.Value, totalMoves ?? 0);
                    EditorUtility.SetDirty(manager);

                    // --- Deselect levels list button if levelIndex doesn't exist ---
                    if (allLevels == null || allLevels.Count == 0 ||
                        !allLevels.Any(l => l.levelIndex == levelIndex.Value))
                    {
                        selectedLevelIndex = -1;
                        Repaint();
                    }

                }
            }

            // Total Moves
            EditorGUI.BeginChangeCheck();
            string totalMovesStr = EditorGUILayout.TextField(LABEL_TOTAL_MOVES, totalMoves?.ToString() ?? "");

            if (EditorGUI.EndChangeCheck())
            {
                if (string.IsNullOrEmpty(totalMovesStr))
                {
                    totalMoves = null;
                }
                else if (int.TryParse(totalMovesStr, out int newMoves))
                {
                    totalMoves = Mathf.Max(1, newMoves);
                    manager.SetTopBarData(levelIndex ?? 0, totalMoves.Value);
                    EditorUtility.SetDirty(manager);
                }
            }

            GUILayout.Space(10);

            // --- Box Settings ---
            blockBoxCount = EditorGUILayout.IntField(LABEL_BLOCK_BOX_COUNT, blockBoxCount);
            blockBoxSize = EditorGUILayout.IntSlider(LABEL_BOX_SIZE, blockBoxSize, 1, manager.MaxBoxSize);

            GUILayout.Space(10);

            if (GUILayout.Button(BTN_ADD_BOXES, GUILayout.Height(buttonHeight)))
            {
                if(savedLevelState == null)
                {
                    savedLevelState = new AllItems();
                }
                manager.AddBlockBoxes(blockBoxCount, blockBoxSize);
                EditorUtility.SetDirty(manager);
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            GUILayout.Space(5);

            if (GUILayout.Button(BTN_VALIDATE_LEVEL, GUILayout.Height(buttonHeight)))
            {
                if (!ValidateLevelData())
                {
                    EditorGUILayout.EndVertical();
                    return;
                }

                if (manager.ValidateLevel(levelIndex.Value, totalMoves.Value))
                    Debug.Log("Level validation successful!");
            }

            GUILayout.Space(5);
            // --- Save Level ---
            if (GUILayout.Button(BTN_SAVE_LEVEL, GUILayout.Height(buttonHeight)))
            {
                if (!ValidateLevelData())
                {
                    EditorGUILayout.EndVertical();
                    return;
                }

                if (!manager.SaveLevel(levelIndex.Value, totalMoves.Value))
                {
                    EditorGUILayout.EndVertical();
                    return;
                }

                LoadAllLevels();
                savedLevelState = JsonUtility.FromJson<AllItems>(JsonUtility.ToJson(manager.currentLevel));
                selectedLevelIndex = allLevels.FindIndex(l => l.levelIndex == levelIndex.Value);
                currentPage = selectedLevelIndex / levelsPerPage;
                DeleteCurrentLevelFile();
                Repaint();
                Undo.ClearAll();
            }

            GUILayout.Space(5);

            // --- Play Level (only if exists in AllLevels.json) ---
            bool levelExists = (levelIndex != null && allLevels.Any(l => l.levelIndex == levelIndex.Value));

            GUI.enabled = levelExists;
            if (GUILayout.Button(BTN_PLAY_LEVEL, GUILayout.Height(buttonHeight)))
            {
                if (!ConfirmSaveChanges())
                {
                    EditorGUILayout.EndVertical();
                    return;
                }

                PlayLevel();
            }
            GUI.enabled = true;
            EditorGUILayout.EndVertical();
        }
        public void PlayLevel()
        {
            AssetDatabase.SaveAssets();

            this.Close();

            var path = Paths.CurrentLevel;

            if (File.Exists(path))
            {
                File.Delete(path);
            }
            GameManager.LevelIndex = levelIndex.Value;
            OpenScene(MAIN_SCENE_PATH);

            EditorApplication.isPlaying = true;
        }
        private void InitStyles()
        {
            if (blueTex == null)
            {
                blueTex = new Texture2D(1, 1);
                blueTex.hideFlags = HideFlags.HideAndDontSave;
                blueTex.SetPixel(0, 0, new Color(0.18f, 0.36f, 0.76f));
                blueTex.Apply();
            }

            normalButtonStyle ??= new GUIStyle(GUI.skin.button)
            {
                normal = { textColor = Color.white }
            };

            selectedButtonStyle ??= new GUIStyle(GUI.skin.button)
            {
                normal = { background = blueTex, textColor = Color.white },
                hover = { background = blueTex, textColor = Color.white },
                active = { background = blueTex, textColor = Color.white },
                focused = { background = blueTex, textColor = Color.white },
                alignment = TextAnchor.MiddleCenter
            };
        }
        private void OnSelectLevel(AllItems level)
        {
            levelIndex = level.levelIndex;
            totalMoves = level.levelMeta?.levelConditions?.totalMoves ?? 0;

            if (manager != null)
            {
                // clear and generate scene prefabs
                manager.LoadLevelFromData(level);
                manager.SetTopBarData(levelIndex.Value, totalMoves.Value);
            }
        }
        private void DeleteCurrentLevelFile()
        {
            var path = Paths.CurrentLevel;
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                AllItems levelPrototype = JsonUtility.FromJson<AllItems>(json);
                if (levelIndex.Value == levelPrototype.levelIndex)
                {
                    File.Delete(path);
                }
            }
            
        }
        //Left Levels Scroll

        private void DrawLevelListPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(200));
            GUILayout.Label(ALL_LEVELS_HEADER, EditorStyles.boldLabel);
            GUILayout.Space(5);

            // Dynamically calculate levelsPerPage based on available height
            CalculateLevelsPerPage();

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            if (allLevels != null && allLevels.Count > 0)
            {
                int start = currentPage * levelsPerPage;
                int end = Mathf.Min(start + levelsPerPage, allLevels.Count);


                //if (selectedLevelIndex != -1 &&
                //(selectedLevelIndex < start || selectedLevelIndex >= end))
                //{
                //    selectedLevelIndex = -1;
                //}


                for (int i = start; i < end; i++)
                {
                    var level = allLevels[i];

                    bool isSelected = (selectedLevelIndex == i);

                    GUIStyle style = isSelected ? selectedButtonStyle : normalButtonStyle;

                    //ListItemButton
                    if (GUILayout.Button(string.Format(LABEL_LEVEL_ITEM, level.levelIndex), style, GUILayout.Height(buttonHeight)))
                    {
                        GUI.FocusControl(null);

                        if (selectedLevelIndex != i)
                        {
                            if (!ConfirmSaveChanges())
                            {
                                EditorGUILayout.EndScrollView();
                                EditorGUILayout.EndVertical();
                                return;
                            }
                            savedLevelState = level;
                            pendingLevelSelect = level;
                            selectedLevelIndex = i;
                        }
                    }
                }
            }
            else
            {
                GUILayout.Label(LABEL_NO_LEVELS_FOUND);
            }

            EditorGUILayout.EndScrollView();

            GUILayout.Space(8);

            DrawPaginationBar();

            GUILayout.Space(5);

            if (GUILayout.Button(BTN_CREATE_NEW, GUILayout.Height(25)))
            {
                GUI.FocusControl(null);

                if (!ConfirmSaveChanges())
                {
                    EditorGUILayout.EndVertical();
                    return;
                }

                
                ClearAllData();
                selectedLevelIndex = -1;
                pendingLevelSelect = null;


                if (allLevels != null && allLevels.Count > 0)
                {
                    levelIndex = allLevels.Max(l => l.levelIndex) + 1;
                    currentPage = allLevels.Count / levelsPerPage; // jump to last page
                }
                else
                {
                    levelIndex = 1;
                    currentPage = 0;
                }

                totalMoves = 10; // optional default
                if (manager != null)
                    manager.SetTopBarData(levelIndex.Value, totalMoves.Value);

                savedLevelState = null;
                Repaint();
                SceneView.RepaintAll();
                Undo.ClearAll();
            }

            // Always show the Delete button, but disable it if no level is selected
            GUI.enabled = (selectedLevelIndex >= 0);

            if (GUILayout.Button(BTN_DELETE_LEVEL, GUILayout.Height(25)))
            {
                if (selectedLevelIndex >= 0 &&
                    EditorUtility.DisplayDialog(
                        DIALOG_TITLE_DELETE,
                        string.Format(DIALOG_MSG_DELETE, levelIndex),
                        DIALOG_BTN_DELETE,
                        DIALOG_BTN_CANCEL))
                {
                    manager.DeleteSelectedLevel(levelIndex.Value);
                    manager.SetTopBarData(0, 0);
                    ClearAllData();
                    LoadAllLevels();
                    selectedLevelIndex = -1;
                    savedLevelState = null;
                    pendingLevelSelect = null;
                    Repaint();
                    SceneView.RepaintAll();
                    Undo.ClearAll();
                    EditorUtility.SetDirty(manager);
                }
            }

            // Re-enable GUI for other controls
            GUI.enabled = true;
            GUILayout.Space(5);
            EditorGUILayout.EndVertical();

            if (pendingLevelSelect != null)
            {
                OnSelectLevel(pendingLevelSelect);
                pendingLevelSelect = null; // extra safety
                Repaint();
                Undo.ClearAll();
            }
        }
        private void CalculateLevelsPerPage()
        {
            float windowHeight = position.height;
            float reservedHeight = 120f;
            float availableHeight = Mathf.Max(0, windowHeight - reservedHeight);

            levelsPerPage = Mathf.Max(1, Mathf.FloorToInt(availableHeight / buttonHeight));

            // If levelsPerPage changed, recalc currentPage to keep same level visible
            if (levelsPerPage != lastLevelsPerPage && selectedLevelIndex >= 0)
            {
                currentPage = selectedLevelIndex / levelsPerPage;
            }

            // Clamp to valid page range
            int totalPages = GetTotalPages();
            if (currentPage >= totalPages)
                currentPage = Mathf.Max(0, totalPages - 1);

            lastLevelsPerPage = levelsPerPage;
        }
        private void DrawPaginationBar()
        {
            int totalPages = GetTotalPages();

            EditorGUILayout.BeginHorizontal(GUILayout.Height(25));

            GUI.enabled = currentPage > 0;
            if (GUILayout.Button("<<", GUILayout.Width(35)))
            {
                currentPage = 0;
               // CheckSelectionVisibility();
            }
            if (GUILayout.Button("<", GUILayout.Width(35)))
            {
                currentPage--;
               // CheckSelectionVisibility();
            }
            GUI.enabled = true;

            GUILayout.FlexibleSpace();
            GUILayout.Label($"{currentPage + 1} / {totalPages}", GUILayout.Width(60), GUILayout.ExpandWidth(false));
            GUILayout.FlexibleSpace();

            GUI.enabled = (currentPage + 1) < totalPages;
            if (GUILayout.Button(">", GUILayout.Width(35)))
            {
                currentPage++;
            }
            if (GUILayout.Button(">>", GUILayout.Width(35)))
            {
                currentPage = totalPages - 1;
            }
            GUI.enabled = true;

            EditorGUILayout.EndHorizontal();
        }
        private int GetTotalPages()
        {
            if (allLevels == null || allLevels.Count == 0)
                return 1;

            return Mathf.CeilToInt(allLevels.Count / (float)levelsPerPage);
        }
        private void ClearAllData()
        {
            if (manager != null)
            {
                manager.ClearAll();
            }
            levelIndex = null;
            totalMoves = null;
            blockBoxCount = 1;
            blockBoxSize = 3;
        }
    }
}