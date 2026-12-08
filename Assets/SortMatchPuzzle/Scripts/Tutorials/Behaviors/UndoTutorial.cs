using System.Collections;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class UndoTutorial : BaseTutorial
    {
        private readonly BoosterType BOOSTER_TYPE = BoosterType.Undo;
        [SerializeField] Color textHighlightColor = Color.blue;

        [Space]
        [SerializeField] string firstMessage = "点一下 <color={0}>撤销</color> 就可以选中它！";
        public override bool IsFinished => PrefManager.GetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 0) == 1;
        private BoosterUIBehavior boosterPanel;
        public override void Init()
        {
            if (isInitialised) return;

            isInitialised = true;

            if (IsFinished) return;

            BoosterController.Unlocked += OnBoosterUnlocked;
            BoosterController.OnPurchaseBooster += OnPurchaseBooster;

        }
        private void OnBoosterUnlocked(BoosterType boosterType)
        {
            if (boosterType != BOOSTER_TYPE) return;

            if (TutorialController.TutorialActive)
            {
                TutorialController.TutorialQueue.Enqueue(boosterType);
                return;
            }

            if (UndoManager._moves.Count == 0) return;

            StartTutorial();
        }
        public override void StartTutorial()
        {
            GameManager.SetGameMode(GameMode.Pause);
            boosterPanel = BoosterController.BoosterUIController.GetPanel(BOOSTER_TYPE);
            boosterPanel.Redraw();
            boosterPanel.Behavior.SelectStateChanged += OnSelectStateChanged;

            HighlightBooster();
        }
        private void OnSelectStateChanged(bool value)
        {
            if (value)
            {
                TutorialController.Instance.TutorialOverlay.ResetAllObjects();
                BoosterController.Used += OnBoosterUsed;
            }
        }
        private void OnBoosterUsed(BoosterType boosterType)
        {
            if (boosterType != BOOSTER_TYPE) return;

            BoosterSettings settings = boosterPanel.Behavior.Settings;
            if (settings != null)
            {
                settings.Save = Mathf.Max(settings.Save, settings.NoOfClaim);
            }
            boosterPanel.Behavior.SelectStateChanged -= OnSelectStateChanged;
            BoosterController.Used -= OnBoosterUsed;

            FinishTutorial();
            StartCoroutine(WaitAndStartNextTutorial());

        }
        private IEnumerator WaitAndStartNextTutorial()
        {
            yield return new WaitForSeconds(0.25f); // Wait for 0.25 seconds

            if (TutorialController.TutorialQueue.Count > 0)
            {
                BoosterType nextBooster = TutorialController.TutorialQueue.Dequeue();
                StartCoroutine(BoosterController.DelayedStartTutorial(nextBooster));
            }
        }
        private void OnPurchaseBooster(BoosterType boosterType)
        {
            if (boosterType != BOOSTER_TYPE) return;

            FinishTutorial();
        }
        private void HighlightBooster()
        {
            boosterPanel.SetTutorialOrder();
            TutorialController.Instance.TutorialOverlay.ActiveBoosterTutorial(boosterPanel.FreeTagTransform, string.Format(firstMessage, textHighlightColor.ToHex()));
            TutorialController.StartTutorial();
        }
        public override void Unload()
        {
            isInitialised = false;
        }
        public override void FinishTutorial()
        {
            BoosterController.Unlocked -= OnBoosterUnlocked;
            BoosterController.OnPurchaseBooster -= OnPurchaseBooster;

            TutorialController.FinishTutorial();
            if (IsFinished) return;

            PrefManager.SetInt(string.Format(ITutorial.SAVE_IDENTIFIER, tutorialId.ToString()), 1);
        }
    }
}
