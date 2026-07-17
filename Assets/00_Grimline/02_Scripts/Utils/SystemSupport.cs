using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimline.Utils
{
    public static class SystemSupport
    {
        private const string SYSTEM_SCENE_NAME = "System";

        private static bool isLoadingSystemScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Initialize()
        {
            isLoadingSystemScene = false;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            EnsureSystemSceneLoaded();
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureSystemSceneLoaded();
        }

        private static void EnsureSystemSceneLoaded()
        {
            if (isLoadingSystemScene)
                return;

            Scene systemScene = SceneManager.GetSceneByName(SYSTEM_SCENE_NAME);
            if (systemScene.IsValid() && systemScene.isLoaded)
                return;

            isLoadingSystemScene = true;
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(SYSTEM_SCENE_NAME, LoadSceneMode.Additive);
            loadOperation.completed += _ => isLoadingSystemScene = false;
        }
    }
}
