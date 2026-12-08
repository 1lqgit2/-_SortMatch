using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class LevelMakerGoal : MonoBehaviour
    {
        public Dictionary<int, int> ColorIndexWithCount = new();
        public void SetGoal(AllItems levelPrototype)
        {
            GameManager.MovesGoalScore = levelPrototype.levelMeta.levelConditions.totalMoves;
            GameManager.BlockGoalScore = GetTotalBlocksCount(levelPrototype);
            GameManager.InvisibleGoalScore = GetTotalInvisibleBlocksCount(levelPrototype);
            GameManager.LockGoalScore = GetTotalLockBoxCount(levelPrototype);

            LevelManager.OnLevelGoalLoaded?.Invoke();
        }
        private int GetTotalBlocksCount(AllItems levelPrototype)
        {
            int totalCount = 0;

            // Iterate through all the totalObjectives in the levelPrototype
            foreach (var totalObjective in levelPrototype.levelMeta.levelConditions.totalObjectives)
            {
                totalCount += totalObjective.count; // Add the count of each totalObjective
            }

            return totalCount;
        }
        private int GetTotalInvisibleBlocksCount(AllItems levelPrototype)
        {
            int totalCount = 0;
            foreach (var slot in levelPrototype.slots.slots)
            {
                // Loop through each GameItem in the slot
                foreach (var gameItem in slot.gameItems)
                {
                    // Check each item inside the item list
                    foreach (int item in gameItem.items)
                    {
                        if (item == -2)
                        {
                            totalCount++;
                        }
                    }
                }
            }


            return totalCount;
        }
        private int GetTotalLockBoxCount(AllItems levelPrototype)
        {
            return levelPrototype.slots.slots.Count(slot => slot.slotObjectives != null && slot.slotObjectives.Count > 0);
        }
        public void PopulateColorIndexWithCount(AllItems levelPrototype)
        {
            // Clear previous data
            ColorIndexWithCount.Clear();

            // Iterate through all totalObjectives and populate the dictionary
            foreach (var totalObjective in levelPrototype.levelMeta.levelConditions.totalObjectives)
            {
                int colorIndex = totalObjective.objective; // Assuming objective represents a color index
                int count = totalObjective.count;

                // Add to the dictionary
                if (ColorIndexWithCount.ContainsKey(colorIndex))
                {
                    ColorIndexWithCount[colorIndex] += count;
                }
                else
                {
                    ColorIndexWithCount[colorIndex] = count;
                }
            }
            LevelManager.SetColorIndexes(ColorIndexWithCount);
        }
    }
}