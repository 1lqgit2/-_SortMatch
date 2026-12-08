using UnityEngine;
using UnityEngine.UI;

//Source Code Website 开vpn全局模式打开 https://web3incubators.com/
//Customer service contact information https://web3incubators.com/kefu.html

namespace SortMatchPuzzle
{
    public static class UIUtils
    {
        public static bool IsWideScreen(Camera camera)
        {
#if UNITY_IOS
            bool deviceIsIpad = UnityEngine.iOS.Device.generation.ToString().Contains("iPad");
            if (deviceIsIpad)
                return true;

            return false;
#else
            return camera.aspect > (9f / 16f);
#endif
        }
        public static void MatchSize(this CanvasScaler canvasScaler)
        {
            canvasScaler.matchWidthOrHeight = ((float)Screen.width / Screen.height) > (9f / 16f) ? 1.0f : 0.0f;
        }
    }
}