using System;
using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class EventManager
    {
        public static Action ChangeScreen;

        public static Action ChangeMusicSetting;
        public static Action ChangeSoundSetting;
        public static Action ChangeVibrateSetting;

        public static Action OpenLevelComplete;

        public static Action CloseLevelComplete;
        public static Action CreateLevelPrototype;

        public static Action RestartLevel;
        public static Action LoadNextLevel;

        public static Action UpdateMovesScore;
        public static Action UpdateBlockScore;
        public static Action UpdateLockScore;
        public static Action UpdateInvisibleScore;
    }
}
