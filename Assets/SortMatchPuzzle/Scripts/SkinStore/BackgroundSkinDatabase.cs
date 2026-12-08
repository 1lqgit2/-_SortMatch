using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "BackgroundSkinDatabase", menuName = "Content/Skins/Background Skin Database")]
    public class BackgroundSkinDatabase : ScriptableObject
    {
        public List<BackgroundSkinData> skins;
    }
}
