using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "NewColorPalette", menuName = "Game/Color Palette")]
    public class ColorPalette : ScriptableObject
    {
        public int paletteID;
        public List<ColorData> colorDataList = new List<ColorData>();

        [System.Serializable]
        public class ColorData
        {
            //public Sprite blockColor;
            public Sprite blockSprite;
            public Color color1;
            public Color color2;
            public int startFrame;
        }

//        public void MigrateData() // One-time migration function
//        {
//            if (blockColors.Length != matchParticles.Count)
//            {
//                Debug.LogError("BlockColors and MatchParticles count mismatch! Fix manually before running migration.");
//                return;
//            }

//            colorDataList.Clear();
//            for (int i = 0; i < blockColors.Length; i++)
//            {
//                colorDataList.Add(new ColorData
//                {
//                    //blockColor = blockColors[i],
//                    blockSprite = blockColors[i],
//                    color1 = matchParticles[i].color1,
//                    color2 = matchParticles[i].color2,
//                    startFrame = matchParticles[i].startFrame
//                });
//            }

//#if UNITY_EDITOR
//            EditorUtility.SetDirty(this);
//            AssetDatabase.SaveAssets();
//            AssetDatabase.Refresh();
//#endif
//            Debug.Log("Migration Completed! Now you can safely remove the old lists.");
//        }
    }
}
