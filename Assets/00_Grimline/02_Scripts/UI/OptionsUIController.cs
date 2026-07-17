using System;
using System.Collections.Generic;
using System.Linq;
using Grimline.Sound;
using UnityEngine;

namespace Grimline.UI
{
    [RequireComponent(typeof(OptionsUIView))]
    public class OptionsUIController : MonoBehaviour
    {
        private const string RESOLUTION_INDEX = "Resolution";
        private const string FULLSCREEN_MODE_INDEX = "FullscreenMode";
        private const string FRAME_RATE_INDEX = "FrameRate";
        private const string VSYNC_INDEX = "VSync";
        private const string QUALITY_INDEX = "Quality";
        private OptionsUIView view;
        private readonly List<Resolution> _resolutions = new List<Resolution>();
        private readonly FullScreenMode[] _fullScreenModes =
        {
            FullScreenMode.ExclusiveFullScreen,
            FullScreenMode.FullScreenWindow,
            FullScreenMode.Windowed
        };
        private readonly int[] _targetFrameRates = { 30, 60, 120, -1 };
        private readonly string[] _fullscreenLabels = { "전체 화면", "전체 창 모드", "창 모드" };
        private readonly string[] _frameRateLabels = { "30 FPS", "60 FPS", "120 FPS", "제한 없음" };

        private void Awake()
        {
            TryGetComponent<OptionsUIView>(out view);
        }

        private void Start()
        {
            PopulateDropdowns();
            ApplySavedSettings();
            SyncControlsFromPrefsOrCurrent();
            BindControls();
        }

        private void OnDisable()
        {
            UnbindControls();
        }

        private void PopulateDropdowns()
        {
            BuildResolutionDropdown();
            view.FillFullscreenModeOptions(_fullscreenLabels);
            view.FillFrameRateOptions(_frameRateLabels);
            view.FillQualityOptions(QualitySettings.names);
        }

        private void BindControls()
        {
            view.ResolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
            view.FullscreenModeDropdown.onValueChanged.AddListener(OnFullscreenModeChanged);
            view.FrameRateDropdown.onValueChanged.AddListener(OnFrameRateChanged);
            view.VSyncToggle.onValueChanged.AddListener(OnVSyncToggleChanged);
            view.QualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            view.BgmVolumeSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
            view.SfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }

        private void UnbindControls()
        {
            view.ResolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
            view.FullscreenModeDropdown.onValueChanged.RemoveListener(OnFullscreenModeChanged);
            view.FrameRateDropdown.onValueChanged.RemoveListener(OnFrameRateChanged);
            view.VSyncToggle.onValueChanged.RemoveListener(OnVSyncToggleChanged);
            view.QualityDropdown.onValueChanged.RemoveListener(OnQualityChanged);
            view.BgmVolumeSlider.onValueChanged.RemoveListener(OnBgmVolumeChanged);
            view.SfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
        }

        private void BuildResolutionDropdown()
        {
            _resolutions.Clear();
            var best = new Dictionary<(int w, int h), Resolution>();
            foreach (var r in Screen.resolutions)
            {
                if ((long)r.width * 9 != (long)r.height * 16)
                    continue;

                var key = (r.width, r.height);
                if (!best.TryGetValue(key, out var cur) || cur.refreshRateRatio.value < r.refreshRateRatio.value)
                    best[key] = r;
            }

            _resolutions.AddRange(best.Values.OrderBy(x => x.width * x.height));
            view.FillResolutionOptions(_resolutions.Select(r => $"{r.width} x {r.height}").ToList());
        }

        private void ApplySavedSettings()
        {
            if (PlayerPrefs.HasKey(RESOLUTION_INDEX) && _resolutions.Count > 0)
            {
                var ri = Mathf.Clamp(PlayerPrefs.GetInt(RESOLUTION_INDEX), 0, _resolutions.Count - 1);
                var r = _resolutions[ri];
                int modeIdx;
                if (PlayerPrefs.HasKey(FULLSCREEN_MODE_INDEX))
                    modeIdx = Mathf.Clamp(PlayerPrefs.GetInt(FULLSCREEN_MODE_INDEX), 0, _fullScreenModes.Length - 1);
                else
                {
                    var idx = Array.IndexOf(_fullScreenModes, Screen.fullScreenMode);
                    modeIdx = idx < 0 ? 2 : idx;
                }

                Screen.SetResolution(r.width, r.height, _fullScreenModes[modeIdx], r.refreshRateRatio);
            }
            else if (PlayerPrefs.HasKey(FULLSCREEN_MODE_INDEX))
            {
                var modeIdx = Mathf.Clamp(PlayerPrefs.GetInt(FULLSCREEN_MODE_INDEX), 0, _fullScreenModes.Length - 1);
                Screen.fullScreenMode = _fullScreenModes[modeIdx];
                Screen.SetResolution(Screen.width, Screen.height, _fullScreenModes[modeIdx],
                    Screen.currentResolution.refreshRateRatio);
            }

            if (PlayerPrefs.HasKey(FRAME_RATE_INDEX))
            {
                var fi = Mathf.Clamp(PlayerPrefs.GetInt(FRAME_RATE_INDEX), 0, _targetFrameRates.Length - 1);
                Application.targetFrameRate = _targetFrameRates[fi];
            }

            if (PlayerPrefs.HasKey(VSYNC_INDEX))
                QualitySettings.vSyncCount = Mathf.Clamp(PlayerPrefs.GetInt(VSYNC_INDEX), 0, 2);

            if (PlayerPrefs.HasKey(QUALITY_INDEX) && QualitySettings.names.Length > 0)
            {
                var qi = Mathf.Clamp(PlayerPrefs.GetInt(QUALITY_INDEX), 0, QualitySettings.names.Length - 1);
                QualitySettings.SetQualityLevel(qi, true);
            }

            view.ApplyBgmVolume(PlayerPrefs.GetFloat(AudioVolumeSettings.BGM_VOLUME_PREF, 0.5f));
            view.ApplySfxVolume(PlayerPrefs.GetFloat(AudioVolumeSettings.SFX_VOLUME_PREF, 0.5f));
        }

