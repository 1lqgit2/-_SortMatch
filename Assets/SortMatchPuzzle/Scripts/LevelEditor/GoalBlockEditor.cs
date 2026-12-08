using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace SortMatchPuzzle
{
    public class GoalBlockEditor : MonoBehaviour
    {
        [SerializeField]
        private int index;
        public int Index => index;

        [SerializeField]
        private SpriteRenderer goalSprite;

        [SerializeField]
        private TMP_Text goalText;
        public TMP_Text GoalText => goalText;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                // Lock Transform and Object itself
                gameObject.hideFlags = HideFlags.NotEditable;

                // Lock block sprite
                if (goalSprite != null)
                {
                    goalSprite.gameObject.hideFlags = HideFlags.NotEditable;
                }

                // Lock invisible sprite
                if (goalText != null)
                {
                    goalText.gameObject.hideFlags = HideFlags.NotEditable;
                }


                EditorUtility.SetDirty(this);
            }
        }
#endif
        public void SetData(LockSlotObjective obj)
        {
#if UNITY_EDITOR

            Undo.RecordObject(goalSprite, "Change Goal Sprite");
            Undo.RecordObject(goalText, "Change Goal Text");

            index = obj.colorIndex;
            goalSprite.sprite = obj.sprite;
            goalText.text = obj.count.ToString();
            goalText.gameObject.SetActive(true);

            EditorUtility.SetDirty(goalSprite);
            EditorUtility.SetDirty(goalText);
#endif
        }
        public void UpdateCount(int newCount)
        {
            goalText.text = newCount.ToString();
        }

    }
}
