#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

namespace SortMatchPuzzle
{
    public partial class LevelEditorManager : MonoBehaviour
    {

        [Header("References")]
        public ColorPalette colorPalette;

        [SerializeField] private TMP_Text levelIndex;
        [SerializeField] private TMP_Text totalMoves;

        public Transform LevelParent;
        public GameObject BlockBoxEditorPrefab;
        public GameObject BlockEditorPrefab;

        [Header("Editor Block Spacing Settings")]
        public int MaxBoxSize = 12;
        public float BlockYoffset = 1.01f;
        public float BlockZoffset = 0.5f;
        [SerializeField] public float defaultOneBlockBoxSize = 1.63f;

        public AllItems currentLevel = new AllItems();
        private readonly string allLevelsJson = Path.Combine(Application.dataPath, "SortMatchPuzzle/Resources/JsonFiles/AllLevels.json");

        public void AddBlockBoxes(int count, int size)
        {
            if (BlockBoxEditorPrefab == null)
            {
                Debug.LogError("BlockBoxEditorPrefab not assigned!");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                float spacing = 1.5f; // match JSON spacing
                float startX = -((count - 1) * spacing) / 2f; // center align
                Vector3 pos = new Vector3(startX + i * spacing, -1.5f, 0); // match Y = -1.5
                GameObject box = (GameObject)PrefabUtility.InstantiatePrefab(BlockBoxEditorPrefab, LevelParent);
                Undo.RegisterCreatedObjectUndo(box, "Add Block Box");

                box.transform.localPosition = pos;

                int index = LevelParent.childCount;
                box.name = $"BlockBox#{index}";

                BlockBoxEditor blockBoxEditor = box.GetComponent<BlockBoxEditor>();
                if(blockBoxEditor != null)
                {
                    blockBoxEditor.SetData(size);
                }

                blockBoxEditor.UpdateBoxHeight(BlockYoffset, defaultOneBlockBoxSize);
            }

            EditorUtility.SetDirty(LevelParent);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }
        public void SetTopBarData(int level, int moves)
        {
            levelIndex.text = $"Level {level.ToString()}";
            totalMoves.text = $"{moves.ToString()}";
        }
        public bool ValidateLevel(int levelIndex, int totalMoves)
        {
            if (LevelParent == null || LevelParent.childCount == 0)
            {
                Debug.LogError("No block boxes found under LevelParent. Cannot validate level.");
                return false;
            }

            // Prepare and validate level data
            PrepareCurrentLevelData(levelIndex, totalMoves);

            if (!ValidatePreparedLevel(ref currentLevel, levelIndex, totalMoves))
            {
                Debug.LogError("Level validation failed. Fix the issues before saving.");
                return false;
            }

            return true;
        }
        public bool SaveLevel(int levelIndex, int totalMoves)
        {
            if (!ValidateLevel(levelIndex, totalMoves))
            {
                return false;
            }

            SaveJsonLevel(levelIndex);
            
            return true;
        }
        public void PrepareCurrentLevelData(int levelIndex, int totalMoves)
        {
            bool hasLockedSlots = false;
            bool hasInvisibleBlocks = false;

            currentLevel = new AllItems();
            currentLevel.levelIndex = levelIndex;

            // Meta info
            currentLevel.levelMeta = new LevelMeta();
            currentLevel.levelMeta.levelConditions = new LevelConditions();
            currentLevel.levelMeta.levelConditions.totalTime = -1;
            currentLevel.levelMeta.levelConditions.totalMoves = totalMoves;
            currentLevel.levelMeta.levelConditions.totalObjectives = CalculateTotalObjectives();

            // Slots
            currentLevel.slots = new SlotsWrapper();
            currentLevel.slots.slots = new List<Slot>();

            foreach (Transform child in LevelParent)
            {
                BlockBoxEditor box = child.GetComponent<BlockBoxEditor>();
                if (box == null) continue;

                int childIndex = child.GetSiblingIndex();

                Slot slot = new Slot();
                slot.type = 1;
                slot.index = childIndex;
                slot.size = box.size;

                slot.position = new Position
                {
                    x = box.transform.position.x,
                    y = box.transform.position.y,
                    z = box.transform.position.z
                };
                //Debug.Log($"Set Position: {childIndex},  { slot.position.x}:{slot.position.y}:{slot.position.z}");
                slot.rotation = new Rotation
                {
                    x = box.transform.localEulerAngles.x,
                    y = box.transform.localEulerAngles.y,
                    z = box.transform.localEulerAngles.z
                };

                // Fill items
                slot.gameItems = AddSlotItems(box);

                // Check if this slot contains any invisible (-2) item
                foreach (var item in slot.gameItems)
                {
                    if (item.items.Contains(-2))
                    {
                        hasInvisibleBlocks = true;
                        break; // we can stop checking this slot
                    }
                }

                // Optional: per-slot objectives
                slot.slotObjectives = AddLockedSlotItems(box);

                if (slot.slotObjectives != null && slot.slotObjectives.Count > 0)
                    hasLockedSlots = true;

                currentLevel.slots.slots.Add(slot);
            }

            //  Set difficulty
            if (hasLockedSlots)
                currentLevel.levelMeta.difficulty = 2; // Hard
            else if (hasInvisibleBlocks)
                currentLevel.levelMeta.difficulty = 1; // Medium
            else
                currentLevel.levelMeta.difficulty = 0; // Easy
        }
        private List<TotalObjective> AddLockedSlotItems(BlockBoxEditor box)
        {
            List<TotalObjective> slotItems = new List<TotalObjective>();

            // Find lock container inside this box
            Transform lockContainer = box.transform.Find("LockContainer");
            if (lockContainer == null) return slotItems;

            // Get BlockLockEditor from container
            BlockLockEditor blockLockEditor = lockContainer.GetComponent<BlockLockEditor>();
            if (blockLockEditor == null) return slotItems;

            // If there’s a GoalBoxContainer inside lock
            if (blockLockEditor.GoalBoxContainer != null)
            {
                foreach (Transform child in blockLockEditor.GoalBoxContainer)
                {
                    GoalBlockEditor goalBlockEditor = child.GetComponent<GoalBlockEditor>();
                    if (goalBlockEditor == null) continue;

                    // Create and fill objective data
                    TotalObjective gItem = new TotalObjective();
                    gItem.objective = goalBlockEditor.Index; // your color or target ID
                    int countValue = 0;
                    if (goalBlockEditor.GoalText != null)
                        int.TryParse(goalBlockEditor.GoalText.text, out countValue);

                    gItem.count = countValue;

                    slotItems.Add(gItem);
                }
            }

            return slotItems;
        }

