using UnityEngine;

namespace SortMatchPuzzle
{
    [RequireComponent(typeof(LevelMakerMainThreadActions))]
    public class LevelMaker : MonoBehaviour
    {
        public static LevelMaker Instance { get; private set; }
        public LevelMakerCreateBlock LevelMakerCreateBlock;
        private LevelMakerMainThreadActions _levelMakerMainThreadActions;
        
        public void Awake()
        {
            Instance = this;
            _levelMakerMainThreadActions = GetComponent<LevelMakerMainThreadActions>();
            LevelMakerCreateBlock = GetComponent<LevelMakerCreateBlock>();
        }
        public void CreateLevelFromPrototype(AllItems prototypeLevel)
        {
            _levelMakerMainThreadActions.MainThread_SetGoal(prototypeLevel);
            _levelMakerMainThreadActions.MainThread_PopulateColorIndexWithCount(prototypeLevel);
            _levelMakerMainThreadActions.MainThread_CreateLevelParent();
            _levelMakerMainThreadActions.MainThread_CreateBlockAndAssignPositions(prototypeLevel);
            
        }
        public void SetLevelGoalFromPrototype(AllItems prototypeLevel)
        {
            _levelMakerMainThreadActions.MainThread_SetGoal(prototypeLevel);
        }
    }
}