        private void SyncControlsFromPrefsOrCurrent()
        {
            if (PlayerPrefs.HasKey(RESOLUTION_INDEX))
                view.SyncResolutionIndexWithoutNotify(PlayerPrefs.GetInt(RESOLUTION_INDEX));
            else
                view.SyncResolutionIndexWithoutNotify(FindResolutionIndex(Screen.width, Screen.height));

            if (PlayerPrefs.HasKey(FULLSCREEN_MODE_INDEX))
                view.SyncFullscreenModeIndexWithoutNotify(PlayerPrefs.GetInt(FULLSCREEN_MODE_INDEX));
            else
            {
                var idx = Array.IndexOf(_fullScreenModes, Screen.fullScreenMode);
                view.SyncFullscreenModeIndexWithoutNotify(idx < 0 ? 2 : idx);
            }

            if (PlayerPrefs.HasKey(FRAME_RATE_INDEX))
                view.SyncFrameRateIndexWithoutNotify(PlayerPrefs.GetInt(FRAME_RATE_INDEX));
            else
            {
                var idx = Array.IndexOf(_targetFrameRates, Application.targetFrameRate);
                view.SyncFrameRateIndexWithoutNotify(idx < 0 ? _targetFrameRates.Length - 1 : idx);
            }

            if (PlayerPrefs.HasKey(VSYNC_INDEX))
                view.SyncVSyncWithoutNotify(PlayerPrefs.GetInt(VSYNC_INDEX) != 0);
            else
                view.SyncVSyncWithoutNotify(QualitySettings.vSyncCount != 0);

            if (QualitySettings.names.Length > 0)
            {
                var qualityIndex = PlayerPrefs.HasKey(QUALITY_INDEX)
                    ? Mathf.Clamp(PlayerPrefs.GetInt(QUALITY_INDEX), 0, QualitySettings.names.Length - 1)
                    : Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, QualitySettings.names.Length - 1);
                view.SyncQualityIndexWithoutNotify(qualityIndex);
            }

            view.SyncBgmSliderWithoutNotify(PlayerPrefs.GetFloat(AudioVolumeSettings.BGM_VOLUME_PREF, 0.5f));
            view.SyncSfxSliderWithoutNotify(PlayerPrefs.GetFloat(AudioVolumeSettings.SFX_VOLUME_PREF, 0.5f));
        }

        private int FindResolutionIndex(int width, int height)
        {
            for (var i = 0; i < _resolutions.Count; i++)
            {
                if (_resolutions[i].width == width && _resolutions[i].height == height)
                    return i;
            }

            return 0;
        }

        private void OnResolutionChanged(int index)
        {
            var r = _resolutions[index];
            Screen.SetResolution(r.width, r.height, Screen.fullScreenMode, r.refreshRateRatio);
            SavePref(RESOLUTION_INDEX, index);
        }

        private void OnFullscreenModeChanged(int index)
        {
            var mode = _fullScreenModes[index];
            Screen.fullScreenMode = mode;
            Screen.SetResolution(Screen.width, Screen.height, mode, Screen.currentResolution.refreshRateRatio);
            SavePref(FULLSCREEN_MODE_INDEX, index);
        }

        private void OnFrameRateChanged(int index)
        {
            Application.targetFrameRate = _targetFrameRates[index];
            SavePref(FRAME_RATE_INDEX, index);
        }

        private void OnVSyncToggleChanged(bool isOn)
        {
            QualitySettings.vSyncCount = isOn ? 1 : 0;
            SavePref(VSYNC_INDEX, QualitySettings.vSyncCount);
        }

        private void OnQualityChanged(int index)
        {
            QualitySettings.SetQualityLevel(index, true);
            SavePref(QUALITY_INDEX, index);
        }

        private void OnBgmVolumeChanged(float value)
        {
            view.ApplyBgmVolume(value);
            SavePref(AudioVolumeSettings.BGM_VOLUME_PREF, value);
        }

        private void OnSfxVolumeChanged(float value)
        {
            view.ApplySfxVolume(value);
            SavePref(AudioVolumeSettings.SFX_VOLUME_PREF, value);
        }

        private static void SavePref(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

        private static void SavePref(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }
    }
}
