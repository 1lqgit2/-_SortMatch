using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "Palette Collection", menuName = "Game/Palette Collection")]
    public class PaletteManager : ScriptableObject
    {
        public List<ColorPalette> colorPalettes;

        public ColorPalette GetPaletteByID(int paletteID)
        {
            return colorPalettes.Find(p => p.paletteID == paletteID);
        }
    }
}
