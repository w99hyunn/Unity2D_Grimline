using UnityEngine;
using UnityEngine.SceneManagement;
using Grimline.Utils;

namespace Grimline.UI
{
    [RequireComponent(typeof(PrologueUIView))]
    public class PrologueUIController : MonoBehaviour
    {
        [SerializeField] private string dungeonSceneName = "Dungeon";

        [TextArea(2, 6)]
        [SerializeField] private string dialogueLine1 = "";

        [TextArea(2, 6)]
        [SerializeField] private string dialogueLine2 = "";

        private PrologueUIView view;

        private void Awake()
        {
            TryGetComponent<PrologueUIView>(out view);
            view.Init();
        }

        private async void Start()
        {
            Scene prologueScene = SceneManager.GetActiveScene();

            AsyncOperation dungeonLoad = SceneManager.LoadSceneAsync(dungeonSceneName, LoadSceneMode.Additive);
            dungeonLoad.allowSceneActivation = false;

            await view.RunPresentationAsync(dialogueLine1, dialogueLine2);

            while (dungeonLoad.progress < 0.9f)
                await Awaitable.NextFrameAsync();

            dungeonLoad.allowSceneActivation = true;
            while (!dungeonLoad.isDone)
                await Awaitable.NextFrameAsync();

            Scene dungeonScene = SceneManager.GetSceneByName(dungeonSceneName);
            SceneManager.SetActiveScene(dungeonScene);

            await view.CloseBackgroundAsync();

            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(prologueScene);
            while (!unloadOp.isDone)
                await Awaitable.NextFrameAsync();

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            WinTitle.TryApplyWindowsTitleBarColor(new Color(18f / 255f, 17f / 255f, 34f / 255f, 1f));
#endif
        }
    }
}
