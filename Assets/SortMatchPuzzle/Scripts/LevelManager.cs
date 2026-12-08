using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class LevelManager : MonoBehaviour
    {
        
        public static Dictionary<int, int> ColorIndexWithCount = new();
        public static LevelManager Instance { get; private set; }
        public static Action LevelLoaded;
        public static Action OnLevelGoalLoaded;
        private GameObject _currentLevel;
        private void OnEnable()
        {
            EventManager.RestartLevel += RestartLevel;
            EventManager.LoadNextLevel += LoadNextLevel;
            EventManager.ChangeScreen += ChangeScreen;
        }
        public void Init()
        {
            Instance = this;
        }
        private void OnDisable()
        {
            EventManager.RestartLevel -= RestartLevel;
            EventManager.LoadNextLevel -= LoadNextLevel;
            EventManager.ChangeScreen -= ChangeScreen;
        }
        private void CreateLevel()
        {
            UndoManager.ResetUndoActions();
            if (_currentLevel != null)
            {
                _currentLevel.transform.DOKill(); // Stops all tweens associated with this Transform
                Destroy(_currentLevel.gameObject);
            }

            var path = Paths.CurrentLevel;
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                AllItems levelPrototype = JsonUtility.FromJson<AllItems>(json);
                if (GameManager.LevelIndex == levelPrototype.levelIndex)
                {
                    LevelMaker.Instance.CreateLevelFromPrototype(levelPrototype);
                }
                else
                {
                    JsonManager.FromResourceToCurrentLevel(CreateLevel);
                }
            }
            else
            {
                JsonManager.FromResourceToCurrentLevel(CreateLevel);
            }
            DevPanelEnabler.SetDevLevelText();
        }
        private void RestartLevel()
        {
            // If Current Level is available in AllLevels.Json.
            if (JsonManager.IsAvailableInAllLevels())
            {
                JsonManager.FromResourceToCurrentLevel(CreateLevel);
                return;
            }

            // This will use for random levels.
            var path = Paths.RestartLevel;
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                AllItems levelPrototype = JsonUtility.FromJson<AllItems>(json);
                if (GameManager.LevelIndex == levelPrototype.levelIndex)
                {
                    File.WriteAllText(Paths.CurrentLevel, json);
                    CreateLevel();
                    return;
                }
            }
            JsonManager.FromResourceToCurrentLevel(CreateLevel);
        }
        private void ChangeScreen()
        {
            if (GameManager.IsLevelScreen)
            {
                EventManager.LoadNextLevel?.Invoke();
            }
            else
            {
                if (_currentLevel != null)
                {
                    _currentLevel.transform.DOKill(); // Stops all tweens associated with this Transform
                    Destroy(_currentLevel.gameObject);
                }
            }
        }
        private void LoadNextLevel()
        {
            GameManager.SetGameMode(GameMode.Playing);
            CreateLevel();
        }
        public static void OpenLevelPlay()
        {
            var path = Paths.CurrentLevel;
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                AllItems levelPrototype = JsonUtility.FromJson<AllItems>(json);
                if (GameManager.LevelIndex == levelPrototype.levelIndex)
                {
                    LevelMaker.Instance.SetLevelGoalFromPrototype(levelPrototype);
                }
                else
                {
                    JsonManager.FromResourceToCurrentLevel(() => OpenLevelPlay());
                }
            }
            else
            {
                JsonManager.FromResourceToCurrentLevel(() => OpenLevelPlay());
            }
        }
        public void SetCurrentLevel(GameObject level)
        {
            _currentLevel = level;
        }
        public static void SetColorIndexes(Dictionary<int, int> colorIndexWithCount)
        {
            ColorIndexWithCount = colorIndexWithCount;
        }
        
        
        public static void UpdateColorIndexWithCount(int colorIndex, int countToRemove)
        {
            if (ColorIndexWithCount.ContainsKey(colorIndex))
            {
                ColorIndexWithCount[colorIndex] += countToRemove;

                // If count is less than or equal to 0, remove it from the dictionary
                if (ColorIndexWithCount[colorIndex] <= 0)
                {
                    ColorIndexWithCount[colorIndex] = 0;
                }
            }
        }

        public static (int originalColorIndex, int newColorIndex) RecolorIndexes()
        {
            
            var validColors = ColorIndexWithCount.Where(c => c.Value > 0).Select(c => c.Key).ToList();
            if (validColors.Count == 0)
            {
                Debug.LogWarning("No valid colors left to recolor.");
                return (0, 0); // or (0,0) if you want default
            }
            // Pick a random color index from the valid ones
            int originalColorIndex = validColors[UnityEngine.Random.Range(0, validColors.Count)];

           
            var newColorCandidates = ColorIndexWithCount.Keys.Where(c => c != originalColorIndex).OrderBy(_ => UnityEngine.Random.value).ToList();

            if (newColorCandidates.Count == 0) return (0, 0); // No valid new color found

            // Try to find a new color index with count > 0, otherwise pick any available
            int newColorIndex = newColorCandidates.FirstOrDefault(c => ColorIndexWithCount[c] > 0);

            if (!newColorCandidates.Contains(newColorIndex) || ColorIndexWithCount[newColorIndex] <= 0) // Default(int) is 0, so check if valid
            {
                newColorIndex = newColorCandidates[UnityEngine.Random.Range(0, newColorCandidates.Count)];
            }

            // Step 3: Transfer counts
            ColorIndexWithCount[newColorIndex] = ColorIndexWithCount.GetValueOrDefault(newColorIndex, 0) + ColorIndexWithCount[originalColorIndex];
            ColorIndexWithCount[originalColorIndex] = 0; // Reset original color count

            return (originalColorIndex, newColorIndex);
        }
        public  bool IsMatchAvailable()
        {
            // If any block is empty (NumberOfTotalBlocks == 0),
            // that's considered available for a match.
            if (GameManager.BlockControllers.Any(b => b.BlockData.NumberOfTotalBlocks == 0))
            {
                return true;
            }

            // Group non-empty blocks by their TopColorIndex.
            var groups = GameManager.BlockControllers
                         .Where(b => b.BlockData.NumberOfTotalBlocks > 0 && !b.BlockData.IsLocked)
                         .GroupBy(b => b.BlockData.TopColorIndex);

            // If any group has more than one block, then a match is available.
            foreach (var group in groups)
            {
                if (group.Count() > 1)
                {
                    return true;
                }
            }

            return false;
        }
       

        #region Development

        public void ReloadDev()
        {
            RestartLevel();
        }
        public void PrevLevelDev()
        {
            if (GameManager.LevelIndex == 1) return;
            GameManager.LevelIndex--;
            OnLevelGoalLoaded += OnDevLevelLoaded;
            CreateLevel();
        }
        public void NextLevelDev()
        {
            GameManager.LevelIndex++;
            BoosterController.BoosterUIController.UnlockBoosters();
            GameManager.Instance.DevTryStartChallengeTutorial();
            OnLevelGoalLoaded += OnDevLevelLoaded;
            CreateLevel();
        }
        private void OnDevLevelLoaded()
        {
            // Safely unsubscribe if it's a one-time call
            OnLevelGoalLoaded -= OnDevLevelLoaded;

            // Update top bar
            LevelPanel gameUI = UIController.GetPage<LevelPanel>();
            gameUI.LevelTopBar.UpdateTopBarUIBlocks();
        }

        #endregion
        
    }
}