using UnityEngine;

namespace SortMatchPuzzle
{
    public class BoosterAddboxBehavior : BoosterBehavior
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

            return true;
        }
        public override void OnSelected()
        {
            base.OnSelected();
        }

        public override void OnDeselected(bool skipStackRemoval = false)
        {
            base.OnDeselected(skipStackRemoval);
        }

        public override bool IsActive() => false;
        //public override bool IsSelectable() => true;
    }
}