using UnityEngine;

namespace SortMatchPuzzle
{
    public class BoosterUndoBehavior : BoosterBehavior
    {
        private void OnEnable()
        {
            UndoManager.OnMoveChange += OnMoveChange;
        }

        private void OnDisable()
        {
            UndoManager.OnMoveChange -= OnMoveChange;
        }
        public override void Init()
        {
            IsSelectable = false;
        }

        public override bool Activate()
        {
            return true;
        }
        public override bool ApplyToElement(BlockController clickableObject)
        {
            IsBusy = true;
            int remainingMoves = UndoManager.UndoLastMove();
            if (remainingMoves == 0)
            {
                return false;

            }
            return true;
        }
        public void SetBusy()
        {
            IsBusy = true;
        }
        private void OnMoveChange()
        {
            IsSelectable = UndoManager._moves.Count > 0;
        }
        public override void OnSelected()
        {
            GameManager.Instance.MainCanvas.sortingOrder = -1;
            base.OnSelected();
        }

        public override void OnDeselected(bool skipStackRemoval = false)
        {
            IsBusy = false;
            base.OnDeselected(skipStackRemoval);
        }

        //public override bool IsSelectable() => true;
    }
}