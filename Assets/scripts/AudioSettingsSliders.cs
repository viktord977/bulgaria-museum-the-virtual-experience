using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsSliders : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider voiceSlider;

    private bool isUpdatingUI = false;
    private bool warnedNoManager = false;

    private void OnEnable()
    {
        SyncSlidersFromSettings();
    }

    private void Start()
    {
        SetupSliders();
        SyncSlidersFromSettings();
    }

    private void SetupSliders()
    {
        ConfigureSlider(musicSlider);
        ConfigureSlider(sfxSlider);
        ConfigureSlider(voiceSlider);
    }

    private void ConfigureSlider(Slider slider)
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    public void SyncSlidersFromSettings()
    {
        if (AudioSettingsManager.Instance == null) return;

        isUpdatingUI = true;

        if (musicSlider != null)
            musicSlider.value = AudioSettingsManager.Instance.GetMusicVolume();

        if (sfxSlider != null)
            sfxSlider.value = AudioSettingsManager.Instance.GetSFXVolume();

        if (voiceSlider != null)
            voiceSlider.value = AudioSettingsManager.Instance.GetVoiceVolume();

        isUpdatingUI = false;
    }

    public void OnMusicSliderChanged(float value)
    {
        if (isUpdatingUI) return;
        if (!HasManager()) return;
        AudioSettingsManager.Instance.SetMusicVolume(value);
    }

    public void OnSFXSliderChanged(float value)
    {
        if (isUpdatingUI) return;
        if (!HasManager()) return;
        AudioSettingsManager.Instance.SetSFXVolume(value);
    }

    public void OnVoiceSliderChanged(float value)
    {
        if (isUpdatingUI) return;
        if (!HasManager()) return;
        AudioSettingsManager.Instance.SetVoiceVolume(value);
    }

    /// <summary>
    /// True when the AudioSettingsManager singleton exists. Logs one clear warning
    /// if it is missing (e.g. when a scene is entered directly without first going
    /// through MainMenu, where the DontDestroyOnLoad manager normally spawns).
    /// </summary>
    private bool HasManager()
    {
        if (AudioSettingsManager.Instance != null) return true;

        if (!warnedNoManager)
        {
            warnedNoManager = true;
            Debug.LogWarning(
                $"{name}: AudioSettingsManager not found in the scene. Volume sliders will not " +
                "work. Add an AudioSettingsManager (with the AudioMixer assigned) to this scene, " +
                "or always start play from the MainMenu scene.", this);
        }
        return false;
    }
}