        private List<GameItem> AddSlotItems(BlockBoxEditor box)
        {
            List<GameItem> slotItems = new List<GameItem>();

            Transform stackParent = box.transform.Find("Stack"); // or use your helper: FindStack(box.transform)
            if (stackParent == null) return slotItems;

            int totalSize = box.size; // expected stack count
            int actualBlocks = stackParent.childCount;

            for (int i = 0; i < totalSize; i++)
            {
                GameItem gItem = new GameItem();
                gItem.items = new List<int>();

                if (i < actualBlocks)
                {
                    Transform block = stackParent.GetChild(i);
                    BlockEditorItem blockData = block.GetComponent<BlockEditorItem>();

                    if (blockData != null)
                    {
                        int colorIndex = blockData.Index;

                        // check invisible
                        if (blockData.InvisibleImage != null && blockData.InvisibleImage.color.a == 1f)
                        {
                            gItem.items.Add(colorIndex);
                            gItem.items.Add(-2);
                        }
                        else
                        {
                            gItem.items.Add(colorIndex);
                        }
                    }
                    else
                    {
                        gItem.items.Add(-1);
                    }
                }
                else
                {
                    // fill with -1 if no child
                    gItem.items.Add(-1);
                }

                slotItems.Add(gItem);
            }

            return slotItems;
        }


