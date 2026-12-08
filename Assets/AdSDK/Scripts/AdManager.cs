using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using TTSDK;
#endif

// 广告平台枚举
public enum AdPlatformType
{
    [InspectorName("抖音小游戏")]
    TickTok,
    [InspectorName("TopOn聚合")]
    TopOn,
    [InspectorName("微信小游戏")]
    WebChat,
}


/// <summary>
/// 广告管理
/// </summary>
public class AdManager : MonoBehaviour
{
   // public GameObject aaa;

    private static AdManager instance;

    /// <summary>
    /// 全局唯一实例。
    /// 这里用属性而不是裸静态字段：初始场景 Loadscreen 是「additive 加载 Master → 再卸载自己」的流程，
    /// 一旦静态字段指向的物体被场景卸载销毁，属性会自动重新找一个，避免 Instance 悄悄变成 null。
    /// </summary>
    public static AdManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AdManager>();
            }

            return instance;
        }
    }

    [Header("平台")]
    public AdPlatformType adPlatformType = AdPlatformType.TickTok;
    [Header("小游戏ID")]
    public string AppId;
    [Header("激励视频广告位")]
    public List<string> videoAdIdList = new();
    [Header("插屏广告位")]

    public List<string> interAdIdList = new();

    [Header("编辑器调试（仅编辑器生效，不会打进包体）")]
    [Tooltip("编辑器里抖音 TTSDK 是空实现，不会有 OnClose 回调，勾上后点激励视频会模拟「完整观看」并正常发奖，方便验证奖励链路")]
    public bool simulateAdsInEditor = true;
    [Tooltip("模拟广告播放时长（秒）")]
    public float simulateRewardedAdSeconds = 0.8f;

    private IAdPlatform platFormIns = null;
    private float lastAdClickTime;

    /// <summary>
    /// 外部注入的「是否已购买去广告」判断。由游戏层（IAPInitModule）注册，
    /// AdSDK 目录本身不依赖具体工程的内购实现，方便整套拷到别的抖音小游戏。
    /// </summary>
    public static Func<bool> ShouldSuppressAds;

    private bool IsAdsSuppressed => ShouldSuppressAds != null && ShouldSuppressAds();

     void Awake()
    {
        if (instance != null && instance != this)
        {
            // 工程里实际存在两个 AdManager：
            //   1) Init 场景根节点上那个 —— AppId / 广告位都填好了；
            //   2) Initializer 预制体里那个 —— AppId 和广告位都是空的。
            // 两者 Awake 顺序在 Unity 里是不确定的，谁先跑谁就占住 Instance。
            // 一旦空配置那份赢了，后面就会拿空 ID 去请求平台（真机上表现就是 1002 /
            // adUnitId is not exist）。所以这里改成「配置齐全的优先」。
            bool selfReady = IsConfigured(this);
            bool otherReady = IsConfigured(instance);

            if (selfReady && !otherReady)
            {
                // 自己更完整：接管静态实例，把空配置那份干掉
                AdManager stale = instance;
                instance = this;
                if (stale != null)
                {
                    stale.enabled = false;
                    Destroy(stale.gameObject);
                }
                Debug.Log("[广告] 场景里有多个 AdManager，已保留填了广告位配置的那个");
            }
            else
            {
                // 对方更完整，或者双方一样：销毁自己，避免广告平台被初始化两次。
                // 先 enabled=false：Destroy 是延迟到帧末执行的，不禁用的话本帧 Start() 仍会跑，
                // 会把 TT.InitSDK 和广告平台再初始化一遍。
                enabled = false;
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            instance = this;
        }

        // 关键：LoadscreenScene 用 LoadSceneAsync(1, Additive) 加载 Master，随后 UnloadSceneAsync(0)
        // 卸载初始场景。AdManager 如果留在初始场景里，会跟着一起被销毁，静态 Instance 变成
        // 「已销毁对象」（Unity 里 == null 为 true），点广告时就报「场景里没有 AdManager」。
        // 所以这里把它移到根节点并设为跨场景常驻。
        if (transform.parent != null)
        {
            transform.SetParent(null, true);
        }

        if (transform.root == transform)
        {
            DontDestroyOnLoad(gameObject);
            Debug.Log("[广告] AdManager 已设为跨场景常驻");
        }
        else
        {
            Debug.LogWarning("[广告] AdManager 不在根节点，无法跨场景常驻，切换场景后广告可能失效");
        }
    }

    private void Start()
    {
        // 抖音小游戏 SDK 初始化（WebGL 真机环境；编辑器下 TTSDK 为 mock，不需要初始化）
        InitTTSdk();

        if (string.IsNullOrWhiteSpace(this.AppId))
        {
            Debug.LogWarning("[广告] 未填写小游戏 AppId：请在 Init 场景的 AdManager 节点填 AppId");
        }
        
        if (this.videoAdIdList == null || this.videoAdIdList.Count == 0)
        {
            Debug.LogWarning("[广告] 激励视频广告位为空：请把抖音开放平台里创建的激励视频广告位 ID " +
                             "填到 Init 场景 AdManager 节点的 videoAdIdList，否则玩家看不了广告、拿不到奖励");
        }

        if (this.interAdIdList == null || this.interAdIdList.Count == 0)
        {
            Debug.LogWarning("[广告] 插屏广告位为空：请把插屏广告位 ID 填到 Init 场景 AdManager 节点的 interAdIdList，否则插屏不会展示");
        }

        switch (adPlatformType)
        {
            case AdPlatformType.TickTok:
                try
                {
                    platFormIns = new TikTokPlatform(this.AppId, this.GetRandVideoAdId(), this.GetRandScreenAdId());
                }
                catch (Exception e)
                {
                    // 广告平台初始化失败绝不能把 AdManager.Start 打断，
                    // 否则后面的广告位日志、埋点时间都不跑了，而且会掩盖真正的启动问题。
                    platFormIns = null;
                    Debug.LogError($"[广告] 抖音平台初始化异常（不影响游戏启动）：{e}");
                }

                break;
            case AdPlatformType.TopOn:
                Debug.LogWarning("TopOn广告平台尚未实现");
                break;
        }
        
        // 添加广告平台初始化检查
        if (this.platFormIns == null)
        {
            Debug.LogError($"未初始化广告平台：{this.adPlatformType}");
        }
        else
        {
            Debug.Log($"[广告] 平台已就绪：抖音小游戏 AppId=[{this.AppId}]，激励视频=[{this.GetRandVideoAdId()}]，插屏=[{this.GetRandScreenAdId()}]");
        }
        
        this.lastAdClickTime = Time.time;
    }

    private void InitTTSdk()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            // OnTTContainerInitCallback 的签名是 void Invoke(int code, ContainerEnv env)
            TT.InitSDK((code, env) =>
            {
                if (code == 0)
                {
                    Debug.Log("[抖音SDK] 初始化完成");
                }
                else
                {
                    // 1 = SDK 版本不支持，2 = 引擎版本不支持
                    Debug.LogWarning($"[抖音SDK] 初始化失败，错误码 {code}");
                }
            });
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音SDK] 初始化异常（不影响广告接口调用）：{e.Message}");
        }
