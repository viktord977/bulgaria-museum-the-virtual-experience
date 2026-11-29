using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsManager : MonoBehaviour
{
    public static AudioSettingsManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";
    private const string VoiceKey = "VoiceVolume";

    private float musicValue;
    private float sfxValue;
    private float voiceValue;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    private void Start()
    {
        // AudioMixer.SetFloat is often ignored during Awake; apply the saved volumes again.
        ApplyMusicVolume(musicValue);
        ApplySFXVolume(sfxValue);
        ApplyVoiceVolume(voiceValue);
    }

    private void LoadSettings()
    {
        musicValue = PlayerPrefs.GetFloat(MusicKey, 1f);
        sfxValue = PlayerPrefs.GetFloat(SFXKey, 1f);
        voiceValue = PlayerPrefs.GetFloat(VoiceKey, 1f);

        ApplyMusicVolume(musicValue);
        ApplySFXVolume(sfxValue);
        ApplyVoiceVolume(voiceValue);
    }

    public void SetMusicVolume(float value)
    {
        musicValue = value;
        ApplyMusicVolume(value);
        PlayerPrefs.SetFloat(MusicKey, value);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value)
    {
        sfxValue = value;
        ApplySFXVolume(value);
        PlayerPrefs.SetFloat(SFXKey, value);
        PlayerPrefs.Save();
    }

    public void SetVoiceVolume(float value)
    {
        voiceValue = value;
        ApplyVoiceVolume(value);
        PlayerPrefs.SetFloat(VoiceKey, value);
        PlayerPrefs.Save();
    }

    public float GetMusicVolume()
    {
        return musicValue;
    }

    public float GetSFXVolume()
    {
        return sfxValue;
    }

    public float GetVoiceVolume()
    {
        return voiceValue;
    }

    private void ApplyMusicVolume(float value)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat(MusicKey, ToDecibels(value));
    }

    private void ApplySFXVolume(float value)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat(SFXKey, ToDecibels(value));
    }

    private void ApplyVoiceVolume(float value)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat(VoiceKey, ToDecibels(value));
    }

    private float ToDecibels(float value)
    {
        if (value <= 0.0001f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }
}