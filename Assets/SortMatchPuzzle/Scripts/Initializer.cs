using UnityEngine;
using UnityEngine.EventSystems;

namespace SortMatchPuzzle
{
    [DefaultExecutionOrder(-900)]
    public class Initializer : MonoBehaviour
    {
        [SerializeField] EventSystem eventSystem;

        public void Awake()
        {
#if MODULE_INPUT_SYSTEM
            eventSystem.gameObject.GetOrSetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            eventSystem.gameObject.GetOrSetComponent<StandaloneInputModule>();
#endif

            DontDestroyOnLoad(gameObject);
            
        }
    }
    
}

//Source Code Website 开vpn全局模式打开 https://web3incubators.com/
//Customer service contact information https://web3incubators.com/kefu.html
