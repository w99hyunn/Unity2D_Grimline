using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace Grimline.Sound
{
    public class MusicController : MonoBehaviour
    {
        private const string MainScene = "Main";
        private const string PrologueScene = "Prologue";
        private const string DungeonScene = "Dungeon";

        [SerializeField] private AudioClip mainBgm;
        [SerializeField] private AudioClip ingameBgm;
        [SerializeField] private AudioMixer bgmMixer;
        [SerializeField] private AudioMixer sfxMixer;

        private AudioSource audioSource;

        private void Awake()
        {
            TryGetComponent<AudioSource>(out audioSource);
            AudioVolumeSettings.ApplySavedVolumes(bgmMixer, sfxMixer);
            SceneManager.sceneLoaded += OnSceneLoaded;
            PlayBgmForLoadedScene();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlaySceneBgm(scene.name);
        }

        private void PlayBgmForLoadedScene()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                    continue;

                if (!TryGetSceneBgm(scene.name, out AudioClip bgm))
                    continue;

                PlayBgm(bgm);
                return;
            }
        }

        private void PlaySceneBgm(string sceneName)
        {
            if (!TryGetSceneBgm(sceneName, out AudioClip bgm))
                return;

            PlayBgm(bgm);
        }

        private void PlayBgm(AudioClip bgm)
        {
            if (audioSource.clip == bgm)
            {
                if (!audioSource.isPlaying)
                    audioSource.Play();
                return;
            }

            audioSource.clip = bgm;

            if (bgm == null)
            {
                audioSource.Stop();
                return;
            }

            audioSource.Play();
        }

        private bool TryGetSceneBgm(string sceneName, out AudioClip bgm)
        {
            switch (sceneName)
            {
                case MainScene:
                    bgm = mainBgm;
                    return true;

                case PrologueScene:
                case DungeonScene:
                    bgm = ingameBgm;
                    return true;

                default:
                    bgm = null;
                    return false;
            }
        }
    }
}
