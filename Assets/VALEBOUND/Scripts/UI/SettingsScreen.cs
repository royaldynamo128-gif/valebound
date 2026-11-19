using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Valebound.Systems;
using Valebound;
using Valebound.Vehicle;

namespace Valebound.UI
{
/// <summary>Settings screen: sliders & toggles writing GameSettings.</summary>
    public class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider ambienceSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Toggle leftHandedToggle;
        [SerializeField] private Toggle showFpsToggle;
        [SerializeField] private TMP_Dropdown graphicsDropdown;

        private GameSettings settings;

        private void OnEnable()
        {
            settings = SaveSystem.LoadSettings();
            if (musicSlider != null) { musicSlider.value = settings.musicVolume; musicSlider.onValueChanged.AddListener(v => { settings.musicVolume = v; Systems.AudioManager.Instance?.SetMusicVolume(v); }); }
            if (sfxSlider != null) { sfxSlider.value = settings.sfxVolume; sfxSlider.onValueChanged.AddListener(v => settings.sfxVolume = v); }
            if (ambienceSlider != null) { ambienceSlider.value = settings.ambienceVolume; ambienceSlider.onValueChanged.AddListener(v => settings.ambienceVolume = v); }
            if (sensitivitySlider != null) { sensitivitySlider.value = settings.cameraSensitivity; sensitivitySlider.onValueChanged.AddListener(v => settings.cameraSensitivity = v); }
            if (invertYToggle != null) { invertYToggle.isOn = settings.invertCameraY; invertYToggle.onValueChanged.AddListener(v => settings.invertCameraY = v); }
            if (leftHandedToggle != null) { leftHandedToggle.isOn = settings.leftHanded; leftHandedToggle.onValueChanged.AddListener(v => settings.leftHanded = v); }
            if (showFpsToggle != null) { showFpsToggle.isOn = settings.showFps; showFpsToggle.onValueChanged.AddListener(v => settings.showFps = v); }
            if (graphicsDropdown != null)
            {
                graphicsDropdown.value = settings.graphicsTier;
                graphicsDropdown.onValueChanged.AddListener(i => { settings.graphicsTier = i; SaveSystem.SaveSettings(settings); });
            }
        }

        private void OnDisable()
        {
            if (settings != null) SaveSystem.SaveSettings(settings);
        }
    }
}
