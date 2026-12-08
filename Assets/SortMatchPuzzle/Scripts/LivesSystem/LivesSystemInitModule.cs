using UnityEngine;

namespace SortMatchPuzzle
{
    public class LivesSystemInitModule : MonoBehaviour
    {
        [SerializeField] LivesData livesData;

        public void Awake()
        {
            if (livesData == null)
            {
                Debug.LogError("LivesData is not assigned in Project Init Settings", this);

                return;
            }

            LivesSystem.Init(livesData);
        }
    }
}