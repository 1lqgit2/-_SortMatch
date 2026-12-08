using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace SortMatchPuzzle
{
    public class LogoIntroAnimator : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private RectTransform background;          // Blue‑cream badge
        [SerializeField] private RectTransform sortGroup;           // Parent for the SORT image (or per letter container)
        [SerializeField] private RectTransform matchGroup;          //MATCH image

        [Header("Timings (sec)")]
        [SerializeField] private float bgDuration = 0.40f;
        [SerializeField] private float sortDuration = 0.30f;
        [SerializeField] private float matchDuration = 0.30f;
        [SerializeField] private float zoomScale = 1.1f;

        [Header("Overlap ratios (0‑1)")]
        [Tooltip("0.5 = SORT starts when BG is 50 % done")]
        [Range(0, 1)]
        [SerializeField] private float bgToSortOverlap = 0.5f;
        [Tooltip("0.5 = MATCH starts when SORT is 50 % done")]
        [Range(0, 1)][SerializeField] private float sortToMatchOverlap = 0.5f;

        [Header("Easing / Positions")]
        
        [SerializeField] private Ease bgEase = Ease.OutBack;     // Pop feel
        [SerializeField] private Ease sortEase = Ease.OutBack;
        [SerializeField] private Ease matchEase = Ease.OutBack;

        private Sequence _seq;
        private Vector3 logoScale;
        private void Awake()
        {
            logoScale = transform.localScale;
        }
        void OnEnable()
        {
            PlayAnimation();
        }
        public void PlayAnimation()
        {
            /* ── 0) reset ─────────────────────────────────────────── */
            background.localScale = Vector3.zero;
            sortGroup.localScale = Vector3.zero;
            matchGroup.localScale = Vector3.zero;

            /* ── 1) calculate start offsets for overlaps ──────────── */
            float sortStartTime = bgDuration * bgToSortOverlap;                    // e.g. 0.2 s
            float matchStartTime = sortStartTime + sortDuration * sortToMatchOverlap;// e.g. 0.35 s

            /* ── 2) build sequence ───────────────────────────────── */
            _seq = DOTween.Sequence();

            // 1) BG pop
            _seq.Insert(0f, background.DOScale(1f, bgDuration).SetEase(bgEase));

            // 2) SORT pop overlaps BG
            _seq.Insert(sortStartTime, sortGroup.DOScale(zoomScale, sortDuration)
                                                .SetEase(sortEase)
                                                .OnComplete(() => sortGroup.DOScale(1f, 0.1f)));

            // 3) MATCH pop overlaps SORT
            _seq.Insert(matchStartTime, matchGroup.DOScale(zoomScale + 0.2f, matchDuration)
                                                  .SetEase(matchEase)
                                                  .OnComplete(() =>
                                                  {
                                                      // settle MATCH to 1
                                                      matchGroup.DOScale(1f, 0.1f).OnComplete(() =>
                                                      {
                                                         
                                                      });


                                                  }));

            _seq.Play();
        }

        void OnDisable()
        {
            _seq?.Kill();
            transform.localScale = logoScale;
        }
    }
}