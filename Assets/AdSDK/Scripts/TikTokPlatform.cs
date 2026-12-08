using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

//#if TickTok
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;

/*
 * 抖音平台广告
 */
public class TikTokPlatform : IAdPlatform
{
    /// <summary>
    /// 是否向第三方（ecpm.xxhygames.com）上报 openid/机型等数据做 ECPM 与转化回传。
    /// 默认关闭：上面报会把用户信息发到外部服务器，抖音审核和隐私政策里必须申报，
    /// 确认是自己的后台、且已在上架材料里写明后再改成 true。
    /// </summary>
    public static bool EnableRemoteTracking = false;

    // 小游戏ID
    private readonly string miniAppid;

    // 激励视频
    private TTRewardedVideoAd rewardedVideoAd = null;
    private string videoAdId = "";
    // 激励视频预加载状态：OnLoad 回调置为 true，重建/销毁时复位
    // 只在 WebGL 分支参与「是否就绪」判断，编辑器分支不会读它，这里关掉 CS0414 噪音
#pragma warning disable 0414
    private bool rewardAdReady;
#pragma warning restore 0414
    private float rewardAdCreateTime;
    private Action onRewardSuccess;
    private Action<string> onRewardFail;
    private float prevTimeScale = 1f;
    // 广告位无效（1002 / adUnitId is not exist）时本局不再请求，
    // 否则玩家每点一次都会刷一屏红色报错，而且永远拿不到奖励
    private bool rewardAdUnitInvalid;

    /// <summary>广告位是否被平台判定为无效（本局不再请求）</summary>
    public bool RewardAdUnitInvalid => this.rewardAdUnitInvalid;

        // 插屏广告
        private TTInterstitialAd interAdIns;
        private string interAdId = "";
        private float moduleStartTime;
        private float lastShowTime;
        // 运行环境是否支持插屏（首次使用时探测一次）
        private bool interstitialProbed;
        private bool interstitialSupported = true;
        // 本次会话创建失败过就不再重试，避免反复刷 JS 报错
        private bool interstitialBroken;

    // 埋点
    private readonly string ecpmURL = "https://ecpm.xxhygames.com/openid/openlog/insertlog";  // ECPM后台地址
    private readonly string conversionURL = "https://analytics.oceanengine.com/api/v2/conversion";   // 巨量引擎API接口

    private TTSystemInfo systemInfo;

    public TikTokPlatform(string appId, string videoAdId, string interAdId)
    {
        this.miniAppid = appId ?? "";
        this.videoAdId = videoAdId;
        this.interAdId = interAdId;
        if (string.IsNullOrEmpty(this.miniAppid))
        {
            // AppID 只用于 ECPM/转化回传，广告本身按广告位 ID 播放，不影响收益流程。
            Debug.Log("[抖音广告] 未填写小游戏 AppID，广告可正常播放，仅埋点上报不可用");
        }
        else if (EnableRemoteTracking && !this.miniAppid.EndsWith("07"))
        {
            // 只有开启回传时才需要 AppID 格式校验，否则这条警告纯属噪音
            Debug.LogWarning($"[抖音广告] AppID「{this.miniAppid}」格式可能不匹配回传接口，广告播放不受影响");
        }

        if (EnableRemoteTracking)
        {
            try
            {
                this.Login();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[抖音广告] 埋点初始化失败（不影响广告）：{e.Message}");
            }
        }

        // 编辑器里 TT 接口是 mock，可能直接抛异常；真机上按正常流程创建。
        try
        {
            this.CreateRewardedVideoAd();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 初始化激励视频失败（真机上会自动重试）：{e.Message}");
        }

        // 插屏广告绝不在启动时创建。
        // 开发者工具模拟器没有插屏 API，启动即创建会抛 createInterstitialAd:fail，
        // 在 WebGL 里这个异常会直接把整个进程卡死在 logo 界面（本次卡住的根因）。
        // 改成「打开设置时才懒创建 + 创建前先探测 API 是否存在」，启动阶段完全不碰插屏。
        Debug.Log("[抖音广告] 插屏广告改为按需创建（不在启动时初始化）");

        moduleStartTime = Time.realtimeSinceStartup;
        lastShowTime = -30f;
    }


