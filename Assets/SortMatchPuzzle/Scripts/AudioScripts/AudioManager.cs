using UnityEngine;

namespace SortMatchPuzzle
{
    public class AudioManager : Singleton<AudioManager>
    {
        // Start is called before the first frame update
        [SerializeField] public AudioSource _musicSource;
        [SerializeField] public AudioSource _SFXSource;

        public AudioClip background;
        public AudioClip touch;
        public AudioClip win1;
        public AudioClip win2;
        public AudioClip blockMatch;
        public AudioClip blockMove;
        public AudioClip blockSet;
        public AudioClip blockShake;
        public AudioClip checkAnim;
        public AudioClip recolor;
        public AudioClip shuffle;
        public AudioClip unlocked;
        public AudioClip coins;
        public AudioClip coinTouch;
        public AudioClip levelFail;
        public AudioClip outOfMoveEnter;
        public AudioClip outOfMoveExit;
        public AudioClip levelStartGameBoardEnter;
        public AudioClip boosterCreate;
        public AudioClip boosterPickUp;
        public AudioClip purchaseComplete;


        public void OnEnable()
        {
            EventManager.ChangeMusicSetting += ChangeMusicSetting;

        }
        public void OnDisable()
        {
            EventManager.ChangeMusicSetting -= ChangeMusicSetting;
        }
        private void Start()
        {
            ChangeMusicSetting();
        }
        public void ChangeMusicSetting()
        {
            if (GameManager.IsMusicEnable)
            {
                _musicSource.clip = background;
                _musicSource.Play();
            }
            else
            {
                _musicSource.Stop();
            }

        }
        public void PlaySFX(AudioClip playAudio)
        {
            // 某些页面的音效字段在预制体上漏配，PlayOneShot(null) 会在 WebGL 里刷警告
            if (playAudio == null || _SFXSource == null) return;

            if (GameManager.IsSoundEnable)
            {
                _SFXSource.PlayOneShot(playAudio);
            }
        }
       
        public void StopSFX()
        {
            _SFXSource.Stop();
        }
    }
}
