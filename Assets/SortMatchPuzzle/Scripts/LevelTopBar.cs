using UnityEngine;
using TMPro;

using DG.Tweening;
using UnityEngine.UI;
using System;

namespace SortMatchPuzzle
{
   
    public class LevelTopBar : MonoBehaviour
    {
        public static LevelTopBar Instance;

        [Header("Horizontal Layout")]
        [SerializeField]
        private GameObject horizontalGoalParent;

        [Header("Block Score")]
        [SerializeField]
        private TMP_Text blockScore_Text;
        [SerializeField]
        private GameObject blockObject;
        [SerializeField]
        private GameObject blockCheckImage;

        [Header("Lock")]
        [SerializeField]
        private TMP_Text lockScore_Text;
        [SerializeField]
        private GameObject lockObject;
        [SerializeField]
        private GameObject lockCheckImage;

        [Header("Invisible")]
        [SerializeField]
        private TMP_Text invisibleScore_Text;
        [SerializeField]
        private GameObject invisibleObject;
        [SerializeField]
        private GameObject invisibleCheckImage;

        [Header("Moves")]

        [SerializeField]
        private TMP_Text totalMoves;

        [SerializeField]
        private Canvas levelTopbarCanvas;

        [Header("Charactor")]
       
        [SerializeField] private GameObject charactorPrefab; // Assign in inspector
        [SerializeField] private Transform charactorParentTransform;   // Assign your Canvas or target UI container here
       
        private GameObject charactorInstance;
        private CharacterAnimDriver characterAnimDriver;

        private RectTransform anim => GetComponent<RectTransform>();

        public void Init()
        {
            Instance = this;
        }
        private void OnEnable()
        {
            SpawnCharactor();
            ShowTopBar();
            EventManager.UpdateBlockScore += UpdateBlockScore;
            EventManager.UpdateLockScore += UpdateLockScore;
            EventManager.UpdateInvisibleScore += UpdateInvisibleScore;
            EventManager.UpdateMovesScore += UpdateMovesScore;

        }

        private void OnDisable()
        {
            EventManager.UpdateBlockScore -= UpdateBlockScore;
            EventManager.UpdateLockScore -= UpdateLockScore;
            EventManager.UpdateInvisibleScore -= UpdateInvisibleScore;
            EventManager.UpdateMovesScore -= UpdateMovesScore;
            ResetCanvas();
            DestroyCharactor();
        }

        public void RefreshGoalScale()
        {
            int activeChildCount = 0;

            Transform parentTf = horizontalGoalParent.transform;

            for (int i = 0; i < parentTf.childCount; i++)
            {
                if (parentTf.GetChild(i).gameObject.activeSelf)
                    activeChildCount++;
            }

            parentTf.localScale = (activeChildCount == 1)
                ? Vector3.one * 1.2f     // enlarge
                : Vector3.one;           // default size
        }
        private void DestroyCharactor()
        {
            if (charactorInstance != null)
            {
                Destroy(charactorInstance);
                charactorInstance = null;
            }
        }
        private void SpawnCharactor()
        {
            charactorInstance = Instantiate(charactorPrefab, charactorParentTransform);
            characterAnimDriver = charactorInstance.GetComponentInChildren<CharacterAnimDriver>(true);
        }
        private void UpdateBlockScore()
        {
            UpdateScoreUI(
                goalScore: GameManager.BlockGoalScore,
                currentScore: GameManager.BlockScore,
                scoreText: blockScore_Text,
                checkImage: blockCheckImage,
                onZeroReached: () =>
                 {
                     CreateCheckAnimation(blockScore_Text, blockCheckImage);
                 }
            );
        }

        private void UpdateLockScore()
        {
            UpdateScoreUI(
                goalScore: GameManager.LockGoalScore,
                currentScore: GameManager.LockScore,
                scoreText: lockScore_Text,
                checkImage: lockCheckImage,
                onZeroReached : () => CreateCheckAnimation(lockScore_Text, lockCheckImage)
            );
        }

