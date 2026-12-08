using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class TutorialController : MonoBehaviour
    {
        public static TutorialController Instance;
        public static bool TutorialActive { get; private set; }
        private static List<ITutorial> registeredTutorials = new List<ITutorial>();
        public static Queue<BoosterType> TutorialQueue = new Queue<BoosterType>();

        [SerializeField] public TutorialOverlayPopup TutorialOverlay;

        public void Init()
        {
            Instance = this;

            TutorialActive = false;

            TutorialOverlay.Init();
        }
       
        public static void StartTutorial()
        {
            TutorialActive = true;
        }
        public static void FinishTutorial()
        {
            TutorialActive = false;
        }
        public static ITutorial GetTutorial(TutorialID tutorialID)
        {
            for (int i = 0; i < registeredTutorials.Count; i++)
            {
                if (registeredTutorials[i].TutorialID == tutorialID)
                {
                    if (!registeredTutorials[i].IsInitialised)
                        registeredTutorials[i].Init();

                    return registeredTutorials[i];
                }
            }

            return null;
        }
        public static void RegisterTutorial(ITutorial tutorial)
        {
            if (registeredTutorials.FindIndex(x => x == tutorial) != -1)
                return;

            // Add tutorial to list
            registeredTutorials.Add(tutorial);
        }

        public static void RemoveTutorial(ITutorial tutorial)
        {
            int tutorialIndex = registeredTutorials.FindIndex(x => x == tutorial);
            if (tutorialIndex != -1)
            {
                // Remove tutorial from list
                registeredTutorials.RemoveAt(tutorialIndex);
            }
        }
        private void OnDestroy()
        {
            if (registeredTutorials != null)
            {
                foreach (ITutorial tutorial in registeredTutorials)
                {
                    tutorial.Unload();
                }

                registeredTutorials.Clear();
            }
        }
    }
}
