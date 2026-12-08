using System.Collections.Generic;
using UnityEngine;
using System;

namespace SortMatchPuzzle
{
    public class UIController : MonoBehaviour
    {
        private static List<UIPage> pages;
        private static Dictionary<Type, UIPage> pagesLink = new Dictionary<Type, UIPage>();

        public void Init()
        {
            pages = new List<UIPage>();
            pagesLink = new Dictionary<Type, UIPage>();
            for (int i = 0; i < transform.childCount; i++)
            {
                UIPage uiPage = transform.GetChild(i).GetComponent<UIPage>();
                if (uiPage != null)
                {
                    uiPage.SetName();

                    if (pagesLink.ContainsKey(uiPage.GetType()))
                    {
                        Debug.LogError($"[UI Controller] Page {uiPage.GetType()} is already added to the Popup Utils. Please remove the duplicate object to resolve this issue.", uiPage);

                        continue;
                    }

                    pagesLink.Add(uiPage.GetType(), uiPage);

                    pages.Add(uiPage);
                    uiPage.Init();
                }
            }
        }

        public static T ShowPage<T, TData>(TData data = default, Action onPageOpened = null) where T : UIPage
        {
            Type pageType = typeof(T);
            UIPage page = pagesLink[pageType];
            GameManager.SetGameMode((page is LevelPanel) ? GameMode.Playing : GameMode.Pause);
            BoosterController.Instance.SetRaycastBlocker(false);
            if (!page.IsPageDisplayed)
            {
                page.OnPageResume();

                // Check if the page implements IPageWithData<TData>
                if (page is IPageWithData<TData> pageWithData)
                {
                    // Call SetData if the page implements IPageWithData<TData>
                    pageWithData.SetData(data);
                }

                page.ActivePage();
                page.PlayShowAnimation();
                BackHandler.AddRecentlyScreen(page.name,page, page.gameObject);
                onPageOpened?.Invoke();
            }
            return (T)page;
        }
        public static void ShowPage<T>(Action onPageOpened = null) where T : UIPage
        {
            
            Type pageType = typeof(T);
            UIPage page = pagesLink[pageType];
            GameManager.SetGameMode((page is LevelPanel) ? GameMode.Playing : GameMode.Pause);
            BoosterController.Instance.SetRaycastBlocker(false);
            if (!page.IsPageDisplayed)
            {
                page.OnPageResume();
                page.ActivePage();
                try
                {
                    page.PlayShowAnimation();
                }
                catch (Exception e)
                {
                    // 动画异常不能打断页面切换链（否则页面 active 了但后续回调不执行）
                    Debug.LogError($"[UI] {pageType.Name} 入场动画异常：{e}");
                }
                BackHandler.AddRecentlyScreen(page.name,page, page.gameObject);
                onPageOpened?.Invoke();
            }
        }

        public static void HidePage<T>(Action onPageClosed = null)
        {
            GameManager.SetGameMode(GameMode.Playing);
            Type pageType = typeof(T);
            UIPage page = pagesLink[pageType];
            if (page.IsPageDisplayed)
            {

                page.PlayHideAnimation(() =>
                {
                    page.DeActivePage();
                    onPageClosed?.Invoke();
                });
            }
            else
            {
                onPageClosed?.Invoke();
            }
        }
        public static void ShowPageByType(Type pageType)
        {
            BoosterController.Instance.SetRaycastBlocker(false);
            if (pagesLink.TryGetValue(pageType, out var page) && !page.IsPageDisplayed)
            {
                GameManager.SetGameMode((page is LevelPanel) ? GameMode.Playing : GameMode.Pause);
                page.OnPageResume();
                page.ActivePage();
                page.PlayShowAnimation();
                BackHandler.AddRecentlyScreen(page.name,page, page.gameObject);
            }
        }
        public static void HidePageByType(Type pageType, Action onPageClosed = null)
        {
            GameManager.SetGameMode(GameMode.Playing);
            if (pagesLink.TryGetValue(pageType, out var page) && page.IsPageDisplayed)
            {
                page.PlayHideAnimation(() =>
                {
                    page.DeActivePage();
                    onPageClosed?.Invoke();
                });
            }
            else
            {
                onPageClosed?.Invoke();
            }
            
        }
        public static T GetPage<T>() where T : UIPage
        {
            UIPage page;

            if (pagesLink.TryGetValue(typeof(T), out page))
                return (T)page;

            return null;
        }
       
        
        public static bool IsPageDisplayed<T>() where T : UIPage
        {
            return TryGetPage<T>(out var page) && page.IsPageDisplayed;
        }

        /// <summary>当前是否已有任何页面处于显示状态（启动看门狗用）。</summary>
        public static bool AnyPageDisplayed
        {
            get
            {
                if (pages == null) return false;

                for (int i = 0; i < pages.Count; i++)
                {
                    var page = pages[i];
                    if (page != null && page.IsPageDisplayed) return true;
                }
                return false;
            }
        }

        public static bool TryGetPage<T>(out T page) where T : UIPage
        {
            page = null;
            if (pagesLink.TryGetValue(typeof(T), out var uiPage))
            {
                page = uiPage as T;
                return true;
            }
            return false;
        }
        public static Type GetPageTypeFromGameObject(GameObject go)
        {
            foreach (var kvp in pagesLink)
            {
                if (kvp.Value.gameObject == go)
                {
                    return kvp.Key;
                }
            }
            return null;
        }
        public static void StopAllPageAnimations()
        {
            if (pages == null) return;

            foreach (var page in pages)
            {
                if (page == null || page.gameObject == null) continue;

                page?.StopAnimations();
            }
        }
    }
}