        private void UpdateInvisibleScore()
        {
            UpdateScoreUI(
                goalScore: GameManager.InvisibleGoalScore,
                currentScore: GameManager.InvisibleScore,
                scoreText: invisibleScore_Text,
                checkImage: invisibleCheckImage,
                onZeroReached :() => CreateCheckAnimation(invisibleScore_Text, invisibleCheckImage)
            );
        }
        private void UpdateMovesScore()
        {
            UpdateScoreUI(
                goalScore: GameManager.MovesGoalScore,
                currentScore: GameManager.MovesScore,
                scoreText: totalMoves,
                checkImage: null,   // no check image for moves
                onZeroReached: () =>
                {
                    // Called when moves reach 0
                    if (!IsScoreReached())
                    {
                        if (characterAnimDriver != null)
                            characterAnimDriver.PlayLose();

                        BackHandler.RemoveAllAboveLevelPanel(() =>
                        {
                            UIController.ShowPage<OutOfMovesPopup, LevelFailedType>(LevelFailedType.NoMoves);
                        });
                        
                    }
                },
                onUpdated: () =>
                {
                    // Called on every update
                    if (characterAnimDriver != null)
                        characterAnimDriver.OnMoveCountChanged();
                },
                onRestart: () =>
                {
                    if (characterAnimDriver != null && GameManager.MovesScore > 0)
                        characterAnimDriver.ResetAnim();
                }
            );

            //if (characterAnimDriver != null && GameManager.MovesScore > 0)
            //    characterAnimDriver.ResetAnim();
        }
        private void UpdateScoreUI(
            int goalScore,
            int currentScore,
            TMP_Text scoreText,
            GameObject checkImage,
            Action onZeroReached = null,   // optional action
            Action onUpdated = null,         // optional per-update action (like anim driver updates)
            Action onRestart = null
        )
        {
            if (goalScore <= 0) return;

            if (!scoreText.gameObject.activeSelf)
                scoreText.gameObject.SetActive(true);

            string scoreStr = scoreText.text;
            float floatValue = string.IsNullOrEmpty(scoreStr) ? goalScore : float.Parse(scoreStr);

            if (floatValue > currentScore)
            {
                DOTween.To(() => floatValue, x => floatValue = x, currentScore, 0.5f)
                .OnUpdate(() =>
                {
                    int t = (int)floatValue;
                    scoreText.text = t.ToString();

                    if (floatValue == 0)
                        onZeroReached?.Invoke();

                    
                });
                onUpdated?.Invoke();
            }
            else
            {
                onRestart?.Invoke();
                scoreText.text = currentScore.ToString();
                if (checkImage != null) checkImage.SetActive(false);
            }
        }
        private void CreateCheckAnimation(TMP_Text text, GameObject checkImage)
        {
            // Lock progress immediately
            //DeclareWinProgress();
            if (IsScoreReached())
            {
                DeclareWinProgress();
            }

            AudioManager.Instance.PlaySFX(AudioManager.Instance.checkAnim);
            text.gameObject.SetActive(false);
            Vector3 worldPosition = text.transform.position;
            GameObject instantiatedObject = Instantiate(GameManager.Instance.CheckAnimationPrefab, worldPosition, Quaternion.identity);

            SpriteRenderer spriteRenderer = instantiatedObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = (GameManager.LevelIndex == 1) ? 1 : 0;
            }


            Vector3 originalScale = instantiatedObject.transform.localScale;
            instantiatedObject.transform.localScale = new Vector3(2, 2, 2);
            instantiatedObject.transform.DOScale(originalScale, 0.15f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                checkImage.SetActive(true);
                Destroy(instantiatedObject);
                if (IsScoreReached())
                {
                    DOVirtual.DelayedCall(0.3f, () =>
                    {
                        DoWinUI();
                    });
                }
               
            });
            
        }
        private bool IsScoreReached()
        {
            if (!GameManager.IsLevelScreen)
                return false;

            // Only check when there's a goal score
            if (GameManager.BlockGoalScore > 0)
                return GameManager.BlockScore == 0;

            return false;

        }
        private void DeclareWinProgress()
        {
            if (GameManager.GameMode == GameMode.Win) return;

            GameManager.SetGameMode(GameMode.Win);
            BoosterController.Instance.SetRaycastBlocker(true);
            BackHandler.RemoveAllAboveLevelPanel(); // close conflict popups

            AnalyticsReporter.LogLevelComplete(GameManager.LevelIndex);

            GameManager.LevelIndex++;
            LivesSystem.AddLife(1);
            CoinManager.AddPendingCoins(10);
        }
        private void DoWinUI()
        {
            
            HighlightTopbarCanvas();
            characterAnimDriver.PlayWin();

            UIController.ShowPage<LevelCompletePanel>(() => { AdManager.Instance?.ShowInterstitialAd(); });

            EventManager.OpenLevelComplete?.Invoke();

        }
        public void UpdateTopBarUIBlocks()
        {
            if (GameManager.IsLevelScreen)
            {
                blockObject.SetActive(false);
                lockObject.SetActive(false);
                invisibleObject.SetActive(false);

                if (GameManager.BlockScore > 0)
                {
                    blockObject.SetActive(true);
                }
                if (GameManager.LockScore > 0)
                {
                    lockObject.SetActive(true);
                }
                if (GameManager.InvisibleScore > 0)
                {
                    invisibleObject.SetActive(true);
                }

                RefreshGoalScale();
            }
        }
        private void ShowTopBar()
        {
            if (GameManager.IsLevelScreen)
            {
                UpdateTopBarUIBlocks();

                UpdateBlockScore();
                UpdateLockScore();
                UpdateInvisibleScore();
                UpdateMovesScore();
                AnimTopbar();
            }
        }
        private void AnimTopbar()
        {
            anim.anchoredPosition = new Vector2(0, 120f);
            anim.DOAnchorPosY(-210f, 0.4f).SetDelay(0.2f).SetEase(Ease.OutBack);//-270f
        }
        
        public void HighlightTopbarCanvas()
        {
            levelTopbarCanvas.sortingOrder = 1;
            characterAnimDriver.SetSortingOrder(2);
        }
        public void HighlightCanvas()
        {
            levelTopbarCanvas.sortingOrder = 0;

            if (characterAnimDriver != null)
                characterAnimDriver.SetSortingOrder(1);
        }
        public void ResetCanvas()
        {
            levelTopbarCanvas.sortingOrder = -2;// -1;

            if (characterAnimDriver != null)
                characterAnimDriver.SetSortingOrder(-1);
        }
    }
}

