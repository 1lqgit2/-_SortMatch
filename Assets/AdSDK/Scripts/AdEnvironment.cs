using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 广告运行环境探测。
/// 抖音开发者工具模拟器里 tt.createInterstitialAd 不存在，调用后会抛 JS 异常
/// （createInterstitialAd:fail / InterstitialAd.load:fail / There is No Api Named[operateInterstitialAd]），
/// 在 WebGL 里这类异常处理不当时会直接把整个进程卡死。
/// 所以在创建插屏之前，先老老实实问一下 JS 侧这个方法在不在。
/// </summary>
public static class AdEnvironment
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int AdEnv_HasInterstitialApi();

    [DllImport("__Internal")]
    private static extern int AdEnv_HasRewardedApi();
#endif

    /// <summary>
    /// 探测插屏 API 是否存在。返回 null 表示探测不可用（例如 jslib 没打进包），需要调用方自己兜底。
    /// </summary>
    public static bool? HasInterstitialApi()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            return AdEnv_HasInterstitialApi() != 0;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[广告] 插屏 API 探测失败（退回系统信息判断）：{e.Message}");
            return null;
        }
#else
        return null;
#endif
    }

    /// <summary>
    /// 探测激励视频 API 是否存在。返回 null 表示探测不可用。
    /// </summary>
    public static bool? HasRewardedApi()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            return AdEnv_HasRewardedApi() != 0;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[广告] 激励视频 API 探测失败（退回系统信息判断）：{e.Message}");
            return null;
        }
#else
        return null;
#endif
    }

    /// <summary>是否运行在抖音开发者工具模拟器里（platform / hostName 兜底判断）</summary>
    public static bool IsDevtoolsSimulator(string platform, string hostName)
    {
        if (!string.IsNullOrEmpty(platform) &&
            platform.IndexOf("devtools", System.StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        if (!string.IsNullOrEmpty(hostName) &&
            hostName.IndexOf("devtools", System.StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        return false;
    }
}
