using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
namespace SortMatchPuzzle
{
    public class HomePanel : UIPage
    {
        [SerializeField] private RectTransform topBar;
        [SerializeField] private RectTransform levelButton;
        [SerializeField] private ParticleSystem levelButtonPartical;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private GameObject addLivesIcon;

        [SerializeField] private CoinUIController coinUIController;

        [Header("Buttons")]
        [SerializeField] private Button CoinBoxButton;
        [SerializeField] private Button LivesBoxButton;
        [SerializeField] private Button LevelPlayButton;
        [SerializeField] private Button SettingButton;
        [SerializeField] private Button FreeCoinsButton;
        [SerializeField] private IAPButton NoAdsButton;
        public ParticleSystem LevelButtonPartical => levelButtonPartical;
        public RectTransform LevelButton => levelButton;
        private Coroutine showCoinRoutine;
        private void OnEnable()
        {
            IAPManager.PurchaseCompleted += OnAdPurchased;
            IsAdsPurchased();
        }
        private void OnDisable()
        {
            IAPManager.PurchaseCompleted -= OnAdPurchased;
        }
        private void OnAdPurchased(ProductKeyType productKeyType, int quantity)
        {
            if (productKeyType == ProductKeyType.NoAds)
            {
                IAPManager.IsNoAdsPurchased = true;
                IsAdsPurchased();
            }
        }
        private void IsAdsPurchased()
        {
            if (IAPManager.IsNoAdsPurchased)
            {
                NoAdsButton.gameObject.SetActive(false);
            }
            else
            {
                NoAdsButton.gameObject.SetActive(true);
            }
        }
        public override void Init()
        {
            CoinBoxButton.onClick.AddListener(OnCoinBox);
            LivesBoxButton.onClick.AddListener(OnLivesBoxClick);
            LevelPlayButton.onClick.AddListener(LevelButtonClick);
            SettingButton.onClick.AddListener(OnSetting);
            FreeCoinsButton.onClick.AddListener(OnFreeCoins);
            NoAdsButton.Init(ProductKeyType.NoAds);
            LevelPlayButton.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            levelText.text = "第 " + (GameManager.LevelIndex).ToString() + " 关";
            ShowAnimation();
        }
        
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            HideAnimation();
            onAnimationComplete?.Invoke();
        }
        private void ShowAnimation()
        {
            if (topBar != null)
            {
                topBar.gameObject.SetActive(true);
                topBar.DOAnchorPosY(-159f, 0.2f).SetEase(Ease.OutBack);
            }

            if (levelButton != null)
            {
                levelButton.DOAnchorPosY(560f, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
                {
                    showCoinRoutine = StartCoroutine(ShowCoinAnimationRoutine());
                });
            }

            // 兜底：万一 tween 没推进（时间缩放/被 Kill），0.6 秒后直接把元素摆到最终位置，
            // 保证首页不会出现「只有背景、按钮不见」的状态。
            StartCoroutine(EnsureLayoutRoutine(0.6f));
        }

        private IEnumerator EnsureLayoutRoutine(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            bool fixedAny = false;

            if (topBar != null && Mathf.Abs(topBar.anchoredPosition.y - (-159f)) > 1f)
            {
                topBar.anchoredPosition = new Vector2(topBar.anchoredPosition.x, -159f);
                fixedAny = true;
            }

            if (levelButton != null && Mathf.Abs(levelButton.anchoredPosition.y - 560f) > 1f)
            {
                levelButton.anchoredPosition = new Vector2(levelButton.anchoredPosition.x, 560f);
                fixedAny = true;
            }

            if (fixedAny)
            {
                Debug.LogWarning("[UI] 入场动画未生效，已直接把 HomePanel 摆到最终位置");
                if (showCoinRoutine == null && isPageDisplayed)
                {
                    showCoinRoutine = StartCoroutine(ShowCoinAnimationRoutine());
                }
            }
        }
        private void HideAnimation()
        {
            Vector3 topBarposition = topBar.anchoredPosition;
            topBarposition.y = 112f;
            topBar.anchoredPosition = topBarposition;
            topBar.gameObject.SetActive(false);

            Vector3 levelposition = levelButton.anchoredPosition;
            levelposition.y = -170f;
            levelButton.anchoredPosition = levelposition;
        }

        private IEnumerator ShowCoinAnimationRoutine()
        {
            BoosterController.Instance.SetRaycastBlocker(true);
            bool hasUnlockableBoosters = BoosterController.BoosterUIController.HasUnlockableBoosters();
            BackgroundSkinData unlockedSkin = SkinController.Instance.CheckForNewUnlockedSkin();

            if (!hasUnlockableBoosters && unlockedSkin == null)
                BoosterController.Instance.SetRaycastBlocker(false);


            if (CoinManager.PendingCoinAddition > 0 && !CoinManager.IsAnimating)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.coins);
                CoinManager.AddCoinsAnim(CoinManager.PendingCoinAddition, true);
                yield return CoreExtensions.WaitUntilTimeout(() => !CoinManager.IsAnimating, 5f, () =>
                {
                    Debug.LogWarning("Coin animation timeout!");
                });
            }
            BoosterController.Instance.SetRaycastBlocker(false);

            if (unlockedSkin != null)
            {
                bool popupDone = false;
                var popup = UIController.ShowPage<SkinUnlockedPopup, BackgroundSkinData>(unlockedSkin);
                popup.OnPopupClosed = () => popupDone = true;  // You add this callback

                yield return new WaitUntil(() => popupDone);
            }

            if (hasUnlockableBoosters)
                BoosterController.BoosterUIController.UnlockBoosters();
            
        }
       
        private void UnlockBoosterAfterCoins()
        {
            CoinManager.OnCoinAnimationFinished -= UnlockBoosterAfterCoins;
            BoosterController.BoosterUIController.UnlockBoosters();
        }
        public void OnSetting()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            coinUIController.StopCoinAnimation();
            UIController.ShowPage<SettingPopup>();
        }
        public void OnFreeCoins()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            coinUIController.StopCoinAnimation();
            UIController.ShowPage<FreeCoinPanel>();
        }

        public void OnCoinBox()
        {
            coinUIController.StopCoinAnimation();

            NavigationBar.Instance.SelectTab(NavigationType.Shop);
            UIController.ShowPage<ShopPanel>();

        }
        public void OnLivesBoxClick()
        {
            if (LivesSystem.IsFull)
            {
                return;
            }

            coinUIController.StopCoinAnimation();

            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            UIController.ShowPage<NoMoreLivesPopup>();
        }
        public void LevelButtonClick()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            coinUIController.StopCoinAnimation();

            UIController.ShowPage<LevelPlayPopup>();
        }
        public override void StopAnimations()
        {
            if (showCoinRoutine != null)
            {
                StopCoroutine(showCoinRoutine);
                showCoinRoutine = null;
            }
            LivesSystem.StopAllAnimation();
            if(topBar!= null)DOTween.Kill(topBar);
            if (levelButton != null) DOTween.Kill(levelButton);
        }
    }
}