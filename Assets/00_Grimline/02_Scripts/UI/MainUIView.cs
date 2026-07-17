using System;
using UnityEngine;

namespace Grimline.UI
{
    [RequireComponent(typeof(MainUIController))]
    public class MainUIView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup splashParentCanvas;
        [SerializeField] private CanvasGroup optionsCanvas;
        [SerializeField] private CanvasGroup sceneFadeoutCanvas;
        [SerializeField] private PopupUI popupUI;

        public void Init()
        {
            optionsCanvas.alpha = 0f;
            sceneFadeoutCanvas.alpha = 0f;
            sceneFadeoutCanvas.gameObject.SetActive(false);
            Utils.Utils.CanvasOpen(splashParentCanvas, true, 0.5f);
        }

        public void OpenOptionsCanvas()
        {
            Utils.Utils.CanvasOpen(optionsCanvas, false);
        }

        public void CloseOptionsCanvas()
        {
            Utils.Utils.CanvasClose(optionsCanvas, false);
        }

        public void ShowQuitConfirmation(Action onConfirm)
        {
            popupUI.Show("게임 종료", "게임을 종료하시겠습니까?", onConfirm);
        }

        public void PrepareSceneFadeout()
        {
            sceneFadeoutCanvas.gameObject.SetActive(true);
        }

        public async Awaitable RunFadeoutSequenceAsync()
        {
            await Utils.Utils.CanvasOpenAsync(sceneFadeoutCanvas, true, 1f);
            await Awaitable.WaitForSecondsAsync(1f);
        }
    }
}
