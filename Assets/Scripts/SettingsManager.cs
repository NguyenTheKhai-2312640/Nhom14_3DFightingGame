using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Screen Settings")]
    [SerializeField] private Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Button applyButton;

    private Resolution[] resolutions;
    private List<Resolution> availableResolutions = new List<Resolution>();

    private void Start()
    {
        // Load audio settings
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);

        // Load screen settings
        LoadResolutions();

        fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 0) == 1;

        int savedWidth = PlayerPrefs.GetInt("ScreenWidth", Screen.width);
        int savedHeight = PlayerPrefs.GetInt("ScreenHeight", Screen.height);

        int selectedIndex = availableResolutions.FindIndex(
            r => r.width == savedWidth && r.height == savedHeight
        );

        if (selectedIndex < 0)
        {
            selectedIndex = availableResolutions.FindIndex(
                r => r.width == Screen.width && r.height == Screen.height
            );
        }

        resolutionDropdown.value = Mathf.Max(0, selectedIndex);
        resolutionDropdown.RefreshShownValue();

        // Apply button
        applyButton.onClick.AddListener(ApplySettings);
    }

    // ================= AUDIO =================

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume",
            Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);

        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume",
            Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);

        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    // ================= RESOLUTION =================

    private void LoadResolutions()
    {
        resolutions = Screen.resolutions;

        availableResolutions.Clear();
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        foreach (Resolution resolution in resolutions)
        {
            bool exists = availableResolutions.Exists(
                r => r.width == resolution.width &&
                     r.height == resolution.height
            );

            if (!exists)
            {
                availableResolutions.Add(resolution);

                options.Add(
                    resolution.width + " x " + resolution.height
                );
            }
        }

        if (options.Count == 0)
        {
            availableResolutions.Add(Screen.currentResolution);
            options.Add(
                Screen.currentResolution.width + " x " +
                Screen.currentResolution.height
            );
        }

        resolutionDropdown.AddOptions(options);
    }

    // ================= APPLY SETTINGS =================

    public void ApplySettings()
    {
        if (availableResolutions.Count == 0)
            return;

        int index = resolutionDropdown.value;

        Resolution resolution = availableResolutions[index];

        bool fullscreen = fullscreenToggle.isOn;

        Screen.SetResolution(
            resolution.width,
            resolution.height,
            fullscreen
        );

        // Save settings
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt("ScreenWidth", resolution.width);
        PlayerPrefs.SetInt("ScreenHeight", resolution.height);

        PlayerPrefs.Save();

        Debug.Log("Settings Applied!");
    }
}
