using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimline.UI
{
    [RequireComponent(typeof(MainUIView))]
    public class MainUIController : MonoBehaviour
    {
        private MainUIView view;
        private bool isOptionOpen = false;

        private void Awake()
        {
            TryGetComponent<MainUIView>(out view);
            view.Init();
        }

        public void OnGameStartButtonClicked()
        {
            _ = SceneFadeoutAsync();
        }

        public void OnOptionsButtonClicked()
        {
            if (isOptionOpen)
            {
                OnOptionsCloseButtonClicked();
                return;
            }
            view.OpenOptionsCanvas();
            isOptionOpen = true;
        }

        public void OnOptionsCloseButtonClicked()
        {
            view.CloseOptionsCanvas();
            isOptionOpen = false;
        }

        public void OnQuitButtonClicked()
        {
            view.ShowQuitConfirmation(() =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                return;
#else
                Application.Quit();
#endif
            });
        }

        private async Awaitable SceneFadeoutAsync()
        {
            view.PrepareSceneFadeout();
            AsyncOperation loadOp = SceneManager.LoadSceneAsync("Prologue");
            loadOp.allowSceneActivation = false;

            await view.RunFadeoutSequenceAsync();

            while (loadOp.progress < 0.9f)
                await Awaitable.NextFrameAsync();

            loadOp.allowSceneActivation = true;
        }
    }
}
