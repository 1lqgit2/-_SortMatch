using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public class RewardedAdUIController : MonoBehaviour
    {
        [Header("Required")]
        [SerializeField] private Button adButton;

        [Header("Optional UI")]
        [SerializeField] private GameObject loadingIcon;
        [SerializeField] private GameObject adsIcon;
        [SerializeField] private Image buttonImage;
        [SerializeField] private Sprite enabledSprite;
        [SerializeField] private Sprite disabledSprite;

        
        public Action onAdRewarded;

        private Coroutine adCheckRoutine;
        private Tween loadingTween;

        // 请求中标记：防止连点两次叠出两条成功回调、把奖励发两遍
        private bool isRequesting;

        public void Init()
        {
            adButton.onClick.AddListener(OnClickButton);
            adButton.AddScaler(ButtonShape.Rectangle);
        }

        private void OnEnable()
        {
            isRequesting = false;
            UpdateButtonState();
            adCheckRoutine = StartCoroutine(CheckAdAvailability());

            if (loadingIcon != null && loadingIcon.activeSelf)
                StartLoadingAnimation();
        }

        private void OnDisable()
        {
            if (adCheckRoutine != null)
                StopCoroutine(adCheckRoutine);

            StopLoadingAnimation();
        }
        private void StopLoadingAnimation()
        {
            loadingTween?.Kill();
            loadingTween = null;
        }
        private void StartLoadingAnimation()
        {

            loadingTween = loadingIcon.transform
                .DORotate(new Vector3(0, 0, -360), 3f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1);
        }
        private void UpdateButtonState()
        {
            bool unavailable = AdManager.Instance != null && AdManager.Instance.IsRewardedAdUnavailable();
            bool isReady = !unavailable &&
                           AdManager.Instance != null &&
                           AdManager.Instance.IsRewardedVideoAdReady();

            if (loadingIcon != null)
            {
                // 广告位没配/无效时不要再转圈，否则按钮会永远停在加载状态
                bool showLoading = !unavailable && !isReady;
                loadingIcon.SetActive(showLoading);
                if (showLoading && loadingTween == null)
                    StartLoadingAnimation();
                else
                    StopLoadingAnimation();
            }
                

            if (adsIcon != null)
                adsIcon.SetActive(isReady);

            if (buttonImage != null)
                buttonImage.sprite = isReady ? enabledSprite : disabledSprite;
        }

        private IEnumerator CheckAdAvailability()
        {
            while (AdManager.Instance == null ||
                   (!AdManager.Instance.IsRewardedVideoAdReady() &&
                    !AdManager.Instance.IsRewardedAdUnavailable()))
            {
                yield return new WaitForSeconds(0.5f);
            }

            UpdateButtonState(); // Once ad is ready, enable button
        }

        private void OnClickButton()
        {
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.touch);

            if (isRequesting)
            {
                Debug.Log("[广告] 上一个广告请求还没结束，忽略这次点击");
                return;
            }

            if (AdManager.Instance == null)
            {
                Debug.LogError("[广告] 场景里没有 AdManager，无法播放激励视频");
                return;
            }

            if (AdManager.Instance.IsRewardedAdUnavailable())
            {
                Debug.LogWarning("[广告] 广告位未配置或无效，本次点击已忽略");
                UpdateButtonState();
                return;
            }

            isRequesting = true;

            AdManager.Instance.ShowRewardedVideoAd(
                () =>
                {
                    isRequesting = false;
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.purchaseComplete);
                    onAdRewarded?.Invoke();
                    // 抖音端播完会销毁并重建实例，这里同步一下图标/转圈状态
                    UpdateButtonState();
                },
                (error) =>
                {
                    isRequesting = false;
                    Debug.LogWarning($"[广告] 激励视频未完成：{error}");
                    // 失败/未看完时刷新一次按钮状态，避免停在转圈
                    UpdateButtonState();
                });
        }
    }
}