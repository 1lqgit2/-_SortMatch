using UnityEngine;

namespace SortMatchPuzzle
{
    public class BoosterShuffleBehavior : BoosterBehavior
    {
        public override void Init()
        {
            
        }

        public override bool Activate()
        {
            return true;
        }
        public override bool ApplyToElement(BlockController clickableObject)
        {
            if (clickableObject != null)
            {
                clickableObject.ApplyOnSuffle();
                return true;
            }
            return false;
        }
        public override void OnSelected()
        {
            base.OnSelected();
            GameManager.Instance.MainCanvas.sortingOrder = -1;
            BlockSortManager.ChangeBlockSortOrder();
        }

        public override void OnDeselected(bool skipStackRemoval = false)
        {
            base.OnDeselected(skipStackRemoval);
            BlockSortManager.ResetBlockSortOrder();
        }

       // public bool IsSelectable = true;
    }
}