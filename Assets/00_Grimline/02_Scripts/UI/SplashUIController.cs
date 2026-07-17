using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimline.UI
{
    [RequireComponent(typeof(SplashUIView))]
    public class SplashUIController : MonoBehaviour
    {
        [SerializeField] private string mainSceneName = "Main";
        private SplashUIView view;

        private void Awake()
        {
            TryGetComponent<SplashUIView>(out view);
            view.Init();
        }

        private async void Start()
        {
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(mainSceneName, LoadSceneMode.Single);
            loadOp.allowSceneActivation = false;

            await view.RunSplashFadeSequenceAsync();

            while (loadOp.progress < 0.9f)
                await Awaitable.NextFrameAsync();

            loadOp.allowSceneActivation = true;
        }
    }
}
