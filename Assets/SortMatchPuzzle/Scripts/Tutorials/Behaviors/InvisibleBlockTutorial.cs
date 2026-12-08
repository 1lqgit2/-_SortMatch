using System;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class InvisibleBlockTutorial : BaseTutorial
    {
        private readonly ChallengeType CHALLENGE_TYPE = ChallengeType.InvisibleBlock;
        public override bool IsFinished => PrefManager.GetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 0) == 1;
        private ChallengeTutorialData data;
        public override void Init()
        {
            if (isInitialised) return;

            isInitialised = true;

            if (IsFinished) return;

            GameManager.Unlocked += OnChallengeUnlocked;
        }
        private void OnChallengeUnlocked(ChallengeTutorialData data)
        {
            if (data.challengeType != CHALLENGE_TYPE) return;

            this.data = data;

            StartTutorial();
        }
        public override void StartTutorial()
        {
            GameManager.onChallangeShown += TutorialComplete;
            TutorialController.StartTutorial();
            UIController.ShowPage<ChallengeIntroPopup, ChallengeTutorialData>(data);
        }
        public override void Unload()
        {
            isInitialised = false;
        }
        private void TutorialComplete()
        {
            GameManager.Unlocked -= OnChallengeUnlocked;
            GameManager.onChallangeShown -= FinishTutorial;

            FinishTutorial();
        }

        public override void FinishTutorial()
        {

            TutorialController.FinishTutorial();
            if (IsFinished) return;

            PrefManager.SetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 1);
        }
    }
}
