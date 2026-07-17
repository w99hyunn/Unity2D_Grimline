using System.Collections.Generic;
using System.Linq;
using Grimline.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Grimline.UI
{
    [RequireComponent(typeof(OptionsUIController))]
    public class OptionsUIView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private TMP_Dropdown fullscreenModeDropdown;
        [SerializeField] private TMP_Dropdown frameRateDropdown;
        [SerializeField] private Toggle vSyncToggle;
        [SerializeField] private TMP_Dropdown qualityDropdown;
        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private AudioMixer bgmMixer;
        [SerializeField] private AudioMixer sfxMixer;

        public TMP_Dropdown ResolutionDropdown => resolutionDropdown;
        public TMP_Dropdown FullscreenModeDropdown => fullscreenModeDropdown;
        public TMP_Dropdown FrameRateDropdown => frameRateDropdown;
        public Toggle VSyncToggle => vSyncToggle;
        public TMP_Dropdown QualityDropdown => qualityDropdown;
        public Slider BgmVolumeSlider => bgmVolumeSlider;
        public Slider SfxVolumeSlider => sfxVolumeSlider;

        public void FillResolutionOptions(IReadOnlyList<string> labels)
        {
            FillDropdown(resolutionDropdown, labels);
        }

        public void FillFullscreenModeOptions(IReadOnlyList<string> labels)
        {
            FillDropdown(fullscreenModeDropdown, labels);
        }

        public void FillFrameRateOptions(IReadOnlyList<string> labels)
        {
            FillDropdown(frameRateDropdown, labels);
        }

        public void FillQualityOptions(IReadOnlyList<string> labels)
        {
            FillDropdown(qualityDropdown, labels);
        }

        public void SyncResolutionIndexWithoutNotify(int index)
        {
            resolutionDropdown.SetValueWithoutNotify(index);
        }

        public void SyncFullscreenModeIndexWithoutNotify(int index)
        {
            fullscreenModeDropdown.SetValueWithoutNotify(index);
        }

        public void SyncFrameRateIndexWithoutNotify(int index)
        {
            frameRateDropdown.SetValueWithoutNotify(index);
        }

        public void SyncVSyncWithoutNotify(bool isOn)
        {
            vSyncToggle.SetIsOnWithoutNotify(isOn);
        }

        public void SyncQualityIndexWithoutNotify(int index)
        {
            qualityDropdown.SetValueWithoutNotify(index);
        }

        public void SyncBgmSliderWithoutNotify(float value)
        {
            bgmVolumeSlider.SetValueWithoutNotify(value);
        }

        public void SyncSfxSliderWithoutNotify(float value)
        {
            sfxVolumeSlider.SetValueWithoutNotify(value);
        }

        public void ApplyBgmVolume(float linear01)
        {
            AudioVolumeSettings.ApplyBgmVolume(bgmMixer, linear01);
        }

        public void ApplySfxVolume(float linear01)
        {
            AudioVolumeSettings.ApplySfxVolume(sfxMixer, linear01);
        }

        private static void FillDropdown(TMP_Dropdown dropdown, IReadOnlyList<string> labels)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(labels.Select(s => new TMP_Dropdown.OptionData(s)).ToList());
        }

    }
}
