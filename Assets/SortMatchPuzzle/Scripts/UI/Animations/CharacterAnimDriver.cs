using UnityEngine;
using UnityEngine.Rendering;

namespace SortMatchPuzzle
{
    public class CharacterAnimDriver : MonoBehaviour
    {
        [SerializeField] private Animator anim;
        [SerializeField] private SortingGroup sortingGroup;
        [SerializeField] private int lowMovesThreshold = 3;

        private static readonly int LowMoves = Animator.StringToHash("LoseMoves");
        private static readonly int Win = Animator.StringToHash("Win");
        private static readonly int Lose = Animator.StringToHash("Lose");
        private static readonly int Reset = Animator.StringToHash("Reset");

        void Awake()
        {
            anim = GetComponent<Animator>();
            anim.keepAnimatorStateOnDisable = false; 
        }
        private void OnEnable()
        {
            EventManager.RestartLevel += ResetAnim;
        }
        private void OnDisable()
        {
            EventManager.RestartLevel -= ResetAnim;
        }
        public void PlayWin()
        {
            anim.SetTrigger(Win);
        }

        public void PlayLose()
        {
            anim.SetTrigger(Lose);
        }
        public void ResetAnim()
        {
            anim.SetTrigger(Reset);

        }
        public void PlayLoseMoves()
        {
            anim.SetTrigger(LowMoves);

        }

        public void OnMoveCountChanged()
        {
            bool isLowMoves = GameManager.MovesScore <= lowMovesThreshold;
            if (isLowMoves)
                PlayLoseMoves();
        }
        public void SetSortingOrder(int order)
        {
            if (sortingGroup != null)
                sortingGroup.sortingOrder = order;
        }
    }
}