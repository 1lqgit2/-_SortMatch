using System.Collections.Generic;
using UnityEngine;
namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "Success Error Database", menuName = "Content/SuccessErrorDatabase")]
    public class SuccessErrorDatabase : ScriptableObject
    {
        public List<SuccessError> SuccessErrors;
    }
}