//private void UpdateBlockScore()
//{
//    if (GameManager.BlockGoalScore > 0)
//    {
//        if (!blockScore_Text.gameObject.activeSelf)
//        {
//            blockScore_Text.gameObject.SetActive(true);
//        }
//        string scoreText = blockScore_Text.text;
//        float floatValue = float.Parse(scoreText);

//        if (floatValue > GameManager.BlockScore)
//        {

//            DOTween.To(() => floatValue, x => floatValue = x, GameManager.BlockScore, 0.5f)
//            .OnUpdate(() =>
//            {
//                int t = (int)floatValue;
//                blockScore_Text.text = t.ToString();
//                if (floatValue == 0)
//                {
//                    // Debug.Log("level complete");
//                    CreateCheckAnimation(blockScore_Text, blockCheckImage);
//                }
//            });
//        }
//        else
//        {
//            blockScore_Text.text = GameManager.BlockScore.ToString();
//            blockCheckImage.SetActive(false);
//        }

//    }

//}
//private void UpdateLockScore()
//{
//    if (GameManager.LockGoalScore > 0)
//    {
//        if (!lockScore_Text.gameObject.activeSelf)
//        {
//            lockScore_Text.gameObject.SetActive(true);
//        }

//        string scoreText = lockScore_Text.text;
//        float floatValue = float.Parse(scoreText);

//        if (floatValue > GameManager.LockScore)
//        {

//            DOTween.To(() => floatValue, x => floatValue = x, GameManager.LockScore, 0.5f)
//            .OnUpdate(() =>
//            {
//                int t = (int)floatValue;
//                lockScore_Text.text = t.ToString();
//                if (floatValue == 0)
//                {
//                    CreateCheckAnimation(lockScore_Text, lockCheckImage);
//                }
//            });
//        }
//        else
//        {
//            lockScore_Text.text = GameManager.LockScore.ToString();
//            lockCheckImage.SetActive(false);
//        }

//    }

//}
//private void UpdateInvisibleScore()
//{
//    if (GameManager.InvisibleGoalScore > 0)
//    {
//        if (!invisibleScore_Text.gameObject.activeSelf)
//        {
//            invisibleScore_Text.gameObject.SetActive(true);
//        }

//        string scoreText = invisibleScore_Text.text;
//        float floatValue = float.Parse(scoreText);

//        if (floatValue > GameManager.InvisibleScore)
//        {

//            DOTween.To(() => floatValue, x => floatValue = x, GameManager.InvisibleScore, 0.5f)
//            .OnUpdate(() =>
//            {
//                int t = (int)floatValue;
//                invisibleScore_Text.text = t.ToString();
//                if (floatValue == 0)
//                {
//                    CreateCheckAnimation(invisibleScore_Text, invisibleCheckImage);
//                }
//            });
//        }
//        else
//        {
//            invisibleScore_Text.text = GameManager.InvisibleScore.ToString();
//            invisibleCheckImage.SetActive(false);
//        }
//    }

//}
//private void UpdateMovesScore()
//{
//    if (GameManager.MovesGoalScore > 0)
//    {
//        string movesText = totalMoves.text;
//        float floatValue = float.Parse(movesText);

//        if (floatValue > GameManager.MovesScore)
//        {

//            DOTween.To(() => floatValue, x => floatValue = x, GameManager.MovesScore, 0.5f)
//            .OnUpdate(() =>
//            {
//                int t = (int)floatValue;
//                totalMoves.text = t.ToString();

//                // Call function when the value reaches 0
//                if (floatValue == 0 && !IsScoreReached())
//                {
//                    if (characterAnimDriver != null)
//                        characterAnimDriver.PlayLose();

//                    UIController.ShowPage<OutOfMovesPopup, LevelFailedType>(LevelFailedType.NoMoves);
//                }
//            });

//            if (characterAnimDriver != null)
//                characterAnimDriver.OnMoveCountChanged();
//        }
//        else
//        {
//            totalMoves.text = GameManager.MovesScore.ToString();

//            if (characterAnimDriver != null)
//                characterAnimDriver.ResetAnim();
//        }


//    }

//}