using System.Collections.Generic;
using UnityEngine;
namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "Continue Popup Database", menuName = "Content/ContinuePopupDatabase")]
    public class ContinuePopupDatabase : ScriptableObject
    {
        public List<ContinuePopupData> data;
    }
}
