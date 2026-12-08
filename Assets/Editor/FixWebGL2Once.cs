#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 一次性修复：抖音构建器会在构建时按 StarkBuilderSetting.isWebGL2
/// 调用 PlayerSettings.SetGraphicsAPIs 把 WebGL 强制成 OpenGLES2（WebGL 1.0）。
/// 本项目是 URP + Linear，构建校验会直接报
///   Error building Player: Incompatible color space with graphics API
/// 这里把 isWebGL2 打开、并把 WebGL 图形 API 显式设为 OpenGLES3。
/// 只跑一次（EditorPrefs 记账），之后不会反复覆盖你的设置。
/// </summary>
[InitializeOnLoad]
public static class FixWebGL2Once
{
    private const string PrefKey = "SortMatch.FixWebGL2Once.v1";
    private const string BuilderSettingPath = "Assets/Editor/StarkBuilderSetting.asset";

    static FixWebGL2Once()
    {
        if (EditorPrefs.GetBool(PrefKey, false)) return;
        EditorPrefs.SetBool(PrefKey, true);
        EditorApplication.delayCall += Apply;
    }

    private static void Apply()
    {
        try
        {
            var before = PlayerSettings.GetGraphicsAPIs(BuildTarget.WebGL);
            Debug.Log("[FixWebGL2] 修改前 WebGL APIs: " + string.Join(", ", before.Select(x => x.ToString())));

            // 1. 关掉「自动选择图形 API」，显式指定 OpenGLES3（WebGL 2.0）
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });

            // 2. URP 必须 Linear（已是 Linear 时不动，避免触发全量重导入）
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
                Debug.Log("[FixWebGL2] 色彩空间 Gamma -> Linear");
            }

            // 3. 抖音构建器读这个字段决定 WebGL1 / WebGL2
            var setting = AssetDatabase.LoadAssetAtPath<ScriptableObject>(BuilderSettingPath);
            if (setting == null)
            {
                Debug.LogError("[FixWebGL2] 找不到 " + BuilderSettingPath);
            }
            else
            {
                var so = new SerializedObject(setting);
                var prop = so.FindProperty("isWebGL2");
                if (prop == null)
                {
                    Debug.LogError("[FixWebGL2] StarkBuilderSetting 里没有 isWebGL2 字段，SDK 版本可能变了");
                }
                else
                {
                    prop.boolValue = true;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(setting);
                    Debug.Log("[FixWebGL2] StarkBuilderSetting.isWebGL2 -> true");
                }
            }

            AssetDatabase.SaveAssets();

            var after = PlayerSettings.GetGraphicsAPIs(BuildTarget.WebGL);
            Debug.Log("[FixWebGL2] 修改后 WebGL APIs: " + string.Join(", ", after.Select(x => x.ToString())) +
                      " / 色彩空间 = " + PlayerSettings.colorSpace);
            Debug.Log("[FixWebGL2] 完成，可以直接重新构建抖音小游戏包");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[FixWebGL2] 修复失败: " + e);
        }
    }
}
#endif
