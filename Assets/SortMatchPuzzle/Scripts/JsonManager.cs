
using UnityEngine;
using System.IO;
using System.Linq;
using System;
using System.Collections.Generic;

namespace SortMatchPuzzle
{
    public static class JsonManager
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public static void FromResourceToCurrentLevel(Action onComplete)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(Paths.GetAllLevels);
            if (textAsset != null)
            {
                string json;
                var data = JsonHelper.FromJson<AllItems>(textAsset.text);
                var currentData = data.FirstOrDefault(i => i.levelIndex == GameManager.LevelIndex);
                if (currentData == null)
                {
                    // Start randomization from level 40 up to (maxLevelCount - 20)
                    int startRange = Mathf.Min(40, data.Length - 1);
                    int endRange = Mathf.Max(startRange + 1, data.Length - 20);

                    // Clamp to ensure it's within valid range
                    endRange = Mathf.Clamp(endRange, startRange + 1, data.Length);

                    int random = UnityEngine.Random.Range(startRange, endRange);

                    //int random = UnityEngine.Random.Range(40, 60);
                    currentData = data.FirstOrDefault(i => i.levelIndex == random);
                    currentData.levelIndex = GameManager.LevelIndex;
                }
                json = JsonUtility.ToJson(currentData);
                File.WriteAllText(Paths.CurrentLevel, json);
                File.WriteAllText(Paths.RestartLevel, json);

                onComplete?.Invoke();
            }

        }
        public static bool IsAvailableInAllLevels()
        {
            TextAsset textAsset = Resources.Load<TextAsset>(Paths.GetAllLevels);
            if (textAsset != null)
            {
                var data = JsonHelper.FromJson<AllItems>(textAsset.text);
                bool isAvailable = data.Any(i => i.levelIndex == GameManager.LevelIndex);
                if (isAvailable) return true;
            }
            return false;
        }
        public static void SaveUndoMovesToJson(List<Move> tempMoves)
        {
            var json = JsonHelper.ToJson(tempMoves.ToArray(), true);
            File.WriteAllText(Paths.UndoMoves, json);
        }
    }
    public static class JsonHelper
    {
        public static T[] FromJson<T>(string json)
        {
            Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
            return wrapper.Items;
        }
        public static string ToJson<T>(T[] array, bool prettyPrint)
        {
            Wrapper<T> wrapper = new Wrapper<T>();
            wrapper.Items = array;
            return JsonUtility.ToJson(wrapper, prettyPrint);
        }

        [System.Serializable]
        private class Wrapper<T>
        {
            public T[] Items;
        }
    }
}
