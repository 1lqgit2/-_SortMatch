using UnityEngine;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class LivesSave
    {
        public int LivesCount;

        public long NewLifeDateBinary;

        public bool InfiniteLives;
        public long InfiniteLivesDateBinary;

    }
}