using System;
using System.IO;
using UnityEngine;

//Source Code Website 开vpn全局模式打开 https://web3incubators.com/
//Customer service contact information https://web3incubators.com/kefu.html


namespace SortMatchPuzzle
{
    public class GameLoader : MonoBehaviour
    {
        private void CheckPlayerPrefs()
        {

            if (!PrefManager.HasKey("FirstTime"))
            {
                DeleteAllData();
                PrefManager.SetInt("FirstTime", 10);
            }
        }
        private void DeleteAllData()
        {
            if (File.Exists(Paths.CurrentLevel))
            {
                File.Delete(Paths.CurrentLevel);
            }
            if (File.Exists(Paths.RestartLevel))
            {
                File.Delete(Paths.RestartLevel);
            }
         
        }
        public void Init()
        {
            CheckPlayerPrefs();
        }
    }
}