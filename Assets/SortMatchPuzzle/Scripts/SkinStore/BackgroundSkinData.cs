using UnityEngine;

namespace SortMatchPuzzle
{
    [System.Serializable]
    public class BackgroundSkinData
    {
        public string id;
        public Sprite image;
        public UnlockType unlockType;  // LevelBased, CoinBased
        public int unlockValue;        // Level required or coin cost
    }
}
