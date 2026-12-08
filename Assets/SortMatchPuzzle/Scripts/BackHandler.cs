using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class BackHandler
    {
        public static List<RecentlyAddedScreen> RecentScreen = new List<RecentlyAddedScreen>();

        public static void BackEvent()
        {
            if (GameManager.GameMode == GameMode.Win) return;

            if (TutorialController.TutorialActive) return;

            if (UIController.IsPageDisplayed<SuccessErrorPopup>()) // Prioritize this
            {
                RemoveRecentlyScreen();
                return;
            }

            if (UIController.IsPageDisplayed<OutOfMovesPopup>() 
                || UIController.IsPageDisplayed<LevelCompletePanel>() 
                || UIController.IsPageDisplayed<UnlockBoosterPopup>()
                || UIController.IsPageDisplayed<LoadingPopup>())
            {
                return;
            }

            if (UIController.IsPageDisplayed<ShopPopup>()) // ShopPanel
            {
                RemoveRecentlyScreen(() =>
                {
                    UIController.ShowPage<FreeCoinPanel>();
                });
                return;
            }

            if (UIController.IsPageDisplayed<ContinueOnFailedPopup>()) // Continues Popup
            {
                RemoveRecentlyScreen(() =>
                {
                    UIController.ShowPage<LevelFailedPopup>();
                });   // LevelFailed
                return;
            }

            if (UIController.IsPageDisplayed<BoosterGuidePopUp>()) // Booster Guide Popup
            {
                BoosterGuidePopUp gameUI = UIController.GetPage<BoosterGuidePopUp>();
                gameUI.OnBackground();
                return;
            }
            if (UIController.IsPageDisplayed<LevelFailedPopup>()) 
            {
                UIController.HidePage<LevelFailedPopup>();
                UIController.HidePage<LevelPanel>();
                GameManager.IsLevelScreen = false;
                return;
            }
            // Default fallback
            RemoveRecentlyScreen();
        }

        public static void AddRecentlyScreen(string name,UIPage page, GameObject gameObject)
        {
            var data = new RecentlyAddedScreen { name = name,page = page, gameObject = gameObject };

            if (name == ScreenState.HomePanel || name == ScreenState.CollectionPanel || name == ScreenState.ShopPanel)
                RecentScreen.Clear();

            var isExist = RecentScreen.Find(x => x.name == name);

            if (isExist != null)
                RecentScreen.Remove(isExist);

            RecentScreen.Add(data);

        }

        public static void RemoveRecentlyScreen(Action onPageClosed = null)
        {
            if (RecentScreen.Count > 1)
            {
                var lastToSecondItem = RecentScreen[RecentScreen.Count - 2];
                var lastItem = RecentScreen[RecentScreen.Count - 1];

                if (lastItem.name == ScreenState.LevelPanel)
                {
                    UIController.ShowPage<QuitLevelPopup>();
                    return;
                }
                RecentScreen.RemoveAt(RecentScreen.Count - 1);
                if (lastItem.gameObject.TryGetComponent<UIPage>(out var lastPage))
                {
                    Type type = UIController.GetPageTypeFromGameObject(lastItem.gameObject);

                    if (type != null)
                    {
                        UIController.HidePageByType(type, () =>
                        {
                            onPageClosed?.Invoke();
                           
                        });
                    }
                }
                else
                {
                    lastItem.gameObject.SetActive(false);
                }

                if (onPageClosed == null)
                    ShowLastToSecond(lastToSecondItem);

            }
            else if (RecentScreen.Count == 1 && (RecentScreen[0].name == ScreenState.HomePanel
                || RecentScreen[0].name == ScreenState.ShopPanel || RecentScreen[0].name == ScreenState.CollectionPanel))
            {
                UIController.ShowPage<QuitGamePopup>();
            }
        }

        private static void ShowLastToSecond(RecentlyAddedScreen lastToSecondItem)
        {
            if (lastToSecondItem.gameObject != null)
            {
                if (lastToSecondItem.gameObject.TryGetComponent<UIPage>(out var page))
                {
                    Type type = UIController.GetPageTypeFromGameObject(lastToSecondItem.gameObject);

                    if (lastToSecondItem.name == ScreenState.NoMoreLivesPopup && 
                        (LivesSystem.IsFull || LivesSystem.InfiniteMode))
                    {
                        RemoveRecentlyScreen();
                        return;
                    }

                    if (type != null)
                    {
                        UIController.ShowPageByType(type); // Registered in PopupUtils
                    }
                }
                else
                {
                    lastToSecondItem.gameObject.SetActive(true); // Fallback
                }
            }
        }
        public static void RemoveAllAboveLevelPanel(Action onAllClosed = null)
        {
            // Start from the last shown page (top of stack)
            for (int i = RecentScreen.Count - 1; i >= 0; i--)
            {
                var item = RecentScreen[i];

                // Stop when we hit LevelPanel
                if (item.name == ScreenState.LevelPanel)
                    break;

                // Remove from stack
                RecentScreen.RemoveAt(i);

                // Hide the page properly
                if (item.gameObject.TryGetComponent<UIPage>(out var page))
                {
                    Type type = UIController.GetPageTypeFromGameObject(item.gameObject);
                    if (type != null)
                        UIController.HidePageByType(type);
                }
                else
                {
                    item.gameObject.SetActive(false);
                }
            }

            BoosterController.Instance.DeselectBooster();
            onAllClosed?.Invoke();
        }
    }
}
