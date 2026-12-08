using System;
using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockData : MonoBehaviour
    {
        private int index;
        public int Index => index;

        private int blockLimit;
        public int BlockLimit => blockLimit;

        private bool isLocked;
        public bool IsLocked => isLocked;

        private List<TotalObjective> lockedObjectives = new();
        public IReadOnlyList<TotalObjective> LockedObjectives => lockedObjectives;

        private int topColorIndex = -1;
        public int TopColorIndex => topColorIndex;

        private List<int> blockColorsIndex = new();
        public IReadOnlyList<int> BlockColorsIndex => blockColorsIndex;

        private int numberOfTopColorLayers = 0;
        public int NumberOfTopColorLayers => numberOfTopColorLayers;

        private List<BlockStackController> actionBlocks = new();
        public IReadOnlyList<BlockStackController> ActionBlocks => actionBlocks;
        public int NumberOfTotalBlocks
        {
            get
            {
                return BlockColorsIndex.Count;
            }
        }
       
        public int PreviousTopColorIndex;

        public void SetIndex(int value) => index = value;
        public void SetBlockLimit(int value) => blockLimit = value;
        public void SetTopColorIndex(int value) => topColorIndex = value;
        public void SetNumberOfTopColorLayers(int value) => numberOfTopColorLayers = value;
        public void SetLocked(bool value) => isLocked = value;
        public void SetLockedObjectives(List<TotalObjective> objectives)
        {
            lockedObjectives = new List<TotalObjective>(objectives); // clone
        }
        public void UpdateLockedObjectivesColor(int oldColor, int newColor)
        {
            foreach (var obj in lockedObjectives)
            {
                if (obj.objective == oldColor)
                {
                    obj.objective = newColor;
                }
            }
        }
        public void ClearBlockColorsIndex() => blockColorsIndex.Clear();
        public void AddBlockColor(int colorIndex) => blockColorsIndex.Add(colorIndex);
        public void RemoveLastBlockColors(int count)
        {
            if (count >= blockColorsIndex.Count)
                blockColorsIndex.Clear();
            else
                blockColorsIndex.RemoveRange(blockColorsIndex.Count - count, count);
        }
        public void RemoveColorRangeFromIndex(int count, int startIndex)
        {
            int validCount = Mathf.Min(count, startIndex + 1); // Prevent out-of-range
            blockColorsIndex.RemoveRange(startIndex - validCount + 1, validCount);

        }
        public void ReplaceColor(int oldColorIndex, int newColorIndex)
        {
            for (int i = 0; i < blockColorsIndex.Count; i++)
            {
                if (blockColorsIndex[i] == oldColorIndex)
                {
                    blockColorsIndex[i] = newColorIndex;
                }
            }
        }

        public void AddActionBlock(BlockStackController block) => actionBlocks.Add(block);
        public void RemoveActionBlock(BlockStackController block) => actionBlocks.Remove(block);
    }
}