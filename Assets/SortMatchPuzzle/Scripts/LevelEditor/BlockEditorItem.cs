#if UNITY_EDITOR

using UnityEditor;
#endif
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockEditorItem : MonoBehaviour
    {
        [SerializeField] private int index;
        public int Index => index;
        [SerializeField] private SpriteRenderer blockSprite;
        [SerializeField] private SpriteRenderer invisibleImage;
        public SpriteRenderer InvisibleImage => invisibleImage;
        public SpriteRenderer BlockSprite => blockSprite;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                // Lock Transform and Object itself
                gameObject.hideFlags = HideFlags.NotEditable;

                // Lock block sprite
                if (blockSprite != null)
                {
                    blockSprite.gameObject.hideFlags = HideFlags.NotEditable;
                }

                // Lock invisible sprite
                if (invisibleImage != null)
                {
                    invisibleImage.gameObject.hideFlags = HideFlags.NotEditable;
                }

                EditorUtility.SetDirty(this);
            }
        }
#endif
        public void SetSpriteChangeData(Sprite sprite, int indexValue)
        {
#if UNITY_EDITOR
            // --- Record both this component and the SpriteRenderer for Undo ---
            if (blockSprite != null)
                Undo.RecordObjects(new Object[] { this, blockSprite }, "Change Sprite and Index");
            else
                Undo.RecordObject(this, "Change Index");

            // --- Apply changes ---
            index = indexValue;

            if (blockSprite != null)
            {
                blockSprite.sprite = sprite;
                EditorUtility.SetDirty(blockSprite);
            }

            EditorUtility.SetDirty(this);
#endif
        }

        public void SetData(Sprite sprite, int indexValue, bool isVisible)
        {
            SetSpriteChangeData(sprite, indexValue);

            SetVisibility(isVisible);
        }

        public void SetVisibility(bool setValue)
        {
            if (invisibleImage == null || blockSprite == null) return;


#if UNITY_EDITOR
            // Record objects for Undo (just like sprite change)
            if (blockSprite != null && invisibleImage != null)
                Undo.RecordObjects(new Object[] { this, blockSprite, invisibleImage }, "Change Visibility");
            else
                Undo.RecordObject(this, "Change Visibility");
#endif

            if (setValue)
            {
                // Invisible
                invisibleImage.color = new Color(invisibleImage.color.r, invisibleImage.color.g, invisibleImage.color.b, 1f);
                blockSprite.color = new Color(blockSprite.color.r, blockSprite.color.g, blockSprite.color.b, 0f);
            }
            else
            {
                // Visible
                blockSprite.color = new Color(blockSprite.color.r, blockSprite.color.g, blockSprite.color.b, 1f);
                invisibleImage.color = new Color(invisibleImage.color.r, invisibleImage.color.g, invisibleImage.color.b, 0f);
            }
        }
    }
}
