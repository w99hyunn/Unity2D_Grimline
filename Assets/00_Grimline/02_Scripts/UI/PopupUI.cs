using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Grimline.UI
{
    public class PopupUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button closeButton;

        private CanvasGroup popupParentCanvas;

        private void Awake()
        {
            TryGetComponent<CanvasGroup>(out popupParentCanvas);
            popupParentCanvas.alpha = 0f;
        }

        public void Show(string title, string message, Action onConfirm)
        {
            ClearButtonListeners();
            titleText.text = title;
            messageText.text = message;
            confirmButton.onClick.AddListener(() => onConfirm());
            closeButton.onClick.AddListener(Close);
            Utils.Utils.CanvasOpen(popupParentCanvas, false);
        }

        private void Close()
        {
            Utils.Utils.CanvasClose(popupParentCanvas, false);
            ClearButtonListeners();
        }

        private void ClearButtonListeners()
        {
            confirmButton.onClick.RemoveAllListeners();
            closeButton.onClick.RemoveAllListeners();
        }
    }
}
