using Grimline.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Grimline.UI
{
    [RequireComponent(typeof(DungeonUIController))]
    public class DungeonUIView : MonoBehaviour
    {
        [SerializeField] private Image roundImage;
        [SerializeField] private Sprite[] roundSprites = new Sprite[5];
        [SerializeField] private TMP_Text roundText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private Color normalTimerColor = Color.white;
        [SerializeField] private Color waitingTimerColor = Color.yellow;
        [SerializeField] private CanvasGroup messageCanvasGroup;
        [SerializeField] private RectTransform messageRect;
        [SerializeField] private TMP_Text mainMessageText;
        [SerializeField] private TMP_Text subMessageText;
        [SerializeField] private GameObject restartButton;
        [SerializeField] private GameObject returnButton;
        [SerializeField] private GameObject closeButton;

        public bool IsMessageOverlayVisible => messageCanvasGroup.alpha > 0.01f;

        public void Init()
        {
            messageCanvasGroup.alpha = 0f;
            SetMessagePanelHeight(0f);
            HideAllFooterButtons();
            mainMessageText.text = "";
            subMessageText.text = "";
        }

        public void UpdateRoundDisplay(int waveSpriteIndex, string stageNumberText)
        {
            roundImage.sprite = roundSprites[waveSpriteIndex];
            roundText.text = stageNumberText;
        }

        public void SetTimerDisplay(string text, bool useWaitingColor)
        {
            timerText.color = useWaitingColor ? waitingTimerColor : normalTimerColor;
            timerText.text = text;
        }

        public void HideAllFooterButtons()
        {
            restartButton.SetActive(false);
            returnButton.SetActive(false);
            closeButton.SetActive(false);
        }

        public void SetFooterGameOver()
        {
            restartButton.SetActive(true);
            returnButton.SetActive(true);
            closeButton.SetActive(false);
        }

        public void SetFooterPause()
        {
            restartButton.SetActive(true);
            returnButton.SetActive(true);
            closeButton.SetActive(true);
        }

        public void PrepareMessage()
        {
            messageCanvasGroup.alpha = 0f;
            SetMessagePanelHeight(0f);
            HideAllFooterButtons();
            mainMessageText.text = "";
            subMessageText.text = "";
            mainMessageText.maxVisibleCharacters = int.MaxValue;
            subMessageText.maxVisibleCharacters = int.MaxValue;
        }

        public void SetMessageCanvasAlpha(float alpha)
        {
            messageCanvasGroup.alpha = alpha;
        }

        public void SetMessagePanelHeight(float height)
        {
            messageRect.sizeDelta = new Vector2(messageRect.sizeDelta.x, height);
        }

        public async Awaitable TypewriterMainAsync(string message, bool useUnscaledTypewriter)
        {
            await Utils.Utils.TypewriterAsync(mainMessageText, message, useUnscaledTypewriter);
        }

        public async Awaitable TypewriterSubAsync(string message, bool useUnscaledTypewriter)
        {
            await Utils.Utils.TypewriterAsync(subMessageText, message, useUnscaledTypewriter);
        }
    }
}
