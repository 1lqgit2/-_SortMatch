using UnityEditor;
using UnityEngine;

//Source Code Website 开vpn全局模式打开 https://web3incubators.com/
//Customer service contact information https://web3incubators.com/kefu.html

namespace SortMatchPuzzle
{
    [CustomPropertyDrawer(typeof(BackgroundSkinData))]
    public class BackgroundSkinDataDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            // Base height + preview height (70) + small padding
            return EditorGUI.GetPropertyHeight(property, label, true) + 70 + 5;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Draw default property field (expands all child properties)
            position.height = EditorGUI.GetPropertyHeight(property, label, true);
            EditorGUI.PropertyField(position, property, label, true);

            // Find the image property
            SerializedProperty imageProp = property.FindPropertyRelative("image");
            if (imageProp != null && imageProp.objectReferenceValue != null)
            {
                Texture2D previewTex = AssetPreview.GetAssetPreview(imageProp.objectReferenceValue);
                if (previewTex != null)
                {
                    // Draw preview BELOW the last drawn property
                    Rect previewRect = new Rect(position.x + 15, position.y + position.height + 5, 64, 64);
                    GUI.DrawTexture(previewRect, previewTex, ScaleMode.ScaleToFit);
                }
            }
        }
    }
}