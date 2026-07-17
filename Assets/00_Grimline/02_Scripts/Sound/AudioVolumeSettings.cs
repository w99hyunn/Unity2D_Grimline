using UnityEngine;
using UnityEngine.Audio;

namespace Grimline.Sound
{
    public static class AudioVolumeSettings
    {
        public const string BGM_VOLUME_PREF = "BgmVolume";
        public const string SFX_VOLUME_PREF = "SfxVolume";

        private const string BGM_VOLUME_PARAMETER = "BGM_VOLUME";
        private const string SFX_VOLUME_PARAMETER = "SFX_VOLUME";

        public static void ApplySavedVolumes(AudioMixer bgmMixer, AudioMixer sfxMixer)
        {
            ApplyBgmVolume(bgmMixer, PlayerPrefs.GetFloat(BGM_VOLUME_PREF, 0.5f));
            ApplySfxVolume(sfxMixer, PlayerPrefs.GetFloat(SFX_VOLUME_PREF, 0.5f));
        }

        public static void ApplyBgmVolume(AudioMixer mixer, float linear01)
        {
            mixer.SetFloat(BGM_VOLUME_PARAMETER, SliderValueToDecibel(linear01));
        }

        public static void ApplySfxVolume(AudioMixer mixer, float linear01)
        {
            mixer.SetFloat(SFX_VOLUME_PARAMETER, SliderValueToDecibel(linear01));
        }

        private static float SliderValueToDecibel(float value)
        {
            if (value <= 0f)
                return -80f;

            return Mathf.Log10(value) * 20f;
        }
    }
}
