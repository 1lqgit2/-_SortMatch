using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SortMatchPuzzle
{
    public class GameManager: MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Pages Controller")]
        [SerializeField] private UIController uiController;

        [Header("Tutorial Invisible/Lock Block")]
        [SerializeField] private ChallengeTutorialDatabase challengeTutorialDatabase;

        [Header("Game Settings")]
        [SerializeField] private GameSettings gameSettings;
        public GameSettings GameSettings => gameSettings;

        [Header("Color Palette")]
        [SerializeField] private PaletteManager paletteManager; 
        private ColorPalette currentColorPalette;
        public ColorPalette CurrentColorPalette => currentColorPalette;

        [Header("Main Canvas")]
        [SerializeField] private Canvas mainCanvas;
        public Canvas MainCanvas => mainCanvas;

        [Header("Block Settings")]
        [SerializeField] private GameObject blockBoxPrefab;
        public GameObject BlockBoxPrefab => blockBoxPrefab;

        [SerializeField] private GameObject blockPrefab;
        public GameObject BlockPrefab => blockPrefab;

        [SerializeField] private GameObject checkAnimationPrefab;
        public GameObject CheckAnimationPrefab => checkAnimationPrefab;

        [SerializeField] private float blockYoffset = 1.01f;
        public float BlockYoffset => blockYoffset;

        [SerializeField] private float blockZoffset = 0.5f;
        public float BlockZoffset => blockZoffset;

        [Header("Developer Panel")]
        [SerializeField] GameObject devOverlay;
        [SerializeField] TMP_Text devLevelText;

        [Header("Managers")]
        private BoosterController boosterController;
        private LevelManager levelManager;
        private TutorialController tutorialController;
        private SkinController skinController;
        private GameLoader gameLoader;

        public static List<BlockController> InActionBlockList = new List<BlockController>();
        public static List<BlockController> BlockSortOrderList = new List<BlockController>();
        public static List<BlockController> BlockControllers = new List<BlockController>();
        public static event ChallangeCallback Unlocked;
        public static Action onChallangeShown;
        private static GameMode gameMode = GameMode.Pause;
        public static GameMode GameMode => gameMode;
        public delegate void ChallangeCallback(ChallengeTutorialData data);
        private void Awake()
        {
            Instance = this;

            // SafeMode 用 try/catch 包住 tween 回调：某条动画报错只会杀掉那条序列，
            // 不会把整条页面入场动画（顶部栏飞入 / 关卡按钮弹出）连带失效。
            // WebGL 下开销只在异常发生时才产生，稳定性比这点性能重要。
            DOTween.useSafeMode = true;
            DOTween.SetTweensCapacity(500, 100);
            IsLevelScreen = false;

            Debug.Log("[启动] GameManager.Awake 开始");

            // 每一步单独兜住异常：任何一个子系统初始化失败都不能让整个启动流程中断，
            // 否则场景会停在 logo/空白背景上，看上去就是「卡住不动」。
            InitStep("CacheComponent", () =>
            {
                gameObject.CacheComponent<GameLoader>(out gameLoader);
                gameObject.CacheComponent<LevelManager>(out levelManager);
                gameObject.CacheComponent<BoosterController>(out boosterController);
                gameObject.CacheComponent<TutorialController>(out tutorialController);
                gameObject.CacheComponent<SkinController>(out skinController);
            });

            InitStep("GameLoader", () => gameLoader.Init());
            InitStep("SkinController", () => skinController.Init());
            InitStep("BoosterController", () => boosterController.Init());
            InitStep("LevelManager", () => levelManager.Init());
            InitStep("TutorialController", () => tutorialController.Init());
            InitStep("UIController", () => uiController.Init());
            InitStep("DevPanelEnabler", () => DevPanelEnabler.RegisterPanel(devOverlay, devLevelText));

            Debug.Log("[启动] GameManager.Awake 完成");
        }

        /// <summary>单步初始化兜底：失败只记日志，不中断后续步骤。</summary>
        private void InitStep(string name, Action action)
        {
            if (action == null) return;
            try
            {
                action();
            }
            catch (Exception e)
            {
                Debug.LogError($"[启动] {name} 初始化失败（已跳过）：{e}");
            }
        }

        void Start()
        {
            Debug.Log("[启动] GameManager.Start");

            try
            {
                EventManager.ChangeScreen?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"[启动] ChangeScreen 异常：{e}");
            }

            InitStep("RaycastBlocker", () => BoosterController.Instance.SetRaycastBlocker(false));

            StartCoroutine(BootWatchdog());
        }

        /// <summary>
        /// 启动看门狗：3 秒后还没有任何页面显示，说明切换流程在中途断了，
        /// 强制打开首页，避免游戏永远停在 logo / 裸背景上。
        /// </summary>
        private System.Collections.IEnumerator BootWatchdog()
        {
            yield return new WaitForSecondsRealtime(3f);

            if (UIController.AnyPageDisplayed)
            {
                Debug.Log("[启动] 看门狗检查：已有页面显示，正常");
                yield break;
            }

            Debug.LogWarning("[启动] 3 秒内没有任何页面显示，强制打开 HomePanel");
            try
            {
                UIController.ShowPage<HomePanel>();
            }
            catch (Exception e)
            {
                Debug.LogError($"[启动] 强制打开 HomePanel 失败：{e}");
            }
        }
      
        void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame) //if (Input.GetKeyDown(KeyCode.Escape))
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
                BackHandler.BackEvent();
            }
        }
        private void OnEnable()
        {
            EventManager.ChangeScreen += ChangeScreen;
            SetColorPalette(0);
        }
        private void OnDisable()
        {
            EventManager.ChangeScreen -= ChangeScreen;
        }
        
        public static int LevelIndex
        {
            get
            {
                return PrefManager.GetInt("LevelIndex", Instance.gameSettings.LevelIndex);
            }
            set
            {
                PrefManager.SetInt("LevelIndex", value);
            }

        }
        public static bool IsSoundEnable
        {
            get
            {
                return PrefManager.GetBool("IsSoundEnable", Instance.gameSettings.IsSoundEnable);
            }
            set
            {
                PrefManager.SetBool("IsSoundEnable", value);
            }

        }
        public static bool IsMusicEnable
        {
            get
            {
                return PrefManager.GetBool("IsMusicEnable", Instance.gameSettings.IsMusicEnable);
            }
            set
            {
                PrefManager.SetBool("IsMusicEnable", value);
            }

        }
        public static bool IsVibrateEnable
        {
            get
            {
                return PrefManager.GetBool("IsVibrateEnable", Instance.gameSettings.IsVibrateEnable);
            }
            set
            {
                PrefManager.SetBool("IsVibrateEnable", value);
            }

        }
       
        public static bool IsLevelScreen
        {
            get
            {
                return PrefManager.GetBool("IsLevelScreen", false);
            }
            set
            {
                PrefManager.SetBool("IsLevelScreen", value);
                EventManager.ChangeScreen?.Invoke();
            }
        }
      

        public static int BlockScore
        {
            get
            {
                return PrefManager.GetInt("BlockScore");
            }
            set
            {
                PrefManager.SetInt("BlockScore", value);
                EventManager.UpdateBlockScore?.Invoke();
            }

        }
        public static int BlockGoalScore
        {
            get
            {
                return PrefManager.GetInt("BlockGoalScore");
            }
            set
            {
                PrefManager.SetInt("BlockGoalScore", value);
                BlockScore = value;
            }
        }
        public static int LockScore
        {
            get
            {
                return PrefManager.GetInt("LockScore");
            }
            set
            {
                PrefManager.SetInt("LockScore", value);
                EventManager.UpdateLockScore?.Invoke();
            }

        }
        public static int LockGoalScore
        {
            get
            {
                return PrefManager.GetInt("LockGoalScore");
            }
            set
            {
                PrefManager.SetInt("LockGoalScore", value);
                LockScore = value;
            }
        }
        public static int InvisibleScore
        {
            get
            {
                return PrefManager.GetInt("InvisibleScore");
            }
            set
            {
                PrefManager.SetInt("InvisibleScore", value);
                EventManager.UpdateInvisibleScore?.Invoke();
            }

        }
        public static int InvisibleGoalScore
        {
            get
            {
                return PrefManager.GetInt("InvisibleGoalScore");
            }
            set
            {
                PrefManager.SetInt("InvisibleGoalScore", value);
                InvisibleScore = value;
            }
        }
        public static int MovesScore
        {
            get
            {
                return PrefManager.GetInt("MovesScore");
            }
            set
            {
                PrefManager.SetInt("MovesScore", value);
                EventManager.UpdateMovesScore?.Invoke();
            }
        }
        public static int MovesGoalScore
        {
            get
            {
                return PrefManager.GetInt("MovesGoalScore");
            }
            set
            {
                PrefManager.SetInt("MovesGoalScore", value);
                MovesScore = value;
            }
        }
        public static void SetGameMode(GameMode newMode)
        {
            if (gameMode != newMode)
            {
                gameMode = newMode;

                // Raise event if needed
               // OnGameModeChanged?.Invoke(gameMode);
            }
        }
        private void ChangeScreen()
        {
            if (IsLevelScreen)
            {
                SetGameMode(GameMode.Playing);

                if (BackHandler.RecentScreen.Count == 0)
                {
                    UIController.ShowPage<HomePanel>(() =>
                    {
                        UIController.HidePage<HomePanel>(() =>
                        {
                            UIController.ShowPage<LevelPanel>();
                        });
                    });
                }
                else if (BackHandler.RecentScreen.Count == 2)
                {
                    BackHandler.RemoveRecentlyScreen();
                    UIController.HidePage<HomePanel>(() =>
                    {
                        UIController.ShowPage<LevelPanel>();
                    });
                }

                CheckTutorial();

            }
            else
            {
                SetGameMode(GameMode.Pause);
                UIController.HidePage<LevelPanel>(() => UIController.ShowPage<HomePanel>());
            }
        }
        private void CheckTutorial()
        {
            if (LevelIndex == 1)
            {
                ITutorial firstLevelTutorial = TutorialController.GetTutorial(TutorialID.FirstLevel);

                if (firstLevelTutorial != null && !firstLevelTutorial.IsFinished)
                {
                    firstLevelTutorial.StartTutorial();
                }
            }
            else if (LevelIndex == 2)
            {
                ITutorial secondLevelTutorial = TutorialController.GetTutorial(TutorialID.SecondLevel);

                if (secondLevelTutorial != null && !secondLevelTutorial.IsFinished)
                {
                    secondLevelTutorial.StartTutorial();
                }
            }

            TryStartChallengeTutorial();
        }
        private void TryStartChallengeTutorial()
        {
            foreach (var data in challengeTutorialDatabase.data)
            {
                if (LevelIndex == data.unlockLevel)
                {
                    Unlocked?.Invoke(data);
                    break;
                }
            }
        }
        public void DevTryStartChallengeTutorial()
        {
            TryStartChallengeTutorial();
        }
        public void SetColorPalette(int paletteID)
        {
            ColorPalette newPalette = paletteManager.GetPaletteByID(paletteID);
            if (newPalette != null)
            {
                currentColorPalette = newPalette;
            }
            else
            {
                Debug.LogWarning("Palette ID not found: " + paletteID);
            }
        }
        public static bool IsInternetConnection()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private void OnDestroy()
        {
            #if UNITY_EDITOR
                        DOTween.Clear(true); // Destroys [DOTween] GameObject as well
            #else
                DOTween.KillAll();   // In builds, we usually only stop tweens
            #endif
            UIController.StopAllPageAnimations();
        }
        private void OnApplicationQuit()
        {
            DOTween.KillAll(); // Kill all tweens before Unity shuts down
            DOTween.Clear(true);
        }
    }
}
