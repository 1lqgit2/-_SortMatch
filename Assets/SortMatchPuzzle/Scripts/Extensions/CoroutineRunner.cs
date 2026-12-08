using UnityEngine;

namespace SortMatchPuzzle
{
    /// <summary>
    /// 全局协程宿主。在场景加载前就创建为常驻对象，Instance 永不懒创建。
    ///
    /// 为什么不用懒创建：切场景时其它组件的 OnDestroy（例如
    /// NoMoreLivesPopup.StopAnimations -> LivesSystem.StopAllAnimation）会访问 Instance，
    /// 这时旧实例可能已被 Unity 判空、而 OnDestroy 顺序不保证，
    /// getter 若 new 一个新对象就会触发
    /// "Some objects were not cleaned up when closing the scene ... CoroutineRunner"。
    /// </summary>
    public class CoroutineRunner : MonoBehaviour
    {
        private static CoroutineRunner _instance;

        public static CoroutineRunner Instance => _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateInstance()
        {
            if (_instance != null)
                return;

            // 场景里若已手动放了一个，直接用它，避免重复
            var existing = FindObjectOfType<CoroutineRunner>(true);
            if (existing != null)
            {
                _instance = existing;
                return;
            }

            var go = new GameObject("CoroutineRunner");
            Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<CoroutineRunner>();
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else if (_instance != this)
            {
                // 场景中重复放置的实例，销毁掉，只保留常驻的那个
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }
    }
}
