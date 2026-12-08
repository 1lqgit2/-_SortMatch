using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockColorController : MonoBehaviour
    {
        public BlockData BlockData { get; private set; }

        private void Awake()
        {
            BlockData = GetComponent<BlockData>();
        }
        public void UpdateColorValues(BlockData blockData, int transferBlocks)
        {
            for (int i = 0; i < transferBlocks; i++)
            {
                BlockData.AddBlockColor(blockData.TopColorIndex);
            }
            FindNumberOfTopLayers(BlockData);
            blockData.RemoveLastBlockColors(transferBlocks);
            FindNumberOfTopLayers(blockData);
        }
        public void UpdateColorValuesOfMatchBlocks()
        {
            BlockData.RemoveLastBlockColors(3);
            FindNumberOfTopLayers(BlockData);
        }

        public void FindNumberOfTopLayers(BlockData blockData)
        {
            if (blockData.BlockColorsIndex.Count == 0)
            {
                blockData.SetTopColorIndex(-1);
                blockData.SetNumberOfTopColorLayers(0);
                return;
            }

            int numberOfTopColorLayers = 1;

            blockData.SetTopColorIndex(blockData.BlockColorsIndex[^1]);
            for (var i = blockData.BlockColorsIndex.Count - 1; i >= 1; i--)
            {
                if (blockData.BlockColorsIndex[i] == blockData.BlockColorsIndex[i - 1])
                {
                    numberOfTopColorLayers++;
                }
                else
                {
                    break;
                }
            }
            blockData.SetNumberOfTopColorLayers(numberOfTopColorLayers);
        }

        public List<(int startIndex, int count)> FindAllMatchThreeGroups(BlockData blockData)
        {
            List<(int startIndex, int count)> matchGroups = new List<(int startIndex, int count)>();

            if (blockData.BlockColorsIndex.Count < 3) return matchGroups;

            int currentColor = blockData.BlockColorsIndex[blockData.BlockColorsIndex.Count - 1];
            int matchCount = 1;
            int startIndex = blockData.BlockColorsIndex.Count - 1;

            for (int i = blockData.BlockColorsIndex.Count - 2; i >= 0; i--)
            {
                if (blockData.BlockColorsIndex[i] == currentColor)
                {
                    matchCount++;
                }
                else
                {
                    if (matchCount >= 3) // Found a valid match-three group
                    {
                        int effectiveCount = (matchCount / 3) * 3;
                        matchGroups.Add((startIndex, effectiveCount));
                    }
                    currentColor = blockData.BlockColorsIndex[i];
                    matchCount = 1;
                    startIndex = i;
                }
            }

            // Check the last set of matches
            if (matchCount >= 3)
            {
                int effectiveCount = (matchCount / 3) * 3;
                matchGroups.Add((startIndex, effectiveCount));
            }

            return matchGroups;
        }

        public void UpdateColorValuesOfMatchBlocks(List<(int startIndex, int count)> matchGroups)
        {
            // Sort in descending order to remove from the top first
            matchGroups.Sort((a, b) => b.startIndex.CompareTo(a.startIndex));

            foreach (var match in matchGroups)
            {

                BlockData.RemoveColorRangeFromIndex(match.count, match.startIndex);
            }

            FindNumberOfTopLayers(BlockData);
        }
    }
}