    #region 插屏广告

    /// 创建并播放插屏广告，在广告模块启动15s内不允许展示插屏广告，在任何地方调用API.GetStarkAdManager，就会启动广告模块
    /// 两个插屏广告展示间隔不能少于30s
    /// 插屏广告支持多实例。简单回调设置，插屏广告完成和错误的回调函数
    /// 插屏广告实例只支持展示一次，出现加载错误，或 展示成功，点击关闭按钮或视频广告外的其他地方，广告实例都会自动销毁。下一次需再次创建。
    /// 提供接口可以手动销毁
    /// 错误码由sdk传出，原因参考
    /// https://microapp.bytedance.com/docs/zh-CN/mini-game/develop/open-capacity/ads/tt-create-interstitial-ad
    public override void ShowInterstitialAd(string AdId)
    {
        // 环境不支持就直接不吭声（模拟器里点开设置不应该刷报错）
        if (!this.CanUseInterstitial()) return;

        Debug.Log("播放插屏广告");

        // 广告位变化时重建实例，避免继续使用旧广告位
        if (!string.IsNullOrEmpty(AdId) && this.interAdId != AdId)
        {
            this.interAdId = AdId;
            this.RemoveInterstitialAd();
        }

        float now = Time.realtimeSinceStartup;
        if (now - moduleStartTime < 15f)
        {
            Debug.LogWarning("广告模块启动15秒内不能展示插屏广告");
            return;
        }
        if (now - lastShowTime < 30f)
        {
            float remainingTime = 30f - (now - lastShowTime);
            Debug.LogWarning($"两次插屏广告展示间隔需大于30秒，剩余时间: {remainingTime:F1} 秒");
            return;
        }

        if (interAdIns == null)
        {
            this.CreateInterstitialAd();
            Debug.LogWarning("插屏广告开始加载，本次先不展示");
            return;
        }

        bool loaded = false;
        try
        {
            loaded = interAdIns.IsLoaded();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 查询插屏状态异常：{e.Message}");
        }

        if (!loaded)
        {
            Debug.LogWarning("插屏广告尚未加载完成，本次跳过");
            return;
        }

        try
        {
            interAdIns.Show();
            lastShowTime = now;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 展示插屏异常：{e.Message}");
        }
    }

    /// <summary>
    /// 当前环境能不能用插屏。先问 JS 侧 API 在不在，探测不可用时退回 systemInfo 判断，
    /// 判定结果只算一次；一旦创建失败过，本次会话彻底放弃插屏。
    /// </summary>
    private bool CanUseInterstitial()
    {
        if (this.interstitialBroken) return false;
        if (this.interstitialProbed) return this.interstitialSupported;

        this.interstitialProbed = true;

        // 两个条件都要满足：不是开发者工具模拟器，且 API 确实存在。
        // 模拟器里 tt.createInterstitialAd 可能「存在但必然失败」（createInterstitialAd:fail），
        // 所以光探测 API 不够，必须同时排除模拟器。
        bool supported = !this.IsDevtoolsSimulator();

        bool? probe = AdEnvironment.HasInterstitialApi();
        if (probe.HasValue && !probe.Value)
        {
            supported = false;
        }

        this.interstitialSupported = supported;

        if (!supported)
        {
            Debug.Log("[抖音广告] 当前环境没有插屏广告 API（开发者工具模拟器属正常），已跳过插屏");
        }

        return supported;
    }

