using TMPro;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class LivesIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private TMP_Text infiniteSymbol;
        [SerializeField] private TMP_Text livesTimer;

        [Space]
        [SerializeField] private GameObject addLivesIcon;

        private void OnEnable()
        {
            LivesSystem.StatusChanged += OnStatusChanged;
            OnStatusChanged(LivesSystem.Status);
        }

        private void OnDisable()
        {
            LivesSystem.StatusChanged -= OnStatusChanged;
        }
       
        private void OnStatusChanged(LivesStatus status)
        {
            if (status.InfiniteMode)
            {
                infiniteSymbol.gameObject.SetActive(true);
                livesText.gameObject.SetActive(false);

                //livesText.text = "∞"; // Show infinity symbol when unlimited lives are active
                //livesText.enableAutoSizing = false;
                //livesText.fontSize = 90;

                livesTimer.text = LivesSystem.GetFormatedTime(status.InfiniteModeTime);

                addLivesIcon.gameObject.SetActive(false);

            }
            else
            {
                infiniteSymbol.gameObject.SetActive(false);
                livesText.gameObject.SetActive(true);

                livesText.text = status.LivesCount.ToString();
                livesText.enableAutoSizing = true;

                if (status.NewLifeTimerEnabled)
                {
                    livesTimer.text = LivesSystem.GetFormatedTime(status.NewLifeTime);

                    addLivesIcon.gameObject.SetActive(true);
                }
                else
                {
                    livesTimer.text = LivesSystem.TEXT_FULL;

                    addLivesIcon.gameObject.SetActive(false);
                }
            }

        }
    }
}
