using UnityEngine;

namespace SortMatchPuzzle
{
    public abstract class BaseTutorial : MonoBehaviour, ITutorial
    {
        [SerializeField]
        protected TutorialID tutorialId;
        public TutorialID TutorialID => tutorialId;
        public abstract bool IsFinished { get; }
        protected bool isInitialised;
        public bool IsInitialised => isInitialised;

        private void OnEnable()
        {
            TutorialController.RegisterTutorial(this);
            Init();
        }

        private void OnDisable()
        {
            TutorialController.RemoveTutorial(this);
        }
        public abstract void Init();
        public abstract void Unload();
        public abstract void StartTutorial();
        public abstract void FinishTutorial();
    }
}