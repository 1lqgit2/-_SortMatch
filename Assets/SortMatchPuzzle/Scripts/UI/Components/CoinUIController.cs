using UnityEngine;
using DG.Tweening;
using TMPro;
using System.Collections.Generic;

namespace SortMatchPuzzle
{
    public class CoinUIController : MonoBehaviour
    {
        [SerializeField] private TMP_Text coinText;
        [SerializeField] private Transform coinFlyTarget;
        [SerializeField] private GameObject coinFlyPrefab;

        [SerializeField] private Transform centerSpawnPoint; //  optional, fallback to screen center
        [SerializeField] private ParticleSystem coinCollectParticles;

        [Header("Coin Floating Text")]
        [SerializeField] private GameObject floatingTextPrefab;

        private List<GameObject> spawnedCoins = new();
        private List<Tween> activeTweens = new();
        private GameObject floatingTextInstance;
        private Tween floatingTextTween;
        private Sequence masterSequence;

        private void OnEnable()
        {
            CoinManager.OnStartCoinAnimation += StartCoinAnimation;
            CoinManager.UpdateCoin += UpdateCoinDisplay;
            UpdateCoinDisplay();
        }

        private void OnDisable()
        {
            CoinManager.OnStartCoinAnimation -= StartCoinAnimation;
            CoinManager.UpdateCoin -= UpdateCoinDisplay;
        }

        public void StartCoinAnimation(int coinAmount)
        {
            SpawnCoinsWithDelay(coinAmount);
            TextAnimation(coinAmount);
        }
        public void StopCoinAnimation()
        {
            if (masterSequence != null && masterSequence.IsActive())
            {
                masterSequence.Kill();
                masterSequence = null;
            }

            // Kill all tweens before destroying coins
            foreach (var tween in activeTweens)
            {
                if (tween.IsActive()) tween.Kill();
            }
            activeTweens.Clear();


            foreach (var coin in spawnedCoins)
            {
                if (coin != null) Destroy(coin);
            }
            spawnedCoins.Clear();

            if (floatingTextTween != null && floatingTextTween.IsActive())
            {
                floatingTextTween.Kill();
                floatingTextTween = null;
            }

            if (floatingTextInstance != null)
            {
                Destroy(floatingTextInstance);
                floatingTextInstance = null;
            }

            CoinManager.ForceFinishAnimation();
        }
        public void UpdateCoinDisplay()
        {
            coinText.text = CoinManager.GoldCoin.ToString();
        }
        private void SpawnCoinsWithDelay(int coinAmount)
        {
            Vector3 start = centerSpawnPoint.position;

            masterSequence = DOTween.Sequence();

            for (int i = 0; i < coinAmount; i++)
            {
                Vector3 scatterOffset = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(-0.8f, 0.8f), 0);
                Vector3 spawnPos = start + scatterOffset;

                GameObject coin = Instantiate(coinFlyPrefab, start, Quaternion.identity);
                coin.transform.localScale = Vector3.zero;
                coin.transform.position = spawnPos;

                // Add animation offset
                Animator animator = coin.GetComponent<Animator>();
                if (animator != null)
                {
                    float randomOffset = Random.Range(0f, animator.GetCurrentAnimatorStateInfo(0).length);
                    animator.Play(0, 0, randomOffset / animator.GetCurrentAnimatorStateInfo(0).length);
                }

                spawnedCoins.Add(coin);

                Vector3 randomArcTarget = start + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f),0);

                Sequence coinSeq = DOTween.Sequence();
                coinSeq.Append(coin.transform.DOScale(1f, 0.5f))
                       .Join(coin.transform.DOMove(randomArcTarget, 0.6f))
                       .Append(coin.transform.DOMove(coinFlyTarget.position, 0.3f).SetEase(Ease.OutQuad))
                       .AppendCallback(() =>
                       {
                           AudioManager.Instance.PlaySFX(AudioManager.Instance.coinTouch);
                           CoinManager.OnCoinReach();
                           transform.DOScale(1f,0f);
                           if (coin != null)
                           {
                             
                               coinCollectParticles.Play();
                               transform.DOScale(0.8f, 0.05f).SetLoops(2, LoopType.Yoyo);
                               Destroy(coin);
                               spawnedCoins.Remove(coin);
                           }
                       });
                activeTweens.Add(coinSeq);
                masterSequence.Insert(i * 0.06f, coinSeq);
            }

            masterSequence.OnComplete(() =>
            {
                CoinManager.FinishAnimation();
                masterSequence.Kill();
                masterSequence = null;
            });
        }
        private void TextAnimation(int coinAmount)
        {
            Vector3 start = centerSpawnPoint.position;

            GameObject txt = Instantiate(floatingTextPrefab, start, Quaternion.identity);
            floatingTextInstance = txt;

            TextMeshPro tmp = txt.GetComponent<TextMeshPro>();

            tmp.text = "+" + coinAmount.ToString();
            tmp.alpha = 0f;

            Sequence seq = DOTween.Sequence();

            Vector3 midPos = txt.transform.position + new Vector3(0, 0.8f, 0);
            Vector3 finalPos = txt.transform.position + new Vector3(0, 1f, 0); ;

            floatingTextTween = seq.Append(tmp.DOFade(1f, 0.2f)) // Fade in
               .Join(txt.transform.DOMoveY(midPos.y, 1.5f).SetEase(Ease.OutQuad)) // Move up a bit while fading in

               .Append(tmp.DOFade(0f, 1f)) // Start fading out
               .Join(txt.transform.DOMoveY(finalPos.y, 0.5f).SetEase(Ease.InQuad)) // Move up more while fading out

               .OnComplete(() =>
               {
                   Destroy(txt);
                   floatingTextInstance = null;
                   floatingTextTween = null;
               });
        }
    }
}
