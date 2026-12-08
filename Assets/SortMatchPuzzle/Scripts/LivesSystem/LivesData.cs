using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "Lives Data", menuName = "Content/Lives")]
    public class LivesData : ScriptableObject
    {
        [SerializeField] int maxLivesCount = 5;
        public int MaxLivesCount => maxLivesCount;

        [Tooltip("In seconds")]
        [SerializeField] int oneLifeRestorationDuration = 1200;
        public int OneLifeRestorationDuration => oneLifeRestorationDuration;
    }
}