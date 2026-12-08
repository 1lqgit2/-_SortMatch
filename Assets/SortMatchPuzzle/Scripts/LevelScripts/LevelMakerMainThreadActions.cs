using UnityEngine;

namespace SortMatchPuzzle
{
    [RequireComponent(typeof(LevelMakerCreateBlock))]
    [RequireComponent(typeof(LevelMakerGoal))]
    public class LevelMakerMainThreadActions : MonoBehaviour
    {
        private LevelMakerCreateBlock _createBlock;
        private LevelMakerGoal _levelMakerGoal;

        private void Awake()
        {
            _createBlock = GetComponent<LevelMakerCreateBlock>();
            _levelMakerGoal = GetComponent<LevelMakerGoal>();
        }

        private void Update()
        {
            Dispatcher.Instance.InvokePending();
        }
        public void MainThread_SetGoal(AllItems levelPrototype)
        {
            Dispatcher.Instance.Invoke(() => _levelMakerGoal.SetGoal(levelPrototype));
        }
        public void MainThread_PopulateColorIndexWithCount(AllItems levelPrototype)
        {
            Dispatcher.Instance.Invoke(() => _levelMakerGoal.PopulateColorIndexWithCount(levelPrototype));
        }

        public void MainThread_CreateLevelParent()
        {
            //Thread.Sleep(50);
            Dispatcher.Instance.Invoke(() => _createBlock.CreateLevelParent());
        }

        public void MainThread_CreateBlockAndAssignPositions(AllItems levelPrototype)
        {
            Dispatcher.Instance.Invoke(() => _createBlock.CreateBlockAndAssignPositions(levelPrototype));
        }
    }
}