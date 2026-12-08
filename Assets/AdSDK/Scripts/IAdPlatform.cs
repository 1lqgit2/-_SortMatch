using System;

public abstract class IAdPlatform
{
    /* 调起侧边栏 */
    public abstract void NavigateToScene(Action onSuccess, Action<string> onFail);

    /* 激励视频广告 */
    public abstract void ShowRewardedVideoAd(string adId, Action onSuccess, Action<string> onFail);

    /* 激励视频是否已预加载好（用于按钮可用态/转圈判断），默认视为可用 */
    public virtual bool IsRewardedVideoAdReady()
    {
        return true;
    }

    /* 插屏广告 */
    public abstract void ShowInterstitialAd(string adId);

    /** 游戏分享 */
    public abstract void ShareGame(Action<bool> callBack);
}