    private void CreateInterstitialAd()
    {
        if (!this.CanUseInterstitial()) return;

        try
        {
            TTInterstitialAd ad = TT.CreateInterstitialAd(new CreateInterstitialAdParam { InterstitialAdId = this.interAdId });
            if (ad == null)
            {
                this.interstitialBroken = true;
                Debug.LogWarning("[抖音广告] 创建插屏返回空，本次会话不再尝试插屏");
                return;
            }

            this.interAdIns = ad;

            ad.OnClose += () =>
            {
                Debug.Log("插屏广告关闭");
                // 实例展示完即失效，置空即可，下次展示时再懒创建。
                // 这里不要在回调里 Destroy（桥接层会报 There is No Api Named[operateInterstitialAd]）。
                this.interAdIns = null;
                this.SendGameAddiction();
            };
            ad.OnLoad += () => Debug.Log("插屏广告加载完成");
            ad.OnError += (code, message) =>
            {
                Debug.LogWarning($"插屏广告异常：{code} {message}");
                // 出错实例由 SDK 自动销毁。只清引用 + 本次会话不再重试，
                // 绝不在回调里调 Destroy，否则会连锁抛出 There is No Api Named[onError]。
                this.interAdIns = null;
                this.interstitialBroken = true;
            };

            ad.Load();
        }
        catch (Exception e)
        {
            this.interAdIns = null;
            this.interstitialBroken = true;
            Debug.LogWarning($"[抖音广告] 创建插屏失败，本次会话不再尝试：{e.Message}");
        }
    }

    /// <summary>
    /// 是否运行在抖音开发者工具模拟器里。仅作为 JS 探测失败时的兜底判断。
    /// </summary>
    private bool IsDevtoolsSimulator()
    {
        try
        {
            if (this.systemInfo == null)
                this.systemInfo = TT.GetSystemInfo();

            return AdEnvironment.IsDevtoolsSimulator(this.systemInfo?.platform, this.systemInfo?.hostName);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 查询运行环境失败（按真机处理）：{e.Message}");
        }
        return false;
    }

    private void RemoveInterstitialAd()
    {
        try
        {
            interAdIns?.Destroy();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 销毁插屏实例异常：{e.Message}");
        }
        interAdIns = null;
    }

    #endregion


    #region 侧边栏

    public override void NavigateToScene(Action onSuccess, Action<string> onFail)
    {
        var data = new JsonData { ["scene"] = "sidebar" };
        TT.NavigateToScene(data,
            () =>
            {
                Debug.Log("侧边栏唤起成功");
                onSuccess?.Invoke();
            },
            () => { },
            (errCode, errMsg) =>
            {
                onFail?.Invoke(errMsg);
                Debug.LogError($"侧边栏显示异常:{errCode}, {errMsg}");
            });
    }

    #endregion

    #region 激励视频
    public override void ShowRewardedVideoAd(string videoAdId, Action onSuccess, Action<string> onFail)
    {
        if (this.rewardAdUnitInvalid)
        {
            // 广告位本身不属于这个小游戏，再请求也是 1002，直接跳过
            Debug.LogWarning("[抖音广告] 激励视频广告位无效，本局跳过请求");
            onFail?.Invoke("广告暂不可用");
            return;
        }

        Debug.Log("播放激励视频广告");
        this.prevTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0; // 看广告需要暂停游戏

        // 广告位发生变化时必须重建实例，否则会继续播旧的广告位
        bool needRecreate = rewardedVideoAd == null || this.videoAdId != videoAdId;
        this.videoAdId = videoAdId;
        onRewardSuccess = onSuccess;
        onRewardFail = onFail;

        if (needRecreate)
        {
            this.DelRewardedVideoAd();
            try
            {
                this.CreateRewardedVideoAd();
            }
            catch (Exception e)
            {
                Debug.LogError($"[抖音广告] 创建激励视频异常：{e.Message}");
            }
        }

        if (rewardedVideoAd == null)
        {
            // 创建失败必须恢复暂停，否则游戏会一直卡在 timeScale=0
            var fail = onRewardFail;
            this.RestoreTimeScale();
            fail?.Invoke("激励视频创建失败");
            return;
        }

        try
        {
            rewardedVideoAd.Show();
        }
        catch (Exception e)
        {
            Debug.LogError($"[抖音广告] 展示激励视频异常：{e.Message}");
            var fail = onRewardFail;
            this.RestoreTimeScale();
            fail?.Invoke("激励视频展示失败");
        }
    }

    private void RestoreTimeScale()
    {
        onRewardSuccess = null;
        onRewardFail = null;
        Time.timeScale = prevTimeScale <= 0f ? 1f : prevTimeScale;
    }

