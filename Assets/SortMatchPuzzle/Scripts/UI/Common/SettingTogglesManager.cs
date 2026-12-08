using UnityEngine;
using UnityEngine.UI;

namespace SortMatchPuzzle
{
    public class SettingTogglesManager : MonoBehaviour
    {
        [Header("UI Sprites")]
        [SerializeField] private GameObject[] musicToggleSprites;
        [SerializeField] private GameObject[] soundToggleSprites;
        [SerializeField] private GameObject[] vibrateToggleSprites;

        [Header("Buttons")]
        [SerializeField] private Button musicToggleButton;
        [SerializeField] private Button noMusicToggleButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private Button noSoundToggleButton;
        [SerializeField] private Button vibrateToggleButton;
        [SerializeField] private Button noVibrateToggleButton;

        private void Awake()
        {

            // Cache Button components
            Button musicButton1 = musicToggleSprites[0].GetComponent<Button>();
            Button musicButton2 = musicToggleSprites[1].GetComponent<Button>();
            Button soundButton1 = soundToggleSprites[0].GetComponent<Button>();
            Button soundButton2 = soundToggleSprites[1].GetComponent<Button>();
            Button vibrateButton1 = vibrateToggleSprites[0].GetComponent<Button>();
            Button vibrateButton2 = vibrateToggleSprites[1].GetComponent<Button>();

            // Add listeners to the buttons
            musicButton1.onClick.AddListener(OnClickMusic);
            musicButton2.onClick.AddListener(OnClickMusic);
            soundButton1.onClick.AddListener(OnClickSound);
            soundButton2.onClick.AddListener(OnClickSound);
            vibrateButton1.onClick.AddListener(OnClickVibrate);
            vibrateButton2.onClick.AddListener(OnClickVibrate);

            // Apply AddScaler method to the buttons
            musicButton1.AddScaler(ButtonShape.Round);
            musicButton2.AddScaler(ButtonShape.Round);
            soundButton1.AddScaler(ButtonShape.Round);
            soundButton2.AddScaler(ButtonShape.Round);
            vibrateButton1.AddScaler(ButtonShape.Round);
            vibrateButton2.AddScaler(ButtonShape.Round);
        }

        private void OnEnable()
        {
            EventManager.ChangeSoundSetting += UpdateSoundUI;
            EventManager.ChangeMusicSetting += UpdateMusicUI;
            EventManager.ChangeVibrateSetting += UpdateVibrateUI;

            // Initialize UI based on current settings
            UpdateSoundUI();
            UpdateMusicUI();
            UpdateVibrateUI();
        }

        private void OnDisable()
        {
            EventManager.ChangeSoundSetting -= UpdateSoundUI;
            EventManager.ChangeMusicSetting -= UpdateMusicUI;
            EventManager.ChangeVibrateSetting -= UpdateVibrateUI;
        }

        private void UpdateSoundUI()
        {
            soundToggleSprites[0].SetActive(GameManager.IsSoundEnable);
            soundToggleSprites[1].SetActive(!GameManager.IsSoundEnable);
        }

        private void UpdateMusicUI()
        {
            musicToggleSprites[0].SetActive(GameManager.IsMusicEnable);
            musicToggleSprites[1].SetActive(!GameManager.IsMusicEnable);
        }

        private void UpdateVibrateUI()
        {
            vibrateToggleSprites[0].SetActive(GameManager.IsVibrateEnable);
            vibrateToggleSprites[1].SetActive(!GameManager.IsVibrateEnable);
        }

        public void OnClickSound()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            GameManager.IsSoundEnable = !GameManager.IsSoundEnable;
            EventManager.ChangeSoundSetting?.Invoke();
        }

        public void OnClickMusic()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            GameManager.IsMusicEnable = !GameManager.IsMusicEnable;
            EventManager.ChangeMusicSetting?.Invoke();
        }

        public void OnClickVibrate()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);
            GameManager.IsVibrateEnable = !GameManager.IsVibrateEnable;
            EventManager.ChangeVibrateSetting?.Invoke();
        }

    }
}