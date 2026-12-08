using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public static class CoreExtensions
    {
        public static T GetOrSetComponent<T>(this GameObject gameObject) where T : Component
        {
            Component component = gameObject.GetComponent(typeof(T));

            if (component != null)
                return (T)component;

            return (T)gameObject.AddComponent(typeof(T));
        }
        public static bool CacheComponent<T>(this GameObject gameObject, out T component) where T : Component
        {
            Component unboxedComponent = gameObject.GetComponent(typeof(T));

            if (unboxedComponent != null)
            {
                component = (T)unboxedComponent;

                return true;
            }

            Debug.LogError($"{gameObject.name} doesn't have {typeof(T)} script added to it", gameObject);

            component = null;

            return false;
        }
        public static string ToHex(this Color color)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", (byte)(Mathf.Clamp01(color.r) * 255), (byte)(Mathf.Clamp01(color.g) * 255), (byte)(Mathf.Clamp01(color.b) * 255));
        }
        public static Transform ResetLocal(this Transform transform)
        {
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            transform.localScale = Vector3.one;

            return transform;
        }
        public static bool IsInRange<T>(this List<T> list, int value)
        {
            return (value >= 0 && value < list.Count);
        }
        public static bool IsNullOrEmpty<T>(this List<T> list)
        {
            return (list == null || list.Count == 0);
        }
        public static bool IsNullOrEmpty<T>(this T[] array)
        {
            return (array == null || array.Length == 0);
        }
        /// <summary>
        /// Waits until a condition is met or timeout (in seconds) occurs.
        /// </summary>
        public static IEnumerator WaitUntilTimeout(Func<bool> condition, float timeout, Action onTimeout = null)
        {
            float elapsed = 0f;

            while (!condition() && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (!condition())
            {
                onTimeout?.Invoke();
            }
        }

        
        /// <summary>
        /// Converts seconds into a concise hour/minute string: "Xh Ym" or "Zm".
        /// </summary>
        public static string ToHourMinuteString(this double totalSeconds)
        {
            var ts = TimeSpan.FromSeconds(totalSeconds);
            int hours = (int)ts.TotalHours;
            int minutes = ts.Minutes;

            if (hours > 0)
            {
                return minutes > 0
                    ? $"{hours}小时{minutes}分"
                    : $"{hours}小时";
            }
            else
            {
                return $"{minutes}分";
            }
        }

        /// <summary>
        /// Overload for integer seconds.
        /// </summary>
        public static string ToHourMinuteString(this int totalSeconds)
            => ((double)totalSeconds).ToHourMinuteString();

        public static void AddScaler(this Button button, ButtonShape shape, Transform childTransform = null)
        {
            if (button == null) return;

            ButtonScaler scaler = button.gameObject.GetOrSetComponent<ButtonScaler>();

            if (childTransform != null)
            {
                scaler.targetTransform = childTransform;
            }

            switch (shape)
            {
                case ButtonShape.Round:
                    scaler.SetScaleValue(0.85f);
                    break;
                case ButtonShape.Rectangle:
                    scaler.SetScaleValue(0.95f);
                    break;
            }

            ColorBlock colors = button.colors;
            //colors.normalColor = Color.white;   // Set normal state color (default state)
            //colors.highlightedColor = Color.white; // Highlighted color (when hovering)
            colors.pressedColor = Color.white;   // Color when pressed
            button.colors = colors;
        }
    }
}