using UnityEngine;
using UnityEngine.UIElements;

namespace SortMatchPuzzle
{
    public class SkinController : MonoBehaviour
    {
        public static SkinController Instance { get; private set; }
        [Header ("Skin Background")]
        [SerializeField] BackgroundSkinDatabase backgroundSkinDatabase;
        [SerializeField] private SpriteRenderer backgroundRenderer;
        public BackgroundSkinDatabase BackgroundSkinDatabase => backgroundSkinDatabase;

        private BackgroundUnlockSave unlockSave = new BackgroundUnlockSave();

        public static event System.Action<string, string> OnSelectionChanged;

        private string selectedSkinBackgroundId;
        public string SelectedSkinBackgroundId => selectedSkinBackgroundId;

        private void OnEnable()
        {
            ScreenResizeManager.OnScreenSizeChanged += OnScreenSizeChanged;
        }
        private void OnDisable()
        {
            ScreenResizeManager.OnScreenSizeChanged -= OnScreenSizeChanged;
        }
        public void Init()
        {
            Instance = this;

            LoadUnlocks();

            selectedSkinBackgroundId = PrefManager.GetString("SkinBackgroundId", "");

            if (string.IsNullOrEmpty(selectedSkinBackgroundId))
            {
                BackgroundSkinData defaultSkin = GetDefaultBackgroundSkin();
                selectedSkinBackgroundId = defaultSkin.id;

                if (!IsUnlocked(defaultSkin))
                {
                    UnlockBackground(defaultSkin);
                }
            }

            ApplySelectedBackground();
        }
        private void OnScreenSizeChanged()
        {
            FitBackground();
        }
        private void FitBackground()
        {
            Camera cam = Camera.main;

            // Get world size of sprite (before scaling)
            float spriteWidth = backgroundRenderer.sprite.bounds.size.x;
            float spriteHeight = backgroundRenderer.sprite.bounds.size.y;

            // Get camera world size
            float worldHeight = cam.orthographicSize * 2f;
            float worldWidth = worldHeight * cam.aspect;

            // Scale needed to fit
            float scaleX = worldWidth / spriteWidth;
            float scaleY = worldHeight / spriteHeight;

            // Pick the larger so it fills screen fully
            float finalScale = Mathf.Max(scaleX, scaleY);

            backgroundRenderer.transform.localScale = new Vector3(finalScale, finalScale, 1f);
        }
        private BackgroundSkinData GetDefaultBackgroundSkin()
        {
            var skins = backgroundSkinDatabase.skins;

            // Prefer LevelBased skin that unlocks at Level 1
            var level1Skin = skins.Find(s => s.unlockType == UnlockType.LevelBased && s.unlockValue <= 1);
            if (level1Skin != null)
            {
                return level1Skin;
            }

            // Otherwise, just return the first skin
            return skins[0];
        }
        public void ApplySelectedBackground()
        {
            var data = backgroundSkinDatabase.skins.Find(x => x.id == selectedSkinBackgroundId);
            if (data != null)
            {
                backgroundRenderer.sprite = data.image;
            }
        }

        public void SelectBackground(BackgroundSkinData data)
        {
            string previousId = selectedSkinBackgroundId;

            selectedSkinBackgroundId = data.id;
            PrefManager.SetString("SkinBackgroundId", selectedSkinBackgroundId);
            PlayerPrefs.Save();

            ApplySelectedBackground();

            OnSelectionChanged?.Invoke(previousId, selectedSkinBackgroundId);
        }

        private void LoadUnlocks()
        {
            string json = PlayerPrefs.GetString("BackgroundUnlocks", "");
            if (!string.IsNullOrEmpty(json))
            {
                unlockSave = JsonUtility.FromJson<BackgroundUnlockSave>(json);
            }
        }
        public bool TryUnlockAndSelect(BackgroundSkinData data)
        {
            if (IsUnlocked(data))
            {
                SelectBackground(data);
                return true;
            }

            if (CanUnlock(data))
            {
                UnlockBackground(data);
                SelectBackground(data);
                return true;
            }

            // Could not unlock
            return false;
        }

        private bool CanUnlock(BackgroundSkinData data)
        {
            if (data.unlockType == UnlockType.LevelBased)
            {
                return GameManager.LevelIndex >= data.unlockValue;
            }
            else if (data.unlockType == UnlockType.CoinBased)
            {
                if (CoinManager.IsEnoughCoin(data.unlockValue))
                {
                    CoinManager.SubtractCoins(data.unlockValue);
                    
                    return true;
                }
                else
                {
                    UIController.ShowPage<ShopPopup>();
                    return false;
                }
                
            }
            return false;
        }
        public bool IsUnlocked(BackgroundSkinData data)
        {
            return unlockSave.unlockedIds.Contains(data.id);
        }

        public void UnlockBackground(BackgroundSkinData data)
        {
            if (!unlockSave.unlockedIds.Contains(data.id))
            {
                unlockSave.unlockedIds.Add(data.id);
                SaveUnlocks();
            }
        }

        private void SaveUnlocks()
        {
            string json = JsonUtility.ToJson(unlockSave);
            PlayerPrefs.SetString("BackgroundUnlocks", json);
            PlayerPrefs.Save();
        }
        public void UpdateAutoUnlocks()
        {
            int playerLevel = GameManager.LevelIndex;

            foreach (var skin in backgroundSkinDatabase.skins)
            {
                if (skin.unlockType == UnlockType.LevelBased && playerLevel >= skin.unlockValue)
                {
                    if (!IsUnlocked(skin))
                    {
                        UnlockBackground(skin);
                    }
                }
            }
        }
        public BackgroundSkinData CheckForNewUnlockedSkin()
        {
            if (GameManager.LevelIndex == 1)
            {
                return null;
            }


            var skins = backgroundSkinDatabase.skins;

            foreach (var skin in skins)
            {
                if (skin.unlockType == UnlockType.LevelBased &&
                    GameManager.LevelIndex >= skin.unlockValue &&
                    !IsUnlocked(skin))
                {
                    UnlockBackground(skin);
                    return skin; // Return first newly unlocked skin
                }
            }

            return null; // No new unlocked skin
        }
    }
}
