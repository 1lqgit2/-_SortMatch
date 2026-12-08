using TMPro;
using UnityEngine;
namespace SortMatchPuzzle
{
    [System.Serializable]
    public class LivesInfiniteModeReward : Reward
    {
        [SerializeField] float durationInMinutes = 60;

        [Space]
        [SerializeField] TextMeshProUGUI durationText;

        public override void Init()
        {
            if (durationText != null)
            {
                double totalSeconds = durationInMinutes * 60;
                durationText.text = totalSeconds.ToHourMinuteString();
            }
        }

        public override void ApplyReward(int quantity)
        {
            int totalTimeInSeconds = Mathf.RoundToInt(durationInMinutes * 60 * quantity);
            LivesSystem.RewardInfiniteMode(totalTimeInSeconds);
        }
    }
}