using UnityEngine;
using DG.Tweening;
using TMPro;

namespace SortMatchPuzzle
{
    public class TutorialOverlayPopup : MonoBehaviour
    {
        [SerializeField] private GameObject backImage;
        [SerializeField] private GameObject arrowUp;
        [SerializeField] private GameObject arrowDown;
        [SerializeField] private TMP_Text textMessage;
        [SerializeField] private GameObject messageBox;
        [SerializeField] private TMP_Text messageBoxText;

        public void Init()
        {
            ResetAllObjects();
        }
        public void ActiveBoosterTutorial(Transform destTransform, string textMessage)
        {
            backImage.SetActive(true);
            Vector3 localPosition = arrowDown.transform.parent.InverseTransformPoint(destTransform.position);

            RectTransform arrowRect = arrowDown.transform as RectTransform;
            Vector3 adjustedPosition = new Vector3(localPosition.x, localPosition.y + (arrowRect.rect.height * arrowRect.pivot.y) + 50f, localPosition.z);

            ActivateArrow(arrowDown.transform, adjustedPosition);
            messageBox.SetActive(true);
            messageBoxText.text = textMessage;
        }

        public void ActiveFirstTutorial(Transform destTransform, string message, int yDirection)
        {
            ResetAllObjects();
            backImage.SetActive(true);
           
            int multiplier = yDirection == 1 ? -1 : 1;
            GameObject arrow = yDirection == 1 ? arrowUp : arrowDown;
            RectTransform arrowRect = arrowDown.transform as RectTransform;

            float destHeight = destTransform.GetComponent<SpriteRenderer>().bounds.size.y;
            RectTransform canvasRect = GameManager.Instance.MainCanvas.GetComponent<RectTransform>();

            Camera uiCamera = GameManager.Instance.MainCanvas.worldCamera;

            Vector3 updatedWorldPos = destTransform.position;
            updatedWorldPos.y = updatedWorldPos.y + (multiplier * destHeight / 2f);

            Vector3 screenPos = uiCamera.WorldToScreenPoint(updatedWorldPos);

            Vector2 localPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, uiCamera, out localPosition);

            Vector3 arrowPosition = new Vector3(localPosition.x,
                localPosition.y + (multiplier * arrowRect.rect.height * arrowRect.pivot.y),
                0);

            ActivateArrow(arrow.transform, arrowPosition, multiplier);
            ActiveTextMessage(new Vector3(arrowPosition.x, arrowPosition.y + (multiplier * arrowRect.rect.height * arrowRect.pivot.y) + (multiplier * 10), 0), message);

        }
        public void ActiveFirstTutorialMessage(Transform destTransform, string message)
        {
            ResetAllObjects();
            backImage.SetActive(true);

            float destHeight = destTransform.GetComponent<SpriteRenderer>().bounds.size.y;
            RectTransform canvasRect = GameManager.Instance.MainCanvas.GetComponent<RectTransform>();

            Camera uiCamera = GameManager.Instance.MainCanvas.worldCamera;

            Vector3 updatedWorldPos = destTransform.position;
            updatedWorldPos.y = updatedWorldPos.y + (destHeight / 2f);

            Vector3 screenPos = uiCamera.WorldToScreenPoint(updatedWorldPos);

            Vector2 localPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, uiCamera, out localPosition);


            ActiveTextMessage(new Vector3(localPosition.x, localPosition.y + 150f, 0), message);

        }
        private void ActiveTextMessage(Vector3 localPosition, string message)
        {
            textMessage.gameObject.SetActive(true);
            textMessage.transform.localPosition = localPosition;
            textMessage.text = message;
        }
        public static void ActivateArrow(Transform arrowTransform, Vector3 localPosition, int multiplier = -1)
        {
            if (arrowTransform == null)
            {
                Debug.LogError("Arrow Transform is null!");
                return;
            }

            arrowTransform.gameObject.SetActive(true);
            arrowTransform.localPosition = localPosition;

            // Stop previous animations (if any)
            arrowTransform.DOKill();

            // Move arrow up and down
            float moveAmount = -multiplier * 40f; // Adjust this for the distance
            float duration = 0.5f; // Adjust for speed

            arrowTransform.DOLocalMoveY(arrowTransform.localPosition.y + moveAmount, duration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
        public void ResetAllObjects()
        {
            arrowUp.SetActive(false);
            arrowDown.SetActive(false);
            textMessage.gameObject.SetActive(false);
            messageBox.SetActive(false);
            backImage.SetActive(false);
            KillAnimation();
        }
        private void KillAnimation()
        {
            arrowUp.transform.DOKill();
            arrowDown.transform.DOKill();
        }

    }
}
