using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using System.Collections;
namespace SortMatchPuzzle
{
    public class SettingPopup : UIPage
    {
        [SerializeField] private ScaleAnimation animPopup;
        [SerializeField] private Button onCloseButton;
        [SerializeField] private Button shareAppButton;
        [SerializeField] private Button rateAppButton;
        [SerializeField] private Button moreAppButton;
        [SerializeField] private Button privacyButton;
        [SerializeField] private Button privacySetting;

        [Header("插屏广告")]
        [Tooltip("打开设置界面时是否尝试弹插屏广告。抖音端本身有「模块启动15秒内不展示」「两次插屏间隔30秒」的限制，被限频时会自动跳过。")]
        [SerializeField] private bool showInterstitialOnOpen = true;
        [Tooltip("等设置弹窗的缩放动画起来之后再弹插屏，避免全屏广告盖掉入场动画")]
        [SerializeField] private float interstitialDelay = 0.4f;

        private Coroutine interstitialRoutine;

        public override void Init()
        {
            onCloseButton.onClick.AddListener(BackClick);
            shareAppButton.onClick.AddListener(OnClickShareApp);
            rateAppButton.onClick.AddListener(OnClickRateThisApp);
            moreAppButton.onClick.AddListener(OnClickMoreApp);
            privacyButton.onClick.AddListener(OnClickPrivacy);
            privacySetting.onClick.AddListener(OnClickPrivacySetting);

            onCloseButton.AddScaler(ButtonShape.Round);
            shareAppButton.AddScaler(ButtonShape.Rectangle);
            rateAppButton.AddScaler(ButtonShape.Rectangle);
            moreAppButton.AddScaler(ButtonShape.Rectangle);
            privacyButton.AddScaler(ButtonShape.Rectangle);
        }
        public override void PlayShowAnimation()
        {
            CheckPrivacyStatus();
            animPopup.Show();

            if (!showInterstitialOnOpen) return;

            CancelInterstitialRoutine();
            interstitialRoutine = StartCoroutine(ShowInterstitialRoutine());
        }
        public override void PlayHideAnimation(Action onAnimationComplete)
        {
            // 玩家在延迟内就关掉设置，插屏不该再弹出来
            CancelInterstitialRoutine();
            animPopup.Hide(onCompleted: onAnimationComplete);
        }

        private IEnumerator ShowInterstitialRoutine()
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, interstitialDelay));
            interstitialRoutine = null;

            if (!IsPageDisplayed) yield break;

            AdManager.Instance?.ShowInterstitialAd();
        }

        private void CancelInterstitialRoutine()
        {
            if (interstitialRoutine == null) return;

            StopCoroutine(interstitialRoutine);
            interstitialRoutine = null;
        }
        public void OnClickShareApp()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            StartCoroutine(ShareTextInAnroid());
        }
        
        public IEnumerator ShareTextInAnroid()
        {
            var shareSubject = "在手机上玩《色块排序》"; //Subject text
            var shareMessage = "点此下载《色块排序》：\n" +//Message text
                               "https://play.google.com/store/apps/details?id=" + GameManager.Instance.GameSettings.AppPackageName; //Your link


            if (!Application.isEditor)
            {
                AndroidJavaClass intentClass =
                    new AndroidJavaClass("android.content.Intent");
                AndroidJavaObject intentObject =
                    new AndroidJavaObject("android.content.Intent");
                intentObject.Call<AndroidJavaObject>
                    ("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
                //put text and subject extra
                intentObject.Call<AndroidJavaObject>("setType", "text/plain");

                intentObject.Call<AndroidJavaObject>
                    ("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), shareSubject);
                intentObject.Call<AndroidJavaObject>
                    ("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), shareMessage);

                //call createChooser method of activity class
                AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");

                AndroidJavaObject currentActivity =
                    unity.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject chooser =
                    intentClass.CallStatic<AndroidJavaObject>
                    ("createChooser", intentObject, "Share Via");
                currentActivity.Call("startActivity", chooser);

            }

            yield return null;
        }
        public void OnClickRateThisApp()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            string url;
            try
            {
                url = "http://play.google.com/store/apps/details?id=" + GameManager.Instance.GameSettings.AppPackageName;
                Application.OpenURL(url);
            }
            catch
            {
                url = "market://details?id=" + GameManager.Instance.GameSettings.AppPackageName;
                Application.OpenURL(url);
            }
        }
        public void OnClickMoreApp()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            Application.OpenURL("http://play.google.com/store/apps/developer?id=" + GameManager.Instance.GameSettings.DeveloperId);
        }
        public void OnClickPrivacy()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            Application.OpenURL(GameManager.Instance.GameSettings.PrivacyPolicy);
        }

        private void CheckPrivacyStatus()
        {
            // 抖音小游戏没有 AdMob 的 UMP 授权表单，第三方广告授权入口直接隐藏，
            // 用户通过下方「隐私政策」按钮查看协议全文。
            if (privacySetting != null)
            {
                privacySetting.gameObject.SetActive(false);
            }
        }
        public void OnClickPrivacySetting()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);

            // 抖音端无第三方广告授权表单，改为直接打开隐私政策页面
            Application.OpenURL(GameManager.Instance.GameSettings.PrivacyPolicy);
        }
        public override void StopAnimations()
        {
            CancelInterstitialRoutine();
            animPopup?.KillAll();
        }
    }
}