        private List<TotalObjective> CalculateTotalObjectives()
        {
            Dictionary<int, int> colorCountDict = new Dictionary<int, int>();

            foreach (Transform child in LevelParent)
            {
                Transform stackParent = child.Find("Stack");
                if (stackParent == null) continue;

                foreach (Transform block in stackParent)
                {
                    BlockEditorItem blockData = block.GetComponent<BlockEditorItem>();
                    if (blockData == null) continue;

                    int colorIndex = blockData.Index;

                    if (colorCountDict.ContainsKey(colorIndex))
                        colorCountDict[colorIndex]++;
                    else
                        colorCountDict[colorIndex] = 1;
                }
            }

            List<TotalObjective> totalObjectives = new List<TotalObjective>();

            foreach (var kvp in colorCountDict)
            {
                TotalObjective obj = new TotalObjective
                {
                    objective = kvp.Key,
                    count = kvp.Value
                };
                totalObjectives.Add(obj);
            }

            return totalObjectives;
        }
        
        public void SaveJsonLevel(int levelIndex)
        {
            if (!File.Exists(allLevelsJson))
            {
                Debug.LogError("AllLevels.json not found at: " + allLevelsJson);
                return;
            }

            // Load all existing levels
            string jsonText = File.ReadAllText(allLevelsJson);
            List<AllItems> allLevelsList = new List<AllItems>();

            try
            {
                allLevelsList = JsonHelper.FromJson<AllItems>(jsonText).ToList();
            }
            catch
            {
                Debug.LogError("Failed to parse AllLevels.json");
            }

            // Update or add new level
            int existingIndex = allLevelsList.FindIndex(l => l.levelIndex == levelIndex);
            if (existingIndex != -1)
            {
                currentLevel.undoMoves = allLevelsList[existingIndex].undoMoves;
                allLevelsList[existingIndex] = currentLevel;
                Debug.Log($"Updated Level {levelIndex} in AllLevels.json");
            }
            else
            {
                allLevelsList.Add(currentLevel);
                Debug.Log($"Added new Level {levelIndex} to AllLevels.json");
            }

            // Convert back to JSON
            string newJson = JsonHelper.ToJson(allLevelsList.ToArray(), true);

            // Write directly to the same file inside Resources
            File.WriteAllText(allLevelsJson, newJson);

#if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
#endif

        }
        public void DeleteSelectedLevel(int levelIndex)
        {
            if (!File.Exists(allLevelsJson))
            {
                Debug.LogError("AllLevels.json not found at: " + allLevelsJson);
                return;
            }

            // Read and parse all levels
            string jsonText = File.ReadAllText(allLevelsJson);
            List<AllItems> allLevelsList = new List<AllItems>();

            try
            {
                allLevelsList = JsonHelper.FromJson<AllItems>(jsonText).ToList();
            }
            catch
            {
                Debug.LogError("Failed to parse AllLevels.json");
                return;
            }

            // Find the level to delete
            int removeIndex = allLevelsList.FindIndex(l => l.levelIndex == levelIndex);
            if (removeIndex != -1)
            {
                allLevelsList.RemoveAt(removeIndex);
                Debug.Log($"Deleted Level {levelIndex} successfully!");
            }
            else
            {
                Debug.LogWarning($" Level {levelIndex} not found in AllLevels.json.");
                return;
            }

            // Save updated list back to file
            string updatedJson = JsonHelper.ToJson(allLevelsList.ToArray(), true);
            File.WriteAllText(allLevelsJson, updatedJson);

#if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
#endif

            Debug.Log("AllLevels.json successfully updated after deletion at: " + allLevelsJson);
        }
        public void ClearAll()
        {
            if (LevelParent == null || BlockBoxEditorPrefab == null)
            {
                Debug.LogError("LevelParent or BlockBoxEditorPrefab not assigned in LevelEditorManager!");
                return;
            }

            // --- Clear existing boxes ---
            for (int i = LevelParent.childCount - 1; i >= 0; i--)
            {
                Undo.DestroyObjectImmediate(LevelParent.GetChild(i).gameObject);
            }
        }