    private void CreateRewardedVideoAd()
    {
        rewardedVideoAd = TT.CreateRewardedVideoAd(new CreateRewardedVideoAdParam() { AdUnitId = videoAdId });
        this.rewardAdReady = false;
        this.rewardAdCreateTime = Time.realtimeSinceStartup;
        rewardedVideoAd.OnLoad += () =>
        {
            this.rewardAdReady = true;
            Debug.Log("激励视频加载完成");
        };
        rewardedVideoAd.OnClose += (ended, count) =>
        {
            
            Debug.Log($"是否看完广告:{ended} 次数:{count}");
            var success = onRewardSuccess;
            var fail = onRewardFail;
            this.RestoreTimeScale();
            if (ended)
            {
                success?.Invoke();
                this.SendGameAddiction();
            }
            else
            {
                Debug.Log("广告未看完，不发放奖励");
                fail?.Invoke("广告未看完");
            }

            // 关闭广告后,创建新的实例（失败也不影响下次点击，下次会自动重建）
            this.DelRewardedVideoAd();
            try { this.CreateRewardedVideoAd(); }
            catch (Exception e) { Debug.LogWarning($"[抖音广告] 预创建激励视频失败：{e.Message}"); }
        };
        rewardedVideoAd.OnError += (errorCode, errorMessage) =>
        {
            this.DelRewardedVideoAd();
            var fail = onRewardFail;
            this.RestoreTimeScale();

            string code = Convert.ToString(errorCode);
            bool adUnitInvalid = code == "1002" ||
                                 (!string.IsNullOrEmpty(errorMessage) &&
                                  errorMessage.IndexOf("not exist", StringComparison.OrdinalIgnoreCase) >= 0);

            if (adUnitInvalid)
            {
                if (!this.rewardAdUnitInvalid)
                {
                    this.rewardAdUnitInvalid = true;
                    Debug.LogWarning($"[抖音广告] 激励视频广告位无效（{code} {errorMessage}），本局不再请求。" +
                                     $"当前使用的 AppId=[{this.miniAppid}] 激励广告位=[{this.videoAdId}]。" +
                                     "请确认这两个值属于同一个抖音小游戏（广告位要在该 AppId 的小游戏下创建）");
                }
            }
            else
            {
                Debug.LogWarning($"激励视频错误 errorCode: {errorCode}, message: {errorMessage}");
            }

            fail?.Invoke(string.IsNullOrEmpty(errorMessage) ? $"广告加载失败（{errorCode}）" : errorMessage);
            // 不在这里重建实例，避免广告位无效时反复创建；下次点击时 needRecreate 会自动重建
        };

        // 主动预加载，让按钮在进界面时就能拿到「已就绪」状态（抖音端 Load 是可选调用，失败不影响 Show）
        try
        {
            rewardedVideoAd.Load();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[抖音广告] 激励视频预加载失败（点击时会重试）：{e.Message}");
        }
    }

    private void DelRewardedVideoAd()
    {
        rewardedVideoAd?.Destroy();
        rewardedVideoAd = null;
        this.rewardAdReady = false;
    }

