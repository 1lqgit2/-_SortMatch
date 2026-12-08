#if UNITY_EDITOR
using UnityEditor;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public partial class LevelEditorManager : MonoBehaviour
    {
        public bool ValidatePreparedLevel(ref AllItems levelData, int levelIndex, int totalMoves)
        {
            if (levelData == null)
            {
                Debug.LogError("No level data found for validation.");
                return false;
            }

            if (LevelParent == null)
            {
                Debug.LogError("LevelParent is not assigned in LevelEditorManager.");
                return false;
            }

            // Remove duplicate boxes (same position)
            ValidateDuplicateBoxPositions();
            PrepareCurrentLevelData(levelIndex, totalMoves);
            levelData = currentLevel; // updates the caller reference

            // Validate minimum block boxes
            if (!ValidateMinimumBlockBoxes())
                return false;
            

            // Validate objectives
            if (!ValidateObjectiveCounts(levelData)) // % 3
                return false;

            if (!ValidateNoImmediateMatches(levelData)) // No allow same 3 color in stack
                return false;

            if (!ValidateInvisibleConsistency(levelData)) //not allow top same color visibility false
                return false;

            if (!ValidateUnlockBoxes(levelData)) // Unlock box validation
                return false;

            return true;
        }

        private bool ValidateUnlockBoxes(AllItems levelData)
        {
            List<string> errors = new List<string>();

            foreach (var slot in levelData.slots.slots)
            {
                if (slot.slotObjectives == null || slot.slotObjectives.Count == 0)
                    continue; // skip non-locked boxes

                string boxName = $"BlockBox#{slot.index + 1}";

                foreach (var objective in slot.slotObjectives)
                {
                    int targetColor = objective.objective;
                    int requiredCount = objective.count;

                    // Skip invalid objectives
                    if (targetColor < 0 || requiredCount <= 0)
                        continue;

                    int availableCount = 0;

                    // check all other slots
                    foreach (var otherSlot in levelData.slots.slots)
                    {
                        if (otherSlot == slot) continue; // skip self

                        foreach (var gameItem in otherSlot.gameItems)
                        {
                            if (gameItem?.items == null) continue;

                            foreach (int colorIndex in gameItem.items)
                            {
                                if (colorIndex == targetColor)
                                    availableCount++;
                            }
                        }
                    }

                    if (availableCount < requiredCount)
                    {
                        errors.Add(
                            $"Box '{boxName}' unlock objective requires color index : {targetColor}, count : {requiredCount}, but only {availableCount} found in other boxes."
                        );
                    }
                }
            }

            if (errors.Count > 0)
            {
                EditorUtility.DisplayDialog("Unlock Validation Failed",
                    string.Join("\n", errors), "OK");

                Debug.LogError("Unlock Validation Failed:\n" + string.Join("\n", errors));
                return false;
            }

            return true;
        }


        private bool ValidateInvisibleConsistency(AllItems levelData)
        {
            if (levelData == null || levelData.slots == null || levelData.slots.slots == null)
            {
                Debug.LogError("Invalid level data for invisible consistency check.");
                return false;
            }


            int totalSlots = Mathf.Min(LevelParent.childCount, levelData.slots.slots.Count);
            List<string> errors = new List<string>();

            for (int i = 0; i < totalSlots; i++)
            {
                Transform boxTrans = LevelParent.GetChild(i);
                string boxName = boxTrans != null ? boxTrans.name : $"Slot_{i}";

                var slot = levelData.slots.slots[i];
                var slotItems = slot.gameItems;

                if (slotItems == null || slotItems.Count == 0)
                    continue;

                int topColor = int.MinValue;
                for (var t = slotItems.Count - 1; t >= 1; t--)
                {
                    var items = slotItems[t]?.items;
                    if (items == null || items.Count == 0)
                        continue;

                    // skip pure empty entry [-1]
                    if (items.Count == 1 && items[0] == -1)
                        continue;

                    

                    if (slotItems[t].items[0] == slotItems[t - 1].items[0])
                    {
                       
                        if ((slotItems[t].items.Count == 2 && slotItems[t].items[1] == -2) 
                            || (slotItems[t - 1].items.Count == 2 && slotItems[t - 1].items[1] == -2))
                        {
                            topColor = items[0];
                            errors.Add($"Box '{boxName}': all top blocks with color index {topColor} must be visible (uncheck the 'Invisible' checkbox).");
                        }
                        break;

                    }
                    else
                    {
                        if(items.Count == 2 && items[1] == -2)
                        {
                            topColor = items[0];
                            errors.Add($"Box '{boxName}': top block with color index {topColor} must be visible (uncheck the 'Invisible' checkbox).");
                        }
                        break;
                    }
                }
            }
            if (errors.Count > 0)
                {
                    StringBuilder full = new StringBuilder();
                    full.AppendLine("Invisible consistency validation failed. Problems found:");
                    foreach (var e in errors)
                        full.AppendLine(" - " + e);

                    Debug.LogError(full.ToString());


                    // dialog: show first few entries
                    const int maxDialogLines = 8;
                    StringBuilder dialog = new StringBuilder();
                    dialog.AppendLine("Some boxes have the top block present as invisible. See console for full details.");
                    dialog.AppendLine();
                    int shown = 0;
                    foreach (var e in errors)
                    {
                        if (shown >= maxDialogLines) break;
                        dialog.AppendLine(e);
                        shown++;
                    }
                    if (errors.Count > maxDialogLines)
                        dialog.AppendLine($"...and {errors.Count - maxDialogLines} more entries.");

                    EditorUtility.DisplayDialog("Level Validation Failed", dialog.ToString(), "OK");


                    return false;
                }

                return true;
        }

        private bool ValidateNoImmediateMatches(AllItems levelData)
        {
            if (levelData?.slots?.slots == null || levelData.slots.slots.Count == 0)
                return true;

            StringBuilder sb = new StringBuilder();
            bool hasInvalid = false;

            // Loop through each slot and its matching LevelParent child
            for (int s = 0; s < levelData.slots.slots.Count; s++)
            {
                var slot = levelData.slots.slots[s];
                if (slot.gameItems == null || slot.gameItems.Count == 0)
                    continue;

                // Try to get the matching GameObject name from LevelParent
                string boxName = (LevelParent != null && s < LevelParent.childCount)
                    ? LevelParent.GetChild(s).name
                    : $"Slot_{slot.index}";

                int runColor = int.MinValue;
                int runLength = 0;
                int runStartIndex = -1;

                for (int i = 0; i < slot.gameItems.Count; i++)
                {
                    var items = slot.gameItems[i]?.items;
                    if (items == null || items.Count == 0)
                    {
                        runColor = int.MinValue;
                        runLength = 0;
                        runStartIndex = -1;
                        continue;
                    }

                    int color = items[0];

                    // ignore empty or special placeholders
                    if (color < 0)
                    {
                        runColor = int.MinValue;
                        runLength = 0;
                        runStartIndex = -1;
                        continue;
                    }

                    if (color == runColor)
                    {
                        runLength++;
                    }
                    else
                    {
                        runColor = color;
                        runLength = 1;
                        runStartIndex = i;
                    }

                    if (runLength >= 3)
                    {
                        hasInvalid = true;
                        int runEndIndex = i;
                        sb.AppendLine($" - Box: {boxName}, stack block positions {runStartIndex}..{runEndIndex} have same color ({color})");
                        runColor = int.MinValue;
                        runLength = 0;
                        runStartIndex = -1;
                    }
                }
            }

            if (hasInvalid)
            {
                string msg = "Invalid stack setup detected: a stack contains three or more consecutive blocks with the same color.\n\nDetails:\n" + sb.ToString();
                Debug.LogError(msg);
#if UNITY_EDITOR
                EditorUtility.DisplayDialog("Level Validation Failed", "Some stacks contain three or more consecutive blocks with the same color.\nCheck Console for details.", "OK");
#endif
                return false;
            }

            return true;
        }
        private bool ValidateDuplicateBoxPositions()
        {
            Transform[] children = LevelParent.GetComponentsInChildren<Transform>(true);
            List<Transform> duplicates = new List<Transform>();
            List<Bounds> boundsList = new List<Bounds>();

            foreach (Transform child in children)
            {
                if (child == LevelParent) continue;

                BoxCollider2D collider = child.GetComponent<BoxCollider2D>();
                if (collider == null)
                    continue;

                Bounds newBounds = collider.bounds;
                bool isOverlapping = false;

                for (int i = 0; i < boundsList.Count; i++)
                {
                    if (newBounds.Intersects(boundsList[i]))
                    {
                        duplicates.Add(child);
                        isOverlapping = true;
                        break;
                    }
                }

                if (!isOverlapping)
                    boundsList.Add(newBounds);
            }

            if (duplicates.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Overlapping Block Boxes found and removed:");

                foreach (Transform dup in duplicates)
                {
                    sb.AppendLine($" - Removed: {dup.name} at {dup.position}");
                    Undo.DestroyObjectImmediate(dup.gameObject);
                }

                Debug.LogWarning(sb.ToString());
            }

            EditorUtility.SetDirty(LevelParent);
            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();

            return true;
        }
        //private bool ValidateDuplicateBoxPositions()
        //{
        //    Dictionary<Vector3, Transform> uniquePositions = new Dictionary<Vector3, Transform>();
        //    List<Transform> duplicates = new List<Transform>();

        //    foreach (Transform child in LevelParent)
        //    {
        //        Vector3 pos = child.position;

        //        if (uniquePositions.ContainsKey(pos))
        //        {
        //            duplicates.Add(child);
        //        }
        //        else
        //        {
        //            uniquePositions.Add(pos, child);
        //        }
        //    }

        //    if (duplicates.Count > 0)
        //    {
        //        StringBuilder sb = new StringBuilder();
        //        sb.AppendLine("Duplicate Block Boxes found at same positions. Removed duplicates:");

        //        foreach (Transform dup in duplicates)
        //        {
        //            sb.AppendLine($" - Removed: {dup.name} at {dup.position}");

        //            Undo.DestroyObjectImmediate(dup.gameObject);
        //        }

        //        Debug.LogWarning(sb.ToString());
        //    }

        //    EditorUtility.SetDirty(LevelParent);
        //    EditorApplication.QueuePlayerLoopUpdate();
        //    SceneView.RepaintAll();

        //    return true; // Continue validation even if duplicates found
        //}

        private bool ValidateMinimumBlockBoxes()
        {
            int boxCount = LevelParent.childCount;

            if (boxCount < 2)
            {
                string msg;

                if (boxCount == 0)
                {
                    msg = "No Block Boxes found in the LevelParent.\nAt least 2 Block Boxes are required to create a valid level.";
                }
                else // only 1 box found
                {
                    string boxName = LevelParent.GetChild(0).name;
                    msg = $"Only 1 Block Box found ({boxName}).\nAt least 2 Block Boxes are required to create a valid level.";
                }

                Debug.LogError(msg);
                EditorUtility.DisplayDialog("Level Validation Failed", msg, "OK");
                return false;
            }

            return true;
        }

        private bool ValidateObjectiveCounts(AllItems levelData)
        {
            var objectives = levelData.levelMeta?.levelConditions?.totalObjectives;
            if (objectives == null || objectives.Count == 0)
            {
                Debug.LogError("No Stack Block found in BlockBoxs.");
                return false;
            }

            List<TotalObjective> invalidObjectives = new List<TotalObjective>();
            foreach (var obj in objectives)
            {
                if (obj.count % 3 != 0)
                    invalidObjectives.Add(obj);
            }

            if (invalidObjectives.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Invalid blocks detected (not multiples of 3):");
                foreach (var invalid in invalidObjectives)
                    sb.AppendLine($" - Color Index: {invalid.objective}, Count: {invalid.count}");

                Debug.LogError(sb.ToString());

                StringBuilder dialogMsg = new StringBuilder();
                dialogMsg.AppendLine("Some color counts are not multiples of 3:\n");
                foreach (var invalid in invalidObjectives)
                    dialogMsg.AppendLine($"Color Index: {invalid.objective}, Count: {invalid.count}");
                EditorUtility.DisplayDialog("Level Validation Failed", dialogMsg.ToString(), "OK");

                return false;
            }

            return true;
        }
    }
}
#endif
