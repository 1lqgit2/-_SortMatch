using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BoosterController : MonoBehaviour
    {
        public static BoosterController Instance;

        [SerializeField] BoosterDatabase database;
        [SerializeField] LevelPanel levelPanel;
        [SerializeField] private GameObject boosterPrefab;
        [SerializeField] private GameObject blockRayCast;
        [SerializeField] private Transform boosterSpawnPoint;
        public static BoosterUIController BoosterUIController { get; private set; }

        public static BoosterBehavior[] ActiveBoosters { get; private set; }
        
        public static BoosterBehavior SelectedBooster { get; private set; }

        private static Dictionary<BoosterType, BoosterBehavior> boostersLink;

        public static event BoosterCallback Used;
        public static event BoosterCallback Unlocked;
        public static event BoosterCallback OnPurchaseBooster;

        public delegate void BoosterCallback(BoosterType boosterType);

        private Transform behaviorsContainer;

        public void Init()
        {
            Instance = this;

            behaviorsContainer = new GameObject("[BOOSTER]").transform;
            behaviorsContainer.gameObject.isStatic = true;

            BoosterSettings[] boosterSettings = database.Boosters;
            ActiveBoosters = new BoosterBehavior[boosterSettings.Length];
            boostersLink = new Dictionary<BoosterType, BoosterBehavior>();

            for (int i = 0; i < ActiveBoosters.Length; i++)
            {
                // Initialise boosters
                boosterSettings[i].Init();

                // Spawn behavior object 
                GameObject boosterBehaviorObject = Instantiate(boosterSettings[i].BehaviorPrefab, behaviorsContainer);
                boosterBehaviorObject.transform.ResetLocal();

                BoosterBehavior boosterBehavior = boosterBehaviorObject.GetComponent<BoosterBehavior>();
                boosterBehavior.InitialiseSettings(boosterSettings[i]);
                boosterBehavior.Init();

                ActiveBoosters[i] = boosterBehavior;

                // Add booster to dictionary
                boostersLink.Add(ActiveBoosters[i].Settings.Type, ActiveBoosters[i]);
            }

            BoosterUIController = levelPanel.BoosterUIController;
            BoosterUIController.Initialise(this);
        }

        public void SetRaycastBlocker(bool active)
        {
            if (blockRayCast != null)
                blockRayCast.SetActive(active);
        }
        public void ShowUnlockedTutorials()
        {
            foreach (var boosterPair in boostersLink)
            {
                BoosterType boosterType = boosterPair.Key;
                BoosterBehavior boosterBehavior = boosterPair.Value;
                BoosterSettings settings = boosterBehavior.Settings;

                if (settings.IsUnlocked)
                {
                    StartCoroutine(DelayedStartTutorial(boosterType));
                }
            }
        }
        
        public static IEnumerator DelayedStartTutorial(BoosterType boosterType)
        {
            yield return null; // Wait 1 frame
            Unlocked?.Invoke(boosterType);
        }

        public void ShowTutorials(BoosterType boosterType)
        {
            StartCoroutine(DelayedStartTutorial(boosterType));
        }

        public static bool SelectBooster(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];

                if (SelectedBooster == boosterBehavior)
                {
                    SelectedBooster.OnDeselected();
                    SelectedBooster = null;

                    return false;
                }

                if (!boosterBehavior.IsBusy)
                {
                    if (SelectedBooster != null)
                    {
                        SelectedBooster.OnDeselected();
                        SelectedBooster = null;
                    }

                    SelectedBooster = boosterBehavior;
                    boosterBehavior.OnSelected();

                    return true;
                }
            }
            else
            {
                Debug.LogWarning(string.Format("Booster with type {0} isn't registered.", boosterType));
            }

            return false;
        }
        public void DeselectBooster()
        {
            if (SelectedBooster != null)
            {
                SelectedBooster.OnDeselected(skipStackRemoval: true);
                SelectedBooster = null;
            }
        }
        public static void ApplyToElement(BlockController clickableObject)
        {
            if (SelectedBooster != null)
            {
                if (SelectedBooster.ApplyToElement(clickableObject))
                {
                    if (!SelectedBooster.IsBusy)
                    {
                        BoosterSettings settings = SelectedBooster.Settings;

                        settings.Save--;

                        Used?.Invoke(settings.Type);

                        SelectedBooster.OnDeselected();
                        SelectedBooster = null;
                    }
                }
                else
                {
                    SelectedBooster.OnDeselected();
                    SelectedBooster = null;
                }
                
            }
        }
        public static void UseElement()
        {
            if (SelectedBooster != null)
            {
                if (!SelectedBooster.IsBusy)
                {
                    BoosterSettings settings = SelectedBooster.Settings;

                    settings.Save--;

                    Used?.Invoke(settings.Type);
                }
                if (!SelectedBooster.ApplyToElement(null))
                {
                    SelectedBooster.OnDeselected();
                    SelectedBooster = null;

                }

            }
        }
        public static void UnlockBooster(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                BoosterSettings settings = boosterBehavior.Settings;

                if (!settings.IsUnlocked)
                {
                    settings.IsUnlocked = true;
                }
            }
        }
        public void ShowBoosterClaimAnimation(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                BoosterSettings settings = boosterBehavior.Settings;
                
                StartCoroutine(PlayBoosterAnimationAndAdd(settings, settings.NoOfClaim));
            }
        }
        public static BoosterSettings GetBoosterSettings(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                BoosterSettings settings = boosterBehavior.Settings;
                return settings;
            }
            return null;

        }
        public static BoosterBehavior GetBoosterBehavior(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                return boosterBehavior;
            }
            return null;

        }
        public static void IncrementBooster(BoosterType boosterType, int amount)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                BoosterSettings settings = boosterBehavior.Settings;
                settings.Save += amount;
                if (!settings.IsUnlocked)
                {
                    settings.IsUnlocked = true;
                    OnPurchaseBooster?.Invoke(boosterType);
                }
            }
        }
       
        public bool PurchaseBooster(BoosterType boosterType)
        {
            if (boostersLink.ContainsKey(boosterType))
            {
                BoosterBehavior boosterBehavior = boostersLink[boosterType];
                BoosterSettings settings = boosterBehavior.Settings;
                if (settings.HasEnoughCurrency())
                {
                    CoinManager.SubtractCoins(settings.Coins);

                    StartCoroutine(PlayBoosterAnimationAndAdd(settings, settings.NoOfBuy));

                    return true;
                }
                else
                {
                    UIController.HidePage<BoosterPurchasePopup>(() =>
                    {
                        UIController.ShowPage<ShopPopup>();
                    });
                    return false;
                }
            }
            else
            {
                Debug.LogWarning(string.Format("[Booster]: Booster with type {0} isn't registered.", boosterType));
            }

            return false;
        }

        //  Booster Animation
        private IEnumerator PlayBoosterAnimationAndAdd(BoosterSettings settings, int count)
        {
            BoosterUIBehavior uiBehaviour = BoosterUIController.GetPanel(settings.Type);
            HomePanel homePanel = UIController.GetPage<HomePanel>();
            Vector3 destPos = GameManager.IsLevelScreen ? uiBehaviour.transform.position : homePanel.LevelButton.position;

            blockRayCast.SetActive(true);
            float delayIncrement = 0.1f;

            int animationsCompleted = 0;
            AudioManager.Instance.PlaySFX(AudioManager.Instance.boosterCreate);
            for (int i = 0; i < count; i++)
            {
                Vector3 startPos = CalculateSpawnPosition(i);
                PlayBoosterAnimation(settings.Icon, startPos, destPos, i, ref delayIncrement, () =>
                {
                    settings.Save++;
                    BoosterUIController.RedrawPanels();
                    animationsCompleted++;
                    if(GameManager.IsLevelScreen) uiBehaviour.PlayClaimSpark(); else homePanel.LevelButtonPartical.Play();
                });
            }
            while (animationsCompleted < count)
            {
                yield return null;
            }
            blockRayCast.SetActive(false);

            if (GameManager.IsLevelScreen)
            {
                BoosterUIController.OnLevelStarted();
            }
        }

        public void PlayBoosterAnimation(Sprite icon, Vector3 startPos, Vector3 endPos, int index, ref float delay, Action onComplete)
        {
            GameObject prefab = Instantiate(boosterPrefab, startPos, Quaternion.identity);
            Vector3 prefabOriginalScale = boosterPrefab.transform.localScale;

            prefab.transform.localScale = Vector3.zero;
            prefab.transform.localPosition = startPos;
            prefab.GetComponent<SpriteRenderer>().sprite = icon;

            Sequence prefabSequence = DOTween.Sequence();

            prefabSequence
                .Append(prefab.transform.DOScale(prefabOriginalScale, 0.5f).SetEase(Ease.OutBounce).SetDelay(delay))
                .Append(prefab.transform.DOMove(endPos, 0.2f).SetEase(Ease.InBack)) //0.2f
                .AppendCallback(() => {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.boosterPickUp);
                    OnBoosterReached(prefab);
                    onComplete?.Invoke();
                });

            delay += 0.15f;
        }

        //  Triggered when booster reaches endPos
        private void OnBoosterReached(GameObject prefab)
        {
            if (prefab != null)
            {
                prefab.transform.DOKill();
                Destroy(prefab); // Remove after animation
            }
        }
        private Vector3 CalculateSpawnPosition(int index)
        {
            Vector3 start = boosterSpawnPoint.position;
            // Predefined positions (x, y) with z = 0
            Vector3[] predefinedPositions = new Vector3[]
            {
                new Vector3(0, 1, 0),   // Top
                new Vector3(-1, 0, 0),  // Left
                new Vector3(1, 0, 0),   // Right
                new Vector3(0, -1, 0)   // Bottom
            };

            if (index < predefinedPositions.Length)
            {
                // Use predefined positions for the first 4 spawns
                return predefinedPositions[index] + start;
            }
            else
            {
                // For extra spawns, randomize within -1 and 1 range
                float minX = -1f, maxX = 1f;
                float minY = -1f, maxY = 1f;

                return new Vector3(
                    UnityEngine.Random.Range(minX, maxX) +start.x,
                    UnityEngine.Random.Range(minY, maxY) +start.y,
                    0f + start.z
                );
            }
        }
    }
}