        public void LoadLevelFromData(AllItems levelData)
        {
            if (LevelParent == null || BlockBoxEditorPrefab == null)
            {
                Debug.LogError("LevelParent or BlockBoxEditorPrefab not assigned in LevelEditorManager!");
                return;
            }

            // --- Clear existing boxes ---
            for (int i = LevelParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(LevelParent.GetChild(i).gameObject);
            }

            // --- Instantiate boxes from JSON data ---
            foreach (var slot in levelData.slots.slots)
            {
                GameObject boxObj = (GameObject)PrefabUtility.InstantiatePrefab(BlockBoxEditorPrefab, LevelParent);
                boxObj.name = $"BlockBox#{slot.index + 1}";
                var localPosition = new Vector3(slot.position.x, slot.position.y, slot.position.z);
                //Debug.Log("Get Position:" + localPosition);
                
                boxObj.transform.localEulerAngles = new Vector3(slot.rotation.x, slot.rotation.y, slot.rotation.z);

                BlockBoxEditor blockBoxEditor = boxObj.GetComponent<BlockBoxEditor>();
                if (blockBoxEditor != null)
                {
                    blockBoxEditor.SetData(slot.size);
                    blockBoxEditor.UpdateBoxHeight(BlockYoffset, defaultOneBlockBoxSize);
                    boxObj.transform.position = localPosition;
                    // Fill game items
                    ApplySlotDataToBox(blockBoxEditor, slot);
                    
                }
            }

        }
        private void ApplyLockDataToBox(BlockBoxEditor boxEditor, Slot slot)
        {
            BlockLockEditor lockEditor = StackUtils.LockBoxContainer(boxEditor.transform);
            if (lockEditor != null)
            {
                foreach (var lockItem in slot.slotObjectives)
                {
                    if (lockItem.objective == -1)
                        continue;

                    Sprite sprite = GetSpriteByColorIndex(lockItem.objective);


#if UNITY_EDITOR
                    // Add via existing logic (calls prefab instantiation)
                    boxEditor.AddLockedItemWithSprite(sprite, lockItem.objective, lockItem.count, this);
#endif

                }

            }
        }
        private void ApplySlotDataToBox(BlockBoxEditor boxEditor, Slot slot)
        {
            Transform stackParent = boxEditor.transform.Find("Stack");
            if (stackParent == null)
                return;

            // Clear old stack
            for (int i = stackParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(stackParent.GetChild(i).gameObject);
            }

            // Create new stacks based on saved items
            foreach (var item in slot.gameItems)
            {
                if (item.items != null && item.items.Count > 0 && item.items[0] != -1)
                {
                    int colorIndex = item.items[0]; //  define colorIndex properly
                    Sprite sprite = GetSpriteByColorIndex(colorIndex); // use helper safely

                    bool inVisible = false;
                    if (item.items.Count > 1 && item.items[1] == -2)
                        inVisible = true;

#if UNITY_EDITOR
                    boxEditor.AddGameItemWithSprite(sprite, colorIndex, inVisible, this); // reuse inspector logic
#endif
                }

            }

            // Handle lock objectives if present
            if (slot.slotObjectives != null && slot.slotObjectives.Count > 0)
            {
                ApplyLockDataToBox(boxEditor, slot);
            }
        }
        public Sprite GetSpriteByColorIndex(int colorIndex)
        {
            if (colorPalette == null || colorPalette.colorDataList == null)
            {
                Debug.LogWarning("ColorPalette not assigned in LevelEditorManager.");
                return null;
            }

            if (colorIndex < 0 || colorIndex >= colorPalette.colorDataList.Count)
            {
                Debug.LogWarning($"Invalid color index: {colorIndex}");
                return null;
            }

            return colorPalette.colorDataList[colorIndex].blockSprite;
        }
    }
}

#endif