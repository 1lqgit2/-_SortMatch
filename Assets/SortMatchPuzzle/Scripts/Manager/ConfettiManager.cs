using DG.Tweening;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class ConfettiManager : MonoBehaviour
    {
        [SerializeField] private ParticleSystem winEffect;
        [SerializeField] private Camera cameraUI;
        [SerializeField] private float playWinDelay = 0.5f;
        Tween confettiDelayTween;
       
        private void OnEnable()
        {
            EventManager.OpenLevelComplete += WinPaticle;
            EventManager.CloseLevelComplete += HidePaticle;
        }

        private void OnDisable()
        {
            EventManager.OpenLevelComplete -= WinPaticle;
            EventManager.CloseLevelComplete -= HidePaticle;
        }
        private void WinPaticle()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.win1);
            
            confettiDelayTween = DOVirtual.DelayedCall(playWinDelay, () =>
            {
                winEffect.gameObject.SetActive(true);
                winEffect.Play();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.win2);
            });
        }
        private void HidePaticle()
        {
            confettiDelayTween?.Kill();
            winEffect.gameObject.SetActive(false);
            winEffect.Stop();
        }
    }
}