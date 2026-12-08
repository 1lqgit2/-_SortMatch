using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SortMatchPuzzle
{
    public class BoosterUIBehavior : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] GameObject defaultElementsObjects;
        [SerializeField] GameObject lockStateObject;
        [SerializeField] private GameObject spriteBgObject;
        [SerializeField] private GameObject boosterIcon;
        [SerializeField] private GameObject lockSprite;
        [SerializeField] private GameObject plusIcon;
        [SerializeField] private GameObject totalCount;
        [SerializeField] private GameObject freeTag;
        [SerializeField] private ParticleSystem claimSpark;
        public Transform FreeTagTransform => freeTag.transform;

        [SerializeField] private ParticleSystem particle;

        [Header("Background Sprites")]
        [SerializeField] private Sprite activeBgSprite;
        [SerializeField] private Sprite inActiveBgSprite;

        protected BoosterBehavior behavior;
        public BoosterBehavior Behavior => behavior;

        protected BoosterSettings settings;
        public BoosterSettings Settings => settings;

        private bool isActive = false;
        public bool IsActive => isActive;

        private bool isLocked = false;
        public bool IsLocked => isLocked;


        private BoosterData boosterData;
        public BoosterData BoosterData => boosterData;
        private Button button;
        private int boosterCount;

        private bool isBusy = false;
        public bool IsBusy => isBusy;


        private bool isDisabled = false;
        public bool IsDisabled => isDisabled;
        private Transform targetButton;

        private int behaviorOriginalOrder;
        private Canvas behaviorCanvas;
        private GameManager _gm;
        private Image boosterIconImage;
        private Image spriteBgObjectImage;
        private TextMeshProUGUI boosterText;

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(() => OnButtonClicked());
            button.AddScaler(ButtonShape.Round, spriteBgObject.transform);
        }
        private void GetComponents()
        {
           
            boosterIconImage = boosterIcon.GetComponent<Image>();
            spriteBgObjectImage = spriteBgObject.GetComponent<Image>();
            boosterText = totalCount.GetComponentInChildren<TextMeshProUGUI>();

            behaviorCanvas = GetComponent<Canvas>();
            if (behaviorCanvas != null)
            {
                behaviorOriginalOrder = behaviorCanvas.sortingOrder; // Store original order

            }

        }
        public void Initialise(BoosterBehavior boosterBehavior)
        {
            GetComponents();

            behavior = boosterBehavior;
            settings = boosterBehavior.Settings;

            ApplyVisuals();

            isActive = false;
        }
        protected virtual void ApplyVisuals()
        {
            freeTag.SetActive(false);
            particle.gameObject.SetActive(false);
        }

        public void Activate()
        {
            isActive = true;
            gameObject.SetActive(true);
            SetBlockState();
            Redraw();
        }
        public void Disable()
        {
            isActive = false;

            gameObject.SetActive(false);
        }
        public void SetBlockState()
        {
            isLocked = !settings.IsUnlocked;

            lockStateObject.SetActive(isLocked);
            defaultElementsObjects.SetActive(!isLocked);
        }
        public void Redraw()
        {
            
            int amount = settings.Save;
            if (amount > 0)
            {
                plusIcon.SetActive(false);
                totalCount.SetActive(true);
                boosterText.text = amount.ToString();
            }
            else
            {
                plusIcon.SetActive(true);
                totalCount.SetActive(false);
            }

            OnSelection();

            behavior.OnRedrawn();
        }

        private void OnSelection()
        {
            boosterIconImage.sprite = isLocked || !behavior.IsSelectable ? settings.InActiveIcon : settings.Icon;
            spriteBgObjectImage.sprite = isLocked || !behavior.IsSelectable ? inActiveBgSprite : activeBgSprite;
         
            if (behavior.IsSelected)
            {
                totalCount.gameObject.SetActive(false);
            }
            
            if(behavior.Settings.Type == BoosterType.Undo)
            {
                particle.gameObject.SetActive(false);
                behaviorCanvas.sortingOrder = -1;
            }
            else
            {
                particle.gameObject.SetActive(behavior.IsSelected);
                behaviorCanvas.sortingOrder = behavior.IsSelected ? 1 : -1;
            }
           
            freeTag.SetActive(false);
        }

        public void OnButtonClicked()
        {
            if (GameManager.GameMode == GameMode.BlockAnimating) return;
            AudioManager.Instance.PlaySFX(AudioManager.Instance.touch);

            if (!settings.IsUnlocked)
            {
                UIController.ShowPage<SuccessErrorPopup, ToasterData>(new ToasterData(ToasterState.LockFeature, $"第 {settings.UnlockLevel} 关解锁"));
                return;
            }

            if (TutorialController.TutorialActive && behavior.IsSelected) return;

            if (settings.Save > 0)
            {
                if (!behavior.IsBusy)
                {
                    if (behavior.IsSelectable)
                    {
                        if (BoosterController.SelectBooster(settings.Type))
                        {
                        }
                    }
                    
                }
            }
            else
            {
                UIController.ShowPage<BoosterPurchasePopup, BoosterSettings>(settings);
            }
        }
        public void SetTutorialOrder()
        {
            behaviorCanvas.sortingOrder = 1;
            totalCount.gameObject.SetActive(false);
            freeTag.SetActive(true);
        }
        public void PlayClaimSpark()
        {
            claimSpark.Play();
        }
    }
}
