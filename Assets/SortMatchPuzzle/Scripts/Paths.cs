using System.IO;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class Paths
    {

        public static string CurrentLevel = Path.Combine(Application.persistentDataPath, "CurrentLevel.json");
        public static string RestartLevel = Path.Combine(Application.persistentDataPath, "RestartLevel.json");

        public static string GetAllLevels = "JsonFiles/AllLevels";

        public static string UndoMoves = Path.Combine(Application.persistentDataPath, "UndoMoves" + ".json");

        public static string Alllevels = Path.Combine(Application.persistentDataPath, "AllLevels.json");
    }
}

//Source Code Website 开vpn全局模式打开 https://web3incubators.com/
//Customer service contact information https://web3incubators.com/kefu.html