    /// <summary>
    /// 激励视频是否已就绪。抖音端创建实例后需要主动 Load 才会触发 OnLoad；
    /// 超过 3 秒仍未回调也放行，点击时 SDK 会自行补加载，避免按钮一直转圈卡死。
    /// </summary>
    public override bool IsRewardedVideoAdReady()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (this.rewardedVideoAd == null) return false;
        return this.rewardAdReady || (Time.realtimeSinceStartup - this.rewardAdCreateTime) > 3f;
#else
        // 编辑器/非 WebGL 环境 TTSDK 为 mock，直接放行，点击失败会走 onFail
        return true;
#endif
    }

    #endregion


    #region 埋点

    private void Login()
    {
        // 1.获取系统信息
        systemInfo = TT.GetSystemInfo();
        if (systemInfo?.system == null)
            return;

        // 2.登录-获取临时登录凭证 
        TT.Login(this.onLoginSuccess, (errMsg) =>
        {
            Debug.LogError("登录失败:" + errMsg);
        }, true);
        // 3.初始化埋点
        this.InitMaidian();
    }

    private void onLoginSuccess(string code, string anonymousCode, bool isLogin)
    {
        // 2.1获取用户的基本信息
        TT.GetUserInfo((ref TTUserInfo scUserInfo) => this.onGetUserInfo(ref scUserInfo, code, anonymousCode),
            (msg) =>
            {
                Debug.LogError($"用户信息获取失败: {msg}");
            });
    }

    private void onGetUserInfo(ref TTUserInfo scUserInfo, string code, string anonymousCode)
    {
        // 2.2向ECPM后台上传设备信息
        Debug.Log(scUserInfo);
        AdManager.Instance.StartCoroutine(this.SendOpenIdLog(
            miniAppid, scUserInfo.nickName, code, anonymousCode, systemInfo, (success, res) =>
            {
                if (success && res.d != null && res.d.user != null && !string.IsNullOrEmpty(res.d.user.openid))
                {
                    string useropenid = res.d.user.openid;
                    Debug.Log("openidlog==succ== " + res);
                    string currentDate = DateTime.UtcNow.ToString("o");
                    PlayerPrefs.SetString(miniAppid + TT.GetSystemInfo().model, currentDate);
                }
                else
                {
                    Debug.Log("openidlog==fail== " + res);
                }
            }));
    }

    private IEnumerator SendOpenIdLog(string appid, string nickName, string code, string anonymousCode, TTSystemInfo sysinfores, Action<bool, OpenIdResponse> callback)
    {
        var query = $"?appid={Uri.EscapeDataString(appid)}" +
                    $"&nickName={Uri.EscapeDataString(nickName)}" +
                    $"&code={Uri.EscapeDataString(code)}" +
                    $"&anonymousCode={Uri.EscapeDataString(anonymousCode)}" +
                    $"&system={Uri.EscapeDataString(sysinfores.system)}" +
                    $"&platform={Uri.EscapeDataString(sysinfores.platform)}" +
                    $"&brand={Uri.EscapeDataString(sysinfores.brand)}" +
                    $"&modelx={Uri.EscapeDataString(sysinfores.model)}" +
                    $"&version={Uri.EscapeDataString(sysinfores.ttVersion)}" +
                    $"&SDKVersion={Uri.EscapeDataString(sysinfores.sdkVersion)}" +
                    $"&appName={Uri.EscapeDataString(sysinfores.hostName)}";

        var www = UnityWebRequest.Get(this.ecpmURL + query);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log("openidlog==fail== " + www.error);
            callback(false, null);
        }
        else
        {
            try
            {
                var response = JsonUtility.FromJson<OpenIdResponse>(www.downloadHandler.text);
                callback(true, response);
            }
            catch (Exception ex)
            {
                Debug.LogError("SendOpenIdLog ERROR：" + ex.Message);
                callback(false, null);
            }
        }
    }

    private void InitMaidian()
    {
        // 3.1获取小游戏启动时的参数
        var launchOptions = TT.GetLaunchOptionsSync();
        Debug.Log($"小游戏启动参数: {launchOptions}");
        if (launchOptions == null || launchOptions.Query == null || !launchOptions.Query.ContainsKey("ad_params"))
        {
            Debug.LogWarning($"小游戏:{miniAppid}没添加埋点参数");
            return;
        }

        string decodedString = Uri.UnescapeDataString(launchOptions.Query["ad_params"]);
        AdParamsData jsonval = JsonUtility.FromJson<AdParamsData>(decodedString);
        string clickid = jsonval?.log_extra?.clickid;
        if (string.IsNullOrEmpty(clickid))
        {
            Debug.LogWarning($"小游戏:{miniAppid}没点击事件埋点");
            return;
        }

        Debug.Log($"clickid: {clickid}");
        PlayerPrefs.SetString(miniAppid + "ClickId", clickid);
        if (!CanClaimReward(miniAppid + "Active"))
        {
            Debug.LogWarning($"小游戏:{miniAppid}奖励已领取，无法重复领取");
            return;
        }

        // 3.2 API上报激活数据
        long timenow = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        AdManager.Instance.StartCoroutine(SendConversionRequest(
            "active", clickid, timenow,
            (success, response) =>
            {
                Debug.Log($"激活埋点事件==={(success ? "success" : "fail")}");
                Debug.Log($"激活结果={response}");
            }
        ));
        string currentDate = DateTime.UtcNow.ToString("o");
        PlayerPrefs.SetString(miniAppid + "Active", currentDate);
    }

    /*是否允许领取奖励*/
    private bool CanClaimReward(string key)
    {
        string lastClaimDateStr = PlayerPrefs.GetString(miniAppid + key);
        if (string.IsNullOrEmpty(lastClaimDateStr))
        {
            return true;
        }

        if (!DateTime.TryParse(lastClaimDateStr, out DateTime lastClaimDate))
        {
            return true;
        }
        DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);
        return lastClaimDate < oneMonthAgo;
    }

    /// <summary>
    /// API上报关键行为
    /// </summary>
    private void SendGameAddiction()
    {
        string clickid = PlayerPrefs.GetString(miniAppid + "ClickId");
        if (string.IsNullOrEmpty(clickid))
        {
            Debug.LogWarning($"小游戏:{miniAppid}没点击事件埋点");
            return;
        }

        long timenow = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        AdManager.Instance.StartCoroutine(SendConversionRequest(
                "game_addiction", clickid, timenow,
                (success, response) =>
                {
                    Debug.Log($"埋点事件===={(success ? "success" : "fail")}");
                    Debug.Log($"关键行为结果={response}");
                }
            ));
        Debug.Log("已触发激活埋点");
    }

    /// <summary>
    /// 转化回传 API
    /// </summary>
    /// <param name="eventType">回传的事件：</param>
    /// <param name="clickid">clickid 参数</param>
    /// <param name="timestamp">事件发生的毫秒级时间戳</param>
    /// <param name="callback"></param>
    /// https://event-manager.oceanengine.com/docs/8650/app_api_docs
    /// <returns></returns>
    public IEnumerator SendConversionRequest(string eventType, string clickid, long timestamp, Action<bool, string> callback)
    {
        var data = new ConversionData
        {
            event_type = eventType,
            context = new Context { ad = new Ad { callback = clickid } },
            timestamp = timestamp
        };

        string json = JsonUtility.ToJson(data);
        byte[] postData = System.Text.Encoding.UTF8.GetBytes(json);

        Dictionary<string, string> headers = new Dictionary<string, string>();
        headers.Add("Content-Type", "application/json");

        using var www = new UnityWebRequest(conversionURL, "POST");
        www.uploadHandler = new UploadHandlerRaw(postData);
        www.downloadHandler = new DownloadHandlerBuffer();
        foreach (var header in headers)
        {
            www.SetRequestHeader(header.Key, header.Value);
        }
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            callback(false, www.error);
        }
        else
        {
            callback(true, www.downloadHandler.text);
        }
    }
    public override void ShareGame(Action<bool> callBack)
    {
        // 通用分享
        JsonData shareJson = new JsonData();
        shareJson["channel"] = "video";
        shareJson["title"] = "Some Title";
        shareJson["extra"] = new JsonData();
        shareJson["extra"]["videoPath"] = "/xxx/xxx.mp4";//录屏分享的话，路径是 OnRecordComplete 拿到的路径
        JsonData videoTopics = new JsonData();
        videoTopics.SetJsonType(JsonType.Array);
        videoTopics.Add("Some Topic1");
        videoTopics.Add("Some Topic2");
        shareJson["extra"]["videoTopics"] = videoTopics;
        shareJson["extra"]["hashtag_list"] = videoTopics;

        Debug.Log($"ShareAppMessageBtnClicked jsonData: {videoTopics.ToJson()}");
        TT.ShareAppMessage(videoTopics, (data) =>
        {
            callBack?.Invoke(true);
            Debug.Log($"ShareAppMessage success: {videoTopics.ToJson()}");//
        },
            (errMsg) =>
            {
                callBack?.Invoke(false);
                Debug.Log($"ShareAppMessage failed: {errMsg}");
            },
            () =>
            {
                callBack?.Invoke(false);
                Debug.Log($"ShareAppMessage cancel");
            });
    }

    #endregion
}

//#endif