using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;
using System.Collections;
namespace SortMatchPuzzle
{
    public class NoMoreLivesPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [Header("Reffiler")]
        [SerializeField] private int refillCoins;
        [SerializeField] private TMP_Text refillCoinText;
        [SerializeField] private Button onRefillCoins;

        [Header("Free Lives")]
        [SerializeField] private int freeLivesCount;
        [SerializeField] private TMP_Text freeLives;
        [SerializeField] private RewardedAdUIController onFreeLives;

        [SerializeField] private TMP_Text livesTitle;
        [SerializeField] private TMP_Text livesCount;
        [SerializeField] private TMP_Text livesTimer;
        
        [SerializeField] private TMP_Text livesCoinText;

        [SerializeField] private GameObject livesWatchLine;

        [SerializeField] private Button onBackButton;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button onCoinBox;

        private void OnEnable()
        {
            LivesSystem.StatusChanged += OnStatusChanged;
        }

        private void OnDisable()
        {
            LivesSystem.StatusChanged -= OnStatusChanged;
        }
        public override void Init()
        {
            onBackButton.onClick.AddListener(BackgroundClick);
            onCloseButton.onClick.AddListener(BackClick);
            onCoinBox.onClick.AddListener(OnCoinBox);
            onRefillCoins.onClick.AddListener(RefillLives);

            onCloseButton.AddScaler(ButtonShape.Round);
            onRefillCoins.AddScaler(ButtonShape.Rectangle);

            onFreeLives.Init();
            onFreeLives.onAdRewarded = OnRewardedAdCompleted;

            OnStatusChanged(LivesSystem.Status);
        }
        public override void OnPageResume()
        {
            livesWatchLine.transform.eulerAngles = Vector3.zero;
            SetFreeLivesData();
            SetRefillerData();
        }
        public override void PlayShowAnimation()
        {
            animPopup.Show();
            StartClockAnimation();
            livesCoinText.text = CoinManager.GoldCoin.ToString();
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            StopClockAnimation();
            animPopup.Hide(onCompleted: onAnimationComplete);
            
        }
        private void SetFreeLivesData()
        {
            string lifeText = "个免费体力";
            freeLives.text = $"{freeLivesCount}{lifeText}";

        }
        private void SetRefillerData()
        {
            refillCoinText.text = $"{refillCoins}";
        }
        public void OnCoinBox()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            UIController.HidePage<NoMoreLivesPopup>(() =>
            {
                UIController.ShowPage<ShopPopup>();
            });
        }
        private void OnRewardedAdCompleted()
        {
            // 体力拉到 4/5 时再看广告 +2 会溢出上限，这里按剩余空间发放，别让广告奖励变成无效数值
            int space = LivesSystem.MaxLivesCount - LivesSystem.Status.LivesCount;
            int add = Mathf.Min(freeLivesCount, Mathf.Max(0, space));

            if (add <= 0)
            {
                Debug.LogWarning("[广告] 体力已满，本次激励视频奖励无法发放");
                BackHandler.BackEvent();
                return;
            }

            LivesSystem.AddLife(add);
        }
       
        public void RefillLives()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            if (CoinManager.IsEnoughCoin(refillCoins))
            {
                CoinManager.SubtractCoins(refillCoins);
                LivesSystem.RefillLives();
            }
            else
            {
                UIController.HidePage<NoMoreLivesPopup>(() =>
                {
                    UIController.ShowPage<ShopPopup>();
                });
            }
        }
       
        private void OnStatusChanged(LivesStatus status)
        {

            livesCount.text = status.LivesCount.ToString();

            if (status.NewLifeTimerEnabled)
            {
                livesTimer.text = LivesSystem.GetFormatedTime(status.NewLifeTime);
            }

            if (status.LivesCount >= LivesSystem.MaxLivesCount)
            {
                BackHandler.BackEvent();
            }
            else if (status.LivesCount == 0)
            {
                livesTitle.text = "体力不足！";
            }
            else
            {
                livesTitle.text = "补充体力！";
            }
        }

        private Coroutine clockTickCoroutine;

        private IEnumerator ClockTickRoutine()
        {
            while (true)
            {
                // Rotate clock hand by -6 degrees (360 / 60 seconds)
                livesWatchLine.transform.DOLocalRotate(new Vector3(0, 0, -90), 0.3f, RotateMode.LocalAxisAdd)
                    .SetEase(Ease.Linear);

                yield return new WaitForSeconds(1f);
            }
        }
        private void StartClockAnimation()
        {
            if (clockTickCoroutine != null) return; // already running

            clockTickCoroutine = StartCoroutine(ClockTickRoutine());
        }

        private void StopClockAnimation()
        {
            if (clockTickCoroutine != null)
            {
                StopCoroutine(clockTickCoroutine);
                clockTickCoroutine = null;
            }

            if (livesWatchLine != null && livesWatchLine.transform != null)
            {
                livesWatchLine.transform.DOKill();
            }
        }
        public override void StopAnimations()
        {
            StopClockAnimation();
            LivesSystem.StopAllAnimation();
        }
    }
}
