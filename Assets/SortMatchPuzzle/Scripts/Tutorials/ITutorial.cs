using UnityEngine;

namespace SortMatchPuzzle
{
    public interface ITutorial
    {
        public const string SAVE_IDENTIFIER = "TUTORIAL_{0}";

        public TutorialID TutorialID { get; }
        public bool IsFinished { get; }
        public bool IsInitialised { get; }
        public void Init();
        public void Unload();
        public void StartTutorial();
    }
}