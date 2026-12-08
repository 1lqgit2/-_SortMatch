// 广告运行环境探测：抖音开发者工具模拟器没有插屏 API，
// 直接查 JS 侧 tt.createInterstitialAd 是否存在，比猜 platform 字段可靠。
mergeInto(LibraryManager.library, {
  // 返回 1 = 有插屏 API，0 = 没有
  AdEnv_HasInterstitialApi: function () {
    try {
      if (typeof tt === 'undefined' || !tt) return 0;
      return (typeof tt.createInterstitialAd === 'function') ? 1 : 0;
    } catch (e) {
      return 0;
    }
  },

  // 返回 1 = 有激励视频 API，0 = 没有
  AdEnv_HasRewardedApi: function () {
    try {
      if (typeof tt === 'undefined' || !tt) return 0;
      return (typeof tt.createRewardedVideoAd === 'function') ? 1 : 0;
    } catch (e) {
      return 0;
    }
  }
});
