using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "ChallengeTutorialDatabase", menuName = "Content/ChallengeTutorialDatabase")]
    public class ChallengeTutorialDatabase : ScriptableObject
    {
        public List<ChallengeTutorialData> data = new List<ChallengeTutorialData>();
    }

    [System.Serializable]
    public class ChallengeTutorialData
    {
        public ChallengeType challengeType;       // e.g., LockedBlock, InvisibleBlock
        public string title;
        [TextArea] public string description;
        public int unlockLevel = 1;
    }

    [System.Serializable]
    public enum ChallengeType
    {
        InvisibleBlock,
        LockedBlock
    }
}