using System.Collections.Generic;
using UnityEngine;
using TTSDK;

namespace SortMatchPuzzle
{
    /// <summary>
    /// 埋点上报：抖音小游戏走 tt.reportAnalytics（经 TTSDK 封装），编辑器/非 WebGL 只打日志。
    /// 用来替代原来的 Firebase Analytics，调用点语义保持不变。
    /// 这里不加 #if UNITY_WEBGL，让 TTSDK 的接口签名在编辑器编译期就能被校验；
    /// 运行期再用平台判断挡掉非真机环境。
    /// </summary>
    public static class AnalyticsReporter
    {
        public static void LogLevelComplete(int levelNumber)
        {
            Report("level_complete", levelNumber);
        }

        public static void LogLevelReset(int levelNumber)
        {
            Report("level_reset", levelNumber);
        }

        private static void Report(string eventName, int levelNumber)
        {
            var data = new Dictionary<string, string>
            {
                { "level_number", levelNumber.ToString() }
            };

            if (!Application.isEditor && Application.platform == RuntimePlatform.WebGLPlayer)
            {
                try
                {
                    TT.ReportAnalytics(eventName, data);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[埋点] {eventName} 上报失败（不影响游戏）：{e.Message}");
                }
                return;
            }

            Debug.Log($"[埋点] {eventName} level_number={levelNumber}（编辑器环境，不上报）");
        }
    }
}
