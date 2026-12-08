using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    [CreateAssetMenu(fileName = "Game Settings", menuName = "Content/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Initial Game Data/ First Time Game Load")]
        [SerializeField] int levelIndex = 1;
        public int LevelIndex => levelIndex;

        [SerializeField] int coins;
        public int Coins => coins;

        [SerializeField] bool isMusicEnable;
        public bool IsMusicEnable => isMusicEnable;

        [SerializeField] bool isSoundEnable;
        public bool IsSoundEnable => isSoundEnable;
        
        [SerializeField] bool isVibrateEnable;
        public bool IsVibrateEnable => isVibrateEnable;

        

        [Header("Setting Panel Data")]
        [SerializeField] string appPackageName;
        public string AppPackageName => appPackageName;

        [SerializeField] string developerId;
        public string DeveloperId => developerId;

        [SerializeField] string privacyPolicy;
        public string PrivacyPolicy => privacyPolicy;

    }
}