#endif
    }


    /// <summary>
    /// 播放插屏广告
    /// </summary>
    public void ShowInterstitialAd()
    {
        // 已购买「去广告」则不弹插屏（激励视频是玩家主动触发，不在此列）
        if (this.IsAdsSuppressed) return;

#if UNITY_EDITOR
        if (this.simulateAdsInEditor)
        {
            Debug.Log("[广告] 编辑器模拟插屏广告：真机上这里会全屏播放，编辑器里只记录调用");
            return;
        }
#endif

        if (this.platFormIns == null)
        {
            Debug.LogWarning("[广告] 广告平台不可用，插屏调用已跳过");
            return;
        }

        try
        {
            string interId = this.GetRandScreenAdId();
            if (string.IsNullOrEmpty(interId))
            {
                Debug.Log("[广告] 未配置插屏广告位，插屏调用已跳过");
                return;
            }
            this.platFormIns.ShowInterstitialAd(interId);
        }
        catch (Exception e)
        {
            // WebGL 里未捕获异常可能直接让整个游戏进程停下来（尤其是关了异常支持时）
            Debug.LogWarning($"[广告] 插屏调用异常（已忽略）：{e.Message}");
        }
    }

    /// <summary>
    /// 激励视频是否已就绪（UI 用它决定按钮可点/转圈）
    /// </summary>
    public bool IsRewardedVideoAdReady()
    {
#if UNITY_EDITOR
        // 编辑器模拟时按钮直接按「就绪」显示，否则会因为 mock 不触发 OnLoad 一直转圈
        if (this.simulateAdsInEditor) return true;
#endif
        return this.platFormIns != null && this.platFormIns.IsRewardedVideoAdReady();
    }

    /// <summary>
    /// 激励视频是否「根本用不了」：没配广告位，或广告位被平台判定无效。
    /// UI 用这个来停止转圈等待，避免按钮永远显示加载中。
    /// </summary>
    public bool IsRewardedAdUnavailable()
    {
        if (this.videoAdIdList == null || this.videoAdIdList.Count == 0)
            return true;

        var tiktok = this.platFormIns as TikTokPlatform;
        return tiktok != null && tiktok.RewardAdUnitInvalid;
    }

    /// <summary>
    /// 跳转场景
    /// </summary>
    /// <param name="onSuccess">成功回调</param>
    /// <param name="onFail">失败回调</param>
    public void NavigateToScene(Action onSuccess = null, Action<string> onFail = null)
    {
        if (this.platFormIns == null)
        {
            Debug.LogError("广告平台实例未初始化，无法跳转场景");
            onFail?.Invoke("广告平台实例未初始化");
            return;
        }
        
        try
        {
            this.platFormIns.NavigateToScene(onSuccess, onFail);
        }
        catch (Exception e)
        {
            Debug.LogError($"跳转场景时发生异常：{e.Message}");
            onFail?.Invoke($"跳转场景时发生异常：{e.Message}");
        }
    }
    public void ShareGame(Action<bool> callBack = null)
    {
        this.platFormIns?.ShareGame(callBack);
    }

    /// <summary>
    /// 播放激励视频广告
    /// </summary>
    /// <param name="onSuccess">成功回调</param>
    /// <param name="onFail">失败回调</param>
    public void ShowRewardedVideoAd(Action onSuccess, Action<string> onFail)
    {
        if (!this.CheckTimeLimit())
        {
            // 之前这里直接 return，调用方收不到任何回调，按钮会一直停在转圈状态
            onFail?.Invoke("点击过于频繁，请稍后再试");
            return;
        }

#if UNITY_EDITOR
        if (this.simulateAdsInEditor)
        {
            this.StartCoroutine(this.SimulateRewardedAdRoutine(onSuccess));
            return;
        }
#endif

        if (this.platFormIns == null)
        {
            Debug.LogError("广告平台实例未初始化，无法显示广告");
            onFail?.Invoke("广告平台实例未初始化");
            return;
        }
        
        string adId = this.GetRandVideoAdId();
        if (string.IsNullOrEmpty(adId))
        {
            // 广告位没配置时不要拿占位 ID 去请求，抖音会连续回 1002 并刷屏
            Debug.LogWarning("[广告] 未配置激励视频广告位，本次不请求广告");
            onFail?.Invoke("广告暂不可用");
            return;
        }

        try
        {
            this.platFormIns.ShowRewardedVideoAd(adId, onSuccess, onFail);
        }
        catch (Exception e)
        {
            Debug.LogError($"显示广告时发生异常：{e.Message}");
            onFail?.Invoke($"显示广告时发生异常：{e.Message}");
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// 编辑器专用：模拟完整观看激励视频后回调成功。
    /// 抖音 TTSDK 在编辑器里是空实现，不模拟的话点击永远不会触发 onSuccess，奖励链路没法在编辑器里验证。
    /// </summary>
    private IEnumerator SimulateRewardedAdRoutine(Action onSuccess)
    {
        float duration = Mathf.Max(0.1f, this.simulateRewardedAdSeconds);
        Debug.Log($"[广告] 编辑器模拟激励视频：{duration:F1} 秒后按「完整观看」回调");
        yield return new WaitForSecondsRealtime(duration);
        Debug.Log("[广告] 编辑器模拟激励视频完成，触发奖励回调");
        onSuccess?.Invoke();
    }
#endif


    // 随机取一个激励视频广告位ID
    private string GetRandVideoAdId()
    {
        if (this.videoAdIdList == null || this.videoAdIdList.Count == 0)
        {
            return "";
        }
        int index = UnityEngine.Random.Range(0, this.videoAdIdList.Count);
        // 从开放平台复制过来的 ID 经常带首尾空格/换行，直接透传会让平台判定
        // 「adUnitId is not exist in this microgame」(1002)，这里统一清干净
        return CleanAdId(this.videoAdIdList[index]);
    }

    // 随机取一个插屏广告位ID
    private string GetRandScreenAdId()
    {
        if (this.interAdIdList == null || this.interAdIdList.Count == 0)
        {
            return "";
        }
        int index = UnityEngine.Random.Range(0, this.interAdIdList.Count);
        return CleanAdId(this.interAdIdList[index]);
    }

    /// <summary>
    /// 判断某个 AdManager 是否「配置齐全」：填了 AppId 且至少有一个激励视频广告位。
    /// 用于在多个实例共存时决定保留哪一个。
    /// </summary>
    private static bool IsConfigured(AdManager mgr)
    {
        if (mgr == null) return false;
        if (string.IsNullOrWhiteSpace(mgr.AppId)) return false;
        if (mgr.videoAdIdList == null || mgr.videoAdIdList.Count == 0) return false;
        return !string.IsNullOrEmpty(CleanAdId(mgr.videoAdIdList[0]));
    }

    /// <summary>
    /// 广告位 ID 清洗：去掉首尾空白、全角空格、零宽字符和换行。
    /// 这些字符肉眼看不出，但会让抖音平台报 1002「adUnitId is not exist in this microgame」。
    /// </summary>
    private static string CleanAdId(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return "";
        return raw.Trim().Trim('\u3000', '\u200B', '\uFEFF', '\r', '\n', '\t').Trim();
    }

    // 限制 0.5 秒内广告只能触发一次
    private bool CheckTimeLimit()
    {
        if (Time.time - lastAdClickTime < 0.5f)
        {
            Debug.LogWarning("广告点击过于频繁，请稍后再试。");
            return false;
        }
        lastAdClickTime = Time.time;
        return true;
